using InvestmentApp.Core.Application.Helpers;
using InvestmentApp.Core.Application.ViewModels.User;
using InvestmentApp.Core.Domain.Common.Enums;
using ItlaInvestmentApp.Core.Application.Interfaces;

namespace ItlaInvestmentApp.Middlewares
{
    public class UserSession : IUserSession
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserSession(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool HasUser()
        {
            UserViewModel? userViewModel = _httpContextAccessor.HttpContext?.Session.Get<UserViewModel>("User");

            if (userViewModel == null)
            {
                return false;
            }

            return true;
        }

        public UserViewModel? GetUserSeccion()
        {
            UserViewModel? userViewModel = _httpContextAccessor.HttpContext?.Session.Get<UserViewModel>("User");

            if (userViewModel == null)
            {
                return null;
            }

            return userViewModel;
        }

        public bool IsAdmin()
        {
            UserViewModel? userViewModel = _httpContextAccessor.HttpContext?.Session.Get<UserViewModel>("User");

            if (userViewModel == null)
            {
                return false;
            }

            return userViewModel?.Role == (int)Role.ADMIN;
        }
    }
}
