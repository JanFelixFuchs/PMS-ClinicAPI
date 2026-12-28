using Application.UseCases.AuthUseCases.Commands.UpdateUsernameCommand;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AuthUseCases.Commands.UpdateUsernameCommandTests;

public class UpdateUsernameCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly UpdateUsernameCommandValidator _sut = new();
    
    private static UpdateUsernameCommand UpdateUsernameCommand() => new(
        TestConstants.ValidInitialUsername,
        TestConstants.ValidUpdatedUsername);
    
    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceOldUsername_HasValidationErrorForOldUsername(string? oldUsername)
    {
        // Arrange
        var command = UpdateUsernameCommand() with { OldUsername = oldUsername! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateUsernameCommand => updateUsernameCommand.OldUsername);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceNewUsername_HasValidationErrorForNewUsername(string? newUsername)
    {
        // Arrange
        var command = UpdateUsernameCommand() with { NewUsername = newUsername! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateUsernameCommand => updateUsernameCommand.NewUsername);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidUsernamesNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithNewUsernameNotMatchingRegex_HasValidationErrorForNewUsername(string newUsername)
    {
        // Arrange
        var command = UpdateUsernameCommand() with { NewUsername = newUsername };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateUsernameCommand => updateUsernameCommand.NewUsername);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = UpdateUsernameCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}