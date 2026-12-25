namespace H26_420_2C3_ST_Web2_ESC.Data
{
    public class DBContext
    {
        private static DBContext instance = null;

        private string connectionString;

        public DBContextVideos dbContextVideos;
        public DBContextUsers dbContextUsers;
        public DBContextChannels dbContextChannels;
        public DBContextChannelsVideos dbContextChannelsVideo;

        public static void Initialiser(string connectionString)
        {
            if (instance == null)
            {
                instance = new DBContext();

                instance.dbContextVideos = new DBContextVideos(connectionString);
                instance.dbContextUsers = new DBContextUsers(connectionString);
                instance.dbContextChannels = new DBContextChannels(connectionString);
                instance.dbContextChannelsVideo = new DBContextChannelsVideos(connectionString);
            }
        }

        public static DBContext GetInstance()
        {
            if (instance == null)
            {
                throw new System.Exception("Le singleton n'a pas été initialisé.");
            }

            return instance;
        }
    }
}
