using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;
namespace EmployeesManagement.Controllers
{
public class ServicesController : Controller
{
private readonly ApplicationDbContext _context;
public ServicesController(ApplicationDbContext context)
{
_context = context;
}
public async Task<IActionResult> Index()
{
var listaServicos = await _context.Services.ToListAsync();
return View(listaServicos);
}
}
}