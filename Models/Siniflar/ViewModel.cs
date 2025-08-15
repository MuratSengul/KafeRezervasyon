using KAFEREZERVASYON.Models.Siniflar.Siniflar;

namespace KAFEREZERVASYON.Models.Siniflar
{
    public class ViewModel
    {
        public AdminGirisYap? Admin { get; set; }
        public List<AdminGirisYap>? Admins { get; set; }
        public Rezervasyon? Rezervasyon { get; set; }
        public List<Rezervasyon>? Rezervasyons { get; set;}
        public İletisim? İletisim { get; set; }
        public List<İletisim>? İletisims { get; set; }
        
    }
}
