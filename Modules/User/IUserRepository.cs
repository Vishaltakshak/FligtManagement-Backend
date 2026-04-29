using FinalProjectFlightManagement.Modules.Model;

namespace FinalProjectFlightManagement.Repository.Interface
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
        Task<bool> EmailExistAsync(string email);
    }
}