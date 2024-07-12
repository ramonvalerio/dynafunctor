using DynaFunctor.Domain.Entities;
using DynaFunctor.Domain.ValueObjects;

namespace DynaFunctor.Domain.Services
{
    public interface ICalculatorService
    {
        List<CalculationResult> CalculateResults(List<RawData> rawDataList, Variable variable);
        void AddVariable(string name, string expression);
        double Evaluate(Variable variable, DataEntry entry);
    }
}