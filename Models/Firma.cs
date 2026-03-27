using System;
using System.Collections.Generic;

namespace FaturaApp.Api.Models
{
    public class Firma
    {
        public Guid Id { get; set; }
        public string Unvan { get; set; }
        public string VergiNo { get; set; }
        public string VergiDairesi { get; set; }
        public string AbonelikPaketi { get; set; }
        public int KalanOcrLimiti { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public ICollection<Kullanici> Kullanicilar { get; set; }
        public ICollection<Cari> Cariler { get; set; }
        public ICollection<GiderFisi> GiderFisleri { get; set; }
        public ICollection<EFatura> EFaturalar { get; set; }
    }
}
