using HospitalApp.Application.DTOs.Manager;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Manager
{
    public class ManagerIndexVM
    {
        public IEnumerable<ManagerListDto> Managers { get; set; } = [];
    }
}
