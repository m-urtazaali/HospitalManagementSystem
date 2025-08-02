using Hospital.Models;
using Hospital.Services;
using Hospital.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
//using System.Web.Mvc;

namespace Hospital.Web.Areas.Doctor.Controllers
{
    [Area("Doctor")]
    public class DoctorsController : Controller
    {
        private IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        public IActionResult Index(int PageNumber = 1, int PageSize = 10)
        {
            return View(_doctorService.GetAll(PageNumber,PageSize));
        }
        [HttpGet]
        public IActionResult AddTiming() 
        {
            Timing timing = new Timing();
            List<SelectListItem> morningShiftStart = new List<SelectListItem>();
            List<SelectListItem> morningShiftEnd = new List<SelectListItem>();
            List<SelectListItem> AfternoonShiftStart = new List<SelectListItem>();
            List<SelectListItem> AfternoonShiftEnd = new List<SelectListItem>();

            for (int i = 1; i <= 11; i++) {
            morningShiftStart.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString() });
            }
            for (int i = 1; i <= 13; i++) {
                morningShiftEnd.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString() });
            }
            for (int i = 13; i <= 16; i++) {
                AfternoonShiftStart.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString() });
            }
            for (int i = 13; i <= 18; i++) {
                AfternoonShiftEnd.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString() });
            }
            ViewBag.morningStart = new SelectList(morningShiftStart, "Value", "Text");
            ViewBag.morningEnd = new SelectList(morningShiftEnd, "Value", "Text");
            ViewBag.afternoonStart = new SelectList(AfternoonShiftStart, "Value", "Text");
            ViewBag.afternoonEnd = new SelectList(AfternoonShiftEnd, "Value", "Text");
            TimingViewModel vm = new TimingViewModel();
            vm.ScheduleDate = DateTime.Now;
            vm.ScheduleDate = vm.ScheduleDate.AddDays(1);


            return View(vm);
        }
        [HttpPost]
        public IActionResult AddTiming(TimingViewModel tm) 
        {
            var ClaimsIdentity = (ClaimsIdentity)User.Identity;
            var Claims = ClaimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (Claims != null)
            {
                tm.Doctor.Id = Claims.Value;
            _doctorService.AddTiming(tm);
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int Id)
        {
            var viewmodel = _doctorService.GetTimingById(Id);
            return View(viewmodel);
        }

        [HttpPost]
        public IActionResult Edit(TimingViewModel tm)
        {
            _doctorService.UpdateTiming(tm);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int Id) { 
            _doctorService.DeleteTiming(Id);
            return RedirectToAction("Index");
        }
    }
}
