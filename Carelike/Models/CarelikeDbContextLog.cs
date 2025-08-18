using System.Data.Entity;
using Carelike.Models.AdminModel;

namespace Carelike.Models
{
    public class CarelikeDbContextLog : DbContext
    {

        public CarelikeDbContextLog(): base("CLDbContextLog")
        {
            Database.SetInitializer<CarelikeDbContextLog>(null);
        }

        public virtual DbSet<SavedProvidersModel> SavedProviders { get; set; }

        public virtual DbSet<SearchModel> Search { get; set; }

        public virtual DbSet<ProviderDetailedViewModel> ProviderDetailedView { get; set; }

        public virtual DbSet<WebsiteProviderModel> WebsiteProvider { get; set; }

        public virtual DbSet<ContactProviderModel> ContactProvider { get; set; }

        public virtual DbSet<CareMatchProviderModel> CareMatchProvider { get; set; }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SavedProvidersModel>().ToTable("SavedProviders");
            modelBuilder.Entity<SearchModel>().ToTable("Search");
            modelBuilder.Entity<ProviderDetailedViewModel>().ToTable("ProviderDetailedView");
            modelBuilder.Entity<WebsiteProviderModel>().ToTable("WebsiteProvider");
            modelBuilder.Entity<ContactProviderModel>().ToTable("ContactProvider");
            modelBuilder.Entity<CareMatchProviderModel>().ToTable("CareMatchProvider");
        }
    }
}
