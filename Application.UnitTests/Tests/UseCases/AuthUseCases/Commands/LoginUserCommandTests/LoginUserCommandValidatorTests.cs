using Application.UseCases.AuthUseCases.Commands.LoginUserCommand;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AuthUseCases.Commands.LoginUserCommandTests;

public class LoginUserCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly LoginUserCommandValidator _sut = new();
    
    private static LoginUserCommand LoginUserCommand() => new(
        TestConstants.ValidInitialCode,
        TestConstants.ValidInitialUsername,
        TestConstants.ValidInitialPassword);
    
    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceCode_HasValidationErrorForCode(string? code)
    {
        // Arrange
        var command = LoginUserCommand() with { Code = code! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(loginUserCommand => loginUserCommand.Code);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceUsername_HasValidationErrorForUsername(string? username)
    {
        // Arrange
        var command = LoginUserCommand() with { Username = username! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(loginUserCommand => loginUserCommand.Username);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespacePassword_HasValidationErrorForPassword(string? password)
    {
        // Arrange
        var command = LoginUserCommand() with { Password = password! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(loginUserCommand => loginUserCommand.Password);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = LoginUserCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}