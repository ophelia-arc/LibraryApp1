using System.Configuration;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public static class DbHelper
    {
        public static SqlConnection CreateConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["LibraryDB"].ConnectionString;
            return new SqlConnection(cs);
        }
    }
}
