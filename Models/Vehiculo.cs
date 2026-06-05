using System.ComponentModel.DataAnnotations;

namespace SistemaAlquilerVehiculos.Models;

public class Vehiculo
{
    [Display(Name = "Vehiculo Id")]
    public int VehiculoId { get; set; }

    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(60)]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(60)]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El ano es obligatorio.")]
    [Range(2000, 2100, ErrorMessage = "Ingrese un ano valido.")]
    [Display(Name = "Ano")]
    public int Anio { get; set; }

    [Required(ErrorMessage = "La categoria es obligatoria.")]
    [StringLength(80)]
    public string Categoria { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo de vehiculo es obligatorio.")]
    [StringLength(80)]
    [Display(Name = "Tipo de Vehiculo")]
    public string TipoVehiculo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Las caracteristicas principales son obligatorias.")]
    [StringLength(220)]
    [Display(Name = "Caracteristicas Principales")]
    public string CaracteristicasPrincipales { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los usos comunes son obligatorios.")]
    [StringLength(160)]
    [Display(Name = "Usos Comunes")]
    public string UsosComunes { get; set; } = string.Empty;

    [Required(ErrorMessage = "La imagen es obligatoria.")]
    [StringLength(180)]
    [Display(Name = "Imagen")]
    public string ImagenUrl { get; set; } = string.Empty;

    [Display(Name = "Disponible")]
    public bool Disponible { get; set; } = true;

    public string Descripcion => $"{Marca} {Modelo} ({Anio})";

    public ICollection<Alquiler> Alquileres { get; set; } = new List<Alquiler>();
}
