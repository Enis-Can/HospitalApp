using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs;
using HospitalApp.Application.Interfaces;
using HospitalApp.Domain.Entities;
using HospitalApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Services
{
    public class AppointmentService(IAppointmentRepository appointmentRepository,IDoctorRepository doctorRepository) : IAppointmentService
    {
        public IAppointmentRepository AppointmentRepository = appointmentRepository;
        public IDoctorRepository DoctorRepository = doctorRepository;
        public async Task<ResultBase<Appointment>> CancelAppointmentAsync(Guid appointmentID)
        {
            var appointment = await AppointmentRepository.GetByIdAsync(appointmentID);
            if (appointment == null)
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = new List<string> { "Randevu bulunamadı." }
                };
            appointment.Status = AppointmentStatus.Cancelled;
            AppointmentRepository.Update(appointment);
            await AppointmentRepository.SaveChangesAsync();
            return new ResultBase<Appointment>
            {
                IsSuccess = true,
                Results = new List<Appointment> { appointment }
            };
        }

        public async Task<ResultBase<Appointment>> CreateAppointmentAsync(CreateAppointmentDTO createAppointmentDTO)
        {
            var doctor = await DoctorRepository.GetByIdAsync(createAppointmentDTO.DoctorID);
            if(doctor == null)
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = new List<string> { "Seçilmiş olan doktor sistemde bulunamadı." }
                };
            if (doctor.DepartmentID != createAppointmentDTO.DepartmentID)
            {
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = new List<string> { "Doktor belirtilen departmanda çalışmamaktadır." }
                };
            }
            if(doctor.HospitalID != createAppointmentDTO.HospitalID)
            {
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = new List<string> { "Doktor belirtilen hastanede çalışmamaktadır." }
                };
            }
            if(await AppointmentRepository.HasDoctorAppointmentAsync(createAppointmentDTO.DoctorID, createAppointmentDTO.Date,createAppointmentDTO.Duration))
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
                PatientID = createAppointmentDTO.PatientID,
                DoctorID = createAppointmentDTO.DoctorID,
                DepartmentID = doctor.DepartmentID,
                HospitalID = doctor.HospitalID,
                Date = createAppointmentDTO.Date,
                Duration = createAppointmentDTO.Duration,
                Notes = createAppointmentDTO.Notes
            };
            await AppointmentRepository.AddAsync(appointment);
            await AppointmentRepository.SaveChangesAsync();
            return new ResultBase<Appointment> 
            { 
                IsSuccess = true, 
                Results = new List<Appointment> { appointment }
            };
        }

        public async Task<ResultBase<Appointment>> GetAppointmentByIdAsync(Guid appointmentID)
        {
            var appointment = await AppointmentRepository.GetByIdAsync(appointmentID);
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

        public async Task<ResultBase<Appointment>> GetDoctorAppointmentsAsync(Guid doctorID)
        {
            var appointments = await AppointmentRepository.GetAllAsync(a => a.DoctorID == doctorID);
            return FromAppointments(appointments);


        }
        public async Task<ResultBase<Appointment>> GetPatientAppointmentsAsync(Guid patientID)
        {
            var appointments = await AppointmentRepository.GetAllAsync(a => a.PatientID == patientID);
            return FromAppointments(appointments);
        }
        public ResultBase<Appointment> FromAppointments(List<Appointment> appointments)
        {
            if (appointments == null)
                return new ResultBase<Appointment>
                {
                    IsSuccess = false,
                    Errors = new List<string> { "Randevular getirilirken bir sorunla karşılaşıldı." }
                };
            else
                return ResultBase<Appointment>.FromResults(appointments, "Randevunuz bulunmamaktadır.");
        }
    }
}
