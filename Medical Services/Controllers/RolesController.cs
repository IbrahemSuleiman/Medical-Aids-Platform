using Medical_Services.Models;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Medical_Services.Controllers
{
    public class RolesController : Controller
    {
        ApplicationDbContext DB = new ApplicationDbContext();
        // GET: Roles
        public ActionResult Index()
        {
            return View(DB.Roles.ToList());
        }

        // GET: Roles/Details/5
        public ActionResult Details(string id)
        {
            var role = DB.Roles.Find(id);
            if (role == null)
            {
                return HttpNotFound();
            }
            return View(role);
        }

        // GET: Roles/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Roles/Create
        [HttpPost]
        public ActionResult Create(IdentityRole role)
        {
            // TODO: Add insert logic here
            if (ModelState.IsValid)
            {
                DB.Roles.Add(role);
                DB.SaveChanges();
                return RedirectToAction("Index");
            }
            else return View(role);
         }

        // GET: Roles/Edit/5
        public ActionResult Edit(string id)
        {
            var role = DB.Roles.Find(id);
            if (role == null)
            {
                return HttpNotFound();
            }
            return View();
        }

        // POST: Roles/Edit/5
        [HttpPost]
        public ActionResult Edit([Bind(Include = "Id,Name")]IdentityRole role)
        {
            if (ModelState.IsValid)
            {
                DB.Entry(role).State = System.Data.Entity.EntityState.Modified;
                DB.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(role);
        }

        // GET: Roles/Delete/5
        public ActionResult Delete(string id)
        {
            var role = DB.Roles.Find(id);
            if (role == null)
            {
                return HttpNotFound();
            }
            return View();
        }

        // POST: Roles/Delete/5
        [HttpPost]
        public ActionResult Delete(IdentityRole role)
        {
            var Myrole = DB.Roles.Find(role.Id);

            DB.Roles.Remove(Myrole);
            DB.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
