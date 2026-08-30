namespace HospitalApp.Presentation.Areas.Manager.ViewModels.Home
{
    public class HomeIndexVM
    {
        public int TotalHospitals { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalPatients { get; set; }
        public int TodayAppointmentCount { get; set; }
        public string ManagerName { get; set; }
    }
}
