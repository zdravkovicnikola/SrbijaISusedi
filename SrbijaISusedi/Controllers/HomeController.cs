using SrbijaISusedi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace SrbijaISusedi.Controllers
{
    public class HomeController : Controller
    {
        private static List<Zemlja> zemlje = new List<Zemlja>
        {
            new Zemlja { Naziv="Србија", GlavniGrad="Београд", BrojStanovnika="6.3мил", Povrsina="88.499км²", Himna="srbija.mp3", Slika = "srbijaaaa.jpg", Top = "60%", Left = "46%" },
            new Zemlja { Naziv="Мађарска", GlavniGrad="Будимпешта", BrojStanovnika="9.6мил", Povrsina="93.030км²", Himna="madjarska.mp3", Slika = "madjarska.jpg", Top = "2%", Left = "9%" },
            new Zemlja { Naziv="Хрватска", GlavniGrad="Загреб", BrojStanovnika="3.8мил", Povrsina="56.594км²", Himna="hrvatska.mp3", Slika = "hrvatska.png", Top = "22%", Left = "2%" },
            new Zemlja { Naziv="Босна и Херцеговина", GlavniGrad="Сарајево", BrojStanovnika="3.3мил", Povrsina="51.197км²", Himna="bih.mp3", Slika = "bosna.png", Top = "40%", Left = "5%" },
            new Zemlja { Naziv="Румунија", GlavniGrad="Букурешт", BrojStanovnika="19.0мил", Povrsina="238.397км²", Himna="rumunija.mp3", Slika = "rumunija.png", Top = "22%", Left = "70%" },
            new Zemlja { Naziv="Црна Гора", GlavniGrad="Подгорица", BrojStanovnika="0.6мил", Povrsina="13.812км²", Himna="crnagora.mp3", Slika = "crnagora.png", Top = "67%", Left = "10%" },
            new Zemlja { Naziv="Албанија", GlavniGrad="Тирана", BrojStanovnika="2.8мил", Povrsina="28.748км²", Himna="albanija.mp3", Slika = "albanija.png", Top = "82%", Left = "25%" },
            new Zemlja { Naziv = "Бугарска", GlavniGrad = "Софија", BrojStanovnika = "7.0мил", Povrsina = "110.994км²", Himna = "bugarska.mp3", Slika = "bugarska.png", Top = "65%", Left = "86%" },
            new Zemlja { Naziv = "Македонија", GlavniGrad = "Скопље", BrojStanovnika = "2.1мил", Povrsina = "25.713км²", Himna = "makedonija.mp3", Slika = "makedonija.png", Top = "84%", Left = "53%" }
        };

        public ActionResult Index()
        {
            return View(zemlje);
        }

        public ActionResult DetaljiZemlje(string naziv)
        {
            var model = zemlje.Find(z => z.Naziv == naziv);
            if (model == null) return HttpNotFound();

            return View(model);
        }
    }
}