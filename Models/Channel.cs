#nullable disable
namespace H26_420_2C3_ST_Web2_ESC.Models
{
    public class Channel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsVisible { get; set; }
        public User User { get; set; } = new User();
        public List<Video> Videos { get; set; } = new List<Video>();
    }
}
