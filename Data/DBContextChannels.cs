using H26_420_2C3_ST_Web2_ESC.Models;
using MySqlConnector;

namespace H26_420_2C3_ST_Web2_ESC.Data
{
    public class DBContextChannels
    {
        private string connectionString;
        private MySqlConnection mySqlConnection;

        public DBContextChannels(string connectionString)
        {
            this.connectionString = connectionString;
            mySqlConnection = new MySqlConnection(connectionString);
        }

        public List<Channel> GetChannelsForVideo(int videoId)
        {
            List<Channel> channels = new List<Channel>();

            string query = "SELECT u.id AS user_id, ch.id AS channel_id, name, is_visible, v.id AS video_id, title, file_path, creation_date, release_date FROM channels ch " +
                "JOIN users u ON ch.user_id = u.id " +
                "JOIN channel_video cv ON cv.channel_id = ch.id " +
                "JOIN videos v ON v.id = cv.video_id " +
                "WHERE v.id = @videoId;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);
            command.Parameters.AddWithValue("@videoId", videoId);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Channel channel = new Channel();

                    channel.Id = reader.GetInt32("channel_id");
                    channel.Name = reader.GetString("name");
                    channel.IsVisible = reader.GetInt32("is_visible") == 1 ? true : false;
                    channel.User = DBContext.GetInstance().dbContextUsers.GetUser(reader.GetInt32("user_id"));

                    Video video = new Video();
                    
                    video.Id = reader.GetInt32("video_id");
                    video.Title = reader.GetString("title");
                    video.FilePath = reader.GetString("file_path");
                    video.CreationDate = reader.GetDateTime("creation_date");
                    video.ReleaseDate = reader.GetDateTime("release_date");
                    video.User = DBContext.GetInstance().dbContextUsers.GetUser(reader.GetInt32("user_id"));

                    channel.Videos.Add(video);

                    channels.Add(channel);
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

            return channels;
        }

        public List<Channel> GetChannelsForUser(int userId)
        {
            List<Channel> channels = new List<Channel>();

            string query = "SELECT u.id AS user_id, ch.id AS channel_id, name, is_visible  FROM channels ch " +
                "JOIN users u ON ch.user_id = u.id " +
                "WHERE u.id = @userId;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);
            command.Parameters.AddWithValue("@userId", userId);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Channel channel = new Channel();

                    channel.Id = reader.GetInt32("channel_id");
                    channel.Name = reader.GetString("name");
                    channel.IsVisible = reader.GetInt32("is_visible") == 1 ? true : false;
                    channel.User = DBContext.GetInstance().dbContextUsers.GetUser(reader.GetInt32("user_id"));

                    channels.Add(channel);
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

            return channels;
        }

        public Channel GetChannel(int channelId)
        {
            Channel channel = new Channel();

            string query = "SELECT id, name, is_visible, user_id FROM channels WHERE id = @channelId;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);
            command.Parameters.AddWithValue("@channelId", channelId);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    channel.Id = reader.GetInt32("id");
                    channel.Name = reader.GetString("name");
                    channel.IsVisible = reader.GetInt32("is_visible") == 1 ? true : false;
                    channel.User = DBContext.GetInstance().dbContextUsers.GetUser(reader.GetInt32("user_id"));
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

            return channel;
        }

        public List<Channel> GetChannelsForAdmin()
        {
            List<Channel> channels = new List<Channel>();

            string query = "SELECT id, name, is_visible, user_id FROM channels;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Channel channel = new Channel();

                    channel.Id = reader.GetInt32("id");
                    channel.Name = reader.GetString("name");
                    channel.IsVisible = reader.GetInt32("is_visible") == 1 ? true : false;
                    channel.User = DBContext.GetInstance().dbContextUsers.GetUser(reader.GetInt32("user_id"));

                    channels.Add(channel);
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

            return channels;
        }

        public void Add(Channel channel)
        {
            string query = $"INSERT INTO channels (name, is_visible, user_id) VALUES (@name, @is_visible, @user_id);";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@name", channel.Name);
            command.Parameters.AddWithValue("@is_visible", channel.IsVisible);
            command.Parameters.AddWithValue("@user_id", channel.User.Id);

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

        public void Modify(Channel channel)
        {
            string query = $"UPDATE channels SET name = @name, is_visible = @is_visible WHERE id = @id;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@id", channel.Id);
            command.Parameters.AddWithValue("@name", channel.Name);
            command.Parameters.AddWithValue("@is_visible", channel.IsVisible);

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

        public void Delete(Channel channel)
        {
            string query = $"DELETE FROM channels WHERE id = @id;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@id", channel.Id);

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
    }
}
