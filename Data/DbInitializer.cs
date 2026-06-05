using Microsoft.EntityFrameworkCore;
using SistemaAlquilerVehiculos.Models;

namespace SistemaAlquilerVehiculos.Data;

public static class DbInitializer
{
    private const int ObjetivoVehiculos = 50;
    private const int ObjetivoClientes = 50;
    private const int ObjetivoAlquileres = 20;

    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await CompletarVehiculosAsync(context);
        await CompletarClientesAsync(context);
        await context.SaveChangesAsync();

        await CompletarAlquileresAsync(context);
        await RecalcularDisponibilidadAsync(context);
        await context.SaveChangesAsync();
    }

    private static async Task CompletarVehiculosAsync(ApplicationDbContext context)
    {
        var catalogo = VehiculoCatalogoData.ObtenerCatalogo();
        var vehiculos = await context.Vehiculos
            .OrderBy(vehiculo => vehiculo.VehiculoId)
            .ToListAsync();

        for (var index = 0; index < vehiculos.Count; index++)
        {
            var referencia = catalogo[index % catalogo.Count];
            var vehiculo = vehiculos[index];

            if (string.IsNullOrWhiteSpace(vehiculo.Categoria))
            {
                vehiculo.Categoria = referencia.Categoria;
            }

            if (string.IsNullOrWhiteSpace(vehiculo.TipoVehiculo))
            {
                vehiculo.TipoVehiculo = referencia.TipoVehiculo;
            }

            if (string.IsNullOrWhiteSpace(vehiculo.CaracteristicasPrincipales))
            {
                vehiculo.CaracteristicasPrincipales = referencia.CaracteristicasPrincipales;
            }

            if (string.IsNullOrWhiteSpace(vehiculo.UsosComunes))
            {
                vehiculo.UsosComunes = referencia.UsosComunes;
            }

            if (string.IsNullOrWhiteSpace(vehiculo.ImagenUrl))
            {
                vehiculo.ImagenUrl = referencia.ImagenUrl;
            }
        }

        if (vehiculos.Count >= ObjetivoVehiculos)
        {
            return;
        }

        foreach (var vehiculo in GenerarVehiculos(vehiculos.Count, ObjetivoVehiculos - vehiculos.Count))
        {
            await context.Vehiculos.AddAsync(vehiculo);
        }
    }

    private static IEnumerable<Vehiculo> GenerarVehiculos(int inicio, int cantidad)
    {
        var catalogo = VehiculoCatalogoData.ObtenerCatalogo();
        var marcas = new[]
        {
            "Toyota", "Chevrolet", "Kia", "Hyundai", "Nissan", "Ford", "Mazda", "Honda",
            "Volkswagen", "Renault", "Suzuki", "Peugeot", "Changan", "JAC", "Audi", "BMW"
        };

        var modelosPorTipo = new Dictionary<string, string[]>
        {
            ["Sedan"] = ["Corolla", "Versa", "City", "Mazda 3", "Sentra"],
            ["Hatchback"] = ["Yaris", "Rio", "Swift", "Fit", "208"],
            ["Coupe"] = ["Mustang", "BRZ", "TT", "370Z", "RC"],
            ["SUV"] = ["RAV4", "Sportage", "Tucson", "Explorer", "CX-5"],
            ["Crossover"] = ["Kicks", "HR-V", "Nivus", "Creta", "Seltos"],
            ["Station Wagon"] = ["Golf Variant", "Focus Wagon", "V60", "Octavia Combi", "E-Class Wagon"],
            ["MPV (Monovolumen)"] = ["Carnival", "Odyssey", "Ertiga", "C4 Picasso", "Touran"],
            ["Convertible"] = ["Miata", "Z4", "A3 Cabrio", "Mini Cabrio", "Mustang Cabrio"],
            ["Pick-up"] = ["Hilux", "Frontier", "Ranger", "D-Max", "BT-50"],
            ["Vehiculos comerciales"] = ["Transit", "Sprinter", "Daily", "Master", "Boxer"],
            ["Motocicletas y cuatriciclos"] = ["XTZ", "Navi", "Dominar", "TRX", "DS 250"],
            ["Vehiculos electricos e hibridos"] = ["Prius", "Leaf", "Kona EV", "BYD Dolphin", "e-208"]
        };

        for (var index = 0; index < cantidad; index++)
        {
            var global = inicio + index;
            var referencia = catalogo[global % catalogo.Count];
            var modelos = modelosPorTipo[referencia.TipoVehiculo];

            yield return new Vehiculo
            {
                Marca = marcas[(global * 3 + 2) % marcas.Length],
                Modelo = modelos[(global * 5 + 1) % modelos.Length],
                Anio = 2016 + (global % 10),
                Categoria = referencia.Categoria,
                TipoVehiculo = referencia.TipoVehiculo,
                CaracteristicasPrincipales = referencia.CaracteristicasPrincipales,
                UsosComunes = referencia.UsosComunes,
                ImagenUrl = referencia.ImagenUrl,
                Disponible = global % 4 != 0
            };
        }
    }

    private static async Task CompletarClientesAsync(ApplicationDbContext context)
    {
        var clientesActuales = await context.Clientes.CountAsync();
        if (clientesActuales >= ObjetivoClientes)
        {
            return;
        }

        var nombres = new[]
        {
            "Mateo", "Andrea", "Carlos", "Valeria", "Sofia", "Daniel", "Camila", "Jorge", "Paula", "Esteban",
            "Lucia", "Kevin", "Maria", "Diego", "Santiago", "Natalia", "Fernanda", "Gabriel", "Adriana", "Jose"
        };

        var apellidos = new[]
        {
            "Cevallos", "Mena", "Paredes", "Lopez", "Vera", "Torres", "Sanchez", "Gomez", "Romero", "Vasquez",
            "Guerrero", "Maldonado", "Arias", "Carrillo", "Herrera", "Benitez", "Loor", "Palacios", "Salazar", "Zambrano"
        };

        for (var index = clientesActuales; index < ObjetivoClientes; index++)
        {
            var nombre = nombres[index % nombres.Length];
            var apellido = apellidos[(index * 3 + 1) % apellidos.Length];

            await context.Clientes.AddAsync(new Cliente
            {
                Nombre = nombre,
                Apellido = apellido,
                Licencia = $"LIC-{500000 + index}",
                Telefono = $"09{(32100000 + (index * 173)) % 100000000:00000000}"
            });
        }
    }

    private static async Task CompletarAlquileresAsync(ApplicationDbContext context)
    {
        var alquileresExistentes = await context.Alquileres
            .OrderBy(alquiler => alquiler.AlquilerId)
            .ToListAsync();

        if (alquileresExistentes.Count >= ObjetivoAlquileres)
        {
            return;
        }

        var vehiculos = await context.Vehiculos
            .OrderBy(vehiculo => vehiculo.VehiculoId)
            .ToListAsync();

        var clientes = await context.Clientes
            .OrderBy(cliente => cliente.ClienteId)
            .ToListAsync();

        var vehiculosConActivo = alquileresExistentes
            .Where(alquiler => alquiler.Estado == "Activo")
            .Select(alquiler => alquiler.VehiculoId)
            .ToHashSet();

        for (var index = alquileresExistentes.Count; index < ObjetivoAlquileres; index++)
        {
            var estado = index % 4 == 0 ? "Activo" : "Finalizado";
            var cliente = clientes[(index * 2 + 1) % clientes.Count];

            Vehiculo vehiculo;
            if (estado == "Activo")
            {
                vehiculo = vehiculos.First(item => !vehiculosConActivo.Contains(item.VehiculoId));
                vehiculosConActivo.Add(vehiculo.VehiculoId);
            }
            else
            {
                vehiculo = vehiculos[(index * 3 + 2) % vehiculos.Count];
            }

            var fechaInicio = new DateTime(2026, 1, 1).AddDays(index * 3);
            var fechaFin = fechaInicio.AddDays(2 + (index % 6));

            await context.Alquileres.AddAsync(new Alquiler
            {
                VehiculoId = vehiculo.VehiculoId,
                ClienteId = cliente.ClienteId,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Estado = estado,
                Total = 95m + (index % 8) * 37.5m
            });
        }
    }

    private static async Task RecalcularDisponibilidadAsync(ApplicationDbContext context)
    {
        var vehiculosConActivo = await context.Alquileres
            .Where(alquiler => alquiler.Estado == "Activo")
            .Select(alquiler => alquiler.VehiculoId)
            .Distinct()
            .ToListAsync();

        var vehiculos = await context.Vehiculos.ToListAsync();
        foreach (var vehiculo in vehiculos)
        {
            vehiculo.Disponible = !vehiculosConActivo.Contains(vehiculo.VehiculoId);
        }
    }
}
