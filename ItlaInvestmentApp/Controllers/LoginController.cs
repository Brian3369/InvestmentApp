using InvestmentApp.Core.Application.Dtos.User;
using InvestmentApp.Core.Application.Helpers;
using InvestmentApp.Core.Application.Interfaces;
using InvestmentApp.Core.Application.ViewModels.User;
using InvestmentApp.Core.Domain.Common.Enums;
using ItlaInvestmentApp.Core.Application.Interfaces;
using ItlaInvestmentApp.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace ItlaInvestmentApp.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUserService _userService;
        private readonly IUserSession _userSession;
        public LoginController(IUserService userService, IUserSession userSession)
        {
            _userService = userService;
            _userSession = userSession;
        }

        public IActionResult Index()
        {
            if (_userSession.HasUser())
            {
                UserViewModel user = _userSession.GetUserSeccion();

                if (user != null) 
                {
                    switch (user.Role)
                    {
                        case (int)Role.ADMIN:
                            return RedirectToRoute(new { controller = "Home", action = "Index" });
                        case (int)Role.INVESTOR:
                            return RedirectToRoute(new { controller = "InvestorHome", action = "Index" });
                        default:
                            return RedirectToRoute(new { controller = "Login", action = "Index" });
                    }
                }
            }
            return View(new LoginViewModel() { Password = "", UserName = "" });
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel vm)
        {
            if (_userSession.HasUser())
            {
                UserViewModel user = _userSession.GetUserSeccion();

                if (user != null)
                {
                    switch (user.Role)
                    {
                        case (int)Role.ADMIN:
                            return RedirectToRoute(new { controller = "Home", action = "Index" });
                        case (int)Role.INVESTOR:
                            return RedirectToRoute(new { controller = "InvestorHome", action = "Index" });
                        default:
                            return RedirectToRoute(new { controller = "Login", action = "Index" });
                    }
                }
            }
            if (!ModelState.IsValid)
            {
                vm.Password = "";
                return View(vm);
            }

            UserDto userDto = await _userService.loginAsync(new LoginDto() 
            { 
                UserName = vm.UserName,
                Password = vm.Password 
            });

            if (userDto != null)
            {
                UserViewModel userViewModel = new()
                {
                    Id = userDto.Id,
                    Name = userDto.Name,
                    Email = userDto.Email,
                    UserName = userDto.UserName,
                    LastName = userDto.LastName,
                    Role = userDto.Role,
                    Phone = userDto.Phone,
                    ProfileImage = userDto.ProfileImage
                };

                HttpContext.Session.Set<UserViewModel>("User", userViewModel);
                if (userViewModel.Role == (int)Role.ADMIN)
                {
                    return RedirectToRoute(new { controller = "Home", action = "Index" });
                }
                return RedirectToRoute(new { controller = "InvestorHome", action = "Index" });
            }
            else
            {
                ModelState.AddModelError("userValidation", "Usuario o contraseña incorrectos");
            }

            vm.Password = "";
            return View(vm); 
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("User");
            return RedirectToRoute(new { controller = "Login", action = "Index" });
        }

        public IActionResult Register()
        {
            if (_userSession.HasUser())
            {
                UserViewModel user = _userSession.GetUserSeccion();

                if (user != null)
                {
                    switch (user.Role)
                    {
                        case (int)Role.ADMIN:
                            return RedirectToRoute(new { controller = "Home", action = "Index" });
                        case (int)Role.INVESTOR:
                            return RedirectToRoute(new { controller = "InvestorHome", action = "Index" });
                        default:
                            return RedirectToRoute(new { controller = "Login", action = "Index" });
                    }
                }
            }
            return View(new RegisterViewModel()
            {
                Name = "",
                Email = "",
                UserName = "",
                LastName = "",
                Password = "",
                ConfirmPassword = "",
                Phone = ""
            });
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (_userSession.HasUser())
            {
                UserViewModel user = _userSession.GetUserSeccion();

                if (user != null)
                {
                    switch (user.Role)
                    {
                        case (int)Role.ADMIN:
                            return RedirectToRoute(new { controller = "Home", action = "Index" });
                        case (int)Role.INVESTOR:
                            return RedirectToRoute(new { controller = "InvestorHome", action = "Index" });
                        default:
                            return RedirectToRoute(new { controller = "Login", action = "Index" });
                    }
                }
            }
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            SaveUserDto dto = new()
            {
                Id = 0,
                Name = vm.Name,
                Email = vm.Email,
                LastName = vm.LastName,
                UserName = vm.UserName,
                Password = vm.Password,
                Role = (int)Role.INVESTOR,
                Phone = vm.Phone
            };
            UserDto returnUser = await _userService.AddAsync(dto);

            if (returnUser != null && returnUser.Id != 0)
            {
                dto.Id = returnUser.Id;
                dto.ProfileImage = FileManage.UploadFile(vm.ProfileImageFile,dto.Id,"Users");
                await _userService.UpdateAsync(dto);
            }
            return RedirectToRoute(new { controller = "Login", action = "Index" });
        }

        public IActionResult AccesDenied()
        {
            if (_userSession.HasUser())
            {
                return View();
            }
            return RedirectToRoute(new { controller = "Login", action = "Index" });
        }
    }
}
