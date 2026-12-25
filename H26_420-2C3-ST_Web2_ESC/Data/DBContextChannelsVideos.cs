using H26_420_2C3_ST_Web2_ESC.Models;
using MySqlConnector;

namespace H26_420_2C3_ST_Web2_ESC.Data
{
    public class DBContextChannelsVideos : DBContext
    {
        private string connectionString;
        private MySqlConnection mySqlConnection;

        public DBContextChannelsVideos(string connectionString)
        {
            this.connectionString = connectionString;
            mySqlConnection = new MySqlConnection(connectionString);
        }

        public ChannelVideo GetChannelVideo(int id)
        {
            ChannelVideo channelVideo = new ChannelVideo();

            string query = "SELECT id, channel_id, video_id FROM channel_video WHERE id = @id;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    channelVideo.Id = reader.GetInt32("id");
                    channelVideo.Channel = DBContext.GetInstance().dbContextChannels.GetChannel(reader.GetInt32("channel_id"));
                    channelVideo.Video = DBContext.GetInstance().dbContextVideos.GetVideo(reader.GetInt32("video_id"));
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

            return channelVideo;
        }

        public List<ChannelVideo> GetChannelsVideos()
        {
            List<ChannelVideo> channelsVideos = new List<ChannelVideo>();

            string query = "SELECT cv.id AS cv_id, channel_id, video_id, user_id FROM channel_video cv " +
                "JOIN channels ch ON ch.id = cv.channel_id " +
                "WHERE ch.is_visible = 1;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    ChannelVideo channelVideo = new ChannelVideo();

                    channelVideo.Id = reader.GetInt32("cv_id");
                    channelVideo.Channel = DBContext.GetInstance().dbContextChannels.GetChannel(reader.GetInt32("channel_id"));
                    channelVideo.Video = DBContext.GetInstance().dbContextVideos.GetVideo(reader.GetInt32("video_id"));
                    channelVideo.User = DBContext.GetInstance().dbContextUsers.GetUser(reader.GetInt32("user_id"));

                    channelsVideos.Add(channelVideo);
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

            return channelsVideos;
        }

        public List<ChannelVideo> GetChannelsVideos(int channelId)
        {
            List<ChannelVideo> channelsVideos = new List<ChannelVideo>();

            string query = " SELECT id, channel_id, video_id FROM channel_video WHERE channel_id = @channel_id;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);
            command.Parameters.AddWithValue("@channel_id", channelId);

            try
            {
                mySqlConnection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    ChannelVideo channelVideo = new ChannelVideo();

                    channelVideo.Id = reader.GetInt32("id");
                    channelVideo.Channel = DBContext.GetInstance().dbContextChannels.GetChannel(reader.GetInt32("channel_id"));
                    channelVideo.Video = DBContext.GetInstance().dbContextVideos.GetVideo(reader.GetInt32("video_id"));

                    channelsVideos.Add(channelVideo);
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

            return channelsVideos;
        }

        public void Add(ChannelVideo channelVideo)
        {
            string query = $"INSERT INTO channel_video (channel_id, video_id) VALUES (@channel_id, @video_id);";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@channel_id", channelVideo.Channel.Id);
            command.Parameters.AddWithValue("@video_id", channelVideo.Video.Id);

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

        public void Modify(ChannelVideo channelVideo)
        {
            string query = $"UPDATE channel_video SET video_id = @video_id WHERE id = @id;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@id", channelVideo.Id);
            command.Parameters.AddWithValue("@video_id", channelVideo.Video.Id);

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

        public void Delete(ChannelVideo channelVideo)
        {
            string query = $"DELETE FROM channel_video WHERE id = @id;";

            MySqlCommand command = new MySqlCommand(query, mySqlConnection);

            command.Parameters.AddWithValue("@id", channelVideo.Id);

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
