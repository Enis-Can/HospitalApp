using HospitalApp.Domain.Entities;
using HospitalApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        public IQueryable<Appointment> GetPatientAppointmentByDate(Guid patientID, DateTime date);
        public IQueryable<Appointment> GetDoctorAppointmentByTime(Guid doctorID, DateTime date, int durationTime);
        public IQueryable<Appointment> GetPatientAppointmentsAroundDate(Guid patientID, DateTime date);
        public Task<bool> HasPatientAppointmentAsync(Guid patientID, DateTime date);
        public Task<bool> HasPatientAppointmentAsync(Guid patientID, Guid departmentID, DateTime date);
        public Task<bool> HasDoctorAppointmentAsync(Guid doctorID, DateTime date, int durationTime);

    }
}
