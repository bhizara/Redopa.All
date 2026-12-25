using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

namespace Redopa.DataHub.Database.Models
{
    public partial class DataHubContext : DbContext
    {
        public DataHubContext(DbContextOptions<DataHubContext> options)
           : base(options)
        {

        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<State> States { get; set; }
        public virtual DbSet<City> Cities { get; set; }
        public virtual DbSet<Area> Areas { get; set; }
        public virtual DbSet<Address> Addresses { get; set; }
        public virtual DbSet<Restaurant> Restaurants { get; set; }
        public virtual DbSet<RestaurantServeArea> RestaurantServeAreas { get; set; }
        public virtual DbSet<Image> Images { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
            modelBuilder.Entity<User>().HasQueryFilter(p => p.IsDeleted == false);
            modelBuilder.Entity<State>().HasQueryFilter(p => p.IsDeleted == false);
            modelBuilder.Entity<City>().HasQueryFilter(p => p.IsDeleted == false);
            modelBuilder.Entity<Area>().HasQueryFilter(p => p.IsDeleted == false);
            modelBuilder.Entity<Address>().HasQueryFilter(p => p.IsDeleted == false);
            modelBuilder.Entity<Restaurant>().HasQueryFilter(p => p.IsDeleted == false);
            modelBuilder.Entity<RestaurantServeArea>().HasQueryFilter(p => p.IsDeleted == false);
            modelBuilder.Entity<Image>().HasQueryFilter(p => p.IsDeleted == false);

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.HasIndex(e => e.Mobile).IsUnique();
                entity.Property(e => e.AddedDateTime).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
                entity.Property(e => e.IsGlobalAdmin).HasDefaultValue(false);
                entity.Property(e => e.IsAdmin).HasDefaultValue(false);
                entity.Property(e => e.IsRestaurantAdmin).HasDefaultValue(false);
                entity.Property(e => e.IsDelivery).HasDefaultValue(false);

            });

            modelBuilder.Entity<State>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.AddedDateTime).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            });

            modelBuilder.Entity<City>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.AddedDateTime).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            });

            modelBuilder.Entity<Area>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.AddedDateTime).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            });

            modelBuilder.Entity<Address>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.AddedDateTime).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            });

            modelBuilder.Entity<Restaurant>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.AddedDateTime).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
                entity.HasIndex(e => e.Alias).IsUnique();
            });

            modelBuilder.Entity<RestaurantServeArea>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.AddedDateTime).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
                entity.Property(e => e.DeliveryCharge).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Image>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.AddedDateTime).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            });


            InitialData(modelBuilder);

        }

        private void InitialData(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<User>().HasData(
               new User()
               {
                   Id = Guid.Parse("e0731e5d-8a50-4a5e-8690-6d84924c9be9"),
                   FirstName = "Global",
                   LastName = "Admin",
                   Mobile = "9810856345",
                   Email = "abc@abc.com",
                   UserCode = "1234",
                   StatusId = Guid.Parse("b311fdb8-bd3b-48fc-9276-9158dfb32a95"),
                   IsGlobalAdmin = true

               });



        }
    }
}
