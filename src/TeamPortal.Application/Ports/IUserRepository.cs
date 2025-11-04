using TeamPortal.Application.Common;
using TeamPortal.Application.Domain.Entities.User;

namespace TeamPortal.Application.Ports;
public interface IUserRepository
{
    Task<IResult<User>> GetById(Guid id);
    Task<IResult<PagedResult<User>>> GetByFilter(FilterSet? filter, object? order, int? offset, int? count);
    Task<IResult<User>> Create(User data);
    Task<IResult<User>> Update(User data);
    Task<IResult<User>> DeleteById(Guid id);
}