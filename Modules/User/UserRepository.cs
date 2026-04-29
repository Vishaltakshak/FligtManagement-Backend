using FinalProjectFlightManagement.Infrastructure.Data;
using FinalProjectFlightManagement.Modules.Model;
using FinalProjectFlightManagement.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectFlightManagement.Repository.Implementation
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(FLightContext context): base(context)
        {

        }
        public async Task<User> GetByEmailAsync(string email)
        {
            var users = await _context.Users
                         .FromSqlInterpolated($"Exec sp_GetUserByEmail @Email = {email}")
                         .ToListAsync();
            return users.FirstOrDefault();
        }
        public async Task<bool> EmailExistAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.UserEmail == email);
        }
    }
}

