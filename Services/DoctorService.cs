using HCAMiniEHR.Data;
using HCAMiniEHR.Models;
using HCAMiniEHR.DTO;
using Microsoft.EntityFrameworkCore;

namespace HCAMiniEHR.Services
{
    public class DoctorService
    {
        private readonly HCAMiniEHRContext _db;

        public DoctorService(HCAMiniEHRContext db)
        {
            _db = db;
        }

        public async Task<List<Doctor>> GetDoctorsAsync()
        {
            return await _db.Doctors
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName)
                .ToListAsync();
        }

        public async Task<List<DoctorDto>> GetDoctorDtosAsync()
        {
            return await _db.Doctors
                .OrderBy(d => d.LastName)
                .Select(d => new DoctorDto(d.Id, d.FullName, d.Specialty))
                .ToListAsync();
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            return await _db.Doctors.FindAsync(id);
        }

        public async Task<Doctor> CreateDoctorAsync(Doctor doctor)
        {
            _db.Doctors.Add(doctor);
            await _db.SaveChangesAsync();
            return doctor;
        }
    }
}