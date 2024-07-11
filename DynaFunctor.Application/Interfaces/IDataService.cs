using DynaFunctor.Domain.Entities;
using DynaFunctor.Domain.ValueObjects;

namespace DynaFunctor.Application.Interfaces
{
    public interface IDataService
    {
        List<CalculationResult> CalculateResults(string expression);
        List<CalculationResult> CalculateResultsWithQueries(List<Query> queries, string expression);
    }
}