using System.ComponentModel.DataAnnotations;

namespace BibliotecaWeb.Models;

public class Prestamo
{
    public int Id { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de préstamo")]
    public DateTime FechaPrestamo { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de devolución")]
    public DateTime? FechaDevolucion { get; set; }

    [Required, StringLength(40)]
    public string Estado { get; set; } = "Pendiente"; // Pendiente, Devuelto, Atrasado

    [Range(0, 100000)]
    [DataType(DataType.Currency)]
    public decimal Multa { get; set; }

    // Relaciones
    [Display(Name = "Libro")]
    public int LibroId { get; set; }
    public Libro? Libro { get; set; }

    [Display(Name = "Estudiante")]
    public int EstudianteId { get; set; }
    public Estudiante? Estudiante { get; set; }
}
