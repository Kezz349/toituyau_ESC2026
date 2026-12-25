#nullable disable
namespace H26_420_2C3_ST_Web2_ESC.Models
{
    public class Video
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string FilePath { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime ReleaseDate { get; set; }
        public User User { get; set; } = new User();
        public List<Channel> Channels { get; set; } = new List<Channel>();
        public string FileName { get; set; }
    }
}
