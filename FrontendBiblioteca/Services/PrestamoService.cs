using System.Net.Http;
using System.Net.Http.Json;
using FrontendBiblioteca.Models;


namespace FrontendBiblioteca.Services

{
    public class PrestamoService
    {
        private readonly HttpClient _http;

        public PrestamoService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Prestamo>> Get()
        {
            return await _http.GetFromJsonAsync<List<Prestamo>>("Prestamos") ?? new List<Prestamo>();
        }

        public async Task Crear(Prestamo prestamo)
        {
            await _http.PostAsJsonAsync("prestamos", prestamo);
        }
    }
}