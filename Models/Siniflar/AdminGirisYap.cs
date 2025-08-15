using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace KAFEREZERVASYON.Models.Siniflar
{
    public class AdminGirisYap
    {
        [Key]
        public int ID { get; set; }
        public required string adminloginkullaniciadi { get; set; }
        public required string adminloginsifre { get; set; }
    }
}