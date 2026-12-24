using Application.UseCases.AuthUseCases.Commands.RefreshTokensCommand;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AuthUseCases.Commands.RefreshTokensCommandTests;

public class RefreshTokensCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly RefreshTokensCommandValidator _sut = new();
    
    private static RefreshTokensCommand RefreshTokensCommand() => new(TestConstants.ValidInitialRefreshToken);
    
    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceRefreshToken_HasValidationErrorForRefreshToken(string? refreshToken)
    {
        // Arrange
        var command = new RefreshTokensCommand(refreshToken!);

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(refreshTokensCommand => refreshTokensCommand.RefreshToken);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = RefreshTokensCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}