namespace FloresApp.Models;

public class RechazoItem
{
    public string CodigoCaja { get; set; } = string.Empty;
    public string Cliente { get; set; } = string.Empty;
    public string Variedad { get; set; } = string.Empty;
    public string Bloque { get; set; } = string.Empty;
    public string Cosechador { get; set; } = string.Empty;
    public int Tallos { get; set; }
    public int LongitudCm { get; set; }
    public string Causa { get; set; } = string.Empty;

    public string Titulo => $"{Variedad} · Caja {CodigoCaja}";
    public string Origen => $"Bloque {Bloque} · Cosechó: {Cosechador}";
    public string Medidas => $"{LongitudCm} cm · {Tallos} tallos · Cliente: {Cliente}";
}

public class ConteoItem
{
    public string Nombre { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public int Tallos { get; set; }
    public string Texto => $"{Cantidad} bonche(s) · {Tallos} tallos";
}

public class ReporteRechazos
{
    public int TotalBonches { get; set; }
    public int TotalRechazados { get; set; }
    public int TallosRechazados { get; set; }
    public double Porcentaje => TotalBonches == 0 ? 0 : 100.0 * TotalRechazados / TotalBonches;

    public List<ConteoItem> PorCausa { get; set; } = new();
    public List<ConteoItem> PorCosechador { get; set; } = new();
    public List<RechazoItem> Detalle { get; set; } = new();
}
