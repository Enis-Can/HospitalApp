using FluentValidation;
using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.Appointment;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Application.Interfaces.Services;
using HospitalApp.Domain.Entities;
using HospitalApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Services
{
    public class AppointmentService(IAppointmentRepository appointmentRepository,IDoctorRepository doctorRepository,IValidator<CreateAppointmentDto> appointmentValidator) : IAppointmentService
    {
        public async Task<ResultBase<Appointment>> CancelAppointmentAsync(Guid appointmentId, Guid patientId)
        {
            var appointment = await appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null || appointment.PatientId!=patientId)
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = new List<string> { "Randevu iptal edilirken bir sorunla karşılaşıldı: Randevu bulunamadı." }
                };
            appointment.Status = AppointmentStatus.Cancelled;
            appointmentRepository.Update(appointment);
            await appointmentRepository.SaveChangesAsync();
            return new ResultBase<Appointment>
            {
                IsSuccess = true,
                Results = new List<Appointment> { appointment }
            };
        }

        public async Task<ResultBase<Appointment>> CreateAppointmentAsync(CreateAppointmentDto createAppointmentDTO)
        {
            var validation = await appointmentValidator.ValidateAsync(createAppointmentDTO);
            if (!validation.IsValid)
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = validation.Errors.Select(e => e.ErrorMessage).ToList()
                };
            var doctor = await doctorRepository.GetByIdAsync(createAppointmentDTO.DoctorId);
            if(doctor == null)
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = new List<string> { "Seçilmiş olan doktor sistemde bulunamadı." }
                };
            if (doctor.DepartmentId != createAppointmentDTO.DepartmentId)
            {
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = new List<string> { "Doktor belirtilen departmanda çalışmamaktadır." }
                };
            }
            if(doctor.HospitalId != createAppointmentDTO.HospitalId)
            {
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = new List<string> { "Doktor belirtilen hastanede çalışmamaktadır." }
                };
            }
            if(await appointmentRepository.HasDoctorAppointmentAsync(createAppointmentDTO.DoctorId, createAppointmentDTO.Date,createAppointmentDTO.Duration))
            {
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = new List<string> { "Doktorun belirtilen tarihte başka bir randevusu bulunmaktadır." }
                };
            }
            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = createAppointmentDTO.PatientId,
                DoctorId = createAppointmentDTO.DoctorId,
                DepartmentId = doctor.DepartmentId,
                HospitalId = doctor.HospitalId,
                Date = createAppointmentDTO.Date,
                Duration = createAppointmentDTO.Duration,
                Notes = createAppointmentDTO.Notes,
                Status = AppointmentStatus.Confirmed
            };
            await appointmentRepository.AddAsync(appointment);
            await appointmentRepository.SaveChangesAsync();
            return new ResultBase<Appointment> 
            { 
                IsSuccess = true, 
                Results = new List<Appointment> { appointment }
            };
        }

        public async Task<ResultBase<Appointment>> GetAppointmentByIdAsync(Guid appointmentId)
        {
            var appointment = await appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null)
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = new List<string> { "Randevu bulunamadı." }
                };
            else
                return new ResultBase<Appointment>
                {
                    IsSuccess = true,
                    Results = new List<Appointment> { appointment }
                };
        }
        public async Task<ResultBase<AppointmentListDto>> GetAllAppointmentDtosAsync()
            => new ResultBase<AppointmentListDto>() { IsSuccess = true, Results=(await appointmentRepository.GetAllAppointmentDtosAsync()) };

        public async Task<ResultBase<Appointment>> GetDoctorAppointmentsAsync(Guid doctorId)
        {
            var appointments = await appointmentRepository.GetAllAsync(a => a.DoctorId == doctorId);
            return ResultBase<Appointment>.FromResults(appointments);
        }
        public async Task<ResultBase<AppointmentListDto>> GetDoctorAppointmentDtosAsync(Guid doctorID)
        {
            var appointments = await appointmentRepository.GetDoctorAppointmentDtosAsync(doctorID);
            return ResultBase<AppointmentListDto>.FromResults(appointments);
        }
        public async Task<ResultBase<Appointment>> GetPatientAppointmentsAsync(Guid patientId)
        {
            var appointments = await appointmentRepository.GetAllAsync(a => a.PatientId == patientId);
            return ResultBase<Appointment>.FromResults(appointments);
        }
        public async Task<ResultBase<AppointmentListDto>> GetPatientAppointmentDtosAsync(Guid patientId)
        {
            var appointments = await appointmentRepository.GetPatientAppointmentDtosAsync(patientId);
            return ResultBase<AppointmentListDto>.FromResults(appointments);
        }
        public async Task<ResultBase<AppointmentListDto>> GetConfirmedPatientAppointmentDtosAsync(Guid patientId)
        {
            var appointments = await appointmentRepository.GetPatientAppointmentDtosAsync(patientId,a=>a.Status==AppointmentStatus.Confirmed && a.Date.AddMinutes(a.Duration) >= DateTime.Now);
            return ResultBase<AppointmentListDto>.FromResults(appointments);
        }
        public async Task<ResultBase<AppointmentListDto>> GetDailyDoctorAppointmentDtosAsync(Guid doctorId)
        {
            var appointments = await appointmentRepository.GetDoctorAppointmentDtosAsync(doctorId, a => a.Date.Date == DateTime.Now.Date && a.Status == AppointmentStatus.Confirmed);
            return ResultBase<AppointmentListDto>.FromResults(appointments);
        }
        public async Task<ResultBase<AppointmentListDto>> GetYearlyPatientAppointmentDtosAsync(Guid patientId)
        {
            var appointments = await appointmentRepository.GetYearlyPatientAppointmentDtosAsync(patientId);
            return ResultBase<AppointmentListDto>.FromResults(appointments);
        }
        public async Task<ResultBase<AppointmentListDto>> GetYearlyDoctorAppointmentDtosAsync(Guid patientId)
        {
            var appointments = await appointmentRepository.GetYearlyDoctorAppointmentDtosAsync(patientId);
            return ResultBase<AppointmentListDto>.FromResults(appointments);
        }

        public async Task<List<DateTime>> GetAvailableSlotsAsync(Guid doctorId, DateTime date, int slotMinutes = 30)
        {
            var workStart = date.Date.AddHours(9);
            var workEnd = date.Date.AddHours(17);
            if (date.Date == DateTime.Today && workStart < DateTime.Now)
            {
                var now = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                workStart = now.AddMinutes(slotMinutes - (now.Minute % slotMinutes));
            }

            var existing = await appointmentRepository.GetAllAsync(a =>
                a.DoctorId == doctorId &&
                a.Status != AppointmentStatus.Cancelled &&
                a.Date.Date == date.Date);

            var slots = new List<DateTime>();
            for (var slot = workStart; slot.AddMinutes(slotMinutes) <= workEnd; slot = slot.AddMinutes(slotMinutes))
            {
                bool taken = existing.Any(a => slot < a.Date.AddMinutes(a.Duration) && a.Date < slot.AddMinutes(slotMinutes));
                if (!taken) slots.Add(slot);
            }
            return slots;
        }
        public async Task<ResultBase<Appointment>> UpdateAppointmentStatusAsync(Guid appointmentId, AppointmentStatus status)
        {
            var appointment = await appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment is null) return new ResultBase<Appointment> { IsSuccess = false, Errors = new() { "Randevu bulunamadı." } };
            appointment.Status = status;
            appointmentRepository.Update(appointment);
            await appointmentRepository.SaveChangesAsync();
            return new ResultBase<Appointment> { IsSuccess = true, Results = new() { appointment } };
        }
        public List<StatusOptionDto> GetAllStatusOptions()
            => Enum.GetValues<AppointmentStatus>().Select(s => new StatusOptionDto { Value = s.ToString(), Label = GetDisplayName(s) }).ToList();

        public async Task<ResultBase<Appointment>> UpdateAppointmentStatusAsync(Guid appointmentId, string status)
        {
            if (!Enum.TryParse<AppointmentStatus>(status, out var parsed))
                return new ResultBase<Appointment> { IsSuccess = false, Errors = new() { "Geçersiz durum." } };

            var appointment = await appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment is null) return new ResultBase<Appointment> { IsSuccess = false, Errors = new() { "Randevu bulunamadı." } };

            appointment.Status = parsed;
            appointmentRepository.Update(appointment);
            await appointmentRepository.SaveChangesAsync();
            return new ResultBase<Appointment> { IsSuccess = true, Results = new() { appointment } };
        }

        private static string GetDisplayName(Enum value)
            => value.GetType().GetMember(value.ToString()).FirstOrDefault()?.GetCustomAttribute<DisplayAttribute>()?.Name ?? value.ToString();
    }
}
