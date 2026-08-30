using HospitalApp.Application.DTOs.Appointment;
using HospitalApp.Domain.Entities;
using HospitalApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces.Repositories
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        public IQueryable<Appointment> GetPatientAppointmentByDate(Guid patientID, DateTime date);
        public IQueryable<Appointment> GetDoctorAppointmentByTime(Guid doctorID, DateTime date, int durationTime);
        public IQueryable<Appointment> GetPatientAppointmentsAroundDate(Guid patientID, DateTime date);
        public Task<bool> HasPatientAppointmentAsync(Guid patientID, DateTime date);
        public Task<bool> HasPatientAppointmentAsync(Guid patientID, Guid departmentID, DateTime date);
        public Task<bool> HasDoctorAppointmentAsync(Guid doctorID, DateTime date, int durationTime);
        public Task<List<AppointmentListDto>> GetPatientAppointmentDtosAsync(Guid patientID);
        public Task<List<AppointmentListDto>> GetPatientAppointmentDtosAsync(Guid patientID, Expression<Func<Appointment, bool>> expression);
        public Task<List<AppointmentListDto>> GetYearlyPatientAppointmentDtosAsync(Guid patientId);
        public Task<List<AppointmentListDto>> GetDoctorAppointmentDtosAsync(Guid doctorId, Expression<Func<Appointment, bool>> expression);
        public Task<List<AppointmentListDto>> GetDoctorAppointmentDtosAsync(Guid doctorId);
        public Task<List<AppointmentListDto>> GetYearlyDoctorAppointmentDtosAsync(Guid doctorId);
        public Task<List<AppointmentListDto>> GetAllAppointmentDtosAsync();
        public Task<int> ExpireOverdueAppointmentsAsync();

    }
}
