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
    [Authorize]
    public class MedicineRequestsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: MedicineRequests
        public ActionResult Index()
        {
            var UserId = User.Identity.GetUserId();
            var medicineRequests = db.MedicineRequests.Where(b => b.UserId == UserId).ToList();
            if (medicineRequests != null)
            {               
                return View(medicineRequests);
            }
            else
            {
                return View();
            }
            
        }

        // GET: MedicineRequests/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MedicineRequest medicineRequest = db.MedicineRequests.Find(id);
            if (medicineRequest == null)
            {
                return HttpNotFound();
            }
            return View(medicineRequest);
        }

        // GET: MedicineRequests/Create
        public ActionResult Create()
        {
            ViewBag.MedicineCategoryId = new SelectList(db.CategoryMedicines, "Id", "CategoryName");
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType");
            return View();
        }

        // POST: MedicineRequests/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,UserId,MedicineName,Quantity,Note,RequestDate,MedicineCategoryId")] MedicineRequest medicineRequest)
        {
            if (ModelState.IsValid)
            {
                medicineRequest.Id = db.MedicineRequests.Count() + 1;
                db.MedicineRequests.Add(medicineRequest);
                db.SaveChanges();

                var MedicineRequestnew = db.MedicineRequests.Where(c => c.RequestDate == medicineRequest.RequestDate).SingleOrDefault();

                AllADDs add = new AllADDs();
                add.MedicineRequestAddid = MedicineRequestnew.Id;
                add.MedicineRequestAdd_name = medicineRequest.MedicineName;
                add.Add_Type = "إعلان احتياج دواء";
                db.AllADDs.Add(add);

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MedicineCategoryId = new SelectList(db.Medicines, "Id", "Name", medicineRequest.MedicineCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType", medicineRequest.UserId);
            return View(medicineRequest);
        }

        // GET: MedicineRequests/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MedicineRequest medicineRequest = db.MedicineRequests.Find(id);
            if (medicineRequest == null)
            {
                return HttpNotFound();
            }
            ViewBag.MedicineCategoryId = new SelectList(db.CategoryMedicines, "Id", "CategoryName", medicineRequest.MedicineCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType", medicineRequest.UserId);
            return View(medicineRequest);
        }

        // POST: MedicineRequests/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,UserId,MedicineName,Quantity,Note,RequestDate,MedicineCategoryId")] MedicineRequest medicineRequest)
        {
            if (ModelState.IsValid)
            {
                db.Entry(medicineRequest).State = EntityState.Modified;
                db.SaveChanges();

                AllADDs add = db.AllADDs.Where(b => b.MedicineRequestAddid == medicineRequest.Id).SingleOrDefault();
                add.MedicineRequestAdd_name = medicineRequest.MedicineName;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MedicineId = new SelectList(db.Medicines, "Id", "Name", medicineRequest.MedicineCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType", medicineRequest.UserId);
            return View(medicineRequest);
        }

        // GET: MedicineRequests/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MedicineRequest medicineRequest = db.MedicineRequests.Find(id);
            if (medicineRequest == null)
            {
                return HttpNotFound();
            }
            ViewBag.MedicineCategoryId = medicineRequest.MedicineCategoryId;
            return View(medicineRequest);
        }

        // POST: MedicineRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            MedicineRequest medicineRequest = db.MedicineRequests.Find(id);
            db.MedicineRequests.Remove(medicineRequest);
            AllADDs AllADDs = db.AllADDs.Where(b => b.MedicineRequestAddid == id).SingleOrDefault();
            db.AllADDs.Remove(AllADDs);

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
