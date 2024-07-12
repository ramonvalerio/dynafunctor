using DynaFunctor.Domain.Entities;
using DynaFunctor.Domain.Services;
using DynaFunctor.Domain.ValueObjects;
using NCalc;

namespace DynaFunctor.Infrastructure.Services
{
    public class CalculatorService : ICalculatorService
    {
        private readonly List<Variable> _variables;

        public CalculatorService()
        {
            _variables = new List<Variable>();
        }

        public List<CalculationResult> CalculateResults(List<RawData> rawDataList, string expression)
        {
            var results = new List<CalculationResult>();

            foreach (var rawData in rawDataList)
            {
                if (!rawData.Loaded)
                {
                    throw new InvalidOperationException($"RawData with ID {rawData.Id} is not loaded.");
                }

                foreach (var data in rawData.Data)
                {
                    var e = new Expression(expression);

                    foreach (var variable in _variables)
                    {
                        e.Parameters[variable.Name] = Evaluate(variable, data);
                    }

                    results.Add(new CalculationResult
                    {
                        Date = data.Date,
                        Value = (double)e.Evaluate()
                    });
                }
            }

            return results;
        }

        public void AddVariable(string name, string expression)
        {
            _variables.Add(new Variable(name, expression));
        }

        public double Evaluate(Variable variable, DataEntry entry)
        {
            var e = new Expression(variable.Expression);
            e.Parameters["Value"] = entry.Value;
            return (double)e.Evaluate();
        }
    }
}
