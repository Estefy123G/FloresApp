using FloresApp.Services;

namespace FloresApp.Views;

/// <summary>Página (d): reporte de rechazos.</summary>
public partial class ReporteRechazosPage : ContentPage
{
    private readonly FincaService _servicio;

    public ReporteRechazosPage(FincaService servicio)
    {
        InitializeComponent();
        _servicio = servicio;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            var r = await _servicio.GetReporteRechazosAsync();

            LblTotal.Text = r.TotalRechazados.ToString();
            LblPorcentaje.Text = $"{r.Porcentaje:0.#} %";
            LblTallos.Text = r.TallosRechazados.ToString();

            BindableLayout.SetItemsSource(ListaCausas, r.PorCausa);
            BindableLayout.SetItemsSource(ListaCosechadores, r.PorCosechador);
            CvDetalle.ItemsSource = r.Detalle;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
