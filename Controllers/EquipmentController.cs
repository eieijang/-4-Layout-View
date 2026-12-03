using EquipmentLoan.Models;
using EquipmentLoan.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentLoan.Controllers;

public class EquipmentController : Controller
{
    private static readonly List<Equipment> _items = new()
    {
        new() { Id = 1, Name = "โน้ตบุ๊ก Dell Latitude", CategoryName = "คอมพิวเตอร์" },
        new() { Id = 2, Name = "โปรเจกเตอร์ Epson", CategoryName = "โสตทัศน์", IsAvailable = false },
        new() { Id = 3, Name = "Arduino Uno", CategoryName = "ไมโครคอนโทรลเลอร์" },
    };

    // GET /Equipment หรือ /Equipment/Index
    public IActionResult Index()
    {
        ViewData["Title"] = "รายการอุปกรณ์";
        var vm = new EquipmentListViewModel { Items = _items };
        return View(vm);
    }

    // GET /equipment/5
    [Route("equipment/{id:int}")]
    public IActionResult Details(int id)
    {
        if (id <= 0) return NotFound();
        return Content($"รายละเอียดอุปกรณ์รหัส {id}");
    }

    // GET /Equipment/Search?keyword=arduino
    public IActionResult Search(string? keyword)
    {
        return Json(new { keyword, resultCount = 0 });
    }

    // GET /Equipment/GoHome
    public IActionResult GoHome()
    {
        return RedirectToAction("Index", "Home");
    }
}
