using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Areas;
using PazaryeriEntegrasyon.WebApplication.Areas.Identity;
using PazaryeriEntegrasyon.WebApplication.Models;

namespace PazaryeriEntegrasyon.WebApplication.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public DbSet<Product> Product { get; set; }

        public DbSet<KorgunConfiguration> KorgunConfiguration { get; set; }

        public DbSet<TrendyolConfiguration> TrendyolConfiguration { get; set; }

        public DbSet<DigicellConfiugration> DigicellConfiugration { get; set; }

        public DbSet<ColumnMapping> ColumnMapping { get; set; }

        public DbSet<Brand> Brand { get; set; }

        public DbSet<TrendyolBrandMapping> TrendyolBrandMapping { get; set; }

        public DbSet<Category> Category { get; set; }

        public DbSet<TrendyolCategoryMapping> TrendyolCategoryMapping { get; set; }

        public DbSet<TrendyolAttributeMapping> TrendyolAttributeMapping { get; set; }

        public DbSet<ProductVariant> ProductVariant { get; set; }

        public DbSet<CategoryPriceAdjustment> CategoryPriceAdjustment { get; set; }

        public DbSet<ProductVariantPicture> ProductPicture { get; set; }

        public DbSet<Customer> Customer { get; set; }

        public DbSet<OrderItem> OrderItem { get; set; }

        public DbSet<Order> Order { get; set; }

        public DbSet<RunTimeInfo> RunTimeInfo { get; set; }

        public DbSet<APIError> APIError { get; set; }

        public DbSet<MarketplaceRequestResult> MarketplaceRequestResult { get; set; }

        public DbSet<MarketplaceRequestItem> MarketplaceRequestItem { get; set; }

        public DbSet<PublishedProduct> PublishedProduct { get; set; }

        public DbSet<UpdateQueue> UpdateQueue { get; set; }

        public DbSet<IntegrationInfo> IntegrationInfo { get; set; }

        public DbSet<KorgunException> KorgunException { get; set; }

        public DbSet<HepsiburadaConfiguration> HepsiburadaConfiguration { get; set; }

        public DbSet<HepsiburadaCategoryMapping> HepsiburadaCategoryMapping { get; set; }

        public DbSet<HepsiburadaAttributeMapping> HepsiburadaAttributeMapping { get; set; }

        public DbSet<HepsiburadaBrandMapping> HepsiburadaBrandMapping { get; set; }


        public DbSet<IntegrationConfiguration> IntegrationConfiguration { get; set; }

        public DbSet<TaskHistory> TaskHistory { get; set; }

        public DbSet<MarketplaceProductPrice> MarketplaceProductPrice { get; set; }

        public DbSet<ProductBasedCategoryMapping> ProductBasedCategoryMapping { get; set; }

        public DbSet<MarketplaceSKUMapping> MarketplaceSKUMapping { get; set; }

        public DbSet<MarketplaceGeneralMapping> MarketplaceGeneralMapping { get; set; }

        public DbSet<BrandPriceAdjustment> BrandPriceAdjustment { get; set; }

        public DbSet<PassiveProduct> PassiveProduct { get; set; }
        public DbSet<YellowList> YellowLists { get; set; }


        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<ColumnMapping>()
                .Property(p => p.ListPriceColumn)
                .HasConversion<string>();

            builder.Entity<ColumnMapping>()
                .Property(p => p.SalePriceColumn)
                .HasConversion<string>();

            builder.Entity<ColumnMapping>()
                .Property(p => p.CategoryColumn)
                .HasConversion<string>();

            builder.Entity<ColumnMapping>()
                .Property(p => p.BrandColumn)
                .HasConversion<string>();

            //Unique SKU
            builder.Entity<Product>()
                .HasIndex(p => p.SKU)
                .IsUnique();


            //unique barkod
            builder.Entity<ProductVariant>()
                .HasIndex(p => p.Barcode)
                .IsUnique();

            //trendyol unique composite constraint
            builder.Entity<TrendyolAttributeMapping>()
                .HasIndex("ProductVariantId", "AttributeId")
                .IsUnique();

            //unique order number
            builder.Entity<Order>()
                .HasIndex(p => p.OrderNumber)
                .IsUnique();

            //unique hepsiburada category mapping for each category
            builder.Entity<HepsiburadaCategoryMapping>()
                .HasIndex(o => o.CategoryId)
                .IsUnique();

            builder.Entity<HepsiburadaBrandMapping>()
                .HasIndex(o => o.BrandId)
                .IsUnique();

            builder.Entity<PublishedProduct>()
                .HasIndex("ProductVariantId", "Marketplace")
                .IsUnique();

            builder.Entity<MarketplaceProductPrice>()
                .HasIndex("Marketplace", "ProductVariantId")
                .IsUnique();            
            
            builder.Entity<ProductBasedCategoryMapping>()
                .HasIndex("Marketplace", "ProductId")
                .IsUnique();

            builder.Entity<ProductVariantBarcodeMapping>()
                .HasIndex("Barcode")
                .IsUnique();

            builder.Entity<MarketplaceSKUMapping>()
                .HasIndex("Marketplace", "ProductId")
                .IsUnique();

            builder.Entity<MarketplaceGeneralMapping>()
                .HasIndex("Marketplace", "CategoryId", "AttributeId", "XKod")
                .IsUnique(); 
            
            builder.Entity<MarketplaceGeneralMapping>()
                .HasIndex("Marketplace", "CategoryId", "AttributeId", "YKod")
                .IsUnique();

            builder.Entity<BrandPriceAdjustment>()
                .HasIndex("Marketplace", "PriceAdjustmentType", "BrandId")
                .IsUnique();            
            
            builder.Entity<PassiveProduct>()
                .HasIndex("Marketplace", "EntityId", "PassiveType")
                .IsUnique();

            base.OnModelCreating(builder);
        }


    }
}
