using HospitalApp.Application.Interfaces;
using HospitalApp.Domain.Entities;
using HospitalApp.Domain.Enums;
using HospitalApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Infrastructure.Repositories
{
    public class AppointmentRepository : RepositoryBase<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(SQLContext _context) : base(_context) { }
        public IQueryable<Appointment> GetPatientAppointmentByDate(Guid patientID, DateTime date) 
            => Context.Set<Appointment>().Where(a => 
            a.Date == date && 
            patientID==a.PatientID);
        public IQueryable<Appointment> GetDoctorAppointmentByTime(Guid doctorID, DateTime date, int durationTime) 
            => Context.Set<Appointment>().Where(a => 
            a.Date <= date.AddMinutes(durationTime) && 
            date <= a.Date.AddMinutes(a.Duration) && 
            doctorID == a.DoctorID && 
            a.Status!=AppointmentStatus.Cancelled);
        public IQueryable<Appointment> GetPatientAppointmentsAroundDate(Guid patientID, DateTime date) 
            => Context.Set<Appointment>().Where(a => 
            a.Date >= date.AddDays(-7) && 
            a.Date < date.AddDays(8) && 
            patientID == a.PatientID);
        public async Task<bool> HasPatientAppointmentAsync(Guid patientID, DateTime date) 
            => await GetPatientAppointmentByDate(patientID,date).AnyAsync();
        public async Task<bool> HasPatientAppointmentAsync(Guid patientID, Guid departmentID, DateTime date) 
            => await GetPatientAppointmentsAroundDate(patientID,date).AnyAsync(a => a.DepartmentID == departmentID);
        public async Task<bool> HasDoctorAppointmentAsync(Guid doctorID, DateTime date, int durationTime) 
            => await GetDoctorAppointmentByTime(doctorID, date, durationTime).AnyAsync();

    }
}
