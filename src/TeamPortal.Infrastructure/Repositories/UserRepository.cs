using Microsoft.EntityFrameworkCore;
using TeamPortal.Application.Common;
using TeamPortal.Application.Domain.Entities.User;
using TeamPortal.Application.Ports;
using TeamPortal.Infrastructure.Common;
using TeamPortal.Infrastructure.Database;
using TeamPortal.Infrastructure.Extensions;

namespace TeamPortal.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) => _context = context;
        public async Task<IResult<User>> Create(User data)
        {
            try
            {
                var user = new User
                {
                    Id = Guid.NewGuid(),
                    FirstName = data.FirstName,
                    LastName = data.LastName,
                    Patronymic = data.Patronymic,
                    BirthDate = data.BirthDate,
                    PasswordHash = data.PasswordHash,
                    Role = data.Role,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Users.Add(user);

                await _context.SaveChangesAsync();

                return Result<User>.Success(user);
            }
            catch (Exception ex)
            {
                return Result<User>.Failure($"Failed to create user: {ex.Message}");
            }
        }

        public async Task<IResult<PagedResult<User>>> GetByFilter(FilterSet? filter, object? order, int? offset, int? count)
        {
            try
            {
                filter ??= [];
                offset ??= 0;
                count ??= 50;
                var query = _context.Users.AsQueryable()
                    .ApplyFilters(filter);

                var total = await query.CountAsync();

                var items = await query
                    .Skip(offset ?? 0)
                    .Take(count ?? 50)
                    .ToListAsync();

                return Result<PagedResult<User>>.Success(new PagedResult<User>(items, total));
            }
            catch (Exception ex)
            {
                return Result<PagedResult<User>>.Failure($"Failed to load users list: {ex.Message}");
            }
        }

        public async Task<IResult<User>> GetById(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            return user is null
                    ? Result<User>.Failure("User not found")
                    : Result<User>.Success(user);
        }
        public async Task<IResult<User>> Update(User user)
        {
            try
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return Result<User>.Success(user);
            }
            catch (Exception ex)
            {
                return Result<User>.Failure($"Failed to update user: {ex.Message}");
            }
        }
        public async Task<IResult<User>> DeleteById(Guid id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);

                if (user is null)
                {
                    return Result<User>.Failure("User not found");
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return Result<User>.Success(user);
            }
            catch (Exception ex)
            {
                return Result<User>.Failure($"Failed to remove user: {ex.Message}");
            }
        }
    }
}