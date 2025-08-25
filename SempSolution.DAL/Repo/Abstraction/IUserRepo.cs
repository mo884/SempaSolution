
namespace SempSolution.DAL.Repo.Abstraction
{
    public interface IUserRepo
    {
        bool Create(User user);
        bool Edit(int UserId , User newUser);
        List<User> GetUsers(Expression<Func<User, bool>>? filter = null);
        User GetById(int UserId);
        bool Delete(int userId);
    }
}
