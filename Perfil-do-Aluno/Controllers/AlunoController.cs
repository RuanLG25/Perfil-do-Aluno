using Microsoft.AspNetCore.Mvc;

namespace Perfil_do_Aluno.Controllers
{
    public class AlunoController : Controller
    {
        
        public IActionResult Index()
        {
            ViewBag.Nome = "Ruan";
            ViewBag.Curso = "Análise e Desenvolvimento de Sistemas";
            ViewBag.Semestre = "3º Semestre";

            return View();
        }

      
        public IActionResult Detalhes(int id)
        {
            ViewBag.IdAluno = id;
            return View();
        }
    }
}