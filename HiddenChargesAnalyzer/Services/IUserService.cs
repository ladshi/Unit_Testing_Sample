using HiddenChargesAnalyzer.Models;

namespace HiddenChargesAnalyzer.Services
{
    public interface IUserService
    {
        void AddUser(User user);
        List<User> GetUsers();
    }
}
