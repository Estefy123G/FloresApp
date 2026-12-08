using Microsoft.Maui.Graphics;
using SQLite;

namespace FloresApp.Models;

/// <summary>Detalle: bonche de rosas que pertenece a una caja.</summary>
[Table("Bonche")]
public class Bonche
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int CajaId { get; set; }

    [Indexed, NotNull]
    public int VariedadId { get; set; }

    [NotNull]
    public string Bloque { get; set; } = string.Empty;

    [NotNull]
    public string Cosechador { get; set; } = string.Empty;

    /// <summary>Se calcula automáticamente (regla 3): 25, o 20 si LongitudCm ≥ 80.</summary>
    public int Tallos { get; set; }

    public int LongitudCm { get; set; }

    public bool Rechazado { get; set; }

    public string? CausaRechazo { get; set; }

    // ---------- Propiedades de presentación ----------
    [Ignore]
    public string NombreVariedad { get; set; } = string.Empty;

    [Ignore]
    public string Detalle => $"Bloque {Bloque} · {Cosechador}";

    [Ignore]
    public string Medidas => $"{LongitudCm} cm · {Tallos} tallos";

    [Ignore]
    public string EstadoTexto => Rechazado ? $"RECHAZADO: {CausaRechazo}" : "Aceptado";

    [Ignore]
    public Color ColorEstado => Rechazado ? Color.FromArgb("#C62828") : Color.FromArgb("#2E7D32");

    [Ignore]
    public Color ColorFondo => Rechazado ? Color.FromArgb("#FFEBEE") : Colors.White;
}
