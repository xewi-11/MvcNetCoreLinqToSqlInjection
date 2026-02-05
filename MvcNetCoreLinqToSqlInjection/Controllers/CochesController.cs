using Microsoft.AspNetCore.Mvc;
using MvcNetCoreLinqToSqlInjection.Models;

namespace MvcNetCoreLinqToSqlInjection.Controllers
{
    public class CochesController : Controller
    {
        private ICoche Car;
        public CochesController(ICoche car)
        {
            this.Car = car;
        }
        public IActionResult Index()
        {
            return View(this.Car);
        }

        [HttpPost]

        public IActionResult Index(string accion)
        {
            if (accion.ToLower() == "acelerar")
            {
                this.Car.Acelerar();
            }
            else
            {
                this.Car.Frenar();
            }
            return View(this.Car);
        }
    }
}
