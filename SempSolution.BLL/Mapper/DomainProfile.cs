using AutoMapper;

namespace SempSolution.BLL.Mapper
{
    public class DomainProfile:Profile
    {
        public DomainProfile()
        {
            CreateMap<User,GetAllUserVM> ().ReverseMap();
        

        }
    }
}
