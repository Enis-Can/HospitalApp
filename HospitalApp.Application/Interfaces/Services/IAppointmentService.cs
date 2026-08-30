using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs;
using HospitalApp.Application.DTOs.Appointment;
using HospitalApp.Domain.Entities;
using HospitalApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Services
{
    public interface IAppointmentService
    {
        public Task<ResultBase<Appointment>> CreateAppointmentAsync(CreateAppointmentDto createAppointmentDTO);
        public Task<ResultBase<Appointment>> GetAppointmentByIdAsync(Guid appointmentId);
        public Task<ResultBase<Appointment>> GetDoctorAppointmentsAsync(Guid doctorId);
        public Task<ResultBase<AppointmentListDto>> GetDoctorAppointmentDtosAsync(Guid doctorID);
        public Task<ResultBase<Appointment>> GetPatientAppointmentsAsync(Guid patientId);
        public Task<ResultBase<Appointment>> CancelAppointmentAsync(Guid appointmentId, Guid patientId);
        public Task<ResultBase<AppointmentListDto>> GetPatientAppointmentDtosAsync(Guid patientId);
        public Task<ResultBase<AppointmentListDto>> GetConfirmedPatientAppointmentDtosAsync(Guid patientId);
        public Task<ResultBase<AppointmentListDto>> GetDailyDoctorAppointmentDtosAsync(Guid doctorId);
        public Task<ResultBase<AppointmentListDto>> GetYearlyDoctorAppointmentDtosAsync(Guid patientId);
        public Task<ResultBase<AppointmentListDto>> GetYearlyPatientAppointmentDtosAsync(Guid patientId);
        public Task<List<DateTime>> GetAvailableSlotsAsync(Guid doctorId, DateTime date, int slotMinutes = 30);
        public Task<ResultBase<Appointment>> UpdateAppointmentStatusAsync(Guid appointmentId, AppointmentStatus status);
        public Task<ResultBase<AppointmentListDto>> GetAllAppointmentDtosAsync();
        public List<StatusOptionDto> GetAllStatusOptions();
        public Task<ResultBase<Appointment>> UpdateAppointmentStatusAsync(Guid appointmentId, string status);

    }
}
