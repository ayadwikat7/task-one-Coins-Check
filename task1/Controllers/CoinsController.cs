using Microsoft.AspNetCore.Mvc;
using task1.BLL.Service;
using task1.DAL.DTOs;

namespace task1.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoinsController : ControllerBase
    {
        private readonly ICoinService _coinService;

        public CoinsController(ICoinService coinService)
        {
            _coinService = coinService;
        }

        [HttpPost("check")]
        public IActionResult CheckCoin([FromBody] CoinCheckRequest request)
        {
            var result = _coinService.CheckCoin(request);

            if (!result.IsAccepted)
                return BadRequest(result);

            return Ok(result);
        }
    }
}