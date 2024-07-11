using System.Collections.Generic;
using DynaFunctor.Application.Interfaces;
using DynaFunctor.Domain.Entities;
using DynaFunctor.Domain.Services;
using DynaFunctor.Domain.ValueObjects;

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
            var queries = new List<Query>
            {
                new Query("SELECT Date, Value FROM Production1", "your_connection_string_1"),
                new Query("SELECT Date, Value FROM Production2", "your_connection_string_2"),
            };

            return CalculateResultsWithQueries(queries, expression);
        }

        public List<CalculationResult> CalculateResultsWithQueries(List<Query> queries, string expression)
        {
            var rawDataList = new List<RawData>
            {
                new RawData(1, "Production1"),
                new RawData(2, "Production2"),
            };

            // Load data for each RawData
            foreach (var rawData in rawDataList)
            {
                foreach (var query in queries)
                {
                    var data = _queryService.LoadData(query);
                    rawData.AddEntries(data);
                }
                rawData.MergeEntries();
            }

            return _calculatorService.CalculateResults(rawDataList, expression);
        }
    }
}
