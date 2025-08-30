using BibliotecaWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaWeb.Data;

public class BibliotecaContext : DbContext
{
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options)
    {
    }

    public DbSet<Autor> Autores => Set<Autor>();
    public DbSet<Biblioteca> Bibliotecas => Set<Biblioteca>();
    public DbSet<Libro> Libros => Set<Libro>();
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Autor 1 - N Libro
        modelBuilder.Entity<Libro>()
            .HasOne(l => l.Autor)
            .WithMany(a => a.Libros)
            .HasForeignKey(l => l.AutorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Biblioteca 1 - N Libro
        modelBuilder.Entity<Libro>()
            .HasOne(l => l.Biblioteca)
            .WithMany(b => b.Libros)
            .HasForeignKey(l => l.BibliotecaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Estudiante 1 - N Prestamo
        modelBuilder.Entity<Prestamo>()
            .HasOne(p => p.Estudiante)
            .WithMany(e => e.Prestamos)
            .HasForeignKey(p => p.EstudianteId)
            .OnDelete(DeleteBehavior.Cascade);

        // Libro 1 - N Prestamo
        modelBuilder.Entity<Prestamo>()
            .HasOne(p => p.Libro)
            .WithMany(l => l.Prestamos)
            .HasForeignKey(p => p.LibroId)
            .OnDelete(DeleteBehavior.Restrict);

        // Precision for currency
        modelBuilder.Entity<Prestamo>()
            .Property(p => p.Multa)
            .HasPrecision(10, 2);
    }
}
