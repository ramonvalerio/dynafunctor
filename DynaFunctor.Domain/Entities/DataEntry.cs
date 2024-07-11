namespace DynaFunctor.Domain.Entities
{
    public class DataEntry
    {
        public DateTime Date { get; set; }
        public double Value { get; set; }

        public DataEntry(DateTime date, double value)
        {
            Date = date;
            Value = value;
        }
    }
}