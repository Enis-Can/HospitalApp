using HospitalApp.Application.DTOs.Department;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Department
{
    public class DepartmentIndexVM
    {
        public IEnumerable<DepartmentListDto> Departments { get; set; } = new List<DepartmentListDto>();
        public DepartmentFormVM DepartmentFormVM { get; set; } = new();
    }
}
