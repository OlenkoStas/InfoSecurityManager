using InfoSecurityManager.Data;
using InfoSecurityManager.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace InfoSecurityManager.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext _dbContext;

        public UserService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<UserListViewModel>> GetUsersWithRoles()
        {
            var query = from u in _dbContext.Users
                        join ur in _dbContext.UserRoles on u.Id equals ur.UserId
                        join r in _dbContext.Roles on ur.RoleId equals r.Id
                        select new
                        {
                            u.Id,
                            u.Email,
                            u.EmailConfirmed,
                            u.UserName,
                            Role = r.Name,
                            u.LockoutEnabled,
                            u.LockoutEnd
                        };

            var users = await query.ToListAsync();
            var result = new List<UserListViewModel>();

            foreach (var group in users.GroupBy(g => g.Id))
            {
                var user = group.First();

                result.Add(new UserListViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    EmailConfirmed = user.EmailConfirmed,
                    UserName = user.UserName,
                    Roles = group.Select(r => r.Role).ToList(),
                    IsLockedOut = user.LockoutEnabled && user.LockoutEnd.HasValue && user.LockoutEnd.Value.UtcDateTime >= DateTime.Now 
                });
            }

            return result;
        }
    }
}
