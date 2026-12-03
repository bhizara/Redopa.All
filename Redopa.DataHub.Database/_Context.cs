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


        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
            modelBuilder.Entity<User>().HasQueryFilter(p => p.IsDeleted == false);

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
