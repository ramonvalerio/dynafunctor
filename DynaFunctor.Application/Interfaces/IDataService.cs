using DynaFunctor.Domain.Entities;
using DynaFunctor.Domain.ValueObjects;

namespace DynaFunctor.Application.Interfaces
{
    public interface IDataService
    {
        List<CalculationResult> CalculateResults(Variable variable);
        List<CalculationResult> CalculateResultsWithQueries(List<Query> queries, Variable variable);
    }
}