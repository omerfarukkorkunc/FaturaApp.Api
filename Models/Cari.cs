using System;
using System.Collections.Generic;

namespace FaturaApp.Api.Models
{
    public class Cari
    {
        public Guid Id { get; set; }
        public Guid FirmaId { get; set; }
        public string Unvan { get; set; }
        public string VergiNo { get; set; }
        public string Tip { get; set; } // Müşteri, Tedarikçi
        public string Eposta { get; set; }
        public string IlIlce { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Firma Firma { get; set; }
        public ICollection<GiderFisi> GiderFisleri { get; set; }
        public ICollection<EFatura> EFaturalar { get; set; }
    }
}
