using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAlquilerVehiculos.Data;
using SistemaAlquilerVehiculos.Models;

namespace SistemaAlquilerVehiculos.Controllers;

public class VehiculosController : Controller
{
    private readonly ApplicationDbContext _context;

    public VehiculosController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vehiculos = await _context.Vehiculos
            .AsNoTracking()
            .OrderBy(vehiculo => vehiculo.Categoria)
            .ThenBy(vehiculo => vehiculo.TipoVehiculo)
            .ThenBy(vehiculo => vehiculo.Marca)
            .ToListAsync();

        return View(vehiculos);
    }

    public async Task<IActionResult> Details(int id)
    {
        var vehiculo = await _context.Vehiculos
            .AsNoTracking()
            .FirstOrDefaultAsync(vehiculo => vehiculo.VehiculoId == id);

        return vehiculo is null ? NotFound() : View(vehiculo);
    }

    public IActionResult Create()
    {
        var referencia = VehiculoCatalogoData.ObtenerCatalogo().First();

        return View(new Vehiculo
        {
            Disponible = true,
            Anio = DateTime.Today.Year,
            Categoria = referencia.Categoria,
            TipoVehiculo = referencia.TipoVehiculo,
            CaracteristicasPrincipales = referencia.CaracteristicasPrincipales,
            UsosComunes = referencia.UsosComunes,
            ImagenUrl = referencia.ImagenUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Vehiculo vehiculo)
    {
        if (!ModelState.IsValid)
        {
            return View(vehiculo);
        }

        vehiculo.Marca = vehiculo.Marca.Trim();
        vehiculo.Modelo = vehiculo.Modelo.Trim();
        vehiculo.Categoria = vehiculo.Categoria.Trim();
        vehiculo.TipoVehiculo = vehiculo.TipoVehiculo.Trim();
        vehiculo.CaracteristicasPrincipales = vehiculo.CaracteristicasPrincipales.Trim();
        vehiculo.UsosComunes = vehiculo.UsosComunes.Trim();
        vehiculo.ImagenUrl = vehiculo.ImagenUrl.Trim();

        _context.Vehiculos.Add(vehiculo);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Vehiculo registrado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var vehiculo = await _context.Vehiculos.FindAsync(id);
        return vehiculo is null ? NotFound() : View(vehiculo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Vehiculo vehiculo)
    {
        if (id != vehiculo.VehiculoId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(vehiculo);
        }

        var vehiculoDb = await _context.Vehiculos.FindAsync(id);
        if (vehiculoDb is null)
        {
            return NotFound();
        }

        var tieneAlquilerActivo = await _context.Alquileres
            .AnyAsync(alquiler => alquiler.VehiculoId == id && alquiler.Estado == "Activo");

        if (tieneAlquilerActivo && vehiculo.Disponible)
        {
            ModelState.AddModelError(nameof(Vehiculo.Disponible), "No puede marcarse como disponible mientras tenga un alquiler activo.");
            return View(vehiculo);
        }

        vehiculoDb.Marca = vehiculo.Marca.Trim();
        vehiculoDb.Modelo = vehiculo.Modelo.Trim();
        vehiculoDb.Anio = vehiculo.Anio;
        vehiculoDb.Categoria = vehiculo.Categoria.Trim();
        vehiculoDb.TipoVehiculo = vehiculo.TipoVehiculo.Trim();
        vehiculoDb.CaracteristicasPrincipales = vehiculo.CaracteristicasPrincipales.Trim();
        vehiculoDb.UsosComunes = vehiculo.UsosComunes.Trim();
        vehiculoDb.ImagenUrl = vehiculo.ImagenUrl.Trim();
        vehiculoDb.Disponible = vehiculo.Disponible;

        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Vehiculo actualizado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var vehiculo = await _context.Vehiculos
            .AsNoTracking()
            .FirstOrDefaultAsync(vehiculo => vehiculo.VehiculoId == id);

        return vehiculo is null ? NotFound() : View(vehiculo);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var vehiculo = await _context.Vehiculos.FindAsync(id);
        if (vehiculo is null)
        {
            return NotFound();
        }

        var tieneAlquileres = await _context.Alquileres.AnyAsync(alquiler => alquiler.VehiculoId == id);
        if (tieneAlquileres)
        {
            TempData["MensajeError"] = "No se puede eliminar el vehiculo porque tiene alquileres registrados.";
            return RedirectToAction(nameof(Index));
        }

        _context.Vehiculos.Remove(vehiculo);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Vehiculo eliminado correctamente.";

        return RedirectToAction(nameof(Index));
    }
}
