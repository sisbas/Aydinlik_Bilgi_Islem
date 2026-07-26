using Aydinlik_Bilgi_Islem.Models.db;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using System.Web.Security;

namespace Aydinlik_Bilgi_Islem.Controllers
{
    [Authorize]
    public class AdministratorController : Controller
    {
        private readonly genelEntities4 _db;

        public AdministratorController()
        {
            _db = new genelEntities4();
        }

        // GET: Administrator
        public ActionResult Index()
        {
            return View(_db.GenelBilgi.ToList());
        }

        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Admin usr)
        {
            if (!ModelState.IsValid)
            {
                return View(usr);
            }

            try
            {
                var admin = _db.Admin.FirstOrDefault();
                if (admin != null && VerifyPassword(usr.password, admin.password))
                {
                    FormsAuthentication.SetAuthCookie(admin.user, false);
                    return RedirectToAction("Index");
                }

                TempData["ErrorMessage"] = "Kullanıcı adı veya şifre hatalı.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Bir hata oluştu. Lütfen tekrar deneyin.";
            }

            return View(usr);
        }

        private bool VerifyPassword(string inputPassword, string storedPassword)
        {
            // TODO: Implement proper password hashing (e.g., bcrypt, PBKDF2)
            // For now, using simple comparison - should be replaced with secure hashing
            return inputPassword == storedPassword;
        }

        // GET: Administrator/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var genelBilgi = _db.GenelBilgi.Find(id);
            if (genelBilgi == null)
            {
                return HttpNotFound();
            }

            return View(genelBilgi);
        }

        // GET: Administrator/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Administrator/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id,ad,islemYapildimi,sikayet,ipAdres,macAdres,dateTime")] GenelBilgi genelBilgi)
        {
            if (ModelState.IsValid)
            {
                genelBilgi.dateTime = DateTime.Now;
                _db.GenelBilgi.Add(genelBilgi);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(genelBilgi);
        }

        // GET: Administrator/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var genelBilgi = _db.GenelBilgi.Find(id);
            if (genelBilgi == null)
            {
                return HttpNotFound();
            }

            return View(genelBilgi);
        }

        // POST: Administrator/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id,ad,islemYapildimi,sikayet,ipAdres,macAdres,dateTime")] GenelBilgi genelBilgi)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _db.Entry(genelBilgi).State = EntityState.Modified;
                    _db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_db.GenelBilgi.Any(e => e.id == genelBilgi.id))
                    {
                        return HttpNotFound();
                    }
                    throw;
                }
            }

            return View(genelBilgi);
        }

        // GET: Administrator/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var genelBilgi = _db.GenelBilgi.Find(id);
            if (genelBilgi == null)
            {
                return HttpNotFound();
            }

            return View(genelBilgi);
        }

        // POST: Administrator/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long id)
        {
            var genelBilgi = _db.GenelBilgi.Find(id);
            if (genelBilgi != null)
            {
                _db.GenelBilgi.Remove(genelBilgi);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
