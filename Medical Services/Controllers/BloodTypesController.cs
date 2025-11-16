using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Medical_Services.Models;
using Microsoft.AspNet.Identity;

namespace Medical_Services.Controllers
{
    public class BloodTypesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: BloodTypes
        public ActionResult Index()
        {
            var bloodTypes = db.BloodTypes.Include(b => b.bloodtypecategory).Include(b => b.user);
            return View(bloodTypes.ToList());
        }

        // GET: BloodTypes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BloodType bloodType = db.BloodTypes.Find(id);
            if (bloodType == null)
            {
                return HttpNotFound();
            }
            return View(bloodType);
        }

        // GET: BloodTypes/Create
        public ActionResult Create()
        {
            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName");
            return View();
        }

        // POST: BloodTypes/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,BloodGroup,Rhesus,Haemoglobin,HealhState,ContagiousDisease,BloodTypeCategoryId,UserId")] BloodType bloodType)
        {
            if (ModelState.IsValid)
            {
                bloodType.UserId= User.Identity.GetUserId();
                bloodType.BloodGroup = db.CategoryBloodTypes.Find(bloodType.BloodTypeCategoryId).CategoryName;
                db.BloodTypes.Add(bloodType);
                db.SaveChanges();
                return RedirectToAction("Index","Home");
            }

            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName", bloodType.BloodTypeCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "Email", bloodType.UserId);
            return View(bloodType);
        }

        // GET: BloodTypes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BloodType bloodType = db.BloodTypes.Find(id);
            if (bloodType == null)
            {
                return HttpNotFound();
            }
            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName", bloodType.BloodTypeCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "Email", bloodType.UserId);
            return View(bloodType);
        }

        // POST: BloodTypes/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,BloodGroup,Rhesus,Haemoglobin,HealhState,ContagiousDisease,BloodTypeCategoryId,UserId")] BloodType bloodType)
        {
            if (ModelState.IsValid)
            {
                bloodType.UserId = User.Identity.GetUserId();
                bloodType.BloodGroup = db.CategoryBloodTypes.Find(bloodType.BloodTypeCategoryId).CategoryName;

                db.Entry(bloodType).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName", bloodType.BloodTypeCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "Email", bloodType.UserId);
            return View(bloodType);
        }

        // GET: BloodTypes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BloodType bloodType = db.BloodTypes.Find(id);
            if (bloodType == null)
            {
                return HttpNotFound();
            }
            return View(bloodType);
        }

        // POST: BloodTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            BloodType bloodType = db.BloodTypes.Find(id);
            db.BloodTypes.Remove(bloodType);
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
