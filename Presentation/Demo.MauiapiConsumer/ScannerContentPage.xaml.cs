using Demo.ApiClient;
using Microsoft.Maui.Controls; // Asegúrate de tener este using si DisplayAlert da error
using ZXing.Net.Maui;
using Demo.Shared;    // Donde está tu clase RegistroPersona
using System.Text.Json;

namespace Demo.MauiapiConsumer
{
    public partial class ScannerContentPage : ContentPage
    {

        private readonly DemoApiClientService _apiService;
        private bool canRegisterLog = false; // Semáforo de validación
        private bool isProcessing = false;
        public ScannerContentPage(DemoApiClientService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            barcodeReader.Options = new ZXing.Net.Maui.BarcodeReaderOptions
                ()
            {
                Formats = BarcodeFormats.OneDimensional
            };
        }

        private void OnPickerSelectedIndexChanged(object sender, EventArgs e)
        {
            SeccionManual.IsVisible = Entrada_Scaner_Manual.SelectedIndex == 0;
            SeccionEscaner.IsVisible = Entrada_Scaner_Manual.SelectedIndex == 1;
        }

        private void OnBarcodesDetected(object sender, BarcodeDetectionEventArgs e)
        {
            if (isProcessing || e.Results.Length == 0) return;
            isProcessing = true;

            Dispatcher.Dispatch(async () =>
            {
                string valorCrudo = e.Results[0].Value;
                var match = System.Text.RegularExpressions.Regex.Match(valorCrudo, @"(?<=V00)\d+");
                string cedulaLimpia = match.Success ? match.Value : valorCrudo;

                LabelCedula.Text = cedulaLimpia;
                await ProcesarBusqueda(cedulaLimpia, true);
                await Task.Delay(2000);
                isProcessing = false;
            });
        }

        private async void Search_Manual(object sender, EventArgs e) => await ProcesarBusqueda(txtCedula.Text, false);

        private async Task ProcesarBusqueda(string cedula, bool esEscaner)
        {
            canRegisterLog = false;
            if (string.IsNullOrWhiteSpace(cedula)) return;

            var persona = await _apiService.GetPersonaById(cedula);
            if (persona == null)
            {
                await DisplayAlert("Error", "Persona no encontrada", "OK");
                return;
            }

            // --- MOSTRAR OPCIÓN DE VEHÍCULO SI ES VISITANTE ---
            if (esEscaner)
                Vehiculo_O_No_Escaner.IsVisible = persona.EsVisitante;
            else
                Vehiculo_O_No_Manual.IsVisible = persona.EsVisitante;

            // --- VALIDACIÓN DE PAGO ---
            if (persona.EstaEnUnet && persona.EsVisitante && persona.TieneVehiculo && !persona.HaPagado)
            {
                await DisplayAlert("DENEGADO", "El visitante con vehículo NO ha pagado.", "OK");
                // No limpiamos aquí para que el guardia vea quién es, pero no dejamos registrar
                return;
            }

            // Cambiar estado
            persona.EstaEnUnet = !persona.EstaEnUnet;

            if (!persona.EsVisitante) persona.HaPagado = true;

            var exito = await _apiService.UpdatePersona(persona.Cedula, persona);
            if (exito)
            {
                canRegisterLog = true;

                // Actualizar UI
                if (esEscaner)
                {
                    LabelNombre.Text = persona.NombreCompleto;
                    LabelVisitante.Text = persona.EsVisitante ? "Visitante" : "Universitario";
                    chkEstaEnUnetScaner.IsChecked = persona.EstaEnUnet;
                    pickerAccion1.SelectedIndex = persona.EstaEnUnet ? 0 : 1;
                }
                else
                {
                    lblNombreManual.Text = persona.NombreCompleto;
                    lblTipoManual.Text = persona.EsVisitante ? "Visitante" : "Universitario";
                    chkEstaEnUnetManual.IsChecked = persona.EstaEnUnet;
                    pickerAccion2.SelectedIndex = persona.EstaEnUnet ? 0 : 1;
                }
            }
        }





        private async void AddLogManual(object sender, EventArgs e)
        {
            if (!canRegisterLog)
            {
                await DisplayAlert("Aviso", "Búsqueda no autorizada.", "OK");
                return;
            }

            // Capturamos la selección del Picker antes de guardar
            string tieneCarro = Vehiculo_O_No_Manual.IsVisible ?
                                Vehiculo_O_No_Manual.SelectedItem?.ToString() : "No";

            var info = new
            {
                Cedula = txtCedula.Text,
                Nombre = lblNombreManual.Text,
                Accion = pickerAccion2.SelectedItem,
                Vehiculo = tieneCarro // Se guarda en el JSON
            };

            if (await _apiService.PostLog(new HistorialLog { FechaRegistro = DateTime.Now, DatosJSON = JsonSerializer.Serialize(info) }))
            {
                // SI EL USUARIO MARCÓ "SI" EN EL PICKER, ACTUALIZAMOS LA BD PARA QUE DEBA PAGAR AL SALIR
                if (tieneCarro == "Si")
                {
                    var persona = await _apiService.GetPersonaById(txtCedula.Text);
                    persona.TieneVehiculo = true;
                    await _apiService.UpdatePersona(persona.Cedula, persona);
                }

                await DisplayAlert("Éxito", "Log Guardado", "OK");
                LimpiarManual();
            }
        }



        private async void AddLogScaner(object sender, EventArgs e)
        {
            var info = new
            {
                Cedula = LabelCedula.Text,
                Nombre = LabelNombre.Text,
                Accion = pickerAccion1.SelectedItem
            };

            if (await _apiService.PostLog(new HistorialLog { FechaRegistro = DateTime.Now, DatosJSON = JsonSerializer.Serialize(info) }))
            {
                await DisplayAlert("Éxito", "Log Guardado", "OK");
                LimpiarEscaner();
            }
            if (!canRegisterLog)
            {
                await DisplayAlert("Acceso Denegado", "No se puede registrar el log. Verifique el pago del visitante.", "OK");
                return;
            }
        }

        private void LimpiarManual()
        {
            canRegisterLog = false;
            txtCedula.Text = string.Empty;
            lblNombreManual.Text = "Nombre Completo";
            lblTipoManual.Text = "¿Es Universitario o Visitante?";
            Vehiculo_O_No_Manual.IsVisible = false;
            chkEstaEnUnetManual.IsChecked = false;
            pickerAccion2.SelectedIndex = -1;
        }

        private void LimpiarEscaner()
        {
            LabelCedula.Text = "Cédula";
            LabelNombre.Text = "Nombre Completo";
            LabelVisitante.Text = "¿Es Universitario o Visitante?";
            Vehiculo_O_No_Escaner.IsVisible = false;
            chkEstaEnUnetScaner.IsChecked = false;
            pickerAccion1.SelectedIndex = -1;
        }
    }
}
