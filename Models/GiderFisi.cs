using System;

namespace FaturaApp.Api.Models
{
    public class GiderFisi
    {
        public Guid Id { get; set; }
        public Guid FirmaId { get; set; }
        public Guid KullaniciId { get; set; }
        public Guid? CariId { get; set; }
        public string FisNo { get; set; }
        public DateTime TarihSaat { get; set; }
        public string Kategori { get; set; }
        public decimal Matrah { get; set; }
        public decimal KdvTutari { get; set; }
        public decimal GenelToplam { get; set; }
        public string GorselUrl { get; set; }
        public string Durum { get; set; }
        public string RedNedeni { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Firma Firma { get; set; }
        public Kullanici Kullanici { get; set; }
        public Cari Cari { get; set; }
    }
}
