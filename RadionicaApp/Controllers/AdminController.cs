using System.Linq;
using System.Web.Mvc;
using RadionicaApp.Models;
using RadionicaApp.Services;

namespace RadionicaApp.Controllers
{
    public class AdminController : Controller
    {
        private bool ProveriPristup()
        {
            return Session["uloga"] != null && Session["uloga"].ToString() == "ADMIN";
        }

        public ActionResult Index(string sortPolje = "", string sortSmer = "asc",
            string filterJMBG = "", string filterIme = "", string filterPrezime = "",
            string filterDatum = "", string filterEmail = "", string filterOblast = "",
            string filterStatus = "")
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            var predavaci = PredavacServis.GetSvi();

            // Filtriranje
            if (!string.IsNullOrEmpty(filterJMBG))
                predavaci = predavaci.Where(p => p.JMBG.Contains(filterJMBG)).ToList();
            if (!string.IsNullOrEmpty(filterIme))
                predavaci = predavaci.Where(p => p.Ime.ToLower()
                    .Contains(filterIme.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterPrezime))
                predavaci = predavaci.Where(p => p.Prezime.ToLower()
                    .Contains(filterPrezime.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterDatum))
                predavaci = predavaci.Where(p => p.DatumRodjenja
                    .Contains(filterDatum)).ToList();
            if (!string.IsNullOrEmpty(filterEmail))
                predavaci = predavaci.Where(p => p.Email.ToLower()
                    .Contains(filterEmail.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterOblast))
                predavaci = predavaci.Where(p => p.OblastEkspertize.ToLower()
                    .Contains(filterOblast.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterStatus))
                predavaci = predavaci.Where(p => p.StatusNaloga == filterStatus).ToList();

            // Sortiranje
            if (sortPolje == "jmbg")
                predavaci = sortSmer == "asc"
                    ? predavaci.OrderBy(p => p.JMBG).ToList()
                    : predavaci.OrderByDescending(p => p.JMBG).ToList();
            else if (sortPolje == "ime")
                predavaci = sortSmer == "asc"
                    ? predavaci.OrderBy(p => p.Ime).ToList()
                    : predavaci.OrderByDescending(p => p.Ime).ToList();
            else if (sortPolje == "prezime")
                predavaci = sortSmer == "asc"
                    ? predavaci.OrderBy(p => p.Prezime).ToList()
                    : predavaci.OrderByDescending(p => p.Prezime).ToList();
            else if (sortPolje == "datum")
                predavaci = sortSmer == "asc"
                    ? predavaci.OrderBy(p => p.DatumRodjenja).ToList()
                    : predavaci.OrderByDescending(p => p.DatumRodjenja).ToList();
            else if (sortPolje == "email")
                predavaci = sortSmer == "asc"
                    ? predavaci.OrderBy(p => p.Email).ToList()
                    : predavaci.OrderByDescending(p => p.Email).ToList();
            else if (sortPolje == "oblast")
                predavaci = sortSmer == "asc"
                    ? predavaci.OrderBy(p => p.OblastEkspertize).ToList()
                    : predavaci.OrderByDescending(p => p.OblastEkspertize).ToList();
            else if (sortPolje == "status")
                predavaci = sortSmer == "asc"
                    ? predavaci.OrderBy(p => p.StatusNaloga).ToList()
                    : predavaci.OrderByDescending(p => p.StatusNaloga).ToList();

            ViewBag.SortPolje = sortPolje;
            ViewBag.SortSmer = sortSmer;
            ViewBag.FilterJMBG = filterJMBG;
            ViewBag.FilterIme = filterIme;
            ViewBag.FilterPrezime = filterPrezime;
            ViewBag.FilterDatum = filterDatum;
            ViewBag.FilterEmail = filterEmail;
            ViewBag.FilterOblast = filterOblast;
            ViewBag.FilterStatus = filterStatus;
            return View(predavaci);
        }

        public ActionResult NapraviPredavaca()
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public ActionResult NapraviPredavaca(Predavac p)
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            if (PredavacServis.PostojiKorisnickoIme(p.KorisnickoIme) ||
                UcesnikServis.PostojiKorisnickoIme(p.KorisnickoIme))
            {
                ViewBag.Greska = "Korisničko ime već postoji.";
                return View(p);
            }
            if (PredavacServis.PostojiJMBG(p.JMBG))
            {
                ViewBag.Greska = "JMBG već postoji.";
                return View(p);
            }
            if (PredavacServis.PostojiEmail(p.Email))
            {
                ViewBag.Greska = "Email već postoji.";
                return View(p);
            }
            if (p.JMBG.Length != 13)
            {
                ViewBag.Greska = "JMBG mora imati tačno 13 karaktera.";
                return View(p);
            }
            p.StatusNaloga = "AKTIVAN";
            PredavacServis.Dodaj(p);
            TempData["Uspeh"] = "Predavač je uspešno kreiran.";
            return RedirectToAction("Index");
        }

        public ActionResult UrediPredavaca(string km)
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            var predavac = PredavacServis.GetByKorisnickoIme(km);
            if (predavac == null) return RedirectToAction("Index");
            return View(predavac);
        }

        [HttpPost]
        public ActionResult UrediPredavaca(Predavac izmenjen)
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            if (PredavacServis.PostojiEmail(izmenjen.Email, izmenjen.KorisnickoIme))
            {
                ViewBag.Greska = "Email već postoji.";
                return View(izmenjen);
            }
            var lista = PredavacServis.GetSvi();
            var predavac = lista.FirstOrDefault(p => p.KorisnickoIme == izmenjen.KorisnickoIme);
            if (predavac != null)
            {
                predavac.Sifra = izmenjen.Sifra;
                predavac.Ime = izmenjen.Ime;
                predavac.Prezime = izmenjen.Prezime;
                predavac.DatumRodjenja = izmenjen.DatumRodjenja;
                predavac.Email = izmenjen.Email;
                predavac.OblastEkspertize = izmenjen.OblastEkspertize;
                PredavacServis.Sacuvaj(lista);
            }
            TempData["Uspeh"] = "Predavač je uspešno ažuriran.";
            return RedirectToAction("Index");
        }

        public ActionResult BlokirajPredavaca(string km)
        {
            if (!ProveriPristup()) return RedirectToAction("Login", "Account");
            var lista = PredavacServis.GetSvi();
            var predavac = lista.FirstOrDefault(p => p.KorisnickoIme == km);
            if (predavac != null)
            {
                predavac.StatusNaloga = "BLOKIRAN";
                PredavacServis.Sacuvaj(lista);
                RadionicaServis.ObrisiZaPredavaca(km);
            }
            TempData["Uspeh"] = "Predavač je blokiran i sve njegove radionice su obrisane.";
            return RedirectToAction("Index");
        }
    }
}