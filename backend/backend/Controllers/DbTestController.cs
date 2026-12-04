using backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("[controller]")]
[Route("db-test")]
public class DbTestController : ControllerBase
{
    private readonly AppDbContext _db;

    public DbTestController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> TestConnection()
    {
        try
        {
            var canConnect = await _db.Database.CanConnectAsync();
            return canConnect
                ? Ok("Connected to SQL Server!")
                : Problem("Failed to connect.");
        }
        catch (Exception ex)
        {
            return Problem($"Database connection error: {ex.Message}");
        }
    }
}
