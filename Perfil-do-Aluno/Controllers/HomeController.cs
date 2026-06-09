using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Perfil_do_Aluno.Models;

namespace Perfil_do_Aluno.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Sobre()
 { 
    return View();
  }
}