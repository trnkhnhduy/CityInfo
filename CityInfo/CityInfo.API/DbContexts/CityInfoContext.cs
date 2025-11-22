using CityInfo.API.Entities;
using CityInfo.API.Models;
using Microsoft.EntityFrameworkCore;
namespace CityInfo.API.DbContexts
{
    public class CityInfoContext : DbContext
    {
        public DbSet<City> Cities { get; set; }
        public DbSet<PointOfInterest> PointOfInterests { get; set; }
        public CityInfoContext(DbContextOptions<CityInfoContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>().HasData(
                new City("New York City") // Thành phố 1: New York City
                {
                    Id = 1,
                    Description = "The one with the big park.",
                },
                new City("Antwerp") // Thành phố 2: Antwerp
                {
                    Id = 2,
                    Description = "The one with the cathedral.",

                },
                new City("Paris") // Thành phố 3: Paris
                {
                    Id = 3,
                    Description = "The one with the Eiffel Tower.",

                });

            modelBuilder.Entity<PointOfInterest>().HasData(
                new PointOfInterest("Central Park")
                {
                    ID = 101,
                    CityId = 1,
                    Description = "The largest park in Manhattan."
                },
                new PointOfInterest("Empire State Building")
                {
                    ID = 102,
                    CityId = 1,
                    Description = "A famous 102-story skyscraper."
                },
                new PointOfInterest("Cathedral of Our Lady")
                {
                    ID = 201,
                    CityId = 2,
                    Description = "A beautiful Gothic cathedral."
                },
                new PointOfInterest("Eiffel Tower")
                {
                    ID = 303,
                    CityId = 3,
                    Description = "A wrought-iron lattice tower."
                },
                new PointOfInterest("Louvre Museum")
                {
                    ID = 302,
                    CityId = 3,
                    Description = "Home to the Mona Lisa."
                });


            base.OnModelCreating(modelBuilder);
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlite("connectionstring");
        //    base.OnConfiguring(optionsBuilder);
        //}
    }
}
