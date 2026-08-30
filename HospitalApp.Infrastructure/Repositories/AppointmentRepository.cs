using HospitalApp.Application.DTOs.Appointment;
using HospitalApp.Application.Interfaces.Repositories;
using HospitalApp.Domain.Entities;
using HospitalApp.Domain.Enums;
using HospitalApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Infrastructure.Repositories
{
    public class AppointmentRepository : RepositoryBase<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(SQLContext context) : base(context) { }
        public IQueryable<Appointment> GetPatientAppointmentByDate(Guid patientId, DateTime date) 
            => _context.Set<Appointment>().Where(a => 
            a.Date == date && 
            patientId==a.PatientId);
        public IQueryable<Appointment> GetDoctorAppointmentByTime(Guid doctorId, DateTime date, int durationTime) 
            => _context.Set<Appointment>().Where(a => 
            a.Date <= date.AddMinutes(durationTime) && 
            date < a.Date.AddMinutes(a.Duration) && 
            doctorId == a.DoctorId && 
            a.Status!=AppointmentStatus.Cancelled);
        public IQueryable<Appointment> GetPatientAppointmentsAroundDate(Guid patientId, DateTime date) 
            => _context.Set<Appointment>().Where(a => 
            a.Date > date.AddDays(-7) && 
            a.Date < date.AddDays(8) && 
            patientId == a.PatientId);
        private IQueryable<AppointmentListDto> GetPatientAppointmentDtosHandler(Guid patientId, Expression<Func<Appointment, bool>> expression)
            => _context.Set<Appointment>()
                .Where(a => a.PatientId == patientId)
                .Where(expression)
                .Select(x =>
                new AppointmentListDto()
                {
                    Id = x.Id,
                    DepartmentName = x.Department.Name,
                    DoctorName = x.Doctor.FullName,
                    HospitalName = x.Hospital.Name,
                    City = x.Hospital.District.City.Name,
                    District = x.Hospital.District.Name,
                    Status = x.Status.ToString(),
                    Date = x.Date
                });
        public async Task<List<AppointmentListDto>> GetPatientAppointmentDtosAsync(Guid patientId,Expression<Func<Appointment,bool>> expression)
            => await GetPatientAppointmentDtosHandler(patientId, expression).ToListAsync();
        public async Task<List<AppointmentListDto>> GetPatientAppointmentDtosAsync(Guid patientId, int count)
            => await GetPatientAppointmentDtosHandler(patientId, a => true).Take(count).ToListAsync();
        public async Task<List<AppointmentListDto>> GetYearlyPatientAppointmentDtosAsync(Guid patientId)
            => await GetPatientAppointmentDtosHandler(patientId, a => true).Where(a=>a.Date.Year == DateTime.Now.Year ).ToListAsync();
        public async Task<List<AppointmentListDto>> GetYearlyDoctorAppointmentDtosAsync(Guid doctorId)
            => await GetDoctorAppointmentDtosHandler(doctorId, a => true).Where(a=>a.Date.Year == DateTime.Now.Year ).ToListAsync();
        public async Task<List<AppointmentListDto>> GetPatientAppointmentDtosAsync(Guid patientId)
            => await GetPatientAppointmentDtosAsync(patientId, a => true);
        private IQueryable<AppointmentListDto> GetDoctorAppointmentDtosHandler(Guid doctorId, Expression<Func<Appointment, bool>> expression)
            => _context.Set<Appointment>()
                .Where(a => a.DoctorId == doctorId)
                .Where(expression)
                .Select(x =>
                new AppointmentListDto()
                {
                    Id = x.Id,
                    DepartmentName = x.Department.Name,
                    DoctorName = x.Doctor.FullName,
                    HospitalName = x.Hospital.Name,
                    City = x.Hospital.District.City.Name,
                    District = x.Hospital.District.Name,
                    Status = x.Status.ToString(),
                    Date = x.Date,
                    PatientName = x.Patient.FullName
                });
        public async Task<List<AppointmentListDto>> GetDoctorAppointmentDtosAsync(Guid doctorId, Expression<Func<Appointment, bool>> expression)
            => await GetDoctorAppointmentDtosHandler(doctorId, expression).ToListAsync();
        public async Task<List<AppointmentListDto>> GetDoctorAppointmentDtosAsync(Guid doctorId)
            => await GetDoctorAppointmentDtosAsync(doctorId, a => true);

        public async Task<bool> HasPatientAppointmentAsync(Guid patientId, DateTime date) 
            => await GetPatientAppointmentByDate(patientId,date).AnyAsync();
        public async Task<bool> HasPatientAppointmentAsync(Guid patientId, Guid departmentId, DateTime date) 
            => await GetPatientAppointmentsAroundDate(patientId,date).AnyAsync(a => a.DepartmentId == departmentId);
        public async Task<bool> HasDoctorAppointmentAsync(Guid doctorId, DateTime date, int durationTime) 
            => await GetDoctorAppointmentByTime(doctorId, date, durationTime).AnyAsync();
        public async Task<List<AppointmentListDto>> GetAllAppointmentDtosAsync()
            => await _context.Set<Appointment>()
                    .Select(x =>
                    new AppointmentListDto()
                    {
                        Id = x.Id,
                        PatientName = x.Patient.FullName,
                        DepartmentName = x.Department.Name,
                        DoctorName = x.Doctor.FullName,
                        HospitalName = x.Hospital.Name,
                        City = x.Hospital.District.City.Name,
                        District = x.Hospital.District.Name,
                        Status = x.Status.ToString(),
                        Date = x.Date
                    }).ToListAsync();
        public Task<int> ExpireOverdueAppointmentsAsync()
            => _context.Set<Appointment>()
                .Where(a 
                => (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Confirmed) 
                && a.Date.AddMinutes(a.Duration) < DateTime.Now)
                .ExecuteUpdateAsync(s 
                => s.SetProperty(a => a.Status, AppointmentStatus.Expired));

    }
}
