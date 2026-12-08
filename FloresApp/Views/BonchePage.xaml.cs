using FloresApp.Models;
using FloresApp.Services;

namespace FloresApp.Views;

/// <summary>Página (c): registro y edición de un bonche.</summary>
public partial class BonchePage : ContentPage
{
    private const string OtraCausa = "Otra";

    private static readonly List<string> Causas = new()
    {
        "Botrytis",
        "Tallo torcido",
        "Cabeza pequeña",
        "Daño mecánico",
        "Plagas",
        "Pétalos maltratados",
        "Punto de corte inadecuado",
        OtraCausa
    };

    private readonly FincaService _servicio;
    private readonly int _cajaId;
    private readonly int _boncheId;
    private Bonche _bonche = new();
    private List<Variedad> _variedades = new();
    private bool _cargado;

    public BonchePage(FincaService servicio, int cajaId, int boncheId)
    {
        InitializeComponent();
        _servicio = servicio;
        _cajaId = cajaId;
        _boncheId = boncheId;
        PkCausa.ItemsSource = Causas;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_cargado) return;
        _cargado = true;
        await CargarAsync();
    }

    private async Task CargarAsync()
    {
        try
        {
            var caja = await _servicio.GetCajaAsync(_cajaId)
                       ?? throw new ReglaNegocioException("La caja no existe.");

            if (caja.EstaCerrada)
            {
                await DisplayAlert("Caja cerrada", "No se pueden modificar bonches de una caja cerrada.", "OK");
                await Navigation.PopAsync();
                return;
            }

            var resumen = await _servicio.GetResumenAsync(caja);
            LblCaja.Text = $"Caja {caja.CodigoEtiqueta} ({caja.TipoCaja}) · " +
                           $"{resumen.BonchesValidos}/{resumen.Capacidad} bonches válidos";

            _variedades = await _servicio.GetVariedadesAsync();
            PkVariedad.ItemsSource = _variedades;

            if (_boncheId == 0)
            {
                Title = "Nuevo bonche";
                _bonche = new Bonche { CajaId = _cajaId };
            }
            else
            {
                Title = "Editar bonche";
                _bonche = await _servicio.GetBoncheAsync(_boncheId)
                          ?? throw new ReglaNegocioException("El bonche no existe.");
                MostrarBonche();
                BtnEliminar.IsVisible = true;
            }
            ActualizarCalculos();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private void MostrarBonche()
    {
        PkVariedad.SelectedItem = _variedades.FirstOrDefault(v => v.Id == _bonche.VariedadId);
        EntBloque.Text = _bonche.Bloque;
        EntCosechador.Text = _bonche.Cosechador;
        EntLongitud.Text = _bonche.LongitudCm.ToString();
        SwRechazado.IsToggled = _bonche.Rechazado;

        if (_bonche.Rechazado && !string.IsNullOrEmpty(_bonche.CausaRechazo))
        {
            if (Causas.Contains(_bonche.CausaRechazo))
                PkCausa.SelectedItem = _bonche.CausaRechazo;
            else
            {
                PkCausa.SelectedItem = OtraCausa;
                EntOtraCausa.Text = _bonche.CausaRechazo;
            }
        }
    }

    // ---------------- Validación y cálculo en tiempo real ----------------
    private void OnVariedadCambiada(object? sender, EventArgs e) => ActualizarCalculos();

    private void OnLongitudCambiada(object? sender, TextChangedEventArgs e) => ActualizarCalculos();

    private void ActualizarCalculos()
    {
        var variedad = PkVariedad.SelectedItem as Variedad;

        LblRango.Text = variedad is null
            ? "Seleccione una variedad para ver el rango permitido."
            : $"Rango permitido para {variedad.Nombre}: {variedad.LongitudMinCm}–{variedad.LongitudMaxCm} cm";

        if (!int.TryParse(EntLongitud.Text, out var longitud) || longitud <= 0)
        {
            LblTallos.Text = "—";
            LblReglaTallos.Text = $"25 tallos, o 20 si mide {ReglasNegocio.LongitudLimiteTallos} cm o más";
            LblValidacion.Text = string.Empty;
            return;
        }

        LblTallos.Text = ReglasNegocio.CalcularTallos(longitud).ToString();
        LblReglaTallos.Text = longitud >= ReglasNegocio.LongitudLimiteTallos
            ? $"Longitud ≥ {ReglasNegocio.LongitudLimiteTallos} cm → 20 tallos"
            : $"Longitud < {ReglasNegocio.LongitudLimiteTallos} cm → 25 tallos";

        if (variedad is null)
        {
            LblValidacion.Text = string.Empty;
            return;
        }

        bool valida = ReglasNegocio.LongitudValida(variedad, longitud);
        LblValidacion.Text = valida
            ? "✔ Longitud dentro del rango de la variedad"
            : $"✖ Fuera del rango ({variedad.LongitudMinCm}–{variedad.LongitudMaxCm} cm)";
        LblValidacion.TextColor = valida ? Color.FromArgb("#2E7D32") : Color.FromArgb("#C62828");
    }

    private void OnRechazadoToggled(object? sender, ToggledEventArgs e) =>
        PanelRechazo.IsVisible = e.Value;

    private void OnCausaCambiada(object? sender, EventArgs e) =>
        EntOtraCausa.IsVisible = PkCausa.SelectedItem as string == OtraCausa;

    private string? ObtenerCausa()
    {
        if (!SwRechazado.IsToggled) return null;
        var causa = PkCausa.SelectedItem as string;
        return causa == OtraCausa ? EntOtraCausa.Text?.Trim() : causa;
    }

    // ---------------- Guardar / eliminar ----------------
    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        try
        {
            _bonche.VariedadId = (PkVariedad.SelectedItem as Variedad)?.Id ?? 0;
            _bonche.Bloque = EntBloque.Text ?? string.Empty;
            _bonche.Cosechador = EntCosechador.Text ?? string.Empty;
            _bonche.LongitudCm = int.TryParse(EntLongitud.Text, out var l) ? l : 0;
            _bonche.Rechazado = SwRechazado.IsToggled;
            _bonche.CausaRechazo = ObtenerCausa();

            await _servicio.GuardarBoncheAsync(_bonche);
            await Navigation.PopAsync(); // CajaDetallePage.OnAppearing recalcula el resumen
        }
        catch (ReglaNegocioException ex)
        {
            await DisplayAlert("Regla de negocio", ex.Message, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        if (!await DisplayAlert("Eliminar bonche", "¿Desea eliminar este bonche?", "Eliminar", "Cancelar"))
            return;
        try
        {
            await _servicio.EliminarBoncheAsync(_bonche);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("No se pudo eliminar", ex.Message, "OK");
        }
    }
}
