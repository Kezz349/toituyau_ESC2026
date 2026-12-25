namespace H26_420_2C3_ST_Web2_ESC.Models
{
    public class ChannelVideo
    {
        public int Id { get; set; }
        public Channel Channel { get; set; } = new Channel();
        public Video Video { get; set; } = new Video();
        public User User { get; set; } = new User();
    }
}
