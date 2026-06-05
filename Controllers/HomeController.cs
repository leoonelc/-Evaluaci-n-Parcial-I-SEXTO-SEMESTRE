using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAlquilerVehiculos.Data;
using SistemaAlquilerVehiculos.Models;

namespace SistemaAlquilerVehiculos.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new DashboardViewModel
        {
            TotalVehiculos = await _context.Vehiculos.CountAsync(),
            VehiculosDisponibles = await _context.Vehiculos.CountAsync(vehiculo => vehiculo.Disponible),
            TotalClientes = await _context.Clientes.CountAsync(),
            AlquileresActivos = await _context.Alquileres.CountAsync(alquiler => alquiler.Estado == "Activo"),
            CatalogoTipos = VehiculoCatalogoData.ObtenerCatalogo()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
