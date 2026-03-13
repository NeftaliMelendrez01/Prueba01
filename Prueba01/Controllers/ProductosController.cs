using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Prueba01.Controllers
{
    public class ProductosController : Controller
    {
        private static List<string[]> productos = new List<string[]>
        {
            new string[] { "001", "Laptop", "Electronica", "16 GB RAM, Ryzen 7, 512 GB SSD", "10,000.00" },
            new string[] { "002", "Mouse", "Electronica", "Inalambrico", "500.00" },
            new string[] { "003", "Teclado", "Electronica", "Mecanico Gris", "1,000.00" },
            new string[] { "004", "USB", "Electronica", "512 GB 3.0", "450.00" },
            new string[] { "005", "Desktop", "Electronica", "32 GB RAM, Ryzen 7, 1TB SSD", "15,000.00" },
        };

        public ActionResult ListaP()
        {
            ViewBag.Productos = productos;
            return View();
        }

        [HttpPost]
        public ActionResult AgregarProducto(string id, string producto, string categoria, string descripcion, string precio)
        {
            productos.Add(new string[] { id, producto, categoria, descripcion, precio });
            return RedirectToAction("ListaP");
        }

        [HttpPost]
        public ActionResult EliminarProducto(int indice)
        {
            if (indice >= 0 && indice < productos.Count)
            {
                productos.RemoveAt(indice);
            }

            return RedirectToAction("ListaP");
        }
    }
}