using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaAlquilerVehiculos.Data;
using SistemaAlquilerVehiculos.Models;

namespace SistemaAlquilerVehiculos.Controllers;

public class AlquileresController : Controller
{
    private static readonly string[] Estados = ["Activo", "Finalizado"];
    private readonly ApplicationDbContext _context;

    public AlquileresController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var alquileres = await _context.Alquileres
            .AsNoTracking()
            .Include(alquiler => alquiler.Vehiculo)
            .Include(alquiler => alquiler.Cliente)
            .OrderByDescending(alquiler => alquiler.FechaInicio)
            .ToListAsync();

        return View(alquileres);
    }

    public async Task<IActionResult> Details(int id)
    {
        var alquiler = await _context.Alquileres
            .AsNoTracking()
            .Include(item => item.Vehiculo)
            .Include(item => item.Cliente)
            .FirstOrDefaultAsync(item => item.AlquilerId == id);

        return alquiler is null ? NotFound() : View(alquiler);
    }

    public async Task<IActionResult> Create()
    {
        var alquiler = new Alquiler
        {
            FechaInicio = DateTime.Today,
            FechaFin = DateTime.Today.AddDays(2),
            Estado = "Activo"
        };

        await CargarCatalogosAsync(alquiler.VehiculoId, null, null, alquiler.Estado);
        return View(alquiler);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Alquiler alquiler)
    {
        await ValidarAlquilerAsync(alquiler, null);

        if (!ModelState.IsValid)
        {
            await CargarCatalogosAsync(alquiler.VehiculoId, alquiler.ClienteId, null, alquiler.Estado);
            return View(alquiler);
        }

        _context.Alquileres.Add(alquiler);

        var vehiculo = await _context.Vehiculos.FindAsync(alquiler.VehiculoId);
        if (vehiculo is not null)
        {
            vehiculo.Disponible = alquiler.Estado != "Activo";
        }

        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Alquiler registrado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var alquiler = await _context.Alquileres.FindAsync(id);
        if (alquiler is null)
        {
            return NotFound();
        }

        await CargarCatalogosAsync(alquiler.VehiculoId, alquiler.ClienteId, alquiler.VehiculoId, alquiler.Estado);
        return View(alquiler);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Alquiler alquiler)
    {
        if (id != alquiler.AlquilerId)
        {
            return BadRequest();
        }

        var alquilerDb = await _context.Alquileres.FindAsync(id);
        if (alquilerDb is null)
        {
            return NotFound();
        }

        var vehiculoAnteriorId = alquilerDb.VehiculoId;

        await ValidarAlquilerAsync(alquiler, alquilerDb.AlquilerId);

        if (!ModelState.IsValid)
        {
            await CargarCatalogosAsync(alquiler.VehiculoId, alquiler.ClienteId, vehiculoAnteriorId, alquiler.Estado);
            return View(alquiler);
        }

        alquilerDb.VehiculoId = alquiler.VehiculoId;
        alquilerDb.ClienteId = alquiler.ClienteId;
        alquilerDb.FechaInicio = alquiler.FechaInicio;
        alquilerDb.FechaFin = alquiler.FechaFin;
        alquilerDb.Estado = alquiler.Estado;
        alquilerDb.Total = alquiler.Total;

        if (vehiculoAnteriorId != alquiler.VehiculoId)
        {
            var vehiculoAnterior = await _context.Vehiculos.FindAsync(vehiculoAnteriorId);
            if (vehiculoAnterior is not null)
            {
                vehiculoAnterior.Disponible = !await ExisteOtroAlquilerActivoAsync(vehiculoAnteriorId, alquilerDb.AlquilerId);
            }
        }

        var vehiculoActual = await _context.Vehiculos.FindAsync(alquiler.VehiculoId);
        if (vehiculoActual is not null)
        {
            vehiculoActual.Disponible = alquiler.Estado != "Activo";
        }

        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Alquiler actualizado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var alquiler = await _context.Alquileres
            .AsNoTracking()
            .Include(item => item.Vehiculo)
            .Include(item => item.Cliente)
            .FirstOrDefaultAsync(item => item.AlquilerId == id);

        return alquiler is null ? NotFound() : View(alquiler);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var alquiler = await _context.Alquileres
            .Include(item => item.Vehiculo)
            .FirstOrDefaultAsync(item => item.AlquilerId == id);

        if (alquiler is null)
        {
            return NotFound();
        }

        var vehiculoId = alquiler.VehiculoId;

        _context.Alquileres.Remove(alquiler);
        await _context.SaveChangesAsync();

        var vehiculo = await _context.Vehiculos.FindAsync(vehiculoId);
        if (vehiculo is not null)
        {
            vehiculo.Disponible = !await ExisteOtroAlquilerActivoAsync(vehiculoId, null);
            await _context.SaveChangesAsync();
        }

        TempData["Mensaje"] = "Alquiler eliminado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCatalogosAsync(
        int? vehiculoSeleccionado = null,
        int? clienteSeleccionado = null,
        int? vehiculoActualId = null,
        string? estadoSeleccionado = null)
    {
        var vehiculos = await _context.Vehiculos
            .AsNoTracking()
            .Where(vehiculo => vehiculo.Disponible || vehiculo.VehiculoId == vehiculoActualId)
            .OrderBy(vehiculo => vehiculo.Marca)
            .ThenBy(vehiculo => vehiculo.Modelo)
            .ToListAsync();

        var clientes = await _context.Clientes
            .AsNoTracking()
            .OrderBy(cliente => cliente.Apellido)
            .ThenBy(cliente => cliente.Nombre)
            .ToListAsync();

        ViewBag.Vehiculos = new SelectList(vehiculos, nameof(Vehiculo.VehiculoId), nameof(Vehiculo.Descripcion), vehiculoSeleccionado);
        ViewBag.Clientes = new SelectList(clientes, nameof(Cliente.ClienteId), nameof(Cliente.NombreCompleto), clienteSeleccionado);
        ViewBag.Estados = new SelectList(Estados, estadoSeleccionado);
    }

    private async Task ValidarAlquilerAsync(Alquiler alquiler, int? alquilerIdActual)
    {
        if (alquiler.FechaFin < alquiler.FechaInicio)
        {
            ModelState.AddModelError(nameof(Alquiler.FechaFin), "La fecha de fin no puede ser menor que la fecha de inicio.");
        }

        var vehiculo = await _context.Vehiculos.FindAsync(alquiler.VehiculoId);
        if (vehiculo is null)
        {
            ModelState.AddModelError(nameof(Alquiler.VehiculoId), "Seleccione un vehiculo valido.");
        }

        var cliente = await _context.Clientes.FindAsync(alquiler.ClienteId);
        if (cliente is null)
        {
            ModelState.AddModelError(nameof(Alquiler.ClienteId), "Seleccione un cliente valido.");
        }

        if (alquiler.Estado == "Activo" && await ExisteOtroAlquilerActivoAsync(alquiler.VehiculoId, alquilerIdActual))
        {
            ModelState.AddModelError(nameof(Alquiler.VehiculoId), "El vehiculo ya tiene un alquiler activo.");
        }
    }

    private async Task<bool> ExisteOtroAlquilerActivoAsync(int vehiculoId, int? alquilerIdExcluir)
    {
        return await _context.Alquileres.AnyAsync(alquiler =>
            alquiler.VehiculoId == vehiculoId &&
            alquiler.Estado == "Activo" &&
            (!alquilerIdExcluir.HasValue || alquiler.AlquilerId != alquilerIdExcluir.Value));
    }
}
