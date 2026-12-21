using Data_Hospital_Manager.Entities;
using Hospital_Manager.Core.Interfaces;
using Hospital_Manager.ViewModels.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Hospital_Manager.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<User> signIn;
        private readonly UserManager<User> userManager;
        private readonly IHospitalService hospitalService;
        private readonly IDoctorService doctorService;
        private readonly IPatientService patientService;
        public AccountController(SignInManager<User> signIn, UserManager<User> userManager,IHospitalService hospitalService, IDoctorService doctorService, IPatientService patientService)
        {
            this.signIn = signIn;
            this.userManager = userManager;
            this.hospitalService = hospitalService;
            this.doctorService = doctorService;
            this.patientService = patientService;
        }
        private async Task PopulateRegisterDropdowns()
        {
            ViewBag.Hospitals = new SelectList(
                await hospitalService.GetAllHospitalsAsync(),
                "Id",
                "Name");
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await userManager.FindByNameAsync(model.UserName);

            if(user != null  && await userManager.IsInRoleAsync(user,"Doctor"))
            {
                var doctor = await doctorService.GetDoctorByUserIdAsync(user.Id);

                if(doctor == null || !doctor.IsAccepted)
                {
                    ModelState.AddModelError("", "Your account is not accepted yet.");
                    return View(model);
                }
            }

            var resilt = await signIn.PasswordSignInAsync(
                model.UserName,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
                );
            if (resilt.Succeeded)
            {
                return RedirectToAction("Index", "Hospital");
            }
            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            await PopulateRegisterDropdowns();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if(model.Role != "Doctor" && model.Role != "Patient")
            {
                ModelState.AddModelError("", "Invalid role selected.");
            }
            if(model.Role == "Doctor")
            {
                if (string.IsNullOrWhiteSpace(model.Specialty))
                {
                    ModelState.AddModelError("Specialty", "Choose specialty");
                }
                var hospital = await hospitalService.GetAllHospitalsAsync();
                if (!hospital.Any(h => h.Id == model.HospitalId))
                {
                    ModelState.AddModelError("HospitalId", "Choose hospital");
                }
            }
            if (!ModelState.IsValid)
            { 
                await PopulateRegisterDropdowns();
                return View(model);
            }
            var user = new User 
            { 
                Id =Guid.NewGuid(),
                UserName = model.UserName,
                FirstName = model.FirstName,
                LirstName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };
            var result = await userManager.CreateAsync(user, model.Password);
            if(result.Succeeded)
            {
                var roleRsult= await userManager.AddToRoleAsync(user, model.Role);

                if(!roleRsult.Succeeded)
                {
                  throw new Exception("Failed to assign role to user.");
                }
                if (model.Role == "Doctor")
                {
                    var doctor = new Doctor
                    {
                        UserId = user.Id,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber,
                        Specialty = model.Specialty,
                        HospitalId = model.HospitalId.Value,
                        IsAccepted = false
                    };
                    await doctorService.AddDoctorAsync(doctor);
                }
                else
                {
                    var patient = new Patient
                    {
                        UserId = user.Id,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber
                    };
                    await patientService.AddPatientAsync(patient);
                }
                return RedirectToAction("Login");
            }
            foreach(var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            await PopulateRegisterDropdowns();
            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signIn.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
