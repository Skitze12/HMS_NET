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
    public class RoomsController : Controller
    {
        private RoomReadyEntities db = new RoomReadyEntities();

        // GET: Rooms
        public ActionResult Index()
        {
            var rooms = db.Rooms.Include(r => r.RoomStatu).Include(r => r.RoomType);
            return View(rooms.ToList());
        }

        // GET: Rooms/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Use .Include(r => r.Amenities) directly
            Room room = db.Rooms
                .Include(r => r.RoomStatu)
                .Include(r => r.RoomType)
                .Include(r => r.Amenities)
                .FirstOrDefault(r => r.Id == id);

            if (room == null)
            {
                return HttpNotFound();
            }
            return View(room);
        }

        // GET: Rooms/Create
        public ActionResult Create()
        {
            ViewBag.StatusId = new SelectList(db.RoomStatus, "Id", "StatusName");
            ViewBag.TypeId = new SelectList(db.RoomTypes, "Id", "Title");
            return View();
        }

        // POST: Rooms/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,RoomNum,TypeId,StatusId")] Room room)
        {
            if (ModelState.IsValid)
            {
                db.Rooms.Add(room);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.StatusId = new SelectList(db.RoomStatus, "Id", "StatusName", room.StatusId);
            ViewBag.TypeId = new SelectList(db.RoomTypes, "Id", "Title", room.TypeId);
            return View(room);
        }

        // GET: Rooms/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Include Amenities so we know which ones are already checked
            Room room = db.Rooms.Include(r => r.Amenities).FirstOrDefault(r => r.Id == id);

            if (room == null)
            {
                return HttpNotFound();
            }

            ViewBag.StatusId = new SelectList(db.RoomStatus, "Id", "StatusName", room.StatusId);
            ViewBag.TypeId = new SelectList(db.RoomTypes, "Id", "Title", room.TypeId);

            // Pass ALL amenities to the view so we can draw checkboxes
            ViewBag.AllAmenities = db.Amenities.ToList();

            return View(room);
        }

        // POST: Rooms/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,RoomNum,TypeId,StatusId")] Room room, int[] selectedAmenities)
        {
            if (ModelState.IsValid)
            {
                // 1. Find the existing room in the database including its current amenities
                var roomToUpdate = db.Rooms.Include(r => r.Amenities).FirstOrDefault(r => r.Id == room.Id);

                if (roomToUpdate != null)
                {
                    // 2. Update basic properties
                    roomToUpdate.RoomNum = room.RoomNum;
                    roomToUpdate.TypeId = room.TypeId;
                    roomToUpdate.StatusId = room.StatusId;

                    // 3. Clear existing amenities and add the ones selected from checkboxes
                    roomToUpdate.Amenities.Clear();
                    if (selectedAmenities != null)
                    {
                        foreach (var amenityId in selectedAmenities)
                        {
                            var amenityToAdd = db.Amenities.Find(amenityId);
                            if (amenityToAdd != null)
                            {
                                roomToUpdate.Amenities.Add(amenityToAdd);
                            }
                        }
                    }

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }

            ViewBag.StatusId = new SelectList(db.RoomStatus, "Id", "StatusName", room.StatusId);
            ViewBag.TypeId = new SelectList(db.RoomTypes, "Id", "Title", room.TypeId);
            ViewBag.AllAmenities = db.Amenities.ToList();
            return View(room);
        }

        // GET: Rooms/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Room room = db.Rooms.Find(id);
            if (room == null)
            {
                return HttpNotFound();
            }
            return View(room);
        }

        // POST: Rooms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Room room = db.Rooms.Find(id);
            db.Rooms.Remove(room);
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
