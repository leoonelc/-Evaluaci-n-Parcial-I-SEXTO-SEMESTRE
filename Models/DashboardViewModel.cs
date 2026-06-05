namespace SistemaAlquilerVehiculos.Models;

public class DashboardViewModel
{
    public int TotalVehiculos { get; set; }
    public int VehiculosDisponibles { get; set; }
    public int TotalClientes { get; set; }
    public int AlquileresActivos { get; set; }
    public IReadOnlyList<TipoVehiculoInfo> CatalogoTipos { get; set; } = [];
}
