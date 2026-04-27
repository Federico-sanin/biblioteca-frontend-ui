using Microsoft.AspNetCore.Components;

namespace FrontendBiblioteca.Models
{
    public class Libro
    {
        public int Id_Libro { get; set; }
        public string? Titulo { get; set; }
        public string? Autor { get; set; }
        public string? Genero { get; set; }
        public string? Descripcion { get; set; }
        public int Anio_Publicacion { get; set; }
        public string? Estado { get; set; }
        public string? Imagen_Portada { get; set; }
        public string? UsuarioPrestamo { get; set; }
        
        
    }
}
