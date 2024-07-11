using DynaFunctor.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DynaFunctor.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DataController : ControllerBase
    {
        private readonly IDataService _dataService;

        public DataController(IDataService dataService)
        {
            _dataService = dataService;
        }

        [HttpGet]
        [Route("calculate")]
        public IActionResult Calculate([FromQuery] string expression)
        {
            var results = _dataService.CalculateResults(expression);
            return Ok(results);
        }
    }
}
