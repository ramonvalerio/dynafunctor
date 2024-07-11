using DynaFunctor.Domain.Entities;
using DynaFunctor.Domain.Services;
using Microsoft.Data.SqlClient;

namespace DynaFunctor.Infrastructure.Data
{
    public class QueryService : IQueryService
    {
        public List<DataEntry> LoadData(Query query)
        {
            var data = new List<DataEntry>();

            using (var connection = new SqlConnection(query.ConnectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(query.Sql, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var date = reader.GetDateTime(reader.GetOrdinal("Date"));
                            var value = reader.GetDouble(reader.GetOrdinal("Value"));
                            data.Add(new DataEntry(date, value));
                        }
                    }
                }
            }

            return data;
        }
    }
}
