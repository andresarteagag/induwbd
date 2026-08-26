using induwbd.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace induwbd.Controllers
{
    public class HomeController : Controller
    {
        private readonly IndukitchenContext db = new IndukitchenContext();

        public ActionResult Index()
        {
            ViewBag.Title = "INDUWBD — Equipos de cocina industrial";
            var destacados = db.Productos.OrderByDescending(p => p.ProductoId).Take(4).ToList();
            return View(destacados);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
