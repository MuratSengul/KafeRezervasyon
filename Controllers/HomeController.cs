using System.Linq;
using System.Web;
using System.Collections.Generic;
using KAFEREZERVASYON.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using KAFEREZERVASYON.Models.Siniflar;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata;
using System.ComponentModel.DataAnnotations;
using KAFEREZERVASYON.Models.Siniflar.Siniflar;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using Sitecore.FakeDb;
using System.Net;
using Microsoft.AspNet.Identity;
using SendGrid.Helpers.Mail;
using GSF.Net.Smtp;
using System.Net.Mail;
namespace KAFEREZERVASYON.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger _logger;
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        Context c = new Context();
        private object db;

        public IActionResult Anasayfa()
        {
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            ViewModel vm = new ViewModel();
            vm.Admin = admin;
            return View(vm);
        }

        [Route("hizmetlerimiz")]
        public IActionResult Hizmetlerimiz()
        {
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            ViewModel vm = new ViewModel();
            vm.Admin = admin;
            return View(vm);
        }

        [Route("hakkimizda")]
        public IActionResult Hakkimizda()
        {
            ViewBag.Message = "Your application description page.";
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            ViewModel vm = new ViewModel();
            vm.Admin = admin;
            return View(vm);
        }
        [Route("iletisim")]
        public IActionResult İletisim()
        {
            ViewBag.Message = "Your contact page.";
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            ViewModel vm = new ViewModel();
            vm.Admin = admin;
            return View(vm);
        }

        [HttpPost("iletisimveri")]
        public IActionResult İletisimveri(string isim, string soyisim, string email, string konu, string mesaj)
        {
            ViewBag.Message = "Your contact page.";
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginsifre == (string)TempData["email"] && u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            ViewModel vm = new ViewModel();
            vm.Admin = admin;
            Dao dao = new Dao();
            int result = dao.iletisimCheck(isim, soyisim, (string)TempData["email"], konu, mesaj);
            ViewBag.Result = result;
            if (result == 1)
            {
                İletisim iletisim = new İletisim();
                iletisim.iletisimad = isim;
                iletisim.iletisimsoyad = soyisim;
                iletisim.iletisimemail = (string)TempData["email"];
                iletisim.iletisimkonu = konu;
                iletisim.iletisimmesaj = mesaj;
                c.İletisims.Add(iletisim);
                c.SaveChanges();
                return View("İletisim", vm);
            }
            else {
                return View("İletisim", vm);
            }


        }


        [Route("admingirisyap")]
        public IActionResult AdminGirisYap()
        {

            return View();

        }


        [Route("sifremiunuttum")]
        public IActionResult SifremiUnuttum()
        {

            return View();

        }
        [Route("sifremiunuttum")]
        [HttpPost]
        public IActionResult SifremiUnuttum(AdminSifremiUnuttum m, SmtpClient smtpClient)
        {

            try
            {
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
                client.Credentials = new NetworkCredential("kafeadmn2@gmail.com", "kaferezerv525352");
                client.EnableSsl= true;

                MailMessage msj= new MailMessage();
                msj.From = new MailAddress(m.adminemail);
                msj.To.Add("kafeadmn2@gmail.com");
                client.Send(msj);

                MailMessage msj1 = new MailMessage();
                msj1.From = new MailAddress("kafeadmn2@gmail.com","Kafe Admin");
                msj1.To.Add(m.adminemail);
                msj1.Subject = "Mailinize Cevap :";
                msj1.Body = "Mailiniz ulaşmıştır";
                client.Send(msj1);

                ViewBag.Succes = "Teşekkürler";
                return View();
            }
            catch (Exception)
            {

                ViewBag.Error = "Gönderim Başarısız.";
                return View();
            }

        }


        [Route("cikis")]
        public IActionResult Cikis()
        {
            TempData["email"] = null;
            TempData["username"] = null;
            TempData["password"] = null;
            return View("anasayfa");
        }
        [Route("yenisifre")]
        public IActionResult YeniSifre()
        {
            return View();
        }
        [Route("adminanasayfa")]
        public IActionResult AdminAnaSayfa()
        {
            List<Rezervasyon> rezervasyonlar = c.Rezervasyons.ToList();
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            ViewModel vm = new ViewModel();
            vm.Admin = admin;
            vm.Rezervasyons = rezervasyonlar;
            return View(vm);
        }
        [Route("mesajlar")]
        public IActionResult Mesajlar()
        {
            List<Rezervasyon> rezervasyonlar = c.Rezervasyons.ToList();
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            List<İletisim> iletisims = c.İletisims.ToList();
            ViewModel vm = new ViewModel();
            vm.Admin = admin;
            vm.Rezervasyons = rezervasyonlar;
            vm.İletisims = iletisims;
            return View(vm);
        }

        [Route("rezervasyon")]
        public ActionResult Rezervasyon()
        {
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            ViewModel vm = new ViewModel();
            vm.Admin = admin;

            return View(vm);
        }

        [HttpPost("kayitislemi")]
        public ActionResult Kayitislemi(string isim, string soyisim, string email, string tel, string rezturu, string ektalep, string kisisayisi, string tarih, string saat)
        {
            Dao dao = new Dao();
            int result = dao.SaveCheck(isim, soyisim, email, tel, rezturu, ektalep, kisisayisi, tarih, saat);
            ViewBag.Result = result;
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            ViewModel vm = new ViewModel();
            vm.Admin = admin;
            if (result == 1)
            {
                List<Rezervasyon> rezervasyonlar = c.Rezervasyons.ToList();


                vm.Rezervasyons = rezervasyonlar;
                return View("Rezervasyon", vm);
            }
            return View("Rezervasyon", vm);

        }

        [HttpPost("rezguncelle")]
        public ActionResult RezGuncelle(int rezid, string isim, string soyisim, string email, string tel, string rezturu, string ektalep, string kisisayisi, string tarih, string saat)
        {
            Rezervasyon rez = c.Rezervasyons.Find(rezid);
            Dao dao = new Dao();
            int result = dao.SaveCheck(isim, soyisim, email, tel, rezturu, ektalep, kisisayisi, tarih, saat);
            ViewBag.Result = result;
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            ViewModel vm = new ViewModel();
            vm.Admin = admin;
            vm.Rezervasyon = rez;
            if (result == 1)
            {
                
                c.Rezervasyons.Remove(rez);
                c.SaveChanges();
                List<Rezervasyon> rezervasyonlar = c.Rezervasyons.ToList();


                vm.Rezervasyons = rezervasyonlar;
                return View("AdminAnasayfa", vm);
            }
            return View("Guncelle", vm);
        }
            [HttpPost("admingiris")]
        public ActionResult AdminGiris(string username, string password)
        {
            Dao dao = new Dao();
            int result = dao.enterCheck(username, password);

            if (result == 1)
            {
                AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginsifre == password).FirstOrDefault();
                List<Rezervasyon> rezervasyonlar = c.Rezervasyons.ToList();
                ViewModel vm = new ViewModel();
                vm.Rezervasyons = rezervasyonlar;
                vm.Admin = admin;
                return View("AdminAnaSayfa", vm);
            }
            return View("AdminGirisYap");

        }
        [Route("guncelle")] 
        public ActionResult Guncelle(int rezid) {
            Rezervasyon rez=c.Rezervasyons.Find(rezid);
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            List<Rezervasyon> rezervasyonlar = c.Rezervasyons.ToList();
            ViewModel vm = new ViewModel();
            vm.Rezervasyons= rezervasyonlar;    
            vm.Admin = admin;
            vm.Rezervasyon = rez;
            return View(vm);
        }
        [HttpPost("rezsil")]
        public ActionResult Rezsil(int rezid)
        {
            Rezervasyon rez = c.Rezervasyons.Find(rezid);
            c.Rezervasyons.Remove(rez);
            c.SaveChanges();
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            List<Rezervasyon> rezervasyonlar = c.Rezervasyons.ToList();
            ViewModel vm = new ViewModel();
            vm.Rezervasyons = rezervasyonlar;
            vm.Admin = admin;
            return View("adminanasayfa",vm);
        }

        [HttpPost("iletisimsil")]
        public ActionResult İletisimsil(int iletisimid)
        {
            
            string username = (string)TempData["username"];
            string password = (string)TempData["password"];
            AdminGirisYap admin = c.AdminGirisYaps
               .Where(u => u.adminloginkullaniciadi == username && u.adminloginsifre == password).FirstOrDefault();
            List<Rezervasyon> rezervasyonlar = c.Rezervasyons.ToList();
            İletisim iletisim = c.İletisims.Find(iletisimid);
            c.İletisims.Remove(iletisim);
            c.SaveChanges();
            List<İletisim> iletisims = c.İletisims.ToList();
            ViewModel vm = new ViewModel();
            vm.Rezervasyons = rezervasyonlar;
            vm.Admin = admin;
            vm.İletisims= iletisims;    
            return View("mesajlar", vm);
        }

        [HttpPost]
        public ActionResult Kaydet(Rezervasyon rezervasyon)
        {
            return RedirectToAction("AdminAnaSayfa","Rezervasyon");
        }

    }
}

