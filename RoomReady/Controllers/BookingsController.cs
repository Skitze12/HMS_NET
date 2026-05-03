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
    public class BookingsController : Controller
    {
        private RoomReadyEntities db = new RoomReadyEntities();

        // GET: Bookings
        public ActionResult Index()
        {
            var bookings = db.Bookings.Include(b => b.Guest).Include(b => b.Room);
            return View(bookings.ToList());
        }

        // GET: Bookings/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            // Include the connected data: Guest, Room, RoomType, and ServiceOrders
            Booking booking = db.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room.RoomType)
                .Include(b => b.ServiceOrders.Select(so => so.Service)) // Fetches the specific services ordered
                .FirstOrDefault(b => b.Id == id);

            if (booking == null) return HttpNotFound();

            // Calculate the costs dynamically for the invoice view
            decimal serviceTotal = 0;
            if (booking.ServiceOrders != null && booking.ServiceOrders.Any())
            {
                // By adding (so.Quantity ?? 1), we safely tell C# to use 1 if the quantity is ever null.
                // This converts the math back into a strict, non-nullable decimal.
                serviceTotal = booking.ServiceOrders.Sum(so => so.Service.Price * (so.Quantity ?? 1));
            }

            // Pass the calculated totals to the View
            ViewBag.RoomTotal = booking.TotalAmount; // The base room cost we calculated during Create
            ViewBag.ServiceTotal = serviceTotal;
            ViewBag.GrandTotal = booking.TotalAmount + serviceTotal;

            return View(booking);
        }

        // GET: Bookings/Create
        public ActionResult Create()
        {
            ViewBag.GuestId = new SelectList(db.Guests, "Id", "FullName");

            // Only show rooms where StatusId is 1 (Available)
            var availableRooms = db.Rooms.Where(r => r.StatusId == 1).ToList();
            ViewBag.RoomId = new SelectList(availableRooms, "Id", "RoomNum");

            return View();
        }
        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,GuestId,RoomId,CheckIn,CheckOut")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                if (booking.CheckOut <= booking.CheckIn)
                {
                    ModelState.AddModelError("", "Check-out date must be after the check-in date.");
                }
                else
                {
                    // Include RoomType to get the BasePrice
                    var room = db.Rooms.Include(r => r.RoomType).FirstOrDefault(r => r.Id == booking.RoomId);

                    if (room != null)
                    {
                        // 1. Calculate Calculation Logic
                        int totalDays = (booking.CheckOut - booking.CheckIn).Days;
                        if (totalDays == 0) totalDays = 1;

                        booking.TotalAmount = totalDays * room.RoomType.BasePrice;
                        booking.BookingStatus = "Confirmed";

                        // 2. AUTOMATION: Update Room Status to 'Occupied' (ID 2)
                        room.StatusId = 2; 
                        db.Entry(room).State = EntityState.Modified;

                        db.Bookings.Add(booking);
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                }
            }

            ViewBag.GuestId = new SelectList(db.Guests, "Id", "FullName", booking.GuestId);
            ViewBag.RoomId = new SelectList(db.Rooms, "Id", "RoomNum", booking.RoomId);
            return View(booking);
        }

        // GET: Bookings/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Booking booking = db.Bookings.Find(id);
            if (booking == null) return HttpNotFound();
            ViewBag.GuestId = new SelectList(db.Guests, "Id", "FullName", booking.GuestId);
            ViewBag.RoomId = new SelectList(db.Rooms, "Id", "RoomNum", booking.RoomId);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,GuestId,RoomId,CheckIn,CheckOut,BookingStatus")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                if (booking.CheckOut <= booking.CheckIn)
                {
                    ModelState.AddModelError("", "Check-out date must be after the check-in date.");
                }
                else
                {
                    var room = db.Rooms.Include(r => r.RoomType).FirstOrDefault(r => r.Id == booking.RoomId);

                    if (room != null)
                    {
                        int totalDays = (booking.CheckOut - booking.CheckIn).Days;
                        if (totalDays == 0) totalDays = 1;

                        booking.TotalAmount = totalDays * room.RoomType.BasePrice;

                        db.Entry(booking).State = EntityState.Modified;
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                }
            }

            ViewBag.GuestId = new SelectList(db.Guests, "Id", "FullName", booking.GuestId);
            ViewBag.RoomId = new SelectList(db.Rooms, "Id", "RoomNum", booking.RoomId);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Booking booking = db.Bookings.Find(id);
            if (booking == null) return HttpNotFound();
            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Booking booking = db.Bookings.Find(id);
            
            // AUTOMATION: If a booking is deleted/cancelled, set the Room back to 'Available' (ID 1)
            var room = db.Rooms.Find(booking.RoomId);
            if (room != null)
            {
                room.StatusId = 1;
                db.Entry(room).State = EntityState.Modified;
            }

            db.Bookings.Remove(booking);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // POST: Bookings/CheckOut/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CheckOut(int id)
        {
            Booking booking = db.Bookings.Find(id);
            if (booking != null)
            {
                // 1. Update Room Status to Available (StatusId = 1)
                var room = db.Rooms.Find(booking.RoomId);
                if (room != null)
                {
                    room.StatusId = 1;
                    db.Entry(room).State = EntityState.Modified;
                }

                // 2. Update Booking Status to prevent duplicate check-outs
                booking.BookingStatus = "Checked-Out";
                db.Entry(booking).State = EntityState.Modified;

                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}