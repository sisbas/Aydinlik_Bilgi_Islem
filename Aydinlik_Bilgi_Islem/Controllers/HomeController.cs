using Aydinlik_Bilgi_Islem.Models.db;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Web.Mvc;

namespace Aydinlik_Bilgi_Islem.Controllers
{
    public class HomeController : Controller
    {
        private readonly genelEntities4 _ent;

        public HomeController()
        {
            _ent = new genelEntities4();
        }

        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(GenelBilgi usr)
        {
            if (!ModelState.IsValid)
            {
                return View(usr);
            }

            try
            {
                usr.ipAdres = GetIpAddress();
                usr.macAdres = GetMacAddress();
                usr.dateTime = DateTime.Now;
                _ent.GenelBilgi.Add(usr);
                _ent.SaveChanges();
                SendEmail();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Bir hata oluştu: " + ex.Message;
                return View(usr);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public ActionResult DataEdit()
        {
            return View();
        }

        private void SendEmail()
        {
            var fromAddress = "sisemih@gmail.com";
            var toAddress = "sisbas@yahoo.com";
            const string subject = "Aydinlik Bilgi Islem";
            var body = $"Bir şikayet mesajı ulaşmıştır\n{GetIpAddress()}\n{GetMacAddress()}";

            using (var message = new MailMessage(fromAddress, toAddress, subject, body))
            using (var smtpClient = new SmtpClient("smtp.gmail.com", 587))
            {
                smtpClient.EnableSsl = true;
                smtpClient.Credentials = new NetworkCredential(fromAddress, "Fifediojo179355.Asu");
                smtpClient.Send(message);
            }
        }

        private string GetIpAddress()
        {
            string hostName = Dns.GetHostName();
            return Dns.GetHostByName(hostName).AddressList[0].ToString();
        }

        private string GetMacAddress()
        {
            NetworkInterface[] nif = NetworkInterface.GetAllNetworkInterfaces();
            foreach (NetworkInterface adapter in nif)
            {
                IPInterfaceProperties ipproperties = adapter.GetIPProperties();
                if (ipproperties.UnicastAddresses.Any(ip => ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork))
                {
                    return adapter.GetPhysicalAddress().ToString();
                }
            }
            return string.Empty;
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
