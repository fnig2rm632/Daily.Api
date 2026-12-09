
using Daily.Domain.Common;
using Daily.Domain.Entities;
using Xunit;

namespace Daily.UnitTests.Domain;

public class UserTest
{
    [Fact]
    public void Create_Valid_Returns_Success_With_New_Id()
    {
        var result = User.Create("serafim", "hash");

        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value!.Id);
        Assert.Equal("serafim", result.Value.Login);
    }

    [Fact]
    public void Create_Empty_Login_Returns_Validation_Error()
    {
        var result = User.Create("", "hash");

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.User.EmptyLogin, result.Error);
    }

    [Fact]
    public void Create_Too_Long_Login_Returns_Validation_Error()
    {
        var result = User.Create(new string('a', 101), "hash");

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.User.LoginTooLong(100), result.Error);
    }

    [Fact]
    public void Create_Empty_Password_Returns_Validation_Error()
    {
        var result = User.Create("serafim", "");

        Assert.False(result.IsSuccess);
        Assert.Equal(Error.User.EmptyPassword, result.Error);
    }
}
