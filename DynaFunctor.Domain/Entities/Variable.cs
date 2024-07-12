namespace DynaFunctor.Domain.Entities
{
    public class Variable
    {
        public string Name { get; }
        public string Expression { get; }

        public Variable(string name, string expression)
        {
            Name = name;
            Expression = expression;
        }
    }
}