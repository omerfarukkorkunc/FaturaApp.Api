using FaturaApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FaturaApp.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Firma> Firmalar { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Cari> Cariler { get; set; }
        public DbSet<GiderFisi> GiderFisleri { get; set; }
        public DbSet<EFatura> EFaturalar { get; set; }
        public DbSet<IslemKalemi> IslemKalemleri { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Firmalar Tablosu
            modelBuilder.Entity<Firma>(entity =>
            {
                entity.ToTable("firmalar");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Unvan).HasColumnName("unvan").IsRequired();
                entity.Property(e => e.VergiNo).HasColumnName("vergi_no");
                entity.Property(e => e.VergiDairesi).HasColumnName("vergi_dairesi");
                entity.Property(e => e.AbonelikPaketi).HasColumnName("abonelik_paketi");
                entity.Property(e => e.KalanOcrLimiti).HasColumnName("kalan_ocr_limiti");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });

            // 2. Kullanıcılar Tablosu
            modelBuilder.Entity<Kullanici>(entity =>
            {
                entity.ToTable("kullanicilar");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FirmaId).HasColumnName("firma_id");
                entity.Property(e => e.AdSoyad).HasColumnName("ad_soyad").IsRequired();
                entity.Property(e => e.Eposta).HasColumnName("eposta").IsRequired();
                entity.Property(e => e.SifreHash).HasColumnName("sifre_hash");
                entity.Property(e => e.Rol).HasColumnName("rol");
                entity.Property(e => e.AylikLimit).HasColumnName("aylik_limit");
                entity.Property(e => e.Durum).HasColumnName("durum");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

                entity.HasOne(d => d.Firma)
                      .WithMany(p => p.Kullanicilar)
                      .HasForeignKey(d => d.FirmaId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("fk_kullanicilar_firmalar_id");
            });

            // 3. Cariler Tablosu
            modelBuilder.Entity<Cari>(entity =>
            {
                entity.ToTable("cariler");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FirmaId).HasColumnName("firma_id");
                entity.Property(e => e.Unvan).HasColumnName("unvan").IsRequired();
                entity.Property(e => e.VergiNo).HasColumnName("vergi_no");
                entity.Property(e => e.Tip).HasColumnName("tip");
                entity.Property(e => e.Eposta).HasColumnName("eposta");
                entity.Property(e => e.IlIlce).HasColumnName("il_ilce");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

                entity.HasOne(d => d.Firma)
                      .WithMany(p => p.Cariler)
                      .HasForeignKey(d => d.FirmaId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("fk_cariler_firmalar_id");
            });

            // 4. Gider Fişleri Tablosu
            modelBuilder.Entity<GiderFisi>(entity =>
            {
                entity.ToTable("gider_fisleri");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FirmaId).HasColumnName("firma_id");
                entity.Property(e => e.KullaniciId).HasColumnName("kullanici_id");
                entity.Property(e => e.CariId).HasColumnName("cari_id");
                entity.Property(e => e.FisNo).HasColumnName("fis_no");
                entity.Property(e => e.TarihSaat).HasColumnName("tarih_saat");
                entity.Property(e => e.Kategori).HasColumnName("kategori");
                entity.Property(e => e.Matrah).HasColumnName("matrah");
                entity.Property(e => e.KdvTutari).HasColumnName("kdv_tutari");
                entity.Property(e => e.GenelToplam).HasColumnName("genel_toplam");
                entity.Property(e => e.GorselUrl).HasColumnName("gorsel_url");
                entity.Property(e => e.Durum).HasColumnName("durum");
                entity.Property(e => e.RedNedeni).HasColumnName("red_nedeni");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

                entity.HasOne(d => d.Firma)
                      .WithMany(p => p.GiderFisleri)
                      .HasForeignKey(d => d.FirmaId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("fk_gider_fisleri_firmalar_id");

                entity.HasOne(d => d.Kullanici)
                      .WithMany(p => p.GiderFisleri)
                      .HasForeignKey(d => d.KullaniciId)
                      .OnDelete(DeleteBehavior.Restrict) 
                      .HasConstraintName("fk_gider_fisleri_kullanicilar_id");

                entity.HasOne(d => d.Cari)
                      .WithMany(p => p.GiderFisleri)
                      .HasForeignKey(d => d.CariId)
                      .OnDelete(DeleteBehavior.SetNull) 
                      .HasConstraintName("fk_gider_fisleri_cariler_id");
            });

            // 5. E-Faturalar Tablosu
            modelBuilder.Entity<EFatura>(entity =>
            {
                entity.ToTable("e_faturalar");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FirmaId).HasColumnName("firma_id");
                entity.Property(e => e.OlusturanId).HasColumnName("olusturan_id");
                entity.Property(e => e.CariId).HasColumnName("cari_id");
                entity.Property(e => e.FaturaNo).HasColumnName("fatura_no").IsRequired();
                entity.Property(e => e.Ettn).HasColumnName("ettn");
                entity.Property(e => e.Senaryo).HasColumnName("senaryo");
                entity.Property(e => e.FaturaTarihi).HasColumnName("fatura_tarihi");
                entity.Property(e => e.ToplamMatrah).HasColumnName("toplam_matrah");
                entity.Property(e => e.ToplamKdv).HasColumnName("toplam_kdv");
                entity.Property(e => e.OdenecekToplam).HasColumnName("odenecek_toplam");
                entity.Property(e => e.GibDurumu).HasColumnName("gib_durumu");
                entity.Property(e => e.PdfUrl).HasColumnName("pdf_url");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

                entity.HasOne(d => d.Firma)
                      .WithMany(p => p.EFaturalar)
                      .HasForeignKey(d => d.FirmaId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("fk_e_faturalar_firmalar_id");

                entity.HasOne(d => d.Olusturan)
                      .WithMany(p => p.OlusturulanEFaturalar)
                      .HasForeignKey(d => d.OlusturanId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_e_faturalar_kullanicilar_id");

                entity.HasOne(d => d.Cari)
                      .WithMany(p => p.EFaturalar)
                      .HasForeignKey(d => d.CariId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_e_faturalar_cariler_id");
            });

            // 6. İşlem Kalemleri Tablosu
            modelBuilder.Entity<IslemKalemi>(entity =>
            {
                entity.ToTable("islem_kalemleri");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.BagliOlduguBelgeId).HasColumnName("bagli_oldugu_belge_id");
                entity.Property(e => e.BelgeTipi).HasColumnName("belge_tipi").IsRequired();
                entity.Property(e => e.UrunHizmetAdi).HasColumnName("urun_hizmet_adi").IsRequired();
                entity.Property(e => e.Miktar).HasColumnName("miktar");
                entity.Property(e => e.BirimFiyat).HasColumnName("birim_fiyat");
                entity.Property(e => e.KdvOrani).HasColumnName("kdv_orani");
                entity.Property(e => e.SatirToplami).HasColumnName("satir_toplami");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });
        }
    }
}
