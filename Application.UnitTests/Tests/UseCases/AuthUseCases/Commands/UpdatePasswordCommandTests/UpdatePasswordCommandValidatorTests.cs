using Application.UseCases.AuthUseCases.Commands.UpdatePasswordCommand;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AuthUseCases.Commands.UpdatePasswordCommandTests;

public class UpdatePasswordCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly UpdatePasswordCommandValidator _sut = new();
    
    private static UpdatePasswordCommand UpdatePasswordCommand() => new(
        TestConstants.ValidInitialPassword,
        TestConstants.ValidUpdatedPassword);
    
    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceOldPassword_HasValidationErrorForOldPassword(string? oldPassword)
    {
        // Arrange
        var command = UpdatePasswordCommand() with { OldPassword = oldPassword! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updatePasswordCommand => updatePasswordCommand.OldPassword);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceNewPassword_HasValidationErrorForNewPassword(string? newPassword)
    {
        // Arrange
        var command = UpdatePasswordCommand() with { NewPassword = newPassword! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updatePasswordCommand => updatePasswordCommand.NewPassword);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidPasswordsNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithNewPasswordNotMatchingRegex_HasValidationErrorForNewPassword(string newPassword)
    {
        // Arrange
        var command = UpdatePasswordCommand() with { NewPassword = newPassword };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updatePasswordCommand => updatePasswordCommand.NewPassword);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = UpdatePasswordCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}