using Microsoft.AspNetCore.Mvc.RazorPages;
using HCAMiniEHR.Services;
using HCAMiniEHR.Models;

namespace HCAMiniEHR.Pages.Doctors
{
    public class IndexModel : PageModel
    {
        private readonly DoctorService _doctorService;

        public IndexModel(DoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        public IList<Doctor> Doctor { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Doctor = await _doctorService.GetDoctorsAsync();
        }
    }
}
