
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DatabaseController : ControllerBase
{
    private readonly LostifyDbContext _context;

    public DatabaseController(LostifyDbContext context)
    {
        _context = context;
    }

    [HttpGet("test")]
    public async Task<IActionResult> TestConnection()
    {
        try
        {
            bool connected = await _context.Database.CanConnectAsync();

            if (connected)
            {
                return Ok(new
                {
                    success = true,
                    message = "LOSTIFY se conectó correctamente a PostgreSQL en Neon."
                });
            }

            return StatusCode(503, new
            {
                success = false,
                message = "No fue posible conectar con PostgreSQL."
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Error al intentar conectar con la base de datos."
            });
        }
    }
}

