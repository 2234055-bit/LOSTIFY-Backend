
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

public class Publicacion
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Tipo { get; set; } = "Perdido";

    [Required]
    [MaxLength(100)]
    public string Categoria { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Ubicacion { get; set; } = string.Empty;

    // La fecha se almacena en UTC
    public DateTime FechaSuceso { get; set; }

    public DateTime FechaPublicacion { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string ImagenUrl { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Estado { get; set; } = "Activo";

    [Required]
    public int UsuarioId { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }
}

