using System.Net.Http;
using System.Net.Http.Json;
using FrontendBiblioteca.Models;


namespace FrontendBiblioteca.Services

{
    public class UsuarioService
    {
        private readonly HttpClient _http;

        public UsuarioService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Usuario>> Get()
        {
            return await _http.GetFromJsonAsync<List<Usuario>>("Usuarios") ?? new List<Usuario>();
        }

        public async Task Crear(Usuario usuario)
        {
            await _http.PostAsJsonAsync("usuarios", usuario);
        }
    }
}