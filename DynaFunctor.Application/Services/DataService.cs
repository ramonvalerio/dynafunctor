using DynaFunctor.Application.Interfaces;
using DynaFunctor.Domain.Services;
using DynaFunctor.Domain.ValueObjects;
using DynaFunctor.Domain.Entities;

namespace DynaFunctor.Application.Services
{
    public class DataService : IDataService
    {
        private readonly ICalculatorService _calculatorService;
        private readonly IQueryService _queryService;

        public DataService(ICalculatorService calculatorService, IQueryService queryService)
        {
            _calculatorService = calculatorService;
            _queryService = queryService;

            // Add example variables
            _calculatorService.AddVariable("Vo", "Value * 0.6");
            _calculatorService.AddVariable("Vw", "Value * 0.4");
        }

        public List<CalculationResult> CalculateResults(string expression)
        {
            var connectionString1 = "your_connection_string_1";
            var connectionString2 = "your_connection_string_2";

            var queries = new List<(string Sql, string ConnectionString)>
            {
                ("SELECT Date, Value FROM Production1", connectionString1),
                ("SELECT Date, Value FROM Production2", connectionString2),
            };

            var rawDataList = new List<RawData>
            {
                new RawData(1, "Production1"),
                new RawData(2, "Production2"),
            };

            // Load data for each RawData
            foreach (var rawData in rawDataList)
            {
                foreach (var (sql, connectionString) in queries)
                {
                    var data = _queryService.LoadData(sql, connectionString);
                    rawData.AddEntries(data);
                }
                rawData.MergeEntries();
            }

            return _calculatorService.CalculateResults(rawDataList, expression);
        }
    }
}