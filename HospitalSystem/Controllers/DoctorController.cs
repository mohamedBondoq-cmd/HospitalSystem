using System.Linq;
using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    public class DoctorController : Controller
    {
        HospitalSystemDbContext _context = new HospitalSystemDbContext();
        
        public IActionResult Index(string DoctorName, string Specialization, int page = 1)
        {

            if (page < 1) page = 1;

            int pageSize = 3;

            var query = _context.Doctors.AsQueryable();

            if (!string.IsNullOrEmpty(DoctorName))

            {
                query = query.Where(d => d.Name.Contains(DoctorName));
            }

            if (!string.IsNullOrEmpty(Specialization))
            {
                query = query.Where(d => d.Specialization.Contains(Specialization));
            }

            var count = query.Count();
            var items = query.Skip((page - 1) * pageSize)
                             .Take(pageSize)
                             .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            ViewBag.DoctorName = DoctorName;
            ViewBag.Specialization = Specialization;

            return View(items);
        }
    }
}
