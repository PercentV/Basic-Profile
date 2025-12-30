using Microsoft.Data.SqlClient;
using System.Data;

namespace BasicProfile.Context
{
    public class DbContext : DbConnection
    {
        protected async Task<SqlConnection> Connection()
        {
            var connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        protected async Task<SqlCommand> Command(string query)
        {
            var command = new SqlCommand(query, await Connection());
            //command.ExecuteNonQuery();
            return command;
        }

        protected async Task<DataTable> GetDataTable(string query)
        {
            var table = new DataTable();
            var adapter = new SqlDataAdapter(new SqlCommand(query, await Connection()));
            adapter.Fill(table);
            return table;
        }

        protected async Task<SqlDataReader> ReadData(string query)
        {
            var read = new SqlCommand(query, await Connection());
            return read.ExecuteReader();
        }

        protected async Task<SqlCommand> GetImage(string query)
        {
            var getImage = new SqlCommand(query, await Connection());
            getImage.ExecuteScalar();
            return getImage;
        }
    }
}
