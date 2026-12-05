using System.Data;
using Microsoft.Data.SqlClient;

namespace RentalCarApp
{
    // small helper class for the database connection
    public static class Db
    {
        public static string ConnectionString;
        public static string MasterConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // runs a query or a stored procedure and returns the result as a DataTable
        // (used by the reports and the export pages)
        public static DataTable GetTable(string sql, object parameters = null, bool isProcedure = false)
        {
            using (var con = GetConnection())
            {
                var type = isProcedure ? CommandType.StoredProcedure : CommandType.Text;
                var reader = Dapper.SqlMapper.ExecuteReader(con, sql, parameters, commandType: type);
                var table = new DataTable();
                table.Load(reader);
                return table;
            }
        }
    }
}
