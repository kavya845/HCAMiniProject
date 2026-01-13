using System;

namespace HCAMiniEHR.DTO
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string? Specialty { get; set; }

        public DoctorDto()
        {
        }

        public DoctorDto(int id, string fullName, string? specialty)
        {
            Id = id;
            FullName = fullName;
            Specialty = specialty;
        }
    }
}