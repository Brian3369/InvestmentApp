using InvestmentApp.Core.Application.Dtos.User;
using InvestmentApp.Core.Domain.Entities;

namespace InvestmentApp.Core.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> AddAsync(SaveUserDto dto);
        Task<bool> UpdateAsync(SaveUserDto dto);
        Task<bool> DeleteAsync(int id);
        Task<List<UserDto>> GetAll();
        Task<List<UserDto>> GetAllWithInclude();
        Task<UserDto?> GetById(int id);
        Task<UserDto> loginAsync(LoginDto dto);
    }
}