using System.ComponentModel.DataAnnotations;

namespace BibliotecaWeb.Models;

public class Libro
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Categoria { get; set; } = string.Empty;

    // Claves foráneas
    [Display(Name = "Autor")]
    public int AutorId { get; set; }
    public Autor? Autor { get; set; }

    [Display(Name = "Biblioteca")]
    public int BibliotecaId { get; set; }
    public Biblioteca? Biblioteca { get; set; }

    // Navegación
    public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}
