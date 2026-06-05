using SistemaAlquilerVehiculos.Models;

namespace SistemaAlquilerVehiculos.Data;

public static class VehiculoCatalogoData
{
    private static readonly IReadOnlyList<TipoVehiculoInfo> Catalogo = new List<TipoVehiculoInfo>
    {
        new() { Categoria = "Diseno y Tamano", TipoVehiculo = "Sedan", CaracteristicasPrincipales = "Tres volumenes separados, comodidad.", UsosComunes = "Ciudad y carretera.", ImagenUrl = "/images/tipos-vehiculos.webp" },
        new() { Categoria = "Diseno y Tamano", TipoVehiculo = "Hatchback", CaracteristicasPrincipales = "Compacto, puerta trasera al maletero.", UsosComunes = "Ciudad.", ImagenUrl = "/images/tipos-vehiculos.webp" },
        new() { Categoria = "Diseno y Tamano", TipoVehiculo = "Coupe", CaracteristicasPrincipales = "Dos puertas, deportivo.", UsosComunes = "Estilo y rendimiento.", ImagenUrl = "/images/tipos-vehiculos.webp" },
        new() { Categoria = "Diseno y Tamano", TipoVehiculo = "SUV", CaracteristicasPrincipales = "Robusto, alto, versatil.", UsosComunes = "Terrenos dificiles.", ImagenUrl = "/images/vehiculo-suv.jpg" },
        new() { Categoria = "Diseno y Tamano", TipoVehiculo = "Crossover", CaracteristicasPrincipales = "Similar a SUV, base de auto compacto.", UsosComunes = "Combinacion de ciudad y todoterreno.", ImagenUrl = "/images/vehiculo-suv.jpg" },
        new() { Categoria = "Diseno y Tamano", TipoVehiculo = "Station Wagon", CaracteristicasPrincipales = "Alargado, espacioso.", UsosComunes = "Carga y confort.", ImagenUrl = "/images/tipos-vehiculos.webp" },
        new() { Categoria = "Diseno y Tamano", TipoVehiculo = "MPV (Monovolumen)", CaracteristicasPrincipales = "Espacioso, versatil.", UsosComunes = "Transporte familiar.", ImagenUrl = "/images/tipos-vehiculos.webp" },
        new() { Categoria = "Diseno y Tamano", TipoVehiculo = "Convertible", CaracteristicasPrincipales = "Techo retractil.", UsosComunes = "Conduccion al aire libre.", ImagenUrl = "/images/tipos-vehiculos.webp" },
        new() { Categoria = "Funcionalidad y Proposito", TipoVehiculo = "Pick-up", CaracteristicasPrincipales = "Zona de carga trasera abierta.", UsosComunes = "Trabajo y aventura.", ImagenUrl = "/images/tipos-vehiculos.webp" },
        new() { Categoria = "Funcionalidad y Proposito", TipoVehiculo = "Vehiculos comerciales", CaracteristicasPrincipales = "Furgonetas y camiones de apoyo.", UsosComunes = "Transporte de mercancias y pasajeros.", ImagenUrl = "/images/tipos-vehiculos.webp" },
        new() { Categoria = "Funcionalidad y Proposito", TipoVehiculo = "Motocicletas y cuatriciclos", CaracteristicasPrincipales = "Agiles y economicos.", UsosComunes = "Movilidad urbana y recreacion.", ImagenUrl = "/images/tipos-vehiculos.webp" },
        new() { Categoria = "Funcionalidad y Proposito", TipoVehiculo = "Vehiculos electricos e hibridos", CaracteristicasPrincipales = "Motorizacion sostenible.", UsosComunes = "Movilidad ecologica.", ImagenUrl = "/images/tipos-vehiculos.webp" }
    };

    public static IReadOnlyList<TipoVehiculoInfo> ObtenerCatalogo()
    {
        return Catalogo;
    }
}
