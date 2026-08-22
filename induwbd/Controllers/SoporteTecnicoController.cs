using induwbd.Models;
using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace induwbd.Controllers
{
    public class SoporteTecnicoController : Controller
    {
        private readonly IndukitchenContext db = new IndukitchenContext();

        // GET: SoporteTecnico
        public ActionResult Index()
        {
            int userId = (int)Session["UserId"];
            var tickets = db.SoporteTecnicos.Where(t => t.UserId == userId).ToList();
            return View(tickets);
        }

        // GET: SoporteTecnico/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SoporteTecnico/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IssueDescription")] SoporteTecnico ticket)
        {
            if (ModelState.IsValid)
            {
                ticket.UserId = (int)Session["UserId"];
                ticket.Status = "Open";
                ticket.CreatedAt = DateTime.Now;
                db.SoporteTecnicos.Add(ticket);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(ticket);
        }

        // GET: SoporteTecnico/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var ticket = db.SoporteTecnicos.Find(id);
            if (ticket == null)
            {
                return HttpNotFound();
            }
            return View(ticket);
        }

        // POST: SoporteTecnico/Close/5
        [HttpPost, ActionName("Close")]
        [ValidateAntiForgeryToken]
        public ActionResult CloseConfirmed(int id)
        {
            var ticket = db.SoporteTecnicos.Find(id);
            if (ticket != null)
            {
                ticket.Status = "Closed";
                ticket.ResolvedAt = DateTime.Now;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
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
