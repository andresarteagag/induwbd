using induwbd.Models;
using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace induwbd.Controllers
{
    public class PedidoController : Controller
    {
        private readonly IndukitchenContext db = new IndukitchenContext();

        // GET: Pedido
        public ActionResult Index()
        {
            int userId = (int)Session["UserId"];
            var pedidos = db.Pedidos.Where(p => p.UserId == userId).ToList();
            return View(pedidos);
        }

        // GET: Pedido/Create
        public ActionResult Create()
        {
            var productos = db.Productos.ToList();
            var items = productos.Select(p => new SelectListItem { Value = p.ProductoId.ToString(), Text = p.Nombre }).ToList();

            // Insertar un elemento por defecto al inicio de la lista
            items.Insert(0, new SelectListItem { Value = "", Text = "Seleccione un producto" });

            // Pasar la lista de elementos SelectListItem a la vista utilizando ViewBag
            ViewBag.ProductoId = items;

            return View();
        }

        // POST: Pedido/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProductoId,Cantidad")] PedidoDetalle pedidoDetalle)
        {
            if (ModelState.IsValid)
            {
                var pedido = new Pedido
                {
                    UserId = (int)Session["UserId"],
                    FechaPedido = DateTime.Now,
                    Estado = "Pending"
                };
                pedido.PedidoDetalles.Add(pedidoDetalle);

                db.Pedidos.Add(pedido);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            var productos = db.Productos.ToList();
            ViewBag.Productos = new SelectList(productos, "ProductoId", "Nombre", pedidoDetalle.ProductoId);
            return View(pedidoDetalle);
        }

        // GET: Pedido/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var pedido = db.Pedidos.Find(id);
            if (pedido == null)
            {
                return HttpNotFound();
            }
            var detalles = db.PedidoDetalles.Where(pd => pd.PedidoId == id).ToList();
            ViewBag.Detalles = detalles;
            return View(pedido);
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
