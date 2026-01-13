using Microsoft.AspNetCore.Mvc.RazorPages;
using HCAMiniEHR.Models;
using HCAMiniEHR.Services;

namespace HCAMiniEHR.Pages.Patients
{
    public class IndexModel : PageModel
    {
        private readonly PatientService _service;

        public IndexModel(PatientService service)
        {
            _service = service;
        }

        public IList<Patient> Patients { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Patients = await _service.GetPatientsAsync();
        }
    }
}
