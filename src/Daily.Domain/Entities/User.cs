using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class User : Entity<Guid>
{
    private const int MaxLoginLength = 100;
    private const int MaxPasswordLength = 255;

    public string Login { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;

    private User(Guid id, string login, string password) : base(id)
    {
        Login = login;
        Password = password;
    }

    private User() { }

    public static Result<User> Create(string login, string password)
    {
        var validation = Validate(login, password);

        if (!validation.IsSuccess)
            return validation.Error;

        return new User(Guid.NewGuid(), login, password);
    }

    public static Result<User> Create(Guid id, string login, string password)
    {
        if (id == Guid.Empty)
            return Error.User.EmptyId;

        var validation = Validate(login, password);

        if (!validation.IsSuccess)
            return validation.Error;

        return new User(id, login, password);
    }

    public Result Rename(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
            return Error.User.EmptyLogin;

        if (login.Length > MaxLoginLength)
            return Error.User.LoginTooLong(MaxLoginLength);

        Login = login;

        return Result.Success();
    }

    public Result ChangePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return Error.User.EmptyPassword;

        if (password.Length > MaxPasswordLength)
            return Error.User.PasswordTooLong(MaxPasswordLength);

        Password = password;

        return Result.Success();
    }

    private static Result Validate(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login))
            return Error.User.EmptyLogin;

        if (login.Length > MaxLoginLength)
            return Error.User.LoginTooLong(MaxLoginLength);

        if (string.IsNullOrWhiteSpace(password))
            return Error.User.EmptyPassword;

        if (password.Length > MaxPasswordLength)
            return Error.User.PasswordTooLong(MaxPasswordLength);

        return Result.Success();
    }
}
