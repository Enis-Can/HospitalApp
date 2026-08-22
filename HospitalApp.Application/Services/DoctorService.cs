using HospitalApp.Application.Common;
using HospitalApp.Application.Interfaces;
using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Services
{
    public class DoctorService(IDoctorRepository doctorRepository) : IDoctorService
    {
        public IDoctorRepository DoctorRepository = doctorRepository;
        public async Task<ResultBase<Doctor>> ListDoctorsByCityAsync(string city, Guid departmentID)
        {
            var doctors = await DoctorRepository.GetAllAsync(d=>d.DepartmentID == departmentID && d.Hospital.City == city);
            return ResultBase<Doctor>.FromResults(doctors,"Seçili ilde, istenilen bölüme ait bir doktor bulunamadı.");
        }

        public async Task<ResultBase<Doctor>> ListDoctorsByDistrictAsync(string district, Guid departmentID)
        {
            var doctors = await DoctorRepository.GetAllAsync(d => d.DepartmentID == departmentID && d.Hospital.District == district);
            return ResultBase<Doctor>.FromResults(doctors, "Seçili ilçede, istenilen bölüme ait bir doktor bulunamadı.");
        }

        public async Task<ResultBase<Doctor>> ListDoctorsByHospitalAsync(Guid hospitalID, Guid departmentID)
        {
            var doctors = await DoctorRepository.GetAllAsync(d => d.DepartmentID == departmentID && d.HospitalID == hospitalID);
            return ResultBase<Doctor>.FromResults(doctors, "Seçili hastanede, istenilen bölüme ait bir doktor bulunamadı.");
        }
    }
}
