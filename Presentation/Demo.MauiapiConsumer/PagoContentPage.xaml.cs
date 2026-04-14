using Demo.ApiClient;
using Demo.Shared;
using System.Text.Json;



namespace Demo.MauiapiConsumer;

public partial class PagoContentPage : ContentPage
{
    private readonly DemoApiClientService _apiService;
    private RegistroPersona _visitante;
    private RegistroPersona _cajero;
    private RegistroPersona _visitanteReciente; // Para la salida directa
    public PagoContentPage(DemoApiClientService apiService)
	{
		InitializeComponent();
        _apiService = apiService;
    }

    // BUSCAR VISITANTE
    private async void OnBuscarVisitanteClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCedulaVisitante.Text)) return;

        try
        {
            var persona = await _apiService.GetPersonaById(txtCedulaVisitante.Text);
            if (persona != null && persona.EsVisitante)
            {
                _visitante = persona;
                lblNombreVisitante.Text = $"Nombre: {_visitante.NombreCompleto}";
            }
            else
            {
                await DisplayAlert("Aviso", "No se encontró o no es visitante", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnBuscarCajeroClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCedulaCajero.Text)) return;

        try
        {
            var persona = await _apiService.GetPersonaById(txtCedulaCajero.Text);
            if (persona != null)
            {
                _cajero = persona;
                lblNombreCajero.Text = $"Nombre: {_cajero.NombreCompleto}";
            }
            else
            {
                await DisplayAlert("Aviso", "Cajero no encontrado", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnProcesarPagoClicked(object sender, EventArgs e)
    {
        if (_visitante == null || _cajero == null)
        {
            await DisplayAlert("Atención", "Busque ambos registros primero", "OK");
            return;
        }

        if (!chkPagoRealizado.IsChecked)
        {
            await DisplayAlert("Validación", "Marque el check de pago", "OK");
            return;
        }

        var infoLogPago = new
        {
            Cedula = _visitante.Cedula,
            Nombre = _visitante.NombreCompleto,
            Accion = "Pago de Vehículo",
            Pago = "SI",
            CajeroCedula = _cajero.Cedula,
            CajeroNombre = _cajero.NombreCompleto
        };

        _visitante.HaPagado = true;

        bool exitoUpdate = await _apiService.UpdatePersona(_visitante.Cedula, _visitante);
        bool exitoLog = await _apiService.PostLog(new HistorialLog
        {
            FechaRegistro = DateTime.Now,
            DatosJSON = JsonSerializer.Serialize(infoLogPago)
        });

        if (exitoUpdate && exitoLog)
        {
            await DisplayAlert("Éxito", "Pago registrado", "OK");
            _visitanteReciente = _visitante;
            btnRegistrarSalidaDirecta.IsVisible = true;
            btnRegistrarPago.IsEnabled = false;
        }
    }

    private async void OnRegistrarSalidaDirectaClicked(object sender, EventArgs e)
    {
        if (_visitanteReciente == null) return;

        _visitanteReciente.EstaEnUnet = false;

        var infoLogSalida = new
        {
            Cedula = _visitanteReciente.Cedula,
            Nombre = _visitanteReciente.NombreCompleto,
            Accion = "Salida Post-Pago"
        };

        bool exitoUpdate = await _apiService.UpdatePersona(_visitanteReciente.Cedula, _visitanteReciente);
        bool exitoLog = await _apiService.PostLog(new HistorialLog
        {
            FechaRegistro = DateTime.Now,
            DatosJSON = JsonSerializer.Serialize(infoLogSalida)
        });

        if (exitoUpdate && exitoLog)
        {
            await DisplayAlert("Finalizado", "Salida procesada", "OK");
            LimpiarFormulario();
        }
    }

    private void LimpiarFormulario()
    {
        txtCedulaVisitante.Text = txtCedulaCajero.Text = string.Empty;
        lblNombreVisitante.Text = lblNombreCajero.Text = "Nombre: ---";
        chkPagoRealizado.IsChecked = false;
        btnRegistrarSalidaDirecta.IsVisible = false;
        btnRegistrarPago.IsEnabled = true;
        _visitante = _cajero = _visitanteReciente = null;
    }

}