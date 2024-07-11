using Microsoft.Data.SqlClient;

namespace DynaFunctor.Infrastructure.Data
{
    public class QueryConnection
    {
        public SqlConnection Connection { get; private set; }

        public QueryConnection(string connectionString)
        {
            Connection = new SqlConnection(connectionString);
            Connection.Open();
        }

        public void Dispose()
        {
            if (Connection != null)
            {
                Connection.Close();
                Connection.Dispose();
            }
        }
    }
}