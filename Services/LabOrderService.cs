using Microsoft.EntityFrameworkCore;
using HCAMiniEHR.Data;
using HCAMiniEHR.Models;

namespace HCAMiniEHR.Services
{
    public class LabOrderService
    {
        private readonly HCAMiniEHRContext _context;

        public LabOrderService(HCAMiniEHRContext context)
        {
            _context = context;
        }

        public async Task<List<LabOrder>> GetLabOrdersAsync()
        {
            return await _context.LabOrders
                .Include(l => l.Appointment)
                .ThenInclude(a => a.Patient)
                .ToListAsync();
        }

        public async Task<List<LabOrder>> GetPendingLabOrdersAsync()
        {
            return await _context.LabOrders
                .Include(l => l.Appointment)
                .ThenInclude(a => a.Patient)
                .Where(l => l.Status == "Pending")
                .ToListAsync();
        }

        public async Task CreateLabOrderAsync(LabOrder order)
        {
            _context.LabOrders.Add(order);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateLabOrderStatusAsync(int id, string status)
        {
            var order = await _context.LabOrders.FindAsync(id);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteLabOrderAsync(int id)
        {
            var order = await _context.LabOrders.FindAsync(id);
            if (order != null)
            {
                _context.LabOrders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }
    }
}
