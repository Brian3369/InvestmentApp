using InvestmentApp.Core.Application.ViewModels.User;

namespace ItlaInvestmentApp.Core.Application.Interfaces
{
    public interface IUserSession
    {
        UserViewModel? GetUserSeccion();
        bool HasUser();
        public bool IsAdmin();
    }
}