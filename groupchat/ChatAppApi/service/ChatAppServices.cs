using ChatAppApi.Models;
using ChatAppApi.Interfaces;

namespace ChatAppApi.Services
{
    public class UserService : IUserService   // <-- implements the interface
    {
        private readonly List<User> _users = new();

        public bool Register(string username, string password)
        {
            if (_users.Any(u => u.Username == username))
                return false;

            _users.Add(new User { Username = username, Password = password });
            return true;
        }

        public bool Login(string username, string password)
        {
            return _users.Any(u => u.Username == username && u.Password == password);
        }
    }
}