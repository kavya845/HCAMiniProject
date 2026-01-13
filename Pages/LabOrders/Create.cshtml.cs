using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using HCAMiniEHR.Models;
using HCAMiniEHR.Services;

namespace HCAMiniEHR.Pages.LabOrders
{
    public class CreateModel : PageModel
    {
        private readonly LabOrderService _labService;
        private readonly AppointmentService _apptService;

        public CreateModel(LabOrderService labService, AppointmentService apptService)
        {
            _labService = labService;
            _apptService = apptService;
        }

        public SelectList AppointmentOptions { get; set; }

        public async Task<IActionResult> OnGet(int? appointmentId)
        {
            var appointments = await _apptService.GetAppointmentsAsync();
            // Show Patient Name and Date in dropdown
            var items = appointments.Select(a => new {
                Id = a.Id,
                Display = $"{a.Patient?.Name} - {a.Date}"
            });
            
            AppointmentOptions = new SelectList(items, "Id", "Display", appointmentId);
            
            LabOrder = new LabOrder();
            if (appointmentId.HasValue)
            {
                LabOrder.AppointmentId = appointmentId.Value;
            }
            
            return Page();
        }

        [BindProperty]
        public LabOrder LabOrder { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("LabOrder.Appointment");
            if (!ModelState.IsValid)
            {
                 var appointments = await _apptService.GetAppointmentsAsync();
                 var items = appointments.Select(a => new {
                    Id = a.Id,
                    Display = $"{a.Patient?.Name} - {a.Date}"
                });
                AppointmentOptions = new SelectList(items, "Id", "Display");
                return Page();
            }

            await _labService.CreateLabOrderAsync(LabOrder);

            return RedirectToPage("./Index");
        }
    }
}
