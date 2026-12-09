using UserEntity = Daily.Domain.Entities.User;

namespace Daily.Application.CQRS.Responses.User;

public class UserResponse
{
    public Guid Id { get; private set; }
    public string Login { get; private set; } = string.Empty;

    public static UserResponse From(UserEntity user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Login = user.Login
        };
    }
}
