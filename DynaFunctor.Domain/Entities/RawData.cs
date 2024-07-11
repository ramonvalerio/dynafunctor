namespace DynaFunctor.Domain.Entities
{
    public class RawData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<DataEntry> Entries { get; private set; }
        public bool Loaded { get; private set; }

        public RawData(int id, string name)
        {
            Id = id;
            Name = name;
            Entries = new List<DataEntry>();
            Loaded = false;
        }

        public void AddEntries(List<DataEntry> entries)
        {
            Entries.AddRange(entries);
            Loaded = true;
        }

        public void MergeEntries()
        {
            Entries = Entries
                .GroupBy(e => e.Date)
                .Select(g => new DataEntry(g.Key, g.Sum(e => e.Value)))
                .OrderBy(e => e.Date)
                .ToList();
        }
    }
}