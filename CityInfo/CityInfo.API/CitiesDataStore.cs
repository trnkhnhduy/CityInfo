using CityInfo.API.Models;

namespace CityInfo.API
{
    public class CitiesDataStore
    {
        internal static readonly object _citiesDataStore;

        public List<CityDto> Cities { get; set; }
        public static CitiesDataStore Current { get; } = new CitiesDataStore();

        public CitiesDataStore()
        {
            Cities = new List<CityDto>()
            {
                new CityDto() // Thành phố 1: New York City
                {
                    id = 1,
                    Name = "New York City",
                    Description = "The one with the big park.",
                    PointsOfInterest = new List<PointOfInterestDto>()
                    {
                        new PointOfInterestDto() { Id = 101, Name = "Central Park", Description = "The largest park in Manhattan." },
                        new PointOfInterestDto() { Id = 102, Name = "Empire State Building", Description = "A famous 102-story skyscraper." }
                    }
                },
                new CityDto() // Thành phố 2: Antwerp
                {
                    id = 2,
                    Name = "Antwerp",
                    Description = "The one with the cathedral.",
                    PointsOfInterest = new List<PointOfInterestDto>()
                    {
                        new PointOfInterestDto() { Id = 201, Name = "Cathedral of Our Lady", Description = "A beautiful Gothic cathedral." }
                    }
                },
                new CityDto() // Thành phố 3: Paris
                {
                    id = 3,
                    Name = "Paris",
                    Description = "The one with the Eiffel Tower.",
                    PointsOfInterest = new List<PointOfInterestDto>()
                    {
                        new PointOfInterestDto() { Id = 301, Name = "Eiffel Tower", Description = "A wrought-iron lattice tower." },
                        new PointOfInterestDto() { Id = 302, Name = "Louvre Museum", Description = "Home to the Mona Lisa." }
                    }
                }
            };
        }
    }
}