using LAB4.Models;
using Microsoft.AspNetCore.Mvc;

namespace LAB4.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BikesController : ControllerBase
    {
        private static readonly string[] Brands = new[]
        {
            "Trek", "Giant", "Specialized", "Cannondale", "Scott",
            "Merida", "Bianchi", "Cube", "Orbea", "Santa Cruz"
        };

        private static readonly string[] Types = new[]
        {
            "Mountain", "Road", "Hybrid", "BMX", "Electric"
        };

        private readonly ILogger<BikesController> _logger;

        public BikesController(ILogger<BikesController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetBikes")]
        public IEnumerable<Bike> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new Bike
            {
                Id = index,
                Brand = Brands[Random.Shared.Next(Brands.Length)],
                Type = Types[Random.Shared.Next(Types.Length)],
                Year = Random.Shared.Next(2018, 2025),
                PriceUSD = Random.Shared.Next(300, 5000)
            })
            .ToArray();
        }
    }
}