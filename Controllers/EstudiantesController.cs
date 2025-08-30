using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaWeb.Data;
using BibliotecaWeb.Models;

namespace BibliotecaWeb.Controllers;

public class EstudiantesController : Controller
{
    private readonly BibliotecaContext _context;
    public EstudiantesController(BibliotecaContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Estudiantes.AsNoTracking().ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var estudiante = await _context.Estudiantes
            .Include(e => e.Prestamos)
            .ThenInclude(p => p.Libro)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (estudiante == null) return NotFound();
        return View(estudiante);
    }

    public IActionResult Create()
    {
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Estudiantes/Create.cshtml");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombre,CarreraEstudio,Email,FechaIngreso")] Estudiante estudiante)
    {
        if (!ModelState.IsValid)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("~/Views/Estudiantes/Create.cshtml", estudiante);
            return View(estudiante);
        }
        _context.Add(estudiante);
        await _context.SaveChangesAsync();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Estudiante creado", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var estudiante = await _context.Estudiantes.FindAsync(id);
        if (estudiante == null) return NotFound();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Estudiantes/Edit.cshtml", estudiante);
        return View(estudiante);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,CarreraEstudio,Email,FechaIngreso")] Estudiante estudiante)
    {
        if (id != estudiante.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("~/Views/Estudiantes/Edit.cshtml", estudiante);
            return View(estudiante);
        }
        try
        {
            _context.Update(estudiante);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Estudiantes.Any(e => e.Id == id)) return NotFound();
            else throw;
        }
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Estudiante actualizado", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var estudiante = await _context.Estudiantes.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (estudiante == null) return NotFound();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Estudiantes/Delete.cshtml", estudiante);
        return View(estudiante);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var estudiante = await _context.Estudiantes.FindAsync(id);
        if (estudiante != null)
        {
            _context.Estudiantes.Remove(estudiante);
            await _context.SaveChangesAsync();
        }
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Estudiante eliminado" });
        return RedirectToAction(nameof(Index));
    }
}
