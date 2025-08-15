using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace KAFEREZERVASYON.Models.Siniflar.Siniflar
{
    public class İletisim
    {
        [Key]
        public int ID { get; set; }
        public  string? iletisimad { get; set; }
        public  string? iletisimsoyad { get; set; }
        public string? iletisimemail { get; set; }
        public string? iletisimkonu { get; set; }
        public  string? iletisimmesaj { get; set; }

        public İletisim()
        {
            
        }
    }
}