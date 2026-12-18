using Data_Hospital_Manager;
using Data_Hospital_Manager.Entities;
using Hospital_Manager.Core.Interfaces;
using Hospital_Manager.ViewModels.Doctor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Manager.Controllers
{
    [Authorize]
    public class DoctorController : Controller
    {
        private readonly IHospitalService hospitalserv;
        private readonly IDoctorService doctorserv;
        public DoctorController(IHospitalService hospitalserv, IDoctorService doctorserv)
        {
            this.hospitalserv = hospitalserv;
            this.doctorserv = doctorserv;
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var doctors = await doctorserv.GetAllDoctorsAsync();

            var model = new List<DoctorIndexViewModel>();

            foreach (var doctor in doctors)
            {
                model.Add(new DoctorIndexViewModel
                {
                    Id = doctor.Id,
                    FirstName = doctor.FirstName,
                    LastName = doctor.LastName,
                    Specialty = doctor.Specialty,
                    HospitalName = doctor.Hospital.Name
                });
            }

            return View(model);
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetFilteredDoctors(string? search,
            string? specialty,
            string? sortOrder)
        {
            var doctors = await doctorserv.GetAllDoctorsAsync(search, specialty,sortOrder);
            var result = doctors.Select(d => new
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                Specialty = d.Specialty,
                hospitalname = d.Hospital.Name
            }).ToList();

            return Json(result);
        }
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var doctor = await doctorserv.GetDoctorDetailAsync(id);

            if (doctor == null)
            {
                return NotFound();
            }
            List<string> patients = new List<string>();

            if(User.IsInRole("Admin") || User.IsInRole("Doctor"))
            {
                patients = doctor.DoctorPatients.Select(dp => dp.Patient.FirstName + " " + dp.Patient.LastName).ToList();
            }
            var model = new DoctorDetailsViewModel
            {
                Id = doctor.Id,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                Specialty = doctor.Specialty,
                Email = doctor.Email,
                PhoneNumber = doctor.PhoneNumber,
                HospitalName = doctor.Hospital.Name,
                Patients = patients
            };

            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Hospitals = new SelectList(
            await hospitalserv.GetAllHospitalsAsync(),
             "Id",
            "Name");

            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(DoctorCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var doctor = new Doctor
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Specialty = model.Specialty,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    IsAccepted = true,
                    HospitalId = model.HospitalId
                };

                doctorserv.AddDoctorAsync(doctor);

                return RedirectToAction(nameof(Index));
            }
            //Вземи болниците от БД и ги сложи във ViewBag.Hospitals.
                        ViewBag.Hospitals = new SelectList(
               await hospitalserv.GetAllHospitalsAsync(),
             "Id",
            "Name");

            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await doctorserv.GetDoctorByIdAsync(id);

            if (doctor == null)
            {
                return NotFound();
            }

            var model = new DoctorEditViewModel
            {
                Id = doctor.Id,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                Specialty = doctor.Specialty,
                Email = doctor.Email,
                PhoneNumber = doctor.PhoneNumber,
                HospitalId = doctor.HospitalId
            };

            ViewBag.Hospitals = new SelectList(
                     await hospitalserv.GetAllHospitalsAsync(),
             "Id",
            "Name");

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, DoctorEditViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var doctor = await doctorserv.GetDoctorByIdAsync(id);

                if (doctor == null)
                {
                    return NotFound();
                }

                doctor.FirstName = model.FirstName;
                doctor.LastName = model.LastName;
                doctor.Specialty = model.Specialty;
                doctor.Email = model.Email;
                doctor.PhoneNumber = model.PhoneNumber;
                doctor.HospitalId = model.HospitalId;

                await doctorserv.UpdateDoctorAsync(doctor);

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Hospitals = new SelectList(
                  await hospitalserv.GetAllHospitalsAsync(),
             "Id",
            "Name");

            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await doctorserv.GetDoctorByIdAsync(id);

            if (doctor == null)
            {
                return NotFound();
            }

            var model = new DoctorDeleteViewModel
            {
                Id = doctor.Id,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName
            };

            return View(model);
        }

        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await doctorserv.GetDoctorByIdAsync(id);

            if (doctor != null)
            {
                await doctorserv.DeleteDoctorAsync(id);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

