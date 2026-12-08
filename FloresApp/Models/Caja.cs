using Microsoft.Maui.Graphics;
using SQLite;

namespace FloresApp.Models;

public static class TiposCaja
{
    public const string QB = "QB";   // Quarter Box
    public const string HB = "HB";   // Half Box
    public static readonly string[] Todos = { QB, HB };
}

public static class EstadosCaja
{
    public const string Armando = "Armando";
    public const string Cerrada = "Cerrada";
}

/// <summary>Maestro: caja de exportación.</summary>
[Table("Caja")]
public class Caja
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Cliente { get; set; } = string.Empty;

    [NotNull]
    public string TipoCaja { get; set; } = TiposCaja.QB;

    [NotNull, Unique]
    public string CodigoEtiqueta { get; set; } = string.Empty;

    [NotNull]
    public string Estado { get; set; } = EstadosCaja.Armando;

    public DateTime? FechaCierre { get; set; }

    // Campos adicionales para la regla 5 (trazabilidad de la reapertura)
    public string? MotivoReapertura { get; set; }

    public DateTime? FechaReapertura { get; set; }

    // ---------- Propiedades calculadas (no se guardan en SQLite) ----------
    [Ignore]
    public bool EstaCerrada => Estado == EstadosCaja.Cerrada;

    [Ignore]
    public string Encabezado => $"{Cliente} · Caja {TipoCaja}";

    [Ignore]
    public string Resumen { get; set; } = string.Empty;

    [Ignore]
    public Color ColorEstado => EstaCerrada ? Color.FromArgb("#757575") : Color.FromArgb("#2E7D32");
}
