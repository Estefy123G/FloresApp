using SQLite;

namespace FloresApp.Models;

/// <summary>Catálogo de variedades de rosa con su rango de longitud permitido.</summary>
[Table("Variedad")]
public class Variedad
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Unique]
    public string Nombre { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public int LongitudMinCm { get; set; }

    public int LongitudMaxCm { get; set; }

    [Ignore]
    public string Descripcion => $"{Nombre} · {Color} · {LongitudMinCm}-{LongitudMaxCm} cm";
}
