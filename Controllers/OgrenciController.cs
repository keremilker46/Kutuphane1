using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Kutuphane1.Models;

namespace Kutuphane1.Controllers;

public class OgrenciController : Controller
{
    private readonly ILogger<OgrenciController> _logger;

    public OgrenciController(ILogger<OgrenciController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {

        if (VeriTabani.Ogrenciler.Count == 0)
        {
        var ogrenciler = new List<Ogrenci>
        {
            new Ogrenci { Id = 1, Ad = "Ahmet", Soyad = "Yılmaz", Sinif = "10A", BolumAdi = "Matematik" },
            new Ogrenci { Id = 2, Ad = "Ayşe", Soyad = "Demir", Sinif = "11B", BolumAdi = "Fen Bilimleri" },
            new Ogrenci { Id = 3, Ad = "Mehmet", Soyad = "Kara", Sinif = "12C", BolumAdi = "Sosyal Bilgiler" }
        };
        VeriTabani.Ogrenciler.AddRange(ogrenciler);
        }
        
        return View(VeriTabani.Ogrenciler);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }


    [HttpPost]
    public IActionResult Ekle(Ogrenci ogrenci)
    {
        VeriTabani.Ogrenciler.Add(ogrenci);
        return RedirectToAction("Index");
    }


    public IActionResult Sil(int id)
    {
        var ogrenci = VeriTabani.Ogrenciler.FirstOrDefault(o => o.Id == id);
        if (ogrenci != null)
        {
            VeriTabani.Ogrenciler.Remove(ogrenci);
        }
        return RedirectToAction("Index");
    }

}
