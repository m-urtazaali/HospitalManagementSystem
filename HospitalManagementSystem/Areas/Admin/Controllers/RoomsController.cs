using Hospital.Services;
using Hospital.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Room.Web.Areas.Admin.Controllers
{
    [Area("Admin")] 
    public class RoomsController : Controller
    {
        private IRoomService _roomservice;
        private IHospitalInfo _hospitalService;

        public RoomsController(IRoomService roomService, IHospitalInfo hospitalService)
        {
            _roomservice = roomService;
            _hospitalService = hospitalService;
        }

        public IActionResult Index(int pageNumber = 1, int pageSize = 10)
        {
            return View(_roomservice.GetAll(pageNumber, pageSize));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.hospital = new SelectList(_hospitalService.GetAll(1,10).Data, "Id", "Name");
            var viewModel = _roomservice.GetRoomById(id);
            return View(viewModel);
        }
        [HttpPost]
        public IActionResult Edit(RoomViewModel vm)
        {
            _roomservice.UpdateRoom(vm);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.hospital = new SelectList(_hospitalService.GetAll(1, 10).Data, "Id", "Name");
            return View();
        }
        [HttpPost]
        public IActionResult Create(RoomViewModel vm)
        {
            _roomservice.InsertRoom(vm);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            _roomservice.DeleteRoom(id);
            return RedirectToAction("Index");
        }
    }
}
