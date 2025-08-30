using System.ComponentModel.DataAnnotations;

namespace BibliotecaWeb.Models;

public class Autor
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Nacionalidad { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de nacimiento")]
    public DateTime FechaNacimiento { get; set; }

    [Required, StringLength(120)]
    public string Especialidad { get; set; } = string.Empty;

    // Relaciones
    public ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
