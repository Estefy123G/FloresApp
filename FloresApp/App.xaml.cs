using FloresApp.Services;
using FloresApp.Views;

namespace FloresApp;

public partial class App : Application
{
    private readonly FincaService _servicio;

    public App(FincaService servicio)
    {
        InitializeComponent();
        _servicio = servicio;
        UserAppTheme = AppTheme.Light; // evita texto blanco sobre tarjetas blancas en modo oscuro
    }

    // NavigationPage como raíz para usar Navigation.PushAsync / PopAsync
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var navegacion = new NavigationPage(new CajasPage(_servicio))
        {
            BarBackgroundColor = Color.FromArgb("#2E7D32"),
            BarTextColor = Colors.White
        };
        return new Window(navegacion) { Title = "Empaque de Rosas" };
    }
}
