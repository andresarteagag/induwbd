using induwbd.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace induwbd.Controllers
{
    public class ProductoController : Controller
    {
        public static List<Producto> productos = new List<Producto>
        {
            new Producto { ProductoId = 1, Nombre = "Horno Industrial", Descripcion = "Horno de alta capacidad", Precio = 1200.00m, Stock = 10 },
            new Producto { ProductoId = 2, Nombre = "Licuadora Profesional", Descripcion = "Licuadora de alta potencia", Precio = 300.00m, Stock = 15 },
            new Producto { ProductoId = 3, Nombre = "Cuchillo Chef", Descripcion = "Cuchillo de acero inoxidable", Precio = 50.00m, Stock = 50 },
            new Producto { ProductoId = 4, Nombre = "Batidora", Descripcion = "Batidora de alta velocidad", Precio = 200.00m, Stock = 20 },
            new Producto { ProductoId = 5, Nombre = "Sartén Anti-adherente", Descripcion = "Sartén de 30cm", Precio = 80.00m, Stock = 30 },
            new Producto { ProductoId = 6, Nombre = "Freidora", Descripcion = "Freidora doble capacidad", Precio = 500.00m, Stock = 8 },
            new Producto { ProductoId = 7, Nombre = "Refrigerador Industrial", Descripcion = "Refrigerador de gran capacidad", Precio = 1500.00m, Stock = 5 },
            new Producto { ProductoId = 8, Nombre = "Lavavajillas", Descripcion = "Lavavajillas de alta eficiencia", Precio = 700.00m, Stock = 12 },
            new Producto { ProductoId = 9, Nombre = "Procesador de Alimentos", Descripcion = "Procesador multifuncional", Precio = 250.00m, Stock = 25 },
            new Producto { ProductoId = 10, Nombre = "Microondas Industrial", Descripcion = "Microondas de alta potencia", Precio = 400.00m, Stock = 10 }
        };

        // GET: Producto
        public ActionResult Index()
        {
            return View(productos);
        }

        // GET: Producto/Details/5
        public ActionResult Details(int id)
        {
            var producto = productos.FirstOrDefault(p => p.ProductoId == id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // GET: Producto/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Producto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                producto.ProductoId = productos.Any() ? productos.Max(p => p.ProductoId) + 1 : 1;
                productos.Add(producto);
                return RedirectToAction("Index");
            }

            return View(producto);
        }

        // GET: Producto/Edit/5
        public ActionResult Edit(int id)
        {
            var producto = productos.FirstOrDefault(p => p.ProductoId == id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // POST: Producto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Producto producto)
        {
            if (ModelState.IsValid)
            {
                var existingProducto = productos.FirstOrDefault(p => p.ProductoId == producto.ProductoId);
                if (existingProducto != null)
                {
                    existingProducto.Nombre = producto.Nombre;
                    existingProducto.Descripcion = producto.Descripcion;
                    existingProducto.Precio = producto.Precio;
                    existingProducto.Stock = producto.Stock;
                }
                return RedirectToAction("Index");
            }
            return View(producto);
        }

        // GET: Producto/Delete/5
        public ActionResult Delete(int id)
        {
            var producto = productos.FirstOrDefault(p => p.ProductoId == id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // POST: Producto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var producto = productos.FirstOrDefault(p => p.ProductoId == id);
            if (producto != null)
            {
                productos.Remove(producto);
            }
            return RedirectToAction("Index");
        }
    }
}

