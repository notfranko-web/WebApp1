
using System.Linq;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext db;

        public ProductsController(ApplicationDbContext context)
        {
            db = context;
        }
        public ActionResult Index()
        {
            var products = db.Products.ToList();
            return View(products);
        }
        
        public ActionResult Create()
        {
            ViewBag.Types = new SelectList(new[] { "Food", "Clothes", "Cosmetics" });
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Types = new SelectList(new[] { "Food", "Clothes", "Cosmetics" });
            return View(product);
        }
        
        public ActionResult EditPrice(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            var product = db.Products.Find(id);

            if (product == null)
                return RedirectToAction("Index");

            return View(product);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPrice(int id, decimal price)
        {
            var product = db.Products.Find(id);

            if (product == null)
                return RedirectToAction("Index");

            product.Price = price;
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            var product = db.Products.Find(id);

            if (product == null)
                return RedirectToAction("Index");

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = db.Products.Find(id);
            db.Products.Remove(product);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
