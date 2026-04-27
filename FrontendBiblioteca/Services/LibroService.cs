using System.Net.Http;
using System.Net.Http.Json;
using FrontendBiblioteca.Models;


namespace FrontendBiblioteca.Services
{
    public class LibroService
    {
        private readonly HttpClient _http;

        public LibroService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Libro>> Get()
        {
            return await _http.GetFromJsonAsync<List<Libro>>("Libros") ?? new List<Libro>();
        }

        public async Task Crear(Libro libro)
        {
            await _http.PostAsJsonAsync("Libros", libro);
        }

        public async Task Eliminar(int id)
        {
            await _http.DeleteAsync($"Libros/{id}");
        }
    }
}