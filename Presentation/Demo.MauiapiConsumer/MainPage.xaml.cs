using Demo.ApiClient; // Donde está el servicio
using Demo.Shared;    // Donde está tu clase RegistroPersona
using System.Text.Json;

namespace Demo.MauiapiConsumer;

public partial class MainPage : ContentPage
{
    private readonly DemoApiClientService _apiService;

    // El servicio se inyecta por el constructor automáticamente
    public MainPage(DemoApiClientService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    void OpenScannerPage(object sender, EventArgs e)
    {
        var scannerPage = new ScannerContentPage(_apiService);
        Navigation.PushAsync(scannerPage);
    }

    void OpenAddPage(object sender, EventArgs e)
    {
        var addPage = new AddPersonaContentPage(_apiService);
        Navigation.PushAsync(addPage);
    }

    void OpenLogPage(object sender, EventArgs e)
    {
        var logPage = new HistorialContentPage(_apiService);
        Navigation.PushAsync(logPage);
    }

    void OpenPagoPage(object sender, EventArgs e)
    {
        var pagoPage = new PagoContentPage(_apiService);
        Navigation.PushAsync(pagoPage);
    }

    void CloseMainPage(object sender, EventArgs e)
    {
        // Lógica para cerrar la página principal si es necesario
    }

}

