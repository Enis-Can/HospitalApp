using FluentValidation;
using HospitalApp.Application.DTOs.Appointment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class CreateAppointmentValidator : AbstractValidator<CreateAppointmentDto>
    {
        public CreateAppointmentValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty().WithMessage("Hasta seçimi boş bırakılamaz.");
            RuleFor(x => x.DoctorId).NotEmpty().WithMessage("Doktor seçimi boş bırakılamaz.");
            RuleFor(x => x.HospitalId).NotEmpty().WithMessage("Hastane seçimi boş bırakılamaz.");
            RuleFor(x => x.DepartmentId).NotEmpty().WithMessage("Bölüm seçimi boş bırakılamaz.");
            RuleFor(x => x.Date).NotEmpty().WithMessage("Randevu tarihi boş bırakılamaz.");
            RuleFor(x => x.Date).GreaterThan(DateTime.Now).WithMessage("Randevu tarihi geçmiş bir tarih olamaz.");
            RuleFor(x => x.Duration).GreaterThan(0).WithMessage("Randevu süresi sıfırdan büyük olmalıdır.");
        }
    }
}
