using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace KAFEREZERVASYON.Models.Siniflar
{
    public class AdminYeniSifre
    {

        [Key]
        public int ID { get; set; }
        public required string adminyenisifre { get; set; }
        public required string adminyenisifretekrar { get; set; }
    }
}