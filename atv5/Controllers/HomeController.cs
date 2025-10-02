using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using atv5.Models;

namespace atv5.Controllers;

public class HomeController : Controller
{
    // armazenado somente em memória do processo
    private static int _contadorDeCliques = 0;

    [HttpGet]
    public IActionResult Index()
    {
        var model = new ContadorModel { Cliques = _contadorDeCliques };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contar()
    {
        // thread-safe
        Interlocked.Increment(ref _contadorDeCliques);
        return RedirectToAction(nameof(Index));
    }

}