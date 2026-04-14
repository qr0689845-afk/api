using Demo.ApiClient;
using Demo.Shared;    // Donde está clase RegistroPersona
using Microsoft.Maui.Controls; //  si DisplayAlert da error
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json;
using ZXing.Net.Maui;
using System.Linq;

namespace Demo.MauiapiConsumer;

public partial class HistorialContentPage : ContentPage
{

    private readonly DemoApiClientService _apiService;
    public HistorialContentPage(DemoApiClientService apiService)
	{
		InitializeComponent();
        _apiService = apiService;
    }
    // 1. OBTENER TODO EL HISTORIAL
    // 1. VER TODO EL HISTORIAL
    private async void OnCargarTodosLogsClicked(object sender, EventArgs e)
    {
        try
        {
            var logs = await _apiService.GetLogs();
            listaPersonas.ItemsSource = logs;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // 2. BUSCAR POR FECHA
    private async void OnBuscarLogDiaClicked(object sender, EventArgs e)
    {
        // Usamos la fecha seleccionada en el Picker
        var logs = await _apiService.GetLogsPorDia((DateTime)pickerFecha.Date);
        listaPersonas.ItemsSource = logs;
    }

    // 3. BUSCAR POR CÉDULA (Filtrando el JSON del historial de ese día)
    private async void OnBuscarLogCedula(object sender, EventArgs e)
    {
        string cedulaABuscar = txtCedula.Text?.Trim();

        if (string.IsNullOrEmpty(cedulaABuscar))
        {
            await DisplayAlert("Aviso", "Por favor, ingresa una cédula", "OK");
            return;
        }

        // 1. Obtenemos TODO el historial de la API (no solo el de un día)
        var todosLosHistoriales = await _apiService.GetLogs();

        if (todosLosHistoriales != null)
        {
            // 2. Filtramos en memoria buscando la cédula en el JSON de cada registro
            var filtrados = todosLosHistoriales.Where(h => {
                if (string.IsNullOrWhiteSpace(h.DatosJSON)) return false;

                try
                {
                    var datos = JsonConvert.DeserializeObject<RegistroPersona>(h.DatosJSON);
                    return datos != null && datos.Cedula == cedulaABuscar;
                }
                catch { return false; }
            }).ToList();

            // 3. Mostramos los resultados (pueden ser de diferentes fechas)
            listaPersonas.ItemsSource = filtrados;

            if (!filtrados.Any())
                await DisplayAlert("Info", "No se encontró ningún registro para esta cédula en todo el historial", "OK");
        }
    }

}