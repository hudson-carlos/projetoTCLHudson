using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoTCL.Data;
using ProjetoTCL.Models;

namespace ProjetoTCL.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContextModel _context;

    public HomeController(AppDbContextModel context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var tarefas = await _context.Tarefas.ToListAsync();
        return View(tarefas);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}