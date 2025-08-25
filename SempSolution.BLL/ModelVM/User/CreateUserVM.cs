
namespace SempSolution.BLL.ModelVM.User
{
    public class CreateUserVM
    {
        [Required(ErrorMessage ="Name is required :(")]
        [MinLength(2,ErrorMessage = "Plz Enter Length bigger Than 2 :(")]
        public string Name { get;  set; }
        [Range(18,60,ErrorMessage ="Age must be Between 18 -60")]
        public int Age { get;  set; }
        public IFormFile PersonalImag { get; set; }
    }
}
