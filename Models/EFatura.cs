using System;

namespace FaturaApp.Api.Models
{
    public class EFatura
    {
        public Guid Id { get; set; }
        public Guid FirmaId { get; set; }
        public Guid OlusturanId { get; set; }
        public Guid CariId { get; set; }
        public string FaturaNo { get; set; }
        public string Ettn { get; set; }
        public string Senaryo { get; set; }
        public DateTime FaturaTarihi { get; set; }
        public decimal ToplamMatrah { get; set; }
        public decimal ToplamKdv { get; set; }
        public decimal OdenecekToplam { get; set; }
        public string GibDurumu { get; set; }
        public string PdfUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Firma Firma { get; set; }
        public Kullanici Olusturan { get; set; }
        public Cari Cari { get; set; }
    }
}
