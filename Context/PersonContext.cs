using Npgsql;
using PercobaanApi1.Helper;
using PercobaanApi1.Models;

namespace PercobaanApi1.Context
{
    public class PersonContext
    {
        private string __constr;
        private string __errormsg;


        public PersonContext(string pConstr)
        {
            __constr = pConstr;
        }
        public List<Person> ListPerson()
        {
            List<Person> list = new List<Person>();
            string query = string.Format("SELECT * FROM person");
            sqlDBHelper db = new sqlDBHelper(__constr);
            try
            {
                using NpgsqlCommand cmd = db.GetCommand(query);
                using NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Person()
                    {
                        IdPerson = int.Parse(reader["id"].ToString()),
                        Nama = reader["nama"].ToString(),
                        Alamat = reader["alamat"].ToString(),
                        Email = reader["email"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                __errormsg = ex.Message;
            }
            finally
            {
                db.CloseConnection();
            }
            return list;
        }

        public bool TambahPerson(Person person)
        {
            string query = string.Format("INSERT INTO person (nama, alamat, email) VALUES (@nama, @alamat, @email)");
            sqlDBHelper db = new sqlDBHelper(__constr);

            try
            {
                using NpgsqlCommand cmd = db.GetCommand(query);

                cmd.Parameters.AddWithValue("@nama", person.Nama);
                cmd.Parameters.AddWithValue("@alamat", person.Alamat);
                cmd.Parameters.AddWithValue("@email", person.Email);
                cmd.ExecuteNonQuery();

                return true;
            }
            catch (Exception ex)
            {
                __errormsg = ex.Message;
                return false;
            }
            finally
            {
                db.CloseConnection();
            }
        }

    }
}
