using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Prueba01.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Tu descripción de la aplicación de la página.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Tu página de contacto.";

            return View();
        }

        public ActionResult Prueba()
        {
            ViewBag.Message = "Mensaje de Prueba";
            return View();
        }

        public ActionResult Lista()
        {
            ViewBag.Alumno = alumno;  // Correcto: asigna a Alumno
            return View();
        }

        public ActionResult InicioSesion()
        {
            ViewBag.Message = "InicioSesion";
            return View();
        }

        [HttpPost]
        public ActionResult Agregar(string matricula, string nombre, string paterno, string materno, string carrera)
        {
             alumno.Add(new string[] { matricula, nombre, paterno, materno, carrera });
            return RedirectToAction("Lista");
        }

        public ActionResult Dinamica()
        {
            List<string> alumnos = new List<string>()
            {
            "Ornelas Valdez",
            "Payan Leyva",
            "Ramirez Felix",
            "Francisco Almader",
            "Neftali Melendrez"
            };

            return View(alumnos);
        }

        public ActionResult Bienvenida(string nombre)
        {   
            ViewBag.Nombre = nombre;
            return View();
        }

        public ActionResult Tabla()
        {
            ViewBag.Message = "Tabla de Alumnos.";

            return View();
        }

        public static List<string[]> alumno = new List<string[]>
        {
            new string [] {"23030689", "Celia Guadalipe", "Payan", "Leyva", "LSC"},
            new string [] {"23030006", "Eleazar", "Ornelas", "Valdez", "LSC"},
        };
    }
}