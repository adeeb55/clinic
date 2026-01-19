using Clinic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Controllers
{
    public class PatientController : Controller
    {
        private readonly ClinicContext context;

        public PatientController(ClinicContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("patientId") != null)
                return RedirectToAction("Welcome");

            return View();
        }

        [HttpPost]
        public IActionResult Login(string name, string password)
        {
            Patient? p = context.Patients
                .FirstOrDefault(p => p.Name == name && p.Password == password);

            if (p != null)
            {
                HttpContext.Session.SetInt32("patientId", p.PatientId);
                return View("Welcome", p);
            }
            else
            {
                ViewBag.Error = "Invalid credentials";
                return View("Login");
            }
        }

        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Signup(Patient patient)
        {
            if (ModelState.IsValid)
            {
                context.Patients.Add(patient);
                context.SaveChanges();
                return RedirectToAction("Login");
            }

            return View(patient);
        }

        public IActionResult Appointments(string searchKey)
        {
            List<Appointment> appointments;

            if (string.IsNullOrEmpty(searchKey))
                appointments = context.Appointments.ToList();
            else
                appointments = context.Appointments
                    .Where(a => a.Title.Contains(searchKey))
                    .ToList();

            return View(appointments);
        }

        [HttpPost]
        public IActionResult BookAppointment(int appointmentId)
        {
            int? patientId = HttpContext.Session.GetInt32("patientId");

            if (patientId != null)
            {
                Booking b = new Booking
                {
                    PatientId = patientId.Value,
                    AppointmentId = appointmentId
                };

                context.Bookings.Add(b);
                context.SaveChanges();

                ViewBag.SuccessId = appointmentId;
            }

            var allAppointments = context.Appointments.ToList();
            return View("Appointments", allAppointments);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (HttpContext.Session.GetInt32("patientId") == null)
                return RedirectToAction("Welcome", "Patient");

            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string newPass)
        {
            int? id = HttpContext.Session.GetInt32("patientId");

            if (id != null)
            {
                Patient? p = context.Patients.Find(id);
                if (p != null)
                {
                    p.Password = newPass;
                    context.Patients.Update(p);
                    context.SaveChanges();
                }
            }

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Welcome()
        {
            int? patientId = HttpContext.Session.GetInt32("patientId");
            if (patientId == null) return RedirectToAction("Login");

            Patient? p = context.Patients.Find(patientId);
            return View(p);
        }

        [HttpGet]
        public IActionResult EditProfile()
        {
            int? id = HttpContext.Session.GetInt32("patientId");
            if (id == null)
                return RedirectToAction("Login");

            Patient? p = context.Patients.Find(id);
            return View(p);
        }

        [HttpPost]
        public IActionResult EditProfile(Patient updatedPatient)
        {
            int? id = HttpContext.Session.GetInt32("patientId");
            if (id == null)
                return RedirectToAction("Login");

            Patient? p = context.Patients.Find(id);
            if (p != null)
            {
                p.Name = updatedPatient.Name;
                p.Email = updatedPatient.Email;
                p.Phone = updatedPatient.Phone;

                context.SaveChanges();
            }

            return RedirectToAction("Welcome");
        }

        [HttpGet]
        public IActionResult DeleteAccount()
        {
            int? id = HttpContext.Session.GetInt32("patientId");
            if (id == null)
                return RedirectToAction("Login");

            Patient? p = context.Patients.Find(id);
            return View(p);
        }

        [HttpPost]
        public IActionResult DeleteAccountConfirmed()
        {
            int? id = HttpContext.Session.GetInt32("patientId");
            if (id == null)
                return RedirectToAction("Login");

            Patient? p = context.Patients.Find(id);
            if (p != null)
            {
                context.Patients.Remove(p);
                context.SaveChanges();
                HttpContext.Session.Clear();
            }

            return RedirectToAction("Index", "Home");
        }


    }
}