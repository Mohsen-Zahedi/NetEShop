using System.Security.Cryptography.X509Certificates;
using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NetEShop.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options){}
        public DbSet<AboutUs> AboutUs { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CategoryDetails> CategoryDetails { get; set; }
        public DbSet<CategoryDetailsAd> CategoryDetailsAd { get; set; }
        public DbSet<ConfigEmail> ConfigEmails { get; set; }
        public DbSet<ConfigSms> ConfigSms { get; set; }
        public DbSet<ContactUs> ContactUs { get; set; }
        public DbSet<Favorites> Favorites { get; set; }
        public DbSet<PhotoGallery> PhotoGalleries { get; set; }
        public DbSet<ProductType> productTypes { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Rules> Rules { get; set; }
        public DbSet<SaleAd> SaleAds { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<TypeOfAd> TypeOfAds { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SaleAd>()
                .HasOne(s => s._SaleAd_SubCategories)
                .WithMany()
                .HasForeignKey(m => m.SubCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CategoryDetailsAd>()
                .HasOne(sa => sa._CategoryDetailsAd_SaleAd)
                .WithMany(cda => cda._SaleAd_CategoryDetailsAd)
                .HasForeignKey(f => f.IDAd)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}
