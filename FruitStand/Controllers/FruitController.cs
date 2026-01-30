using Application.DTOs;
using Application.DTOs.Extensions;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace FruitStand.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class FruitController : Controller
    {
        private readonly CalculateCartPriceService _service;

        public FruitController(CalculateCartPriceService service)
        {
            _service = service;
        }

        [HttpPost("calculate")]
        public ActionResult Create([FromBody] CartDto dto)
        {
            var cart = dto.ToCart();
            var total = _service.Calculate(cart);

            return Ok(total);
        }


    }
}
