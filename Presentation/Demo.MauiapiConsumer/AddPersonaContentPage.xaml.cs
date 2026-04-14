//using Android.Net;
using Demo.ApiClient;
using Microsoft.Maui.Controls; // Asegúrate de tener este using si DisplayAlert da error
using ZXing.Net.Maui;
using Demo.Shared;    // Donde está tu clase RegistroPersona
using System.Text.Json;

namespace Demo.MauiapiConsumer;

public partial class AddPersonaContentPage : ContentPage
{

    private readonly DemoApiClientService _apiService;
    private RegistroPersona _personaRecienCreada; // Para el log directo

    public AddPersonaContentPage(DemoApiClientService apiService)
	{
		InitializeComponent();
        _apiService = apiService;
    }
    private async void OnAddClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCedula.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            await DisplayAlert("Aviso", "Completa los campos", "OK");
            return;
        }

        //bool esVisitanteBool = txtVisitante.SelectedItem?.ToString() == "Visitante";

        _personaRecienCreada = new RegistroPersona
        {
            Cedula = txtCedula.Text,
            NombreCompleto = txtNombre.Text,
            EsVisitante = true,
            EstaEnUnet = false
        };

        var exito = await _apiService.PostPersona(_personaRecienCreada);

        if (exito)
        {
            await DisplayAlert("Éxito", "Guardado en Base de Datos", "OK");

            // MOSTRAR CAMPOS DE VEHÍCULO Y LOG
            lblPaso2.IsVisible = true;
            Vehiculo_O_No.IsVisible = true;
            btnLogDirecto.IsVisible = true;

            // NO se limpian txtCedula ni txtNombre como pediste
        }
    }

    private async void OnLogDirectoClicked(object sender, EventArgs e)
    {
        if (_personaRecienCreada == null) return;
        if (Vehiculo_O_No.SelectedItem == null)
        {
            await DisplayAlert("Aviso", "Seleccione si tiene vehículo", "OK");
            return;
        }

        // 1. Actualizar datos de vehículo y estado
        _personaRecienCreada.TieneVehiculo = Vehiculo_O_No.SelectedItem.ToString() == "Si";
        _personaRecienCreada.EstaEnUnet = true;
        _personaRecienCreada.HaPagado = !_personaRecienCreada.EsVisitante; // Universitario paga auto

        await _apiService.UpdatePersona(_personaRecienCreada.Cedula, _personaRecienCreada);

        // 2. Crear Log
        var infoLog = new
        {
            Cedula = _personaRecienCreada.Cedula,
            Nombre = _personaRecienCreada.NombreCompleto,
            Accion = "Entrada Directa",
            Vehiculo = _personaRecienCreada.TieneVehiculo ? "SI" : "NO"
        };

        var nuevoLog = new HistorialLog
        {
            FechaRegistro = DateTime.Now,
            DatosJSON = JsonSerializer.Serialize(infoLog)
        };

        if (await _apiService.PostLog(nuevoLog))
        {
            await DisplayAlert("Éxito", "Entrada registrada en historial", "OK");

            // Ahora sí, si deseas, podrías limpiar todo para un nuevo registro
            LimpiarTodo();
        }
    }

    private void LimpiarTodo()
    {
        txtCedula.Text = txtNombre.Text = string.Empty;
        Vehiculo_O_No.SelectedItem = null;
        Vehiculo_O_No.IsVisible = false;
        btnLogDirecto.IsVisible = false;
        lblPaso2.IsVisible = false;
        _personaRecienCreada = null;
    }
}