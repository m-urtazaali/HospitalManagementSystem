using Hospital.Services;
using Hospital.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Hospital.Web.Areas.Admin.Controllers
{
    [Area("Admin")] 
    public class ContactsController : Controller
    {
        private IHospitalInfo _hospitalInfo;
        private IContactService _Contactservice;

        public ContactsController(IContactService ContactService, IHospitalInfo hospitalInfo)
        {
            _Contactservice = ContactService;
            _hospitalInfo = hospitalInfo;
        }

        public IActionResult Index(int pageNumber = 1, int pageSize = 10)
        {
            return View(_Contactservice.GetAll(pageNumber, pageSize));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.hospital = new SelectList(_hospitalInfo.GetAll(1, 10).Data, "Id", "Name");
            var viewModel = _Contactservice.GetContactById(id);
            return View(viewModel);
        }
        [HttpPost]
        public IActionResult Edit(ContactViewModel vm)
        {
            _Contactservice.UpdateContact(vm);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.hospital = new SelectList(_hospitalInfo.GetAll(1, 10).Data, "Id", "Name");
            return View();
        }
        [HttpPost]
        public IActionResult Create(ContactViewModel vm)
        {
            _Contactservice.InsertContact(vm);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            _Contactservice.DeleteContact(id);
            return RedirectToAction("Index");
        }
    }
}
