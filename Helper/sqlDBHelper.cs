using Npgsql;
using System.Data;

namespace PercobaanApi1.Helper
{
    public class sqlDBHelper
    {
        private NpgsqlConnection _connection;
        private string _constr;

        public sqlDBHelper(string pConstr)
        {
            _constr = pConstr;
            _connection = new NpgsqlConnection();
            _connection.ConnectionString = _constr;
        }

        public NpgsqlCommand GetCommand(string query)
        {
            _connection.Open();
            NpgsqlCommand cmd = new NpgsqlCommand();
            cmd.Connection = _connection;
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            return cmd;
        }

        public void CloseConnection()
        {
            _connection.Close();
        }
    }
}
