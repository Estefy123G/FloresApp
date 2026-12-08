using FloresApp.Models;
using FloresApp.Services;

namespace FloresApp.Views;

/// <summary>Página (b): detalle de la caja (maestro) con sus bonches (detalle).</summary>
public partial class CajaDetallePage : ContentPage
{
    private readonly FincaService _servicio;
    private int _cajaId;
    private Caja _caja = new();

    public CajaDetallePage(FincaService servicio, int cajaId)
    {
        InitializeComponent();
        _servicio = servicio;
        _cajaId = cajaId;
        PkTipo.ItemsSource = TiposCaja.Todos.ToList();
        PkTipo.SelectedIndex = 0;
    }

    // Al volver de BonchePage (PopAsync) se recalcula el resumen → "tiempo real"
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarAsync();
    }

    private async Task CargarAsync()
    {
        try
        {
            if (_cajaId == 0)
            {
                Title = "Nueva caja";
                _caja = new Caja();
                MostrarCaja();
                return;
            }

            _caja = await _servicio.GetCajaAsync(_cajaId)
                    ?? throw new ReglaNegocioException("La caja no existe.");
            Title = $"Caja {_caja.CodigoEtiqueta}";
            MostrarCaja();
            await RefrescarBonchesAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private void MostrarCaja()
    {
        bool nueva = _caja.Id == 0;
        bool cerrada = _caja.EstaCerrada;

        EntCliente.Text = _caja.Cliente;
        PkTipo.SelectedItem = _caja.TipoCaja;
        EntEtiqueta.Text = _caja.CodigoEtiqueta;

        LblEstado.Text = nueva ? "Nueva (sin guardar)" : _caja.Estado;
        LblEstado.TextColor = cerrada ? Colors.Gray : Color.FromArgb("#2E7D32");

        LblCierre.IsVisible = _caja.FechaCierre.HasValue;
        LblCierre.Text = $"Cerrada el {_caja.FechaCierre:dd/MM/yyyy HH:mm}";

        LblReapertura.IsVisible = !string.IsNullOrEmpty(_caja.MotivoReapertura);
        LblReapertura.Text = $"Última reapertura ({_caja.FechaReapertura:dd/MM/yyyy HH:mm}): {_caja.MotivoReapertura}";

        // Regla 5: caja cerrada = solo lectura
        EntCliente.IsEnabled = !cerrada;
        EntEtiqueta.IsEnabled = !cerrada;
        PkTipo.IsEnabled = !cerrada;
        BtnGuardar.IsVisible = !cerrada;
        BtnGuardar.Text = nueva ? "Crear caja" : "Guardar cambios";
        BannerCerrada.IsVisible = cerrada;

        SeccionBonches.IsVisible = !nueva;
        BtnCerrar.IsVisible = !nueva && !cerrada;
        BtnEliminar.IsVisible = !nueva && !cerrada;
        BtnReabrir.IsVisible = cerrada;
        BtnAgregar.IsVisible = !cerrada;
    }

    private async Task RefrescarBonchesAsync()
    {
        var bonches = await _servicio.GetBonchesAsync(_caja.Id);
        CvBonches.ItemsSource = bonches;
        MostrarResumen(ResumenCaja.Calcular(_caja, bonches));
    }

    private void MostrarResumen(ResumenCaja r)
    {
        LblBonches.Text = $"{r.BonchesValidos} / {r.Capacidad}";
        LblTallos.Text = r.TotalTallos.ToString();
        LblRechazados.Text = r.BonchesRechazados.ToString();
        PbCapacidad.Progress = r.Capacidad == 0 ? 0 : (double)r.BonchesValidos / r.Capacidad;
        LblNumVariedades.Text = $"Variedades distintas: {r.Variedades.Count}";
        LblVariedades.Text = r.TextoVariedades;
    }

    // ---------------- Acciones del maestro ----------------
    private async void OnGuardarCajaClicked(object sender, EventArgs e)
    {
        // Solo se recarga si se guardó; si falla, el usuario conserva lo que escribió
        bool ok = await EjecutarAsync(async () =>
        {
            bool eraNueva = _caja.Id == 0;
            _caja.Cliente = EntCliente.Text ?? string.Empty;
            _caja.TipoCaja = PkTipo.SelectedItem as string ?? string.Empty;
            _caja.CodigoEtiqueta = EntEtiqueta.Text ?? string.Empty;

            await _servicio.GuardarCajaAsync(_caja);
            _cajaId = _caja.Id;

            await DisplayAlert("Listo", eraNueva
                ? "Caja creada. Ahora puede agregar bonches."
                : "Cambios guardados.", "OK");
        });
        if (ok) await CargarAsync();
    }

    private async void OnCerrarClicked(object sender, EventArgs e)
    {
        if (!await DisplayAlert("Cerrar caja",
                "Una caja cerrada ya no podrá editarse. ¿Desea cerrarla?", "Cerrar", "Cancelar"))
            return;

        await EjecutarAsync(() => _servicio.CerrarCajaAsync(_caja.Id));
        await CargarAsync();
    }

    private async void OnReabrirClicked(object sender, EventArgs e)
    {
        var motivo = await DisplayPromptAsync("Reabrir caja",
            "Indique obligatoriamente el motivo de la reapertura:",
            "Reabrir", "Cancelar",
            placeholder: "Ej.: el cliente pidió cambiar una variedad",
            maxLength: 200);

        if (motivo is null) return; // Canceló

        await EjecutarAsync(() => _servicio.ReabrirCajaAsync(_caja.Id, motivo));
        await CargarAsync();
    }

    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        if (!await DisplayAlert("Eliminar caja",
                "Se eliminará la caja y todos sus bonches. ¿Continuar?", "Eliminar", "Cancelar"))
            return;

        bool ok = await EjecutarAsync(() => _servicio.EliminarCajaAsync(_caja.Id));
        if (ok) await Navigation.PopAsync();
    }

    // ---------------- Navegación al detalle ----------------
    private async void OnAgregarBoncheClicked(object sender, EventArgs e) =>
        await Navigation.PushAsync(new BonchePage(_servicio, _caja.Id, 0));

    private async void OnBoncheSeleccionado(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Bonche bonche) return;
        CvBonches.SelectedItem = null;

        if (_caja.EstaCerrada)
        {
            await DisplayAlert("Caja cerrada",
                "La caja está cerrada. Reábrala indicando el motivo para editar sus bonches.", "OK");
            return;
        }
        await Navigation.PushAsync(new BonchePage(_servicio, _caja.Id, bonche.Id));
    }

    // ---------------- Manejo uniforme de errores ----------------
    private async Task<bool> EjecutarAsync(Func<Task> accion)
    {
        try
        {
            await accion();
            return true;
        }
        catch (ReglaNegocioException ex)
        {
            await DisplayAlert("Regla de negocio", ex.Message, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
        return false;
    }
}
