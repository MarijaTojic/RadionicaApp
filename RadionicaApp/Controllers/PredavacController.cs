using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using RadionicaApp.Models;
using RadionicaApp.Services;

namespace RadionicaApp.Controllers
{
    public class PredavacController : Controller
    {
        private bool ProveriPristup()
        {
            return Session["uloga"] != null && Session["uloga"].ToString() == "PREDAVAC";
        }

        public ActionResult Index()
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            var km = Session["korisnik"].ToString();
            var radionice = RadionicaServis.GetByPredavac(km);
            foreach (var r in radionice)
                ViewData["slobodna_" + r.Id] = RadionicaServis.GetBrojSlobodnihMesta(r.Id);
            return View(radionice);
        }

        public ActionResult NapraviRadionicu()
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public ActionResult NapraviRadionicu(Radionica r)
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            var km = Session["korisnik"].ToString();

            DateTime pocetak;
            if (!DateTime.TryParseExact(r.DatumVremePocetka, "dd/MM/yyyy HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out pocetak))
            {
                ViewBag.Greska = "Neispravan format datuma. Koristite dd/MM/yyyy HH:mm";
                return View(r);
            }
            if (pocetak <= DateTime.Now)
            {
                ViewBag.Greska = "Datum i vreme početka ne mogu biti u prošlosti.";
                return View(r);
            }

            r.PredavacKorisnickoIme = km;
            r.Status = "AKTIVNA";
            RadionicaServis.Dodaj(r);
            TempData["Uspeh"] = "Radionica je uspešno kreirana.";
            return RedirectToAction("Index");
        }

        public ActionResult ObrisiRadionicu(string id)
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            var km = Session["korisnik"].ToString();
            var radionica = RadionicaServis.GetById(id);
            if (radionica == null || radionica.PredavacKorisnickoIme != km)
            {
                TempData["Greska"] = "Nemate pristup ovoj radionici.";
                return RedirectToAction("Index");
            }
            RadionicaServis.Obrisi(id);
            TempData["Uspeh"] = "Radionica je obrisana.";
            return RedirectToAction("Index");
        }

        public ActionResult PregledPrijava(string radionicaId, string sortPolje = "",
            string sortSmer = "asc", string filterJMBG = "", string filterIme = "",
            string filterPrezime = "", string filterStatus = "")
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            var km = Session["korisnik"].ToString();
            var radionica = RadionicaServis.GetById(radionicaId);
            if (radionica == null || radionica.PredavacKorisnickoIme != km)
                return RedirectToAction("Index");

            var prijave = PrijavaServis.GetAktivneByRadionica(radionicaId);
            var uczesnici = UcesnikServis.GetSvi();

            var rezultat = prijave.Select(p => new
            {
                Prijava = p,
                Ucesnik = uczesnici.FirstOrDefault(u => u.KorisnickoIme == p.UcesnikKorisnickoIme)
            }).Where(x => x.Ucesnik != null).ToList();

            // Filtriranje
            if (!string.IsNullOrEmpty(filterJMBG))
                rezultat = rezultat.Where(x => x.Ucesnik.JMBG.Contains(filterJMBG)).ToList();
            if (!string.IsNullOrEmpty(filterIme))
                rezultat = rezultat.Where(x => x.Ucesnik.Ime.ToLower()
                    .Contains(filterIme.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterPrezime))
                rezultat = rezultat.Where(x => x.Ucesnik.Prezime.ToLower()
                    .Contains(filterPrezime.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterStatus))
                rezultat = rezultat.Where(x => x.Prijava.Status == filterStatus).ToList();

            // Sortiranje
            if (sortPolje == "jmbg")
                rezultat = sortSmer == "asc"
                    ? rezultat.OrderBy(x => x.Ucesnik.JMBG).ToList()
                    : rezultat.OrderByDescending(x => x.Ucesnik.JMBG).ToList();
            else if (sortPolje == "ime")
                rezultat = sortSmer == "asc"
                    ? rezultat.OrderBy(x => x.Ucesnik.Ime).ToList()
                    : rezultat.OrderByDescending(x => x.Ucesnik.Ime).ToList();
            else if (sortPolje == "prezime")
                rezultat = sortSmer == "asc"
                    ? rezultat.OrderBy(x => x.Ucesnik.Prezime).ToList()
                    : rezultat.OrderByDescending(x => x.Ucesnik.Prezime).ToList();
            else if (sortPolje == "status")
                rezultat = sortSmer == "asc"
                    ? rezultat.OrderBy(x => x.Prijava.Status).ToList()
                    : rezultat.OrderByDescending(x => x.Prijava.Status).ToList();

            ViewBag.Radionica = radionica;
            ViewBag.Prijave = rezultat.Select(x => x.Prijava).ToList();
            ViewBag.Uczesnici = uczesnici;
            ViewBag.SortPolje = sortPolje;
            ViewBag.SortSmer = sortSmer;
            ViewBag.FilterJMBG = filterJMBG;
            ViewBag.FilterIme = filterIme;
            ViewBag.FilterPrezime = filterPrezime;
            ViewBag.FilterStatus = filterStatus;
            return View();
        }
    }
}