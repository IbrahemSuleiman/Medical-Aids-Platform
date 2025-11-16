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
    public class CategoryMedicinesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: CategoryMedicines
        public ActionResult Index()
        {
            return View(db.CategoryMedicines.ToList());
        }

        // GET: CategoryMedicines/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CategoryMedicine categoryMedicine = db.CategoryMedicines.Find(id);
            if (categoryMedicine == null)
            {
                return HttpNotFound();
            }
            return View(categoryMedicine);
        }

        // GET: CategoryMedicines/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategoryMedicines/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,CategoryName,CategoryDescription")] CategoryMedicine categoryMedicine)
        {
            if (ModelState.IsValid)
            {
                db.CategoryMedicines.Add(categoryMedicine);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(categoryMedicine);
        }

        // GET: CategoryMedicines/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CategoryMedicine categoryMedicine = db.CategoryMedicines.Find(id);
            if (categoryMedicine == null)
            {
                return HttpNotFound();
            }
            return View(categoryMedicine);
        }

        // POST: CategoryMedicines/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,CategoryName,CategoryDescription")] CategoryMedicine categoryMedicine)
        {
            if (ModelState.IsValid)
            {
                db.Entry(categoryMedicine).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(categoryMedicine);
        }

        // GET: CategoryMedicines/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CategoryMedicine categoryMedicine = db.CategoryMedicines.Find(id);
            if (categoryMedicine == null)
            {
                return HttpNotFound();
            }
            return View(categoryMedicine);
        }

        // POST: CategoryMedicines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CategoryMedicine categoryMedicine = db.CategoryMedicines.Find(id);
            db.CategoryMedicines.Remove(categoryMedicine);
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
