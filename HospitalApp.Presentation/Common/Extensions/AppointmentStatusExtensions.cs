using HospitalApp.Domain.Enums;

namespace HospitalApp.Presentation.Common.Extensions
{
    public static class AppointmentStatusExtensions
    {
        public static string ToTurkish(this string status)
        {
            return status switch
            {
                "Pending" => "Bekliyor",
                "Confirmed" => "Onaylandı",
                "Cancelled" => "İptal Edildi",
                "Completed" => "Tamamlandı",
                "NoShow" => "Gelmedi",
                "Expired" => "Geçmiş",
                _ => "Bilinmiyor"
            };
        }
    }
}
