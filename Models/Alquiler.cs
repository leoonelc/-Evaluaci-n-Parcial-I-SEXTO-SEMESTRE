using System.ComponentModel.DataAnnotations;

namespace SistemaAlquilerVehiculos.Models;

public class Alquiler
{
    [Display(Name = "Alquiler Id")]
    public int AlquilerId { get; set; }

    [Required(ErrorMessage = "Seleccione un vehiculo.")]
    [Display(Name = "Vehiculo")]
    public int VehiculoId { get; set; }

    [Required(ErrorMessage = "Seleccione un cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha Inicio")]
    public DateTime FechaInicio { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha Fin")]
    public DateTime FechaFin { get; set; } = DateTime.Today.AddDays(2);

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [StringLength(20)]
    public string Estado { get; set; } = "Activo";

    [Range(0, 100000, ErrorMessage = "Ingrese un total valido.")]
    public decimal Total { get; set; }

    public Vehiculo? Vehiculo { get; set; }
    public Cliente? Cliente { get; set; }
}
