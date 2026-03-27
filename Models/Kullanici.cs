using System;
using System.Collections.Generic;

namespace FaturaApp.Api.Models
{
    public class Kullanici
    {
        public Guid Id { get; set; }
        public Guid FirmaId { get; set; }
        public string AdSoyad { get; set; }
        public string Eposta { get; set; }
        public string SifreHash { get; set; }
        public string Rol { get; set; }
        public int AylikLimit { get; set; }
        public string Durum { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Firma Firma { get; set; }
        public ICollection<GiderFisi> GiderFisleri { get; set; }
        public ICollection<EFatura> OlusturulanEFaturalar { get; set; }
    }
}
