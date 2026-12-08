using FloresApp.Models;
using FloresApp.Services;

namespace FloresApp.Views;

/// <summary>Página (a): lista de cajas.</summary>
public partial class CajasPage : ContentPage
{
    private readonly FincaService _servicio;

    public CajasPage(FincaService servicio)
    {
        InitializeComponent();
        _servicio = servicio;
    }

    // Se recarga cada vez que se vuelve a esta página (PopAsync desde el detalle)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarAsync();
    }

    private async Task CargarAsync()
    {
        try
        {
            var cajas = await _servicio.GetCajasAsync();
            CvCajas.ItemsSource = cajas;
            LblContador.Text = $"{cajas.Count} caja(s) · {cajas.Count(c => c.EstaCerrada)} cerrada(s) · " +
                               $"{cajas.Count(c => !c.EstaCerrada)} en armado";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnNuevaCajaClicked(object sender, EventArgs e) =>
        await Navigation.PushAsync(new CajaDetallePage(_servicio, 0));

    private async void OnCajaSeleccionada(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Caja caja) return;
        CvCajas.SelectedItem = null;
        await Navigation.PushAsync(new CajaDetallePage(_servicio, caja.Id));
    }

    private async void OnReporteClicked(object sender, EventArgs e) =>
        await Navigation.PushAsync(new ReporteRechazosPage(_servicio));
}
