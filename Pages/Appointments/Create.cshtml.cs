using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using HCAMiniEHR.Models;
using HCAMiniEHR.Services;

namespace HCAMiniEHR.Pages.Appointments
{
    public class CreateModel : PageModel
    {
        private readonly AppointmentService _apptService;
        private readonly PatientService _patientService;
        private readonly DoctorService _doctorService;

        public CreateModel(AppointmentService apptService, PatientService patientService, DoctorService doctorService)
        {
            _apptService = apptService;
            _patientService = patientService;
            _doctorService = doctorService;
        }

        public SelectList PatientOptions { get; set; }
        public SelectList DoctorOptions { get; set; }

        public async Task<IActionResult> OnGet()
        {
            var patients = await _patientService.GetPatientsAsync();
            PatientOptions = new SelectList(patients, "Id", "Name");

            var doctors = await _doctorService.GetDoctorsAsync();
            var doctorItems = doctors.Select(d => new { d.Id, Display = d.FullName });
            DoctorOptions = new SelectList(doctorItems, "Id", "Display");

            return Page();
        }

        [BindProperty]
        public Appointment Appointment { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            // Remove navigation properties from modelstate so binding of ids works correctly.
            ModelState.Remove("Appointment.Patient");
            ModelState.Remove("Appointment.Doctor");

            if (!ModelState.IsValid)
            {
                var patients = await _patient_service_refill();
                PatientOptions = new SelectList(patients, "Id", "Name");

                var doctors = await _doctorService.GetDoctorsAsync();
                var doctorItems = doctors.Select(d => new { d.Id, Display = d.FullName });
                DoctorOptions = new SelectList(doctorItems, "Id", "Display");

                return Page();
            }

            if (Appointment.DoctorId.HasValue)
            {
                var doctor = await _doctorService.GetDoctorByIdAsync(Appointment.DoctorId.Value);
                if (doctor != null)
                {
                    Appointment.DoctorName = doctor.FullName;
                }
            }

            await _apptService.CreateAppointmentAsync(Appointment);

            return RedirectToPage("./Index");
        }

        // small helper to reduce duplication
        private async Task<IEnumerable<Models.Patient>> _patient_service_refill()
        {
            return await _patientService.GetPatientsAsync();
        }
    }
}