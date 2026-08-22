using HospitalApp.Application.Common;
using HospitalApp.Application.DTOs;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces
{
    public interface IAppointmentService
    {
        public Task<ResultBase<Appointment>> CreateAppointmentAsync(CreateAppointmentDTO createAppointmentDTO);
        public Task<ResultBase<Appointment>> GetAppointmentByIdAsync(Guid appointmentID);
        public Task<ResultBase<Appointment>> GetDoctorAppointmentsAsync(Guid doctorID);
        public Task<ResultBase<Appointment>> GetPatientAppointmentsAsync(Guid patientID);
        public Task<ResultBase<Appointment>> CancelAppointmentAsync(Guid appointmentID);

    }
}
