using DynaFunctor.Domain.Entities;

namespace DynaFunctor.Domain.Repositories
{
    public interface IVariableRepository
    {
        void AddVariable(Variable variable);
        Variable GetVariable(string name);
        IEnumerable<Variable> GetAllVariables();
        bool VariableExists(string name);
    }
}
