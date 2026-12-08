using FloresApp.Services;

namespace FloresApp.Models;

/// <summary>Resumen en tiempo real de una caja (regla 4).</summary>
public class ResumenCaja
{
    public int BonchesValidos { get; set; }
    public int BonchesRechazados { get; set; }
    public int Capacidad { get; set; }
    public int TotalTallos { get; set; }
    public List<string> Variedades { get; set; } = new();

    public string TextoCorto =>
        $"{BonchesValidos}/{Capacidad} bonches · {TotalTallos} tallos · {Variedades.Count} variedad(es)";

    public string TextoVariedades => Variedades.Count == 0 ? "—" : string.Join(", ", Variedades);

    /// <summary>
    /// Solo cuentan los bonches NO rechazados (los rechazados no van en la caja que se exporta).
    /// Los bonches deben venir con NombreVariedad cargado.
    /// </summary>
    public static ResumenCaja Calcular(Caja caja, IEnumerable<Bonche> bonches)
    {
        var lista = bonches.ToList();
        var validos = lista.Where(b => !b.Rechazado).ToList();

        return new ResumenCaja
        {
            BonchesValidos = validos.Count,
            BonchesRechazados = lista.Count - validos.Count,
            Capacidad = ReglasNegocio.MaxBonches(caja.TipoCaja),
            TotalTallos = validos.Sum(b => b.Tallos),
            Variedades = validos.Select(b => b.NombreVariedad)
                                .Distinct()
                                .OrderBy(n => n)
                                .ToList()
        };
    }
}
