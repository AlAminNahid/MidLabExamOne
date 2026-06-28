using Microsoft.AspNetCore.Mvc;
using LabExam.Models;

namespace LabExam.Controllers;

[Route("hotel")]
public class HotelController : Controller
{
    [Route("booking")]
    [HttpPost]
    public IActionResult Booking(RegistrationModel obj)
    {
        if (ModelState.IsValid)
        {
            ViewBag.Name = obj.guestName;
            ViewBag.Email = obj.emailAddress;
            ViewBag.RoomType = obj.roomType;
            ViewBag.NumberOfNight = obj.numberNights;
            ViewBag.CheckInDate = obj.checkinDate;

            return View(obj);
        }
        return View(obj);
    }

    [Route("booking")]
    [HttpGet]
    public IActionResult Booking()
    {
        return View();
    }
}