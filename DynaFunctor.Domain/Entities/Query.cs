namespace DynaFunctor.Domain.Entities
{
    public class Query
    {
        public string Sql { get; set; }
        public string ConnectionString { get; set; }

        public Query(string sql, string connectionString)
        {
            Sql = sql;
            ConnectionString = connectionString;
        }
    }
}