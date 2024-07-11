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

        public void AddVariable(string name, string expression)
        {
            _variables.Add(new Variable(name, expression));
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

                foreach (var entry in rawData.Entries)
                {
                    var e = new Expression(expression);

                    foreach (var variable in _variables)
                    {
                        e.Parameters[variable.Name] = variable.Evaluate(entry);
                    }

                    results.Add(new CalculationResult
                    {
                        Id = rawData.Id,
                        Date = entry.Date,
                        Value = (double)e.Evaluate()
                    });
                }
            }

            return results;
        }

        private class Variable
        {
            public string Name { get; }
            public string Expression { get; }

            public Variable(string name, string expression)
            {
                Name = name;
                Expression = expression;
            }

            public double Evaluate(DataEntry entry)
            {
                var e = new Expression(Expression);
                e.Parameters["Value"] = entry.Value;
                return (double)e.Evaluate();
            }
        }
    }
}
