using HiddenChargesAnalyzer.Models;

namespace HiddenChargesAnalyzer.Services
{
    public class UserService : IUserService
    {
        private readonly List<User> _users = new();
        public void AddUser(User user) => _users.Add(user);
        public List<User> GetUsers() => _users;
    }
}
