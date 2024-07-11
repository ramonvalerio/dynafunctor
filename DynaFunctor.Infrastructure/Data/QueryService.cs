using DynaFunctor.Domain.Entities;
using DynaFunctor.Domain.Services;
using Microsoft.Data.SqlClient;

namespace DynaFunctor.Infrastructure.Data
{
    public class QueryService : IQueryService
    {
        public List<DataEntry> LoadData(string sql, string connectionString)
        {
            var data = new List<DataEntry>();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(sql, connection))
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