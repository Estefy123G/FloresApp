using FloresApp.Models;
using SQLite;

namespace FloresApp.Services;

/// <summary>
/// Acceso a SQLite local + validación de reglas de negocio.
/// Todas las reglas se validan aquí (no solo en la UI) para que no puedan saltarse.
/// </summary>
public class FincaService
{
    private const string NombreBd = "finca_rosas.db3";
    private SQLiteAsyncConnection? _db;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    // =====================================================================
    // Inicialización
    // =====================================================================
    private async Task<SQLiteAsyncConnection> DbAsync()
    {
        if (_db is not null) return _db;

        await _initLock.WaitAsync();
        try
        {
            if (_db is null)
            {
                var ruta = Path.Combine(FileSystem.AppDataDirectory, NombreBd);
                var db = new SQLiteAsyncConnection(ruta,
                    SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

                await db.CreateTableAsync<Variedad>();
                await db.CreateTableAsync<Caja>();
                await db.CreateTableAsync<Bonche>();

                if (await db.Table<Variedad>().CountAsync() == 0)
                    await db.InsertAllAsync(VariedadesIniciales());

                _db = db;
            }
        }
        finally
        {
            _initLock.Release();
        }
        return _db;
    }

    private static List<Variedad> VariedadesIniciales() => new()
    {
        new() { Nombre = "Freedom",    Color = "Rojo",    LongitudMinCm = 40, LongitudMaxCm = 90 },
        new() { Nombre = "Explorer",   Color = "Rojo",    LongitudMinCm = 50, LongitudMaxCm = 100 },
        new() { Nombre = "Mondial",    Color = "Blanco",  LongitudMinCm = 40, LongitudMaxCm = 90 },
        new() { Nombre = "Vendela",    Color = "Crema",   LongitudMinCm = 40, LongitudMaxCm = 80 },
        new() { Nombre = "Pink Floyd", Color = "Rosado",  LongitudMinCm = 50, LongitudMaxCm = 90 },
        new() { Nombre = "Brighton",   Color = "Amarillo", LongitudMinCm = 40, LongitudMaxCm = 70 },
    };

    // =====================================================================
    // Variedades
    // =====================================================================
    public async Task<List<Variedad>> GetVariedadesAsync()
    {
        var db = await DbAsync();
        return await db.Table<Variedad>().OrderBy(v => v.Nombre).ToListAsync();
    }

    // =====================================================================
    // Cajas (maestro)
    // =====================================================================
    public async Task<List<Caja>> GetCajasAsync()
    {
        var db = await DbAsync();
        var cajas = await db.Table<Caja>().OrderByDescending(c => c.Id).ToListAsync();
        var bonches = await db.Table<Bonche>().ToListAsync();
        await CargarNombresVariedadAsync(bonches);

        foreach (var caja in cajas)
            caja.Resumen = ResumenCaja.Calcular(caja, bonches.Where(b => b.CajaId == caja.Id)).TextoCorto;

        return cajas;
    }

    public async Task<Caja?> GetCajaAsync(int id)
    {
        var db = await DbAsync();
        return await db.FindAsync<Caja>(id);
    }

    public async Task GuardarCajaAsync(Caja caja)
    {
        var db = await DbAsync();

        caja.Cliente = caja.Cliente?.Trim() ?? string.Empty;
        caja.CodigoEtiqueta = (caja.CodigoEtiqueta?.Trim() ?? string.Empty).ToUpperInvariant();

        if (string.IsNullOrEmpty(caja.Cliente))
            throw new ReglaNegocioException("Ingrese el cliente.");
        if (string.IsNullOrEmpty(caja.CodigoEtiqueta))
            throw new ReglaNegocioException("Ingrese el código de etiqueta.");
        if (!TiposCaja.Todos.Contains(caja.TipoCaja))
            throw new ReglaNegocioException("Seleccione el tipo de caja (QB o HB).");

        var codigo = caja.CodigoEtiqueta;
        var id = caja.Id;
        var repetidas = await db.Table<Caja>()
            .Where(c => c.CodigoEtiqueta == codigo && c.Id != id)
            .CountAsync();
        if (repetidas > 0)
            throw new ReglaNegocioException($"Ya existe una caja con la etiqueta {codigo}.");

        if (caja.Id == 0)
        {
            caja.Estado = EstadosCaja.Armando;
            caja.FechaCierre = null;
            await db.InsertAsync(caja);
            return;
        }

        var actual = await db.FindAsync<Caja>(caja.Id)
                     ?? throw new ReglaNegocioException("La caja ya no existe.");

        // Regla 5: una caja cerrada no puede editarse
        if (actual.EstaCerrada)
            throw new ReglaNegocioException("La caja está cerrada y no puede editarse. Reábrala indicando el motivo.");

        // Regla 1 al cambiar de HB a QB con más de 4 bonches válidos
        var validos = await ContarBonchesValidosAsync(db, caja.Id);
        var max = ReglasNegocio.MaxBonches(caja.TipoCaja);
        if (validos > max)
            throw new ReglaNegocioException(
                $"No se puede cambiar a {caja.TipoCaja}: la caja tiene {validos} bonches válidos y el máximo es {max}.");

        // Campos de estado que no se modifican desde este formulario
        caja.Estado = actual.Estado;
        caja.FechaCierre = actual.FechaCierre;
        caja.MotivoReapertura = actual.MotivoReapertura;
        caja.FechaReapertura = actual.FechaReapertura;

        await db.UpdateAsync(caja);
    }

    public async Task EliminarCajaAsync(int cajaId)
    {
        var db = await DbAsync();
        var caja = await db.FindAsync<Caja>(cajaId)
                   ?? throw new ReglaNegocioException("La caja ya no existe.");

        if (caja.EstaCerrada)
            throw new ReglaNegocioException("No se puede eliminar una caja cerrada.");

        await db.RunInTransactionAsync(cn =>
        {
            cn.Execute("DELETE FROM Bonche WHERE CajaId = ?", cajaId);
            cn.Delete<Caja>(cajaId);
        });
    }

    /// <summary>Regla 6: no se cierra una caja vacía ni una con solo bonches rechazados.</summary>
    public async Task CerrarCajaAsync(int cajaId)
    {
        var db = await DbAsync();
        var caja = await db.FindAsync<Caja>(cajaId)
                   ?? throw new ReglaNegocioException("La caja ya no existe.");

        if (caja.EstaCerrada)
            throw new ReglaNegocioException("La caja ya está cerrada.");

        var validos = await ContarBonchesValidosAsync(db, cajaId);
        if (validos == 0)
        {
            var total = await db.Table<Bonche>().Where(b => b.CajaId == cajaId).CountAsync();
            throw new ReglaNegocioException(total == 0
                ? "No se puede cerrar una caja vacía."
                : "No se puede cerrar: la caja solo contiene bonches rechazados.");
        }

        caja.Estado = EstadosCaja.Cerrada;
        caja.FechaCierre = DateTime.Now;
        await db.UpdateAsync(caja);
    }

    /// <summary>Regla 5: para reabrir es obligatorio indicar el motivo.</summary>
    public async Task ReabrirCajaAsync(int cajaId, string? motivo)
    {
        var db = await DbAsync();
        var caja = await db.FindAsync<Caja>(cajaId)
                   ?? throw new ReglaNegocioException("La caja ya no existe.");

        if (!caja.EstaCerrada)
            throw new ReglaNegocioException("La caja no está cerrada.");

        motivo = motivo?.Trim();
        if (string.IsNullOrEmpty(motivo))
            throw new ReglaNegocioException("El motivo de reapertura es obligatorio.");
        if (motivo.Length < ReglasNegocio.MinCaracteresMotivo)
            throw new ReglaNegocioException(
                $"Describa el motivo con al menos {ReglasNegocio.MinCaracteresMotivo} caracteres.");

        caja.Estado = EstadosCaja.Armando;
        caja.FechaCierre = null;
        caja.MotivoReapertura = motivo;
        caja.FechaReapertura = DateTime.Now;
        await db.UpdateAsync(caja);
    }

    // =====================================================================
    // Bonches (detalle)
    // =====================================================================
    public async Task<List<Bonche>> GetBonchesAsync(int cajaId)
    {
        var db = await DbAsync();
        var bonches = await db.Table<Bonche>()
            .Where(b => b.CajaId == cajaId)
            .OrderBy(b => b.Id)
            .ToListAsync();
        await CargarNombresVariedadAsync(bonches);
        return bonches;
    }

    public async Task<Bonche?> GetBoncheAsync(int id)
    {
        var db = await DbAsync();
        return await db.FindAsync<Bonche>(id);
    }

    public async Task<ResumenCaja> GetResumenAsync(Caja caja)
    {
        var bonches = await GetBonchesAsync(caja.Id);
        return ResumenCaja.Calcular(caja, bonches);
    }

    public async Task GuardarBoncheAsync(Bonche bonche)
    {
        var db = await DbAsync();

        var caja = await db.FindAsync<Caja>(bonche.CajaId)
                   ?? throw new ReglaNegocioException("La caja ya no existe.");

        // Regla 5
        if (caja.EstaCerrada)
            throw new ReglaNegocioException("La caja está cerrada. Reábrala para modificar sus bonches.");

        var variedad = await db.FindAsync<Variedad>(bonche.VariedadId)
                       ?? throw new ReglaNegocioException("Seleccione una variedad.");

        bonche.Bloque = bonche.Bloque?.Trim() ?? string.Empty;
        bonche.Cosechador = bonche.Cosechador?.Trim() ?? string.Empty;
        bonche.CausaRechazo = bonche.CausaRechazo?.Trim();

        if (string.IsNullOrEmpty(bonche.Bloque))
            throw new ReglaNegocioException("Ingrese el bloque de donde se cortaron las flores.");
        if (string.IsNullOrEmpty(bonche.Cosechador))
            throw new ReglaNegocioException("Ingrese la persona que cosechó.");
        if (bonche.LongitudCm <= 0)
            throw new ReglaNegocioException("Ingrese una longitud válida en cm.");

        // Regla 2
        if (!ReglasNegocio.LongitudValida(variedad, bonche.LongitudCm))
            throw new ReglaNegocioException(
                $"La longitud {bonche.LongitudCm} cm está fuera del rango de {variedad.Nombre} " +
                $"({variedad.LongitudMinCm}-{variedad.LongitudMaxCm} cm).");

        // Regla 3 (el usuario no puede alterar el número de tallos)
        bonche.Tallos = ReglasNegocio.CalcularTallos(bonche.LongitudCm);

        if (bonche.Rechazado)
        {
            if (string.IsNullOrEmpty(bonche.CausaRechazo))
                throw new ReglaNegocioException("Indique la causa del rechazo.");
        }
        else
        {
            bonche.CausaRechazo = null;

            // Regla 1: los rechazados no cuentan para el límite
            var cajaId = bonche.CajaId;
            var boncheId = bonche.Id;
            var otrosValidos = await db.Table<Bonche>()
                .Where(b => b.CajaId == cajaId && b.Rechazado == false && b.Id != boncheId)
                .CountAsync();
            var max = ReglasNegocio.MaxBonches(caja.TipoCaja);

            if (otrosValidos + 1 > max)
                throw new ReglaNegocioException(
                    $"Una caja {caja.TipoCaja} admite máximo {max} bonches y ya tiene {otrosValidos} válidos. " +
                    "Solo puede registrar este bonche como rechazado.");
        }

        if (bonche.Id == 0)
            await db.InsertAsync(bonche);
        else
            await db.UpdateAsync(bonche);
    }

    public async Task EliminarBoncheAsync(Bonche bonche)
    {
        var db = await DbAsync();
        var caja = await db.FindAsync<Caja>(bonche.CajaId);
        if (caja is not null && caja.EstaCerrada)
            throw new ReglaNegocioException("La caja está cerrada. Reábrala para eliminar bonches.");

        await db.DeleteAsync<Bonche>(bonche.Id);
    }

    // =====================================================================
    // Reporte de rechazos
    // =====================================================================
    public async Task<ReporteRechazos> GetReporteRechazosAsync()
    {
        var db = await DbAsync();
        var bonches = await db.Table<Bonche>().ToListAsync();
        var cajas = (await db.Table<Caja>().ToListAsync()).ToDictionary(c => c.Id);
        await CargarNombresVariedadAsync(bonches);

        var rechazados = bonches.Where(b => b.Rechazado).ToList();

        var detalle = rechazados.Select(b =>
            {
                cajas.TryGetValue(b.CajaId, out var caja);
                return new RechazoItem
                {
                    CodigoCaja = caja?.CodigoEtiqueta ?? "?",
                    Cliente = caja?.Cliente ?? "?",
                    Variedad = b.NombreVariedad,
                    Bloque = b.Bloque,
                    Cosechador = b.Cosechador,
                    Tallos = b.Tallos,
                    LongitudCm = b.LongitudCm,
                    Causa = string.IsNullOrWhiteSpace(b.CausaRechazo) ? "Sin causa" : b.CausaRechazo!
                };
            })
            .OrderBy(r => r.Causa).ThenBy(r => r.CodigoCaja)
            .ToList();

        return new ReporteRechazos
        {
            TotalBonches = bonches.Count,
            TotalRechazados = rechazados.Count,
            TallosRechazados = rechazados.Sum(b => b.Tallos),
            PorCausa = Agrupar(detalle, r => r.Causa),
            PorCosechador = Agrupar(detalle, r => r.Cosechador),
            Detalle = detalle
        };
    }

    // =====================================================================
    // Auxiliares
    // =====================================================================
    private static Task<int> ContarBonchesValidosAsync(SQLiteAsyncConnection db, int cajaId) =>
        db.Table<Bonche>().Where(b => b.CajaId == cajaId && b.Rechazado == false).CountAsync();

    private async Task CargarNombresVariedadAsync(IEnumerable<Bonche> bonches)
    {
        var variedades = (await GetVariedadesAsync()).ToDictionary(v => v.Id, v => v.Nombre);
        foreach (var b in bonches)
            b.NombreVariedad = variedades.TryGetValue(b.VariedadId, out var nombre) ? nombre : "(sin variedad)";
    }

    private static List<ConteoItem> Agrupar(IEnumerable<RechazoItem> items, Func<RechazoItem, string> clave) =>
        items.GroupBy(clave)
             .Select(g => new ConteoItem { Nombre = g.Key, Cantidad = g.Count(), Tallos = g.Sum(x => x.Tallos) })
             .OrderByDescending(c => c.Cantidad)
             .ToList();
}
