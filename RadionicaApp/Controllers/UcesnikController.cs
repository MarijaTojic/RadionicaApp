using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using RadionicaApp.Models;
using RadionicaApp.Services;

namespace RadionicaApp.Controllers
{
    public class UcesnikController : Controller
    {
        private bool ProveriPristup()
        {
            return Session["uloga"] != null && Session["uloga"].ToString() == "UCESNIK";
        }

        public ActionResult Index()
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            var radionice = RadionicaServis.GetSve()
                .Where(r => r.Status == "AKTIVNA" && !RadionicaServis.JePocela(r))
                .ToList();
            foreach (var r in radionice)
                ViewData["slobodna_" + r.Id] = RadionicaServis.GetBrojSlobodnihMesta(r.Id);
            return View(radionice);
        }

        public ActionResult PrijaviSeNaRadionicu(string id)
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            var km = Session["korisnik"].ToString();
            var radionica = RadionicaServis.GetById(id);

            if (radionica == null || radionica.Status != "AKTIVNA")
            {
                TempData["Greska"] = "Radionica nije dostupna.";
                return RedirectToAction("Index");
            }
            if (RadionicaServis.JePocela(radionica))
            {
                TempData["Greska"] = "Radionica je već počela.";
                return RedirectToAction("Index");
            }
            if (RadionicaServis.GetBrojSlobodnihMesta(id) <= 0)
            {
                TempData["Greska"] = "Nema slobodnih mesta.";
                return RedirectToAction("Index");
            }
            if (PrijavaServis.VecPrijavljen(km, id))
            {
                TempData["Greska"] = "Već ste prijavljeni na ovu radionicu.";
                return RedirectToAction("Index");
            }

            var prijava = new Prijava
            {
                UcesnikKorisnickoIme = km,
                RadionicaId = id
            };
            PrijavaServis.Dodaj(prijava);
            TempData["Uspeh"] = "Uspešno ste se prijavili na radionicu.";
            return RedirectToAction("MojePrijave");
        }

        public ActionResult MojePrijave(string filterNaziv = "", string filterKategorija = "",
            string filterDatum = "", string sortPolje = "", string sortSmer = "asc")
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            var km = Session["korisnik"].ToString();
            var prijave = PrijavaServis.GetByUcesnik(km);

            // Dodaj info o radionici
            var radionice = RadionicaServis.GetSve();
            var rezultat = prijave.Select(p => new
            {
                Prijava = p,
                Radionica = radionice.FirstOrDefault(r => r.Id == p.RadionicaId)
            }).Where(x => x.Radionica != null).ToList();

            // Filtriranje
            if (!string.IsNullOrEmpty(filterNaziv))
                rezultat = rezultat.Where(x => x.Radionica.Naziv.ToLower()
                    .Contains(filterNaziv.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterKategorija))
                rezultat = rezultat.Where(x => x.Radionica.Kategorija.ToLower()
                    .Contains(filterKategorija.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterDatum))
                rezultat = rezultat.Where(x => x.Radionica.DatumVremePocetka
                    .StartsWith(filterDatum)).ToList();

            // Sortiranje
            if (sortPolje == "naziv")
                rezultat = sortSmer == "asc"
                    ? rezultat.OrderBy(x => x.Radionica.Naziv).ToList()
                    : rezultat.OrderByDescending(x => x.Radionica.Naziv).ToList();
            else if (sortPolje == "kategorija")
                rezultat = sortSmer == "asc"
                    ? rezultat.OrderBy(x => x.Radionica.Kategorija).ToList()
                    : rezultat.OrderByDescending(x => x.Radionica.Kategorija).ToList();
            else if (sortPolje == "datum")
                rezultat = sortSmer == "asc"
                    ? rezultat.OrderBy(x => x.Radionica.DatumVremePocetka).ToList()
                    : rezultat.OrderByDescending(x => x.Radionica.DatumVremePocetka).ToList();

            ViewBag.Prijave = rezultat.Select(x => x.Prijava).ToList();
            ViewBag.Radionice = radionice;
            ViewBag.FilterNaziv = filterNaziv;
            ViewBag.FilterKategorija = filterKategorija;
            ViewBag.FilterDatum = filterDatum;
            ViewBag.SortPolje = sortPolje;
            ViewBag.SortSmer = sortSmer;
            return View();
        }

        public ActionResult OtkaziPrijavu(string id)
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            if (!PrijavaServis.MozeOtkazati(id))
            {
                TempData["Greska"] = "Ne možete otkazati prijavu manje od 24h pre početka radionice.";
                return RedirectToAction("MojePrijave");
            }
            PrijavaServis.Otkazi(id);
            TempData["Uspeh"] = "Prijava je otkazana.";
            return RedirectToAction("MojePrijave");
        }
    }
}