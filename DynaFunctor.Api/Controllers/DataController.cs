using DynaFunctor.Application.Interfaces;
using DynaFunctor.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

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

        // Endpoint para receber consultas dinâmicas
        [HttpPost]
        [Route("calculate")]
        public IActionResult CalculateWithQueries([FromBody] List<Query> queries, [FromQuery] string expression)
        {
            // Utilize as queries dinâmicas para carregar dados e calcular os resultados
            var results = _dataService.CalculateResultsWithQueries(queries, expression);
            return Ok(results);
        }
    }
}
