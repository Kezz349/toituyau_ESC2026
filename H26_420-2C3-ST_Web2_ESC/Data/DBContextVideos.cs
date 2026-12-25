using H26_420_2C3_ST_Web2_ESC.Models;
using MySqlConnector;

namespace H26_420_2C3_ST_Web2_ESC.Data
{
    public class DBContextVideos
    {
        private string connectionString;
        private MySqlConnection mySqlConnection;

        public DBContextVideos(string connectionString)
        {
            this.connectionString = connectionString;
            mySqlConnection = new MySqlConnection(connectionString);
        }

        public List<Video> GetVideos(int userId)
        {
            List<Video> videos = new List<Video>();

            string query = "SELECT v.id AS video_id, v.title, v.file_path, v.creation_date, v.release_date, u.id AS user_id FROM videos v " +
                "JOIN users u ON v.user_id = u.id " +
                "WHERE user_id = @userId;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);
            command.Parameters.AddWithValue("@userId", userId);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Video video = new Video();

                    video.Id = reader.GetInt32("video_id");
                    video.Title = reader.GetString("title");
                    video.FilePath = reader.GetString("file_path");
                    video.CreationDate = reader.GetDateTime("creation_date");
                    video.ReleaseDate = reader.GetDateTime("release_date");
                    video.User = DBContext.GetInstance().dbContextUsers.GetUser(reader.GetInt32("user_id"));
                    video.Channels = DBContext.GetInstance().dbContextChannels.GetChannelsForVideo(reader.GetInt32("video_id"));

                    videos.Add(video);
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

            return videos;
        }

        public Video GetVideo(int videoId)
        {
            Video video = new Video();

            string query = "SELECT id, title, file_path, creation_date, release_date, user_id, file_name FROM videos WHERE id = @videoId;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);
            command.Parameters.AddWithValue("@videoId", videoId);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    video.Id = reader.GetInt32("id");
                    video.Title = reader.GetString("title");
                    video.FilePath = reader.GetString("file_path");
                    video.CreationDate = reader.GetDateTime("creation_date");
                    video.ReleaseDate = reader.GetDateTime("release_date");
                    video.User = DBContext.GetInstance().dbContextUsers.GetUser(reader.GetInt32("user_id"));
                    video.FileName = reader.GetString("file_name");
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

            return video;
        }

        public List<Video> GetVideos()
        {
            List<Video> videos = new List<Video>();

            string query = "SELECT id, title, file_path, creation_date, release_date, user_id, file_name FROM videos;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Video video = new Video();

                    video.Id = reader.GetInt32("id");
                    video.Title = reader.GetString("title");
                    video.FilePath = reader.GetString("file_path");
                    video.CreationDate = reader.GetDateTime("creation_date");
                    video.ReleaseDate = reader.GetDateTime("release_date");
                    video.User = DBContext.GetInstance().dbContextUsers.GetUser(reader.GetInt32("user_id"));
                    video.FileName = reader.GetString("file_name");

                    videos.Add(video);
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

            return videos;
        }

        public void Add(Video video)
        {
            string query = $"INSERT INTO videos (title, file_path, creation_date, user_id, file_name) VALUES (@title, @file_path, @creation_date, @user_id, @file_name);";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@title", video.Title);
            command.Parameters.AddWithValue("@file_path", video.FilePath);
            command.Parameters.AddWithValue("@creation_date", video.CreationDate);
            command.Parameters.AddWithValue("@user_id", video.User.Id);
            command.Parameters.AddWithValue("@file_name", video.FileName);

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

        public void Modify(Video video)
        {
            string query = $"UPDATE videos SET title = @title, file_path = @file_path, creation_date = @creation_date, user_id = @user_id, file_name = @file_name WHERE id = @id;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@id", video.Id);
            command.Parameters.AddWithValue("@title", video.Title);
            command.Parameters.AddWithValue("@file_path", video.FilePath);
            command.Parameters.AddWithValue("@creation_date", video.CreationDate);
            command.Parameters.AddWithValue("@user_id", video.User.Id);
            command.Parameters.AddWithValue("@file_name", video.FileName);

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

        public void Delete(Video video)
        {
            string query = $"DELETE FROM videos WHERE id = @id;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@id", video.Id);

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
