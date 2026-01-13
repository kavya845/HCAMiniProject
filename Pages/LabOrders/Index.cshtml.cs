using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HCAMiniEHR.Models;
using HCAMiniEHR.Services;

namespace HCAMiniEHR.Pages.LabOrders
{
    public class IndexModel : PageModel
    {
        private readonly LabOrderService _service;

        public IndexModel(LabOrderService service)
        {
            _service = service;
        }

        public IList<LabOrder> LabOrders { get; set; } = default!;

        public async Task OnGetAsync()
        {
            LabOrders = await _service.GetLabOrdersAsync();
        }

        public async Task<IActionResult> OnPostMarkAsCompletedAsync(int id)
        {
            await _service.UpdateLabOrderStatusAsync(id, "Completed");
            return RedirectToPage();
        }
    }
}
