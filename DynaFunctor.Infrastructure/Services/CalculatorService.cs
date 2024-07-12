using DynaFunctor.Domain.Entities;
using DynaFunctor.Domain.Repositories;
using DynaFunctor.Domain.Services;
using DynaFunctor.Domain.ValueObjects;
using NCalc;
using System.Text.RegularExpressions;

namespace DynaFunctor.Infrastructure.Services
{
    public class CalculatorService : ICalculatorService
    {
        private readonly IVariableRepository _variableRepository;
        private readonly List<Variable> _variables;

        public CalculatorService(IVariableRepository variableRepository)
        {
            _variables = new List<Variable>();
            _variableRepository = variableRepository;
        }

        public List<CalculationResult> CalculateResults(List<RawData> rawDataList, Variable variable)
        {
            var results = new List<CalculationResult>();

            // Extract and add all variables from the main expression
            ExtractAndAddVariables(variable.Expression);

            foreach (var rawData in rawDataList)
            {
                if (!rawData.Loaded)
                {
                    throw new InvalidOperationException($"RawData with ID {rawData.Id} is not loaded.");
                }

                foreach (var data in rawData.Data)
                {
                    var e = new Expression(variable.Expression);

                    foreach (var v in _variables)
                    {
                        // Evaluate the expression for each variable
                        var evaluatedValue = Evaluate(v, data);
                        e.Parameters[v.Name] = evaluatedValue;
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

        public double Evaluate(Variable variable, DataEntry entry)
        {
            var e = new Expression(variable.Expression);
            e.Parameters["Value"] = entry.Value;
            return (double)e.Evaluate();
        }

        private void AddVariable(string name, string expression)
        {
            _variables.Add(new Variable(name, expression));
        }

        private void ExtractAndAddVariables(string expression)
        {
            var matches = Regex.Matches(expression, @"\b[a-zA-Z_][a-zA-Z0-9_]*\b");
            foreach (Match match in matches)
            {
                var variableName = match.Value;
                if (!_variables.Any(v => v.Name == variableName))
                {
                    var variable = _variableRepository.GetVariable(variableName);
                    AddVariable(variable.Name, variable.Expression);
                }
            }
        }
    }
}
