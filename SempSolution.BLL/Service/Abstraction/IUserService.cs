namespace SempSolution.BLL.Service.Abstraction
{
    public interface IUserService
    {
        (bool,string) Create(CreateUserVM user);
        (bool, string, List<GetAllUserVM>) GetAll();
    }
}
