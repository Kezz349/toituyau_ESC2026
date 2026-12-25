#nullable disable
namespace H26_420_2C3_ST_Web2_ESC.Models
{
    public enum Role { User, Admin };

    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }
    }
}
