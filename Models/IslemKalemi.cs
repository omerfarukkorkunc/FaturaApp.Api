using System;

namespace FaturaApp.Api.Models
{
    public class IslemKalemi
    {
        public Guid Id { get; set; }
        public Guid BagliOlduguBelgeId { get; set; } // Fiş Id veya Fatura Id
        public string BelgeTipi { get; set; } // "FIS" veya "FATURA"
        public string UrunHizmetAdi { get; set; }
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal KdvOrani { get; set; }
        public decimal SatirToplami { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
