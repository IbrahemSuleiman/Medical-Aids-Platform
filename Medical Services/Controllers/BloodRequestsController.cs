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
    public class BloodRequestsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: BloodRequests
        public ActionResult Index()
        {
            var UserId = User.Identity.GetUserId();
            var bloodRequests = db.BloodRequests.Where(b => b.UserId == UserId).ToList();
            return View(bloodRequests.ToList());
        }

        // GET: BloodRequests/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BloodRequest bloodRequest = db.BloodRequests.Find(id);
            if (bloodRequest == null)
            {
                return HttpNotFound();
            }
            return View(bloodRequest);
        }

        // GET: BloodRequests/Create
        public ActionResult Create()
        {
            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName");
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType");
            return View();
        }

        // POST: BloodRequests/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,UserId,BloodTypeCategoryId,BloodGroup,Rhesus,Amount,Note,RequestDate")] BloodRequest bloodRequest)
        {
            if (ModelState.IsValid)
            {
                db.BloodRequests.Add(bloodRequest);
                var CategoryBlood = db.CategoryBloodTypes.Where(c => c.Id == bloodRequest.BloodTypeCategoryId).SingleOrDefault();
                bloodRequest.BloodGroup = CategoryBlood.CategoryName;
                db.SaveChanges();

                var bloodrequestnew = db.BloodRequests.Where(c => c.RequestDate == bloodRequest.RequestDate).SingleOrDefault();

                AllADDs add = new AllADDs();
                add.BloodRequestAddid = bloodrequestnew.Id;
                add.BloodRequestAdd_bloodtype = bloodRequest.BloodGroup;
                add.Add_Type = "إعلان احتياج زمرة دم ";
                db.AllADDs.Add(add);

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName", bloodRequest.BloodTypeCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType", bloodRequest.UserId);
            return View(bloodRequest);
        }

        // GET: BloodRequests/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BloodRequest bloodRequest = db.BloodRequests.Find(id);
            if (bloodRequest == null)
            {
                return HttpNotFound();
            }
            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName", bloodRequest.BloodTypeCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType", bloodRequest.UserId);
            return View(bloodRequest);
        }

        // POST: BloodRequests/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,UserId,BloodTypeCategoryId,BloodGroup,Rhesus,Amount,Note,RequestDate")] BloodRequest bloodRequest)
        {
            if (ModelState.IsValid)
            {
                db.Entry(bloodRequest).State = EntityState.Modified;
                var CategoryBlood = db.CategoryBloodTypes.Where(c => c.Id == bloodRequest.BloodTypeCategoryId).SingleOrDefault();
                bloodRequest.BloodGroup = CategoryBlood.CategoryName;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.BloodTypeCategoryId = new SelectList(db.CategoryBloodTypes, "Id", "CategoryName", bloodRequest.BloodTypeCategoryId);
            ViewBag.UserId = new SelectList(db.ApplicationUsers, "Id", "UserType", bloodRequest.UserId);
            return View(bloodRequest);
        }

        // GET: BloodRequests/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BloodRequest bloodRequest = db.BloodRequests.Find(id);
            if (bloodRequest == null)
            {
                return HttpNotFound();
            }
            return View(bloodRequest);
        }

        // POST: BloodRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            db = new ApplicationDbContext();

            BloodRequest bloodRequest = db.BloodRequests.Find(id);

            var AllADDs = db.AllADDs.Where(b => b.BloodRequestAddid == id).SingleOrDefault();
            db.AllADDs.Remove(AllADDs);

            db.BloodRequests.Remove(bloodRequest);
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
