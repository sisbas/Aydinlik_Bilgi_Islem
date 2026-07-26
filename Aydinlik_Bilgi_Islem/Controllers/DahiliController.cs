using Aydinlik_Bilgi_Islem.Models.db;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Aydinlik_Bilgi_Islem.Controllers
{
    public class DahiliController : Controller
    {
        private readonly genelEntities4 _ent;

        public DahiliController()
        {
            _ent = new genelEntities4();
        }

        // GET: Dahili
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult AjaxGetJsonData()
        {
            var list = _ent.dahiliNum.ToList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _ent?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
