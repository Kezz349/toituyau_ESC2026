using H26_420_2C3_ST_Web2_ESC.Models;
using MySqlConnector;

namespace H26_420_2C3_ST_Web2_ESC.Data
{
    public class DBContextUsers
    {
        private string connectionString;
        private MySqlConnection mySqlConnection;

        public DBContextUsers(string connectionString)
        {
            this.connectionString = connectionString;
            mySqlConnection = new MySqlConnection(connectionString);
        }

        public User GetUser(int id)
        {
            User user = new User();

            string query = " SELECT * FROM users WHERE id = @id;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    user.Id = reader.GetInt32("id");
                    user.FirstName = reader.GetString("first_name");
                    user.LastName = reader.GetString("last_name");
                    user.Email = reader.GetString("email");
                    user.Password = reader.GetString("password");
                    user.Role = Enum.Parse<Role>(reader["role"].ToString());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur - Message : {ex.Message} StackTrace : {ex.StackTrace}");
            }
            finally
            {
                mySqlConnection.Close();
            }

            return user;
        }

        public User? VerifyConnection(string firstName, string password)
        {
            User user = null;

            string query = $"SELECT id, first_name, last_name, email, password, role " +
                $" FROM users " +
                $" WHERE first_name = @firstName AND password = @password";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);
            command.Parameters.AddWithValue("@firstName", firstName);
            command.Parameters.AddWithValue("@password", password);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    user = new User();
                    user.Id = Convert.ToInt32(reader["id"].ToString());
                    user.FirstName = reader["first_name"].ToString();
                    user.LastName = reader["last_name"].ToString();
                    user.Email = reader["email"].ToString();
                    user.Password = reader["password"].ToString();
                    user.Role = Enum.Parse<Role>(reader["role"].ToString());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                mySqlConnection.Close();
            }

            return user;
        }

        public void Add(User user)
        {
            string query = $"INSERT INTO users (first_name, last_name, email, password, role) VALUES (@first_name, @last_name, @email, @password, @role);";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@first_name", user.FirstName);
            command.Parameters.AddWithValue("@last_name", user.LastName);
            command.Parameters.AddWithValue("@email", user.Email);
            command.Parameters.AddWithValue("@password", user.Password);
            command.Parameters.AddWithValue("@role", user.Role);

            try
            {
                mySqlConnection.Open();

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                mySqlConnection.Close();
            }
        }

        public void Modify(User user)
        {
            string query = $"UPDATE users SET first_name = @first_name, last_name = @last_name, email = @email, password = @password, role = @role WHERE id = @id;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@id", user.Id);
            command.Parameters.AddWithValue("@first_name", user.FirstName);
            command.Parameters.AddWithValue("@last_name", user.LastName);
            command.Parameters.AddWithValue("@email", user.Email);
            command.Parameters.AddWithValue("@password", user.Password);
            command.Parameters.AddWithValue("@role", user.Role);

            try
            {
                mySqlConnection.Open();

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur : " + ex.Message);
            }
            finally
            {
                mySqlConnection.Close();
            }
        }

        public void Delete(User user)
        {
            string query = $"DELETE FROM users WHERE id = @id;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@id", user.Id);

            try
            {
                mySqlConnection.Open();

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur : " + ex.Message);
            }
            finally
            {
                mySqlConnection.Close();
            }
        }

        public User GetUserWithChannel(int channelId)
        {
            User user = new User();

            string query = "SELECT * FROM channels WHERE id = @channelId";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);
            command.Parameters.AddWithValue("@channelId", channelId);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    user.Id = Convert.ToInt32(reader["id"].ToString());
                    user.FirstName = reader["first_name"].ToString();
                    user.LastName = reader["last_name"].ToString();
                    user.Email = reader["email"].ToString();
                    user.Password = reader["password"].ToString();
                    user.Role = Enum.Parse<Role>(reader["role"].ToString());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur - Message : {ex.Message} StackTrace : {ex.StackTrace}");
            }
            finally
            {
                mySqlConnection.Close();
            }

            return user;
        }

        public List<User> GetUsers()
        {
            List<User> users = new List<User>();

            string query = "SELECT * FROM users;";


            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    User user = new User();

                    user.Id = Convert.ToInt32(reader["id"].ToString());
                    user.FirstName = reader["first_name"].ToString();
                    user.LastName = reader["last_name"].ToString();
                    user.Email = reader["email"].ToString();
                    user.Password = reader["password"].ToString();
                    user.Role = Enum.Parse<Role>(reader["role"].ToString());

                    users.Add(user);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur - Message : {ex.Message} StackTrace : {ex.StackTrace}");
            }
            finally
            {
                mySqlConnection.Close();
            }

            return users;
        }
    }
}
