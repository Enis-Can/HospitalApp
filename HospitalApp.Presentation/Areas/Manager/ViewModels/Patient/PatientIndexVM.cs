using HospitalApp.Application.DTOs.Patient;

namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Patient
{
    public class PatientIndexVM
    {
        public IEnumerable<PatientListDto> Patients { get; set; }
    }
}
