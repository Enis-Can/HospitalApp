using FluentValidation;
using HospitalApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Validators
{
    public class CreateAppointmentValidator : AbstractValidator<CreateAppointmentDTO>
    {
        public CreateAppointmentValidator()
        {
            RuleFor(x => x.PatientID).NotEmpty().WithMessage("Hasta seçimi boş bırakılamaz.");
            RuleFor(x => x.DoctorID).NotEmpty().WithMessage("Doktor seçimi boş bırakılamaz");
            RuleFor(x => x.HospitalID).NotEmpty().WithMessage("Hastane seçimi boş bırakılamaz");
            RuleFor(x => x.DepartmentID).NotEmpty().WithMessage("Bölüm seçimi boş bırakılamaz.");
            RuleFor(x => x.Date).NotEmpty().WithMessage("Randevu tarihi boş bırakılamaz.");
            RuleFor(x => x.Date).GreaterThan(DateTime.Now).WithMessage("Randevu tarihi geçmiş bir tarih olamaz.");
        }
    }
}
