using System.Web.Mvc;
using RadionicaApp.Models;
using RadionicaApp.Services;

namespace RadionicaApp.Controllers
{
    public class AccountController : Controller
    {
        // GET: Login
        public ActionResult Login()
        {
            if (Session["korisnik"] != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public ActionResult Login(string korisnickoIme, string sifra)
        {
            // Provera administrator
            var admin = AdminServis.GetByKorisnickoIme(korisnickoIme);
            if (admin != null && admin.Sifra == sifra)
            {
                Session["korisnik"] = admin.KorisnickoIme;
                Session["uloga"] = "ADMIN";
                return RedirectToAction("Index", "Admin");
            }

            // Provera predavac
            var predavac = PredavacServis.GetByKorisnickoIme(korisnickoIme);
            if (predavac != null && predavac.Sifra == sifra)
            {
                if (predavac.StatusNaloga == "BLOKIRAN")
                {
                    ViewBag.Greska = "Vaš nalog je blokiran.";
                    return View();
                }
                Session["korisnik"] = predavac.KorisnickoIme;
                Session["uloga"] = "PREDAVAC";
                return RedirectToAction("Index", "Predavac");
            }

            // Provera ucesnik
            var ucesnik = UcesnikServis.GetByKorisnickoIme(korisnickoIme);
            if (ucesnik != null && ucesnik.Sifra == sifra)
            {
                Session["korisnik"] = ucesnik.KorisnickoIme;
                Session["uloga"] = "UCESNIK";
                return RedirectToAction("Index", "Ucesnik");
            }

            ViewBag.Greska = "Pogrešno korisničko ime ili šifra.";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        // GET: Registracija
        public ActionResult Registracija()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Registracija(Ucesnik u, string potvrda)
        {
            if (u.Sifra != potvrda)
            {
                ViewBag.Greska = "Šifre se ne poklapaju.";
                return View();
            }
            if (UcesnikServis.PostojiKorisnickoIme(u.KorisnickoIme) ||
                PredavacServis.PostojiKorisnickoIme(u.KorisnickoIme))
            {
                ViewBag.Greska = "Korisničko ime već postoji.";
                return View();
            }
            if (UcesnikServis.PostojiJMBG(u.JMBG))
            {
                ViewBag.Greska = "JMBG već postoji.";
                return View();
            }
            if (UcesnikServis.PostojiEmail(u.Email))
            {
                ViewBag.Greska = "Email već postoji.";
                return View();
            }
            if (u.JMBG.Length != 13)
            {
                ViewBag.Greska = "JMBG mora imati tačno 13 karaktera.";
                return View();
            }

            UcesnikServis.Dodaj(u);
            return RedirectToAction("Login");
        }
    }
}