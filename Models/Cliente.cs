using System.ComponentModel.DataAnnotations;

namespace SistemaAlquilerVehiculos.Models;

public class Cliente
{
    [Display(Name = "Cliente Id")]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(80)]
    public string Apellido { get; set; } = string.Empty;

    [Required(ErrorMessage = "La licencia es obligatoria.")]
    [StringLength(30)]
    [Display(Name = "Licencia")]
    public string Licencia { get; set; } = string.Empty;

    [Required(ErrorMessage = "El telefono es obligatorio.")]
    [Phone(ErrorMessage = "Ingrese un telefono valido.")]
    [StringLength(20)]
    [Display(Name = "Telefono")]
    public string Telefono { get; set; } = string.Empty;

    public string NombreCompleto => $"{Nombre} {Apellido}";

    public ICollection<Alquiler> Alquileres { get; set; } = new List<Alquiler>();
}
