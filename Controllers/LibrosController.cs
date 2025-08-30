using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BibliotecaWeb.Data;
using BibliotecaWeb.Models;

namespace BibliotecaWeb.Controllers;

public class LibrosController : Controller
{
    private readonly BibliotecaContext _context;
    public LibrosController(BibliotecaContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var libros = _context.Libros
            .Include(l => l.Autor)
            .Include(l => l.Biblioteca)
            .AsNoTracking();
        return View(await libros.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _context.Libros
            .Include(l => l.Autor)
            .Include(l => l.Biblioteca)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (libro == null) return NotFound();
        return View(libro);
    }

    public IActionResult Create()
    {
        ViewData["AutorId"] = new SelectList(_context.Autores.AsNoTracking(), "Id", "Nombre");
        ViewData["BibliotecaId"] = new SelectList(_context.Bibliotecas.AsNoTracking(), "Id", "Nombre");
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Libros/Create.cshtml");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Titulo,ISBN,Categoria,AutorId,BibliotecaId")] Libro libro)
    {
        if (!ModelState.IsValid)
        {
            ViewData["AutorId"] = new SelectList(_context.Autores, "Id", "Nombre", libro.AutorId);
            ViewData["BibliotecaId"] = new SelectList(_context.Bibliotecas, "Id", "Nombre", libro.BibliotecaId);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("~/Views/Libros/Create.cshtml", libro);
            return View(libro);
        }
        _context.Add(libro);
        await _context.SaveChangesAsync();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Libro creado", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _context.Libros.FindAsync(id);
        if (libro == null) return NotFound();
        ViewData["AutorId"] = new SelectList(_context.Autores.AsNoTracking(), "Id", "Nombre", libro.AutorId);
        ViewData["BibliotecaId"] = new SelectList(_context.Bibliotecas.AsNoTracking(), "Id", "Nombre", libro.BibliotecaId);
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Libros/Edit.cshtml", libro);
        return View(libro);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,ISBN,Categoria,AutorId,BibliotecaId")] Libro libro)
    {
        if (id != libro.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewData["AutorId"] = new SelectList(_context.Autores, "Id", "Nombre", libro.AutorId);
            ViewData["BibliotecaId"] = new SelectList(_context.Bibliotecas, "Id", "Nombre", libro.BibliotecaId);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("~/Views/Libros/Edit.cshtml", libro);
            return View(libro);
        }
        try
        {
            _context.Update(libro);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Libros.Any(e => e.Id == id)) return NotFound();
            else throw;
        }
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Libro actualizado", redirectUrl = Url.Action(nameof(Index)) });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var libro = await _context.Libros
            .Include(l => l.Autor)
            .Include(l => l.Biblioteca)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (libro == null) return NotFound();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("~/Views/Libros/Delete.cshtml", libro);
        return View(libro);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var libro = await _context.Libros.FindAsync(id);
        if (libro != null)
        {
            _context.Libros.Remove(libro);
            await _context.SaveChangesAsync();
        }
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, message = "Libro eliminado" });
        return RedirectToAction(nameof(Index));
    }
}
