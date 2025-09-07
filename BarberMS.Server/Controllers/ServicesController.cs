using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BarberMS.Server.Controllers
{

    [ApiController]
    [Route("api/[controller]")]

    public class ServicesController : ControllerBase
    {
        private static readonly List<ServiceDto> _data = new()
        {
            new ServiceDto { Id = 1, Name = "Corte Clasico", Price = 150, DurationMin = 30 },
            new ServiceDto { Id = 2, Name = "Crop Fade", Price = 120, DurationMin = 30 }
        };

        [HttpGet]
        public ActionResult<IEnumerable<ServiceDto>> Get() => Ok(_data);
    }

    public class ServiceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int DurationMin { get; set; }
    }


}
