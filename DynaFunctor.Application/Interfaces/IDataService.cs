using DynaFunctor.Domain.ValueObjects;

namespace DynaFunctor.Application.Interfaces
{
    public interface IDataService
    {
        List<CalculationResult> CalculateResults(string expression);
    }
}