using System.Web.Mvc;

namespace Dalupang.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return RedirectToAction("Profile", "Portfolio");
        }
    }
}