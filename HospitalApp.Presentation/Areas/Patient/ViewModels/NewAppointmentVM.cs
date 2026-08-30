using HospitalApp.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Presentation.Areas.Patient.ViewModels
{
    public class NewAppointmentVM
    {
        [Required] public string City { get; set; }
        public string? District { get; set; }
        [Required] public Guid DepartmentID { get; set; }
        public Guid? HospitalID { get; set; }
        [Required] public Guid DoctorID { get; set; }
        [Required] public DateTime Date { get; set; }
        public int Duration { get; set; } = 30;
        public string? Notes { get; set; }

        public IEnumerable<SelectListItem> Cities { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Departments { get; set; } = new List<SelectListItem>();
    }
}
