
using AutoMapper;
using SempSolution.BLL.Helper;

namespace SempSolution.BLL.Service.Impelementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepo userRepo;
        private readonly IMapper mapper;

        public UserService(IMapper mapper, IUserRepo userRepo)
        {
            this.userRepo =userRepo;
            this.mapper=mapper;
        }
        public (bool, string) Create(CreateUserVM user)
        {
            try
            {
                //Get Image Path in server 
                var imagePath= Upload.UploadFile("Files", user.PersonalImag);
                var mappuser = new User(user.Name, user.Age, "Essam", imagePath);

                var result = userRepo.Create(mappuser);
                if (result)
                    return (false, null);
                return (true, "There is error to save user :( ");

            }
            catch (Exception ex)
            {
                return (true, ex.Message);

            }
        }

        public (bool, string, List<GetAllUserVM>) GetAll()
        {
            try
            {
                var users = userRepo.GetUsers();
                var result = mapper.Map<List<GetAllUserVM>>(users);
                //List<GetAllUserVM> result = new();
                //foreach (var useritem in users)
                //{
                //    result.Add(new GetAllUserVM()
                //    {
                //        Id = useritem.Id,
                //        Name = useritem.Name,
                //        Image = useritem.ImagePath
                //    });
                //}
                return (false, null, result);
            }
            catch (Exception ex)
            {
                return (true, ex.Message,null);

            }
        }
    }
}
