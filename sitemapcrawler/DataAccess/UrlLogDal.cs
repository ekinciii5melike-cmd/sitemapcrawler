using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace sitemapcrawler.DataAccess
{
    class UrlLogDal
    {
        private string _connectionString;

        public UrlLogDal(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Add(string url, int status)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "INSERT INTO UrlLogs (Url, StatusCode) VALUES (@url, @status)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@url", url);
                    cmd.Parameters.AddWithValue("@status", status);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}