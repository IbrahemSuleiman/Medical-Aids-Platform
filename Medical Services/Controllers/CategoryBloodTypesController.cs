using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Medical_Services.Models;

namespace Medical_Services.Controllers
{
    public class CategoryBloodTypesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: CategoryBloodTypes
        public ActionResult Index()
        {
            return View(db.CategoryBloodTypes.ToList());
        }

        // GET: CategoryBloodTypes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CategoryBloodType categoryBloodType = db.CategoryBloodTypes.Find(id);
            if (categoryBloodType == null)
            {
                return HttpNotFound();
            }
            return View(categoryBloodType);
        }

        // GET: CategoryBloodTypes/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategoryBloodTypes/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,CategoryName,CategoryDescription")] CategoryBloodType categoryBloodType)
        {
            if (ModelState.IsValid)
            {
                db.CategoryBloodTypes.Add(categoryBloodType);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(categoryBloodType);
        }

        // GET: CategoryBloodTypes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CategoryBloodType categoryBloodType = db.CategoryBloodTypes.Find(id);
            if (categoryBloodType == null)
            {
                return HttpNotFound();
            }
            return View(categoryBloodType);
        }

        // POST: CategoryBloodTypes/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,CategoryName,CategoryDescription")] CategoryBloodType categoryBloodType)
        {
            if (ModelState.IsValid)
            {
                db.Entry(categoryBloodType).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(categoryBloodType);
        }

        // GET: CategoryBloodTypes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CategoryBloodType categoryBloodType = db.CategoryBloodTypes.Find(id);
            if (categoryBloodType == null)
            {
                return HttpNotFound();
            }
            return View(categoryBloodType);
        }

        // POST: CategoryBloodTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CategoryBloodType categoryBloodType = db.CategoryBloodTypes.Find(id);
            db.CategoryBloodTypes.Remove(categoryBloodType);
            db.SaveChanges();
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
