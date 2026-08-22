using induwbd.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace induwbd.Controllers
{
    public class PedidoController : Controller
    {
        private static List<Pedido> Pedidos = new List<Pedido>();
        private static List<PedidoDetalle> PedidoDetalles = new List<PedidoDetalle>();

        // GET: Pedido
        public ActionResult Index()
        {
            int userId = (int)Session["UserId"];
            var pedidos = Pedidos.Where(p => p.UserId == userId).ToList();
            return View(pedidos);
        }

        // GET: Pedido/Create
        public ActionResult Create()
        {
            var productos = ProductoController.productos;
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
                    PedidoId = Pedidos.Count > 0 ? Pedidos.Max(p => p.PedidoId) + 1 : 1,
                    UserId = (int)Session["UserId"],
                    FechaPedido = DateTime.Now,
                    Estado = "Pending"
                };
                pedidoDetalle.PedidoDetalleId = PedidoDetalles.Count > 0 ? PedidoDetalles.Max(pd => pd.PedidoDetalleId) + 1 : 1;
                pedidoDetalle.PedidoId = pedido.PedidoId;

                Pedidos.Add(pedido);
                PedidoDetalles.Add(pedidoDetalle);

                // Simulate sending an order confirmation email
                // SendOrderConfirmationEmail(pedido.UserId);

                return RedirectToAction("Index");
            }

            var productos = ProductoController.productos;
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
            Pedido pedido = Pedidos.FirstOrDefault(p => p.PedidoId == id);
            if (pedido == null)
            {
                return HttpNotFound();
            }
            var detalles = PedidoDetalles.Where(pd => pd.PedidoId == id).ToList();
            ViewBag.Detalles = detalles;
            return View(pedido);
        }
    }
}

