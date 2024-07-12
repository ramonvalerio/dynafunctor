using DynaFunctor.Domain.Entities;
using DynaFunctor.Domain.Repositories;

namespace DynaFunctor.Infrastructure.Repositories
{
    public class VariableRepository : IVariableRepository
    {
        private readonly Dictionary<string, Variable> _variables;

        public VariableRepository()
        {
            _variables = new Dictionary<string, Variable>();
        }

        public void AddVariable(Variable variable)
        {
            if (!_variables.ContainsKey(variable.Name))
            {
                _variables.Add(variable.Name, variable);
            }
        }

        public Variable GetVariable(string name)
        {
            _variables.TryGetValue(name, out var variable);
            return variable;
        }

        public IEnumerable<Variable> GetAllVariables()
        {
            return _variables.Values.ToList();
        }

        public bool VariableExists(string name)
        {
            return _variables.ContainsKey(name);
        }
    }
}
