using InvestmentApp.Core.Application.Helpers;
using InvestmentApp.Core.Domain.Entities;
using InvestmentApp.Core.Domain.Interfaces;
using InvestmentApp.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace InvestmentApp.Infrastructure.Persistence.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly InvestmentAppContext _context;
        public UserRepository(InvestmentAppContext context) : base(context)
        {
            _context = context;
        }

        public async Task<User> LoginAsync(string userName, string password)
        {
            string passwordEncryted = PasswordEncryptation.ComputeSha256Hash(password);
            User? user = await _context.Set<User>().FirstOrDefaultAsync
            (u => u.UserName == userName && u.Password == passwordEncryted);
            return user;
        }
    }
}