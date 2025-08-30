using System.ComponentModel.DataAnnotations;

namespace BibliotecaWeb.Models;

public class Biblioteca
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(250)]
    [Display(Name = "Dirección")]
    public string Direccion { get; set; } = string.Empty;

    [Range(0, 100000)]
    public int Capacidad { get; set; }

    [Required, StringLength(80)]
    [Display(Name = "Tipo de institución")]
    public string TipoInstitucion { get; set; } = string.Empty;

    public ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
