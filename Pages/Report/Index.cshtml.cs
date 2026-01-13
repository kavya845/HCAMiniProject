using System.Linq;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HCAMiniEHR.Data;
using HCAMiniEHR.Models;

namespace HCAMiniEHR.Pages.Report
{
    public class IndexModel : PageModel
    {
        private readonly HCAMiniEHRContext _db;

        public IndexModel(HCAMiniEHRContext db)
        {
            _db = db;
        }

        public int CompletedLabOrders { get; set; }
        public int PendingLabOrders { get; set; }

        public List<(string DoctorName, int AppointmentCount)> AppointmentsPerDoctor { get; set; } = new();

        // Patients with no follow-up: defined as patients that have 0 or 1 appointment
        public List<string> PatientsWithNoFollowUp { get; set; } = new();

        public async Task OnGetAsync()
        {
            CompletedLabOrders = await _db.LabOrders.CountAsync(l => l.Status == "Completed");
            PendingLabOrders = await _db.LabOrders.CountAsync(l => l.Status == "Pending");

            // Materialize appointments with related doctor, then group in memory and project to tuples.
            var appointments = await _db.Appointments
                .Include(a => a.Doctor)
                .AsNoTracking()
                .ToListAsync();

            AppointmentsPerDoctor = appointments
                .GroupBy(a => a.Doctor != null
                    ? (a.Doctor.FirstName + " " + a.Doctor.LastName)
                    : (a.DoctorName ?? "Unassigned"))
                .Select(g => (DoctorName: g.Key, AppointmentCount: g.Count()))
                .OrderByDescending(t => t.AppointmentCount)
                .ToList();

            PatientsWithNoFollowUp = await _db.Patients
                .Include(p => p.Appointments)
                .AsNoTracking()
                .Select(p => new { p.Name, Count = p.Appointments.Count })
                .Where(p => p.Count <= 1)
                .OrderBy(p => p.Name)
                .Select(p => p.Name)
                .ToListAsync();
        }
    }
}