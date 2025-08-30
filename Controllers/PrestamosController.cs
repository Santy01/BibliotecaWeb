using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BibliotecaWeb.Data;
using BibliotecaWeb.Models;

namespace BibliotecaWeb.Controllers;

public class PrestamosController : Controller
{
    private readonly BibliotecaContext _context;
    public PrestamosController(BibliotecaContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var prestamos = _context.Prestamos
            .Include(p => p.Libro)
            .Include(p => p.Estudiante)
            .AsNoTracking();
        return View(await prestamos.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var prestamo = await _context.Prestamos
            .Include(p => p.Libro)
            .Include(p => p.Estudiante)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (prestamo == null) return NotFound();
        return View(prestamo);
    }

    public IActionResult Create()
    {
        ViewData["LibroId"] = new SelectList(_context.Libros.AsNoTracking(), "Id", "Titulo");
        ViewData["EstudianteId"] = new SelectList(_context.Estudiantes.AsNoTracking(), "Id", "Nombre");
        var model = new Prestamo { FechaPrestamo = DateTime.Today, Estado = "Pendiente" };
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Prestamos/Create.cshtml", model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FechaPrestamo,FechaDevolucion,Estado,Multa,LibroId,EstudianteId")] Prestamo prestamo)
    {
        if (prestamo.FechaDevolucion.HasValue && prestamo.FechaDevolucion.Value < prestamo.FechaPrestamo)
            ModelState.AddModelError(nameof(Prestamo.FechaDevolucion), "La fecha de devolución no puede ser anterior a la de préstamo.");

        if (!ModelState.IsValid)
        {
            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Titulo", prestamo.LibroId);
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", prestamo.EstudianteId);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("~/Views/Prestamos/Create.cshtml", prestamo);
            return View(prestamo);
        }
        _context.Add(prestamo);
        await _context.SaveChangesAsync();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Préstamo creado", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var prestamo = await _context.Prestamos.FindAsync(id);
        if (prestamo == null) return NotFound();
        ViewData["LibroId"] = new SelectList(_context.Libros.AsNoTracking(), "Id", "Titulo", prestamo.LibroId);
        ViewData["EstudianteId"] = new SelectList(_context.Estudiantes.AsNoTracking(), "Id", "Nombre", prestamo.EstudianteId);
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Prestamos/Edit.cshtml", prestamo);
        return View(prestamo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FechaPrestamo,FechaDevolucion,Estado,Multa,LibroId,EstudianteId")] Prestamo prestamo)
    {
        if (id != prestamo.Id) return NotFound();
        if (prestamo.FechaDevolucion.HasValue && prestamo.FechaDevolucion.Value < prestamo.FechaPrestamo)
            ModelState.AddModelError(nameof(Prestamo.FechaDevolucion), "La fecha de devolución no puede ser anterior a la de préstamo.");

        if (!ModelState.IsValid)
        {
            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Titulo", prestamo.LibroId);
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", prestamo.EstudianteId);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("~/Views/Prestamos/Edit.cshtml", prestamo);
            return View(prestamo);
        }
        try
        {
            _context.Update(prestamo);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Prestamos.Any(e => e.Id == id)) return NotFound();
            else throw;
        }
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Préstamo actualizado", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var prestamo = await _context.Prestamos
            .Include(p => p.Libro)
            .Include(p => p.Estudiante)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (prestamo == null) return NotFound();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Prestamos/Delete.cshtml", prestamo);
        return View(prestamo);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var prestamo = await _context.Prestamos.FindAsync(id);
        if (prestamo != null)
        {
            _context.Prestamos.Remove(prestamo);
            await _context.SaveChangesAsync();
        }
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Préstamo eliminado" });
        return RedirectToAction(nameof(Index));
    }
}
