
using Common.DTO;

namespace WebApplication2.Models
{
    public class RegisterUserModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }

        public static implicit operator RegisterUserModel(UserDTO v)
        {
            throw new NotImplementedException();
        }
    }
}
