using HospitalApp.Application.DTOs.Department;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Hospital
{
    public class HospitalDepartmentsVM
    {
        public Guid HospitalId { get; set; }
        public string HospitalName { get; set; }
        public List<Guid>? SelectedDepartmentIds { get; set; }
        public List<DepartmentListDto>? AllDepartments { get; set; }
    }
}
