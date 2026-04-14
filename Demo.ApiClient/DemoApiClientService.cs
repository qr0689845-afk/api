//using Demo.Api.Data;
using Demo.ApiClient.Models;
using Demo.Shared;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers; // NECESARIO PARA LA AUTORIZACIÓN
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ApiClient
{
    public class DemoApiClientService
    {
        private readonly HttpClient _httpClient;

        public DemoApiClientService(ApiClientOptions apiClientOptions)
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new System.Uri(apiClientOptions.ApiBaseAddress);

            // ============================================================
            // AGREGAR CREDENCIALES PARA SALTAR EL BLOQUEO DEL SERVIDOR
            // ============================================================
            // Usuario: 11297545 | Contraseña: 60-dayfreetrial
            var authString = "11297545:60-dayfreetrial";
            var authBytes = Encoding.UTF8.GetBytes(authString);
            var base64Auth = Convert.ToBase64String(authBytes);

            // Añadimos la cabecera de autorización básica
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", base64Auth);
            // ============================================================
        }

        // ==========================================
        // MÉTODOS PARA PERSONAS (LOS QUE YA TENÍAS)
        // ==========================================

        public async Task<List<RegistroPersona>> GetRegistroPersonas()
        {
            return await _httpClient.GetFromJsonAsync<List<RegistroPersona>>("api/personas") ?? new List<RegistroPersona>();
        }

        public async Task<bool> PostPersona(RegistroPersona persona)
        {
            var response = await _httpClient.PostAsJsonAsync("api/personas", persona);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeletePersona(string cedula)
        {
            var response = await _httpClient.DeleteAsync($"api/personas/{cedula}");
            return response.IsSuccessStatusCode;
        }

        public async Task<RegistroPersona?> GetPersonaById(string cedula)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<RegistroPersona>($"api/personas/{cedula}");
            }
            catch { return null; }
        }

        public async Task<bool> UpdatePersona(string cedula, RegistroPersona persona)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/personas/{cedula}", persona);
            return response.IsSuccessStatusCode;
        }

        // ==========================================
        // MÉTODOS PARA HISTORIAL_LOG (LOS NUEVOS)
        // ==========================================

        // 1. Obtener todos los logs
        public async Task<List<HistorialLog>> GetLogs()
        {
            return await _httpClient.GetFromJsonAsync<List<HistorialLog>>("api/historial") ?? new List<HistorialLog>();
        }

        // 2. Obtener un log por fecha exacta (ID)
        public async Task<HistorialLog?> GetLogByFecha(DateTime fecha)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<HistorialLog>($"api/historial/{fecha:s}");
            }
            catch { return null; }
        }

        // 3. OBTENER REGISTROS DE UN DÍA ESPECÍFICO (El que querías)
        public async Task<List<HistorialLog>> GetLogsPorDia(DateTime fecha)
        {
            // Llama a la ruta: api/historial/dia/2026/4/5
            var url = $"api/historial/dia/{fecha.Year}/{fecha.Month}/{fecha.Day}";
            return await _httpClient.GetFromJsonAsync<List<HistorialLog>>(url) ?? new List<HistorialLog>();
        }

        // 4. Añadir nuevo registro (POST)
        public async Task<bool> PostLog(HistorialLog log)
        {
            var response = await _httpClient.PostAsJsonAsync("api/historial", log);
            return response.IsSuccessStatusCode;
        }

        // 5. Editar registro (PUT)
        public async Task<bool> UpdateLog(DateTime fecha, HistorialLog log)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/historial/{fecha:s}", log);
            return response.IsSuccessStatusCode;
        }

        // 6. Eliminar registro (DELETE)
        public async Task<bool> DeleteLog(DateTime fecha)
        {
            var response = await _httpClient.DeleteAsync($"api/historial/{fecha:s}");
            return response.IsSuccessStatusCode;
        }
    }
}

