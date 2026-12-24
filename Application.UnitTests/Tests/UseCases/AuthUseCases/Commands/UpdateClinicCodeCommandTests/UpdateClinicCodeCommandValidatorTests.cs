using Application.UseCases.AuthUseCases.Commands.UpdateClinicCodeCommand;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AuthUseCases.Commands.UpdateClinicCodeCommandTests;

public class UpdateClinicCodeCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly UpdateClinicCodeCommandValidator _sut = new();
    
    private static UpdateClinicCodeCommand UpdateClinicCodeCommand() => new(
        TestConstants.ValidInitialCode,
        TestConstants.ValidUpdatedCode);
    
    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceOldCode_HasValidationErrorForOldCode(string? oldCode)
    {
        // Arrange
        var command = UpdateClinicCodeCommand() with { OldCode = oldCode! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCodeCommand => updateClinicCodeCommand.OldCode);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceNewCode_HasValidationErrorForNewCode(string? newCode)
    {
        // Arrange
        var command = UpdateClinicCodeCommand() with { NewCode = newCode! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCodeCommand => updateClinicCodeCommand.NewCode);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidCodesNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithNewCodeNotMatchingRegex_HasValidationErrorForNewCode(string newCode)
    {
        // Arrange
        var command = UpdateClinicCodeCommand() with { NewCode = newCode };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCodeCommand => updateClinicCodeCommand.NewCode);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = UpdateClinicCodeCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}