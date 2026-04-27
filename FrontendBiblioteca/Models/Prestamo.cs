namespace FrontendBiblioteca.Models
{
    public class Prestamo
    {
        public int? Id_Prestamo { get; set; }
        public int Id_Libro { get; set; }
        public int Id_Usuario { get; set; }
        public DateTime Fecha_Prestamo { get; set; }
        public DateTime? Fecha_Devolucion { get; set; }
        public string? Estado { get; set; }
    }
}
