using System.Web.Mvc;

namespace RadionicaApp.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            if (Session["uloga"] == null)
                return RedirectToAction("Login", "Account");
            if (Session["uloga"].ToString() == "ADMIN")
                return RedirectToAction("Index", "Admin");
            if (Session["uloga"].ToString() == "PREDAVAC")
                return RedirectToAction("Index", "Predavac");
            return RedirectToAction("Index", "Ucesnik");
        }
    }
}