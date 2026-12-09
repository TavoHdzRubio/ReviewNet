using System.Linq.Expressions;
using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Domain.Entities;

namespace Mantenimiento.Application.Users;

internal static class UserProjections
{
    public static readonly Expression<Func<User, UserResponse>> ToResponse = u => new UserResponse(
        u.Id, u.Name, u.LastName, u.Email, u.Phone, u.Active, u.UpdatedAt, u.LastLogin,
        u.ProfileId, u.Profile != null ? u.Profile.Name : "");
}