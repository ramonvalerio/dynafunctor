namespace DynaFunctor.Domain.Entities
{
    public class RawData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<DataEntry> Data { get; private set; }
        public bool Loaded { get; private set; }

        public string Unit { get; set; }

        public RawData(int id, string name, string unit)
        {
            Id = id;
            Name = name;
            Data = new List<DataEntry>();
            Loaded = false;
            Unit = unit;
        }

        public void Load(List<DataEntry> entries)
        {
            Data.AddRange(entries);
            Loaded = true;
        }

        public void MergeEntries()
        {
            Data = Data
                .GroupBy(e => e.Date)
                .Select(g => new DataEntry(g.Key, g.Sum(e => e.Value)))
                .OrderBy(e => e.Date)
                .ToList();
        }
    }
}