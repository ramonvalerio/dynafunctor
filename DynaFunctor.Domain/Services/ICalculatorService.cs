using DynaFunctor.Domain.Entities;
using DynaFunctor.Domain.ValueObjects;

namespace DynaFunctor.Domain.Services
{
    public interface ICalculatorService
    {
        void AddVariable(string name, string expression);
        List<CalculationResult> CalculateResults(List<RawData> rawDataList, string expression);
    }
}