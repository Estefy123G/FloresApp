using FloresApp.Models;

namespace FloresApp.Services;

/// <summary>Excepción para violaciones de reglas de negocio (se muestran al usuario).</summary>
public class ReglaNegocioException : Exception
{
    public ReglaNegocioException(string mensaje) : base(mensaje) { }
}

/// <summary>Reglas de negocio puras (sin base de datos), fáciles de probar.</summary>
public static class ReglasNegocio
{
    public const int LongitudLimiteTallos = 80;
    public const int TallosNormal = 25;
    public const int TallosLargos = 20;
    public const int MinCaracteresMotivo = 5;

    /// <summary>Regla 1: QB máximo 4 bonches, HB máximo 8.</summary>
    public static int MaxBonches(string tipoCaja) => tipoCaja switch
    {
        TiposCaja.QB => 4,
        TiposCaja.HB => 8,
        _ => throw new ReglaNegocioException($"Tipo de caja no válido: '{tipoCaja}'.")
    };

    /// <summary>Regla 3: 25 tallos, salvo los de 80 cm o más, que tienen 20.</summary>
    public static int CalcularTallos(int longitudCm) =>
        longitudCm >= LongitudLimiteTallos ? TallosLargos : TallosNormal;

    /// <summary>Regla 2: la longitud debe estar dentro del rango de la variedad.</summary>
    public static bool LongitudValida(Variedad variedad, int longitudCm) =>
        longitudCm >= variedad.LongitudMinCm && longitudCm <= variedad.LongitudMaxCm;
}
