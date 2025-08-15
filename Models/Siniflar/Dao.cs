using System.Text.RegularExpressions;

namespace KAFEREZERVASYON.Models.Siniflar
{
    public class Dao
    {
 
        Context c = new Context();
        public int SaveCheck(string isim, string soyisim, string email, string tel, string rezturu, string ektalep, string kisisayisi, string tarih, string saat)
        {
            if (isim == null) return 2;
            if(soyisim==null)   return 3;
            if(email==null)   return 4;
            if (tel == null) return 5;    
            if (rezturu == null) return 6;    
            if (ektalep == null) return 7;    
              
            if (kisisayisi == null) return 8;
            if (tarih == null) return 9;
            if (saat == null) return 10;
            if (!Regex.IsMatch(isim, "^[ÖÜöüĞğşŞçÇıİ|A-Z|a-z]{2,20}(\\s[ÖÜöüĞğşŞçÇıİ|A-Z|a-z]{2,20})?$")) return 11;
            if (!Regex.IsMatch(soyisim, "^[ÖÜöüĞğşŞçÇıİ|A-Z|a-z]{2,20}(\\s[ÖÜöüĞğşŞçÇıİ|A-Z|a-z]{2,20})?$")) return 15;
            if (!Regex.IsMatch(email, "^[\\w-\\.]+@([\\w-]+\\.)+[\\w-]{2,4}$")) return 16;
            if (!Regex.IsMatch(tel, "^0?[0-9]{10}$")) return 14;
            Rezervasyon rez = new Rezervasyon();
            rez.MusteriAd = isim;
            rez.MusteriSoyad = soyisim;
            rez.MusteriEmail = email;
            rez.MusteriTelefon = tel;
            rez.RezervasyonTuru = rezturu;
            rez.EkTalep = ektalep;
            rez.kisiSayisi =kisisayisi;
            rez.Tarih =DateTime.Parse(tarih);
            rez.Saat =saat;
            c.Rezervasyons.Add(rez);
            c.SaveChanges();


            return 1;
        }
        public int enterCheck(string username,string password, string password1) 
        {
           List<AdminGirisYap> admins=c.AdminGirisYaps.ToList();
            int i= 0;
            while(i<admins.Count)
            {
                if (admins[i].adminloginkullaniciadi == username && admins[i].adminloginsifre == password) return 1;
            }
            return 2;
        }
        public int iletisimCheck(string isim, string soyisim, string email, string konu, string mesaj)
        {
            if (isim == null) return 2;
            if (soyisim == null) return 3;
            if (email == null) return 4;
            if (konu == null) return 5;
            if (mesaj == null) return 6;
            if (!Regex.IsMatch(isim, "^[ÖÜöüĞğşŞçÇıİ|A-Z|a-z]{2,20}(\\s[ÖÜöüĞğşŞçÇıİ|A-Z|a-z]{2,20})?$")) return 7;
            if (!Regex.IsMatch(soyisim, "^[ÖÜöüĞğşŞçÇıİ|A-Z|a-z]{2,20}(\\s[ÖÜöüĞğşŞçÇıİ|A-Z|a-z]{2,20})?$")) 
                return 8;
            if (!Regex.IsMatch(email, "^[\\w-\\.]+@([\\w-]+\\.)+[\\w-]{2,4}$")) return 9;
            return 1;
        }

        internal int enterCheck(string username, string password)
        {
            return 1;
        }
    }
}
