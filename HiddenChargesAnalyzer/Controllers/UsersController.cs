using HiddenChargesAnalyzer.Models;
using HiddenChargesAnalyzer.Services;
using Microsoft.AspNetCore.Mvc;

namespace HiddenChargesAnalyzer.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService) => _userService = userService;

        [HttpGet] public IActionResult Get() => Ok(_userService.GetUsers());
        [HttpPost] public IActionResult Add(User user) { _userService.AddUser(user); return Ok(); }
    }
}
