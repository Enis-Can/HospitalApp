using HospitalApp.Domain.Entities;
using HospitalApp.Domain.Enums;
using HospitalApp.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Infrastructure.Persistence.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<SQLContext>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            await SeedRolesAsync(roleManager);
            if (!await context.Hospitals.AnyAsync())
                await SeedDataAsync(context, userManager);
        }
        public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles =
            {
                "Patient",
                "Doctor",
                "Manager"
            };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                }
            }
        }
        private static async Task SeedDataAsync(SQLContext context, UserManager<ApplicationUser> userManager)
        {
            // --- Cities & Districts ---
            var istanbul = new City { Name = "İstanbul" };
            var ankara = new City { Name = "Ankara" };
            await context.Cities.AddRangeAsync(istanbul, ankara);
            await context.SaveChangesAsync(); // need real CityIds before districts reference them

            var kadikoy = new District { Name = "Kadıköy", CityId = istanbul.Id };
            var sisli = new District { Name = "Şişli", CityId = istanbul.Id };
            var cankaya = new District { Name = "Çankaya", CityId = ankara.Id };
            await context.Districts.AddRangeAsync(kadikoy, sisli, cankaya);
            await context.SaveChangesAsync();

            // --- Departments ---
            var kardiyoloji = new Department { Name = "Kardiyoloji" };
            var noroloji = new Department { Name = "Nöroloji" };
            var pediatri = new Department { Name = "Pediatri" };
            var ortopedi = new Department { Name = "Ortopedi" };
            await context.Set<Department>().AddRangeAsync(kardiyoloji, noroloji, pediatri, ortopedi);

            // --- Hospitals ---
            var acme = new Hospital { Name = "Acme Genel Hastanesi", DistrictId = kadikoy.Id };
            acme.Departments.Add(kardiyoloji);
            acme.Departments.Add(noroloji);
            acme.Departments.Add(pediatri);

            var bogazici = new Hospital { Name = "Boğaziçi Tıp Merkezi", DistrictId = sisli.Id };
            bogazici.Departments.Add(kardiyoloji);
            bogazici.Departments.Add(ortopedi);

            var baskent = new Hospital { Name = "Başkent Hastanesi", DistrictId = cankaya.Id };
            baskent.Departments.Add(pediatri);
            baskent.Departments.Add(ortopedi);

            await context.Set<Hospital>().AddRangeAsync(acme, bogazici, baskent);
            await context.SaveChangesAsync(); // need real HospitalIds before doctors/managers reference them

            // --- Doctors ---
            var doctorUser1 = await CreateUserAsync(userManager, "dr.ayse@hospitalapp.com", "Doctor123!", "Doctor", null);
            var doctor1 = new Doctor { UserId = doctorUser1.Id, FullName = "Dr. Ayşe Yılmaz", HospitalId = acme.Id, DepartmentId = kardiyoloji.Id };

            var doctorUser2 = await CreateUserAsync(userManager, "dr.mehmet@hospitalapp.com", "Doctor123!", "Doctor", null);
            var doctor2 = new Doctor { UserId = doctorUser2.Id, FullName = "Dr. Mehmet Demir", HospitalId = acme.Id, DepartmentId = noroloji.Id };

            var doctorUser3 = await CreateUserAsync(userManager, "dr.zeynep@hospitalapp.com", "Doctor123!", "Doctor", null);
            var doctor3 = new Doctor { UserId = doctorUser3.Id, FullName = "Dr. Zeynep Kaya", HospitalId = bogazici.Id, DepartmentId = ortopedi.Id };

            var doctorUser4 = await CreateUserAsync(userManager, "dr.elif@hospitalapp.com", "Doctor123!", "Doctor", null);
            var doctor4 = new Doctor { UserId = doctorUser4.Id, FullName = "Dr. Elif Çelik", HospitalId = baskent.Id, DepartmentId = pediatri.Id };

            await context.Set<Doctor>().AddRangeAsync(doctor1, doctor2, doctor3, doctor4);

            // --- Manager ---
            var managerUser = await CreateUserAsync(userManager, "manager@hospitalapp.com", "Manager123!", "Manager", null);
            var manager = new Manager { UserId = managerUser.Id, FullName = "Can Öztürk", HospitalId = acme.Id };
            await context.Set<Manager>().AddAsync(manager);

            // --- Patients ---
            var patientUser1 = await CreateUserAsync(userManager, "patient1@hospitalapp.com", "Patient123!", "Patient", "+905551112233");
            var patient1 = new Patient { UserId = patientUser1.Id, FullName = "Elif Şahin", DateOfBirth = new DateTime(1990, 5, 12) };

            var patientUser2 = await CreateUserAsync(userManager, "patient2@hospitalapp.com", "Patient123!", "Patient", "+905553334455");
            var patient2 = new Patient { UserId = patientUser2.Id, FullName = "Burak Aydın", DateOfBirth = new DateTime(1985, 11, 30) };

            await context.Set<Patient>().AddRangeAsync(patient1, patient2);
            await context.SaveChangesAsync(); // need real PatientIds/DoctorIds before appointments reference them

            // --- Appointments ---
            var appointment1 = new Appointment
            {
                PatientId = patient1.Id,
                DoctorId = doctor1.Id,
                HospitalId = doctor1.HospitalId,
                DepartmentId = doctor1.DepartmentId,
                Date = DateTime.Today.AddDays(1).AddHours(10),
                Duration = 30,
                Status = AppointmentStatus.Confirmed,
                Notes = "Rutin kontrol"
            };
            var appointment2 = new Appointment
            {
                PatientId = patient2.Id,
                DoctorId = doctor2.Id,
                HospitalId = doctor2.HospitalId,
                DepartmentId = doctor2.DepartmentId,
                Date = DateTime.Today.AddDays(2).AddHours(14),
                Duration = 45,
                Status = AppointmentStatus.Pending
            };
            await context.Set<Appointment>().AddRangeAsync(appointment1, appointment2);
            await context.SaveChangesAsync();
        }

        private static async Task<ApplicationUser> CreateUserAsync(UserManager<ApplicationUser> userManager, string email, string password, string role, string? phoneNumber)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing != null) return existing;

            var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, PhoneNumber = phoneNumber };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new Exception($"Failed to create user {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");

            await userManager.AddToRoleAsync(user, role);
            return user;
        }
    }
}
