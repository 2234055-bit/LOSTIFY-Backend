using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PublicacionesController : ControllerBase
{
    private readonly LostifyDbContext _context;

    public PublicacionesController(LostifyDbContext context)
    {
        _context = context;
    }

    public class CrearPublicacionRequest
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Ubicacion { get; set; } = string.Empty;
        public DateTimeOffset FechaSuceso { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;

        [JsonIgnore]
        public int? UsuarioId { get; set; }
    }

    // Consultar todas las publicaciones
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ObtenerTodas()
    {
        var publicaciones = await _context.Publicaciones
            .AsNoTracking()
            .OrderByDescending(p => p.FechaPublicacion)
            .Select(p => new
            {
                p.Id,
                p.Titulo,
                p.Descripcion,
                p.Tipo,
                p.Categoria,
                p.Ubicacion,
                p.FechaSuceso,
                p.FechaPublicacion,
                p.ImagenUrl,
                p.Estado,
                p.UsuarioId
            })
            .ToListAsync();

        return Ok(publicaciones);
    }

    // Consultar una publicación por ID
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var publicacion = await _context.Publicaciones
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                p.Titulo,
                p.Descripcion,
                p.Tipo,
                p.Categoria,
                p.Ubicacion,
                p.FechaSuceso,
                p.FechaPublicacion,
                p.ImagenUrl,
                p.Estado,
                p.UsuarioId
            })
            .FirstOrDefaultAsync();

        if (publicacion == null)
        {
            return NotFound(new
            {
                mensaje = "Publicación no encontrada."
            });
        }

        return Ok(publicacion);
    }

    // Crear una publicación
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Crear(CrearPublicacionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Titulo) ||
            string.IsNullOrWhiteSpace(request.Descripcion) ||
            string.IsNullOrWhiteSpace(request.Tipo) ||
            string.IsNullOrWhiteSpace(request.Categoria))
        {
            return BadRequest(new
            {
                mensaje = "Título, descripción, tipo y categoría son obligatorios."
            });
        }

        string tipo = request.Tipo.Trim();

        if (tipo != "Perdido" && tipo != "Encontrado")
        {
            return BadRequest(new
            {
                mensaje = "El tipo debe ser Perdido o Encontrado."
            });
        }

        var idUsuario = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst(
            System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;

        if (!int.TryParse(idUsuario, out int usuarioId))
        {
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar al usuario."
            });
        }

        bool usuarioExiste = await _context.Usuarios
            .AnyAsync(u => u.Id == usuarioId && u.Activo);

        if (!usuarioExiste)
        {
            return Unauthorized(new
            {
                mensaje = "El usuario no existe o está inactivo."
            });
        }

        var publicacion = new Publicacion
        {
            Titulo = request.Titulo.Trim(),
            Descripcion = request.Descripcion.Trim(),
            Tipo = tipo,
            Categoria = request.Categoria.Trim(),
            Ubicacion = request.Ubicacion.Trim(),

            // Asegurar que la fecha tenga formato UTC
            FechaSuceso = DateTime.SpecifyKind(
                request.FechaSuceso.UtcDateTime,
                DateTimeKind.Utc
            ),

            ImagenUrl = request.ImagenUrl.Trim(),
            Estado = "Activo",
            FechaPublicacion = DateTime.UtcNow,
            UsuarioId = usuarioId
        };

        _context.Publicaciones.Add(publicacion);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = publicacion.Id },
            new
            {
                mensaje = "Publicación creada correctamente.",
                publicacion.Id,
                publicacion.Titulo,
                publicacion.Tipo,
                publicacion.UsuarioId
            }
        );
    }
}

