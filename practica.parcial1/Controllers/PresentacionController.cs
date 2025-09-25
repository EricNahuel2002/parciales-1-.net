using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using practica.parcial1.Models;

namespace practica.parcial1.Controllers
{
    public class PresentacionController : Controller
    {

        public PresentacionController()
        {
        }

        public IActionResult Bienvenido()
        {
            return View();
        }

    }
}
