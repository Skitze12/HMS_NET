using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using RoomReady.Models;

namespace RoomReady.Controllers
{
    public class ServiceOrdersController : Controller
    {
        private RoomReadyEntities db = new RoomReadyEntities();

        // GET: ServiceOrders
        public ActionResult Index()
        {
            var serviceOrders = db.ServiceOrders.Include(s => s.Booking).Include(s => s.Service);
            return View(serviceOrders.ToList());
        }

        // GET: ServiceOrders/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ServiceOrder serviceOrder = db.ServiceOrders.Find(id);
            if (serviceOrder == null)
            {
                return HttpNotFound();
            }
            return View(serviceOrder);
        }

        public ActionResult Create(int? bookingId)
        {
            // Auto-select the booking if it was passed in the URL
            ViewBag.BookingId = new SelectList(db.Bookings, "Id", "Id", bookingId);
            ViewBag.ServiceId = new SelectList(db.Services, "Id", "ServiceName");

            // Create a default model to pass to the view so the hidden fields populate
            var model = new ServiceOrder();
            if (bookingId.HasValue)
            {
                model.BookingId = bookingId.Value;
            }
            model.OrderDate = DateTime.Now; // Automatically set today's date

            return View(model);
        }

        // POST: ServiceOrders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,BookingId,ServiceId,Quantity,OrderDate")] ServiceOrder serviceOrder)
        {
            if (ModelState.IsValid)
            {
                db.ServiceOrders.Add(serviceOrder);
                db.SaveChanges();

                // REDIRECT CHANGE: Send them back to the Booking Invoice so they can see the updated total!
                return RedirectToAction("Details", "Bookings", new { id = serviceOrder.BookingId });
            }

            ViewBag.BookingId = new SelectList(db.Bookings, "Id", "Id", serviceOrder.BookingId);
            ViewBag.ServiceId = new SelectList(db.Services, "Id", "ServiceName", serviceOrder.ServiceId);
            return View(serviceOrder);
        }

        // GET: ServiceOrders/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ServiceOrder serviceOrder = db.ServiceOrders.Find(id);
            if (serviceOrder == null)
            {
                return HttpNotFound();
            }
            ViewBag.BookingId = new SelectList(db.Bookings, "Id", "BookingStatus", serviceOrder.BookingId);
            ViewBag.ServiceId = new SelectList(db.Services, "Id", "ServiceName", serviceOrder.ServiceId);
            return View(serviceOrder);
        }

        // POST: ServiceOrders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,BookingId,ServiceId,Quantity,OrderDate")] ServiceOrder serviceOrder)
        {
            if (ModelState.IsValid)
            {
                db.Entry(serviceOrder).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.BookingId = new SelectList(db.Bookings, "Id", "BookingStatus", serviceOrder.BookingId);
            ViewBag.ServiceId = new SelectList(db.Services, "Id", "ServiceName", serviceOrder.ServiceId);
            return View(serviceOrder);
        }

        // GET: ServiceOrders/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ServiceOrder serviceOrder = db.ServiceOrders.Find(id);
            if (serviceOrder == null)
            {
                return HttpNotFound();
            }
            return View(serviceOrder);
        }

        // POST: ServiceOrders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            ServiceOrder serviceOrder = db.ServiceOrders.Find(id);
            db.ServiceOrders.Remove(serviceOrder);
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
