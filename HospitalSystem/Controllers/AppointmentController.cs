using HospitalSystem.DataAccess;
using Microsoft.AspNetCore.Mvc;
using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    public class AppointmentController : Controller
    {

        HospitalSystemDbContext _context = new HospitalSystemDbContext();

        public IActionResult Index()
        {
            var appointments = _context.Appointments.Include(a => a.Doctor).ToList();
            return View(appointments);
        }


        [HttpGet]
        public IActionResult Book(int? doctorId)
        {
            ViewBag.Doctors = _context.Doctors.ToList();
            ViewBag.SelectedDoctorId = doctorId;
            return View();
        }


        [HttpPost]
        public IActionResult Book(Appointment appointment)
        {

            if (appointment.AppointmentDate.DayOfWeek == DayOfWeek.Friday ||
                appointment.AppointmentDate.DayOfWeek == DayOfWeek.Saturday)
            {
                ModelState.AddModelError("AppointmentDate", "Hospital is closed on Friday and Saturday.");
            }


            bool isAlreadyBooked = _context.Appointments.Any(a =>
                a.DoctorId == appointment.DoctorId &&
                a.AppointmentDate == appointment.AppointmentDate &&
                a.AppointmentTime == appointment.AppointmentTime);

            if (isAlreadyBooked)
            {
                ModelState.AddModelError("AppointmentTime", "This slot is already taken for this doctor.");
            }

            if (ModelState.IsValid)
            {
                _context.Appointments.Add(appointment);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }


            ViewBag.Doctors = _context.Doctors.ToList();
            return View(appointment);
        }
    }
}
