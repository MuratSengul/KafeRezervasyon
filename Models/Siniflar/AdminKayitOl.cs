using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace KAFEREZERVASYON.Models.Siniflar
{
    public class AdminKayitOl
    {
        [Key]
        public int ID { get; set; }
        public required string adminkayitkullaniciadi { get; set; }
        public required string adminkayitemail { get; set; }
        public required string adminkayitsifre { get; set; }
    }
}