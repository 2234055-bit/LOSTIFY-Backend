using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly LostifyDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<Usuario> _hasher = new();

    public UsuariosController(
        LostifyDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public class RegistroRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class ActualizarPerfilRequest
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Telefono { get; set; } = string.Empty;
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Registrar(RegistroRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre) ||
            string.IsNullOrWhiteSpace(request.Correo) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new
            {
                mensaje = "Nombre, correo y contraseña son obligatorios."
            });
        }

        string correo = request.Correo.Trim().ToLowerInvariant();

        bool existe = await _context.Usuarios
            .AnyAsync(u => u.Correo.ToLower() == correo);

        if (existe)
        {
            return Conflict(new
            {
                mensaje = "Este correo ya está registrado."
            });
        }

        var usuario = new Usuario
        {
            Nombre = request.Nombre.Trim(),
            Correo = correo,
            Telefono = request.Telefono.Trim()
        };

        usuario.PasswordHash = _hasher.HashPassword(
            usuario, request.Password);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Usuario registrado correctamente.",
            usuario = new
            {
                usuario.Id,
                usuario.Nombre,
                usuario.Correo,
                usuario.Telefono
            }
        });
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarPerfil(
        int id,
        ActualizarPerfilRequest request)
    {
        string? idUsuario = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (!int.TryParse(idUsuario, out int usuarioAutenticadoId))
        {
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar al usuario autenticado."
            });
        }

        if (id != usuarioAutenticadoId)
        {
            return Forbid();
        }

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == id && u.Activo);

        if (usuario == null)
        {
            return NotFound(new
            {
                mensaje = "El usuario no existe o está inactivo."
            });
        }

        string correo = request.Correo.Trim().ToLowerInvariant();
        bool correoEnUso = await _context.Usuarios
            .AnyAsync(u => u.Id != id && u.Correo.ToLower() == correo);

        if (correoEnUso)
        {
            return Conflict(new
            {
                mensaje = "Este correo ya está registrado por otro usuario."
            });
        }

        usuario.Nombre = request.Nombre.Trim();
        usuario.Correo = correo;
        usuario.Telefono = request.Telefono?.Trim() ?? string.Empty;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Perfil actualizado correctamente.",
            usuario = new
            {
                usuario.Id,
                usuario.Nombre,
                usuario.Correo,
                usuario.Telefono
            }
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Correo) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new
            {
                mensaje = "Correo y contraseña son obligatorios."
            });
        }

        string correo = request.Correo.Trim().ToLowerInvariant();

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Correo.ToLower() == correo);

        if (usuario == null || !usuario.Activo)
        {
            return Unauthorized(new
            {
                mensaje = "Credenciales incorrectas."
            });
        }

        var resultado = _hasher.VerifyHashedPassword(
            usuario,
            usuario.PasswordHash,
            request.Password
        );

        if (resultado == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                mensaje = "Credenciales incorrectas."
            });
        }

        string jwtKey = _configuration["Jwt:Key"]!;
        string jwtIssuer = _configuration["Jwt:Issuer"]!;
        string jwtAudience = _configuration["Jwt:Audience"]!;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Correo),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Role, usuario.Rol)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey));

        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials
        );

        string tokenGenerado = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return Ok(new
        {
            mensaje = "Inicio de sesión correcto.",
            token = tokenGenerado,
            expiracion = token.ValidTo,
            usuario = new
            {
                usuario.Id,
                usuario.Nombre,
                usuario.Correo,
                usuario.Rol
            }
        });
    }
}

