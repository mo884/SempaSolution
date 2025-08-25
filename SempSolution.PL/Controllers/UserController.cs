using Microsoft.AspNetCore.Mvc;
using SempSolution.BLL.ModelVM.User;
using SempSolution.BLL.Service.Abstraction;
using SempSolution.BLL.Service.Impelementation;

namespace SempSolution.PL.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService userService;
        //Tigth
        public UserController(IUserService userService)
        {
          this.userService = userService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var result = userService.GetAll();
            if (result.Item1 == true)
                ViewBag.Message = result.Item2;
            return View(result.Item3);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateUserVM createUserVM)
        {
            if(ModelState.IsValid)
            {
                var result = userService.Create(createUserVM);
                if (result.Item1 == false)
                    return RedirectToAction("GetAll", "User");
                ViewBag.Message = result.Item2;
            }
            return View(createUserVM);
        }
    }
}
