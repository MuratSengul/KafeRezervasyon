
using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace KAFEREZERVASYON.Models.Siniflar
{
    public class Rezervasyon
    {

        [Key]

        public int Id { get; set; }
        public string? MusteriAd { get; set; }
        public string? MusteriSoyad { get; set; }
        public string? MusteriEmail { get; set; }
        public  string? MusteriTelefon { get; set; }
        public string? RezervasyonTuru { get; set; }
        public  string? EkTalep { get; set; }
        public string? kisiSayisi { get; set; }
        public  DateTime? Tarih { get; set; }
        public  string? Saat { get; set; }

        
        
        }
    }


    
