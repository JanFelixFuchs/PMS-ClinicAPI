using Application.UseCases.AppointmentCategoryUseCases.Commands.UpdateAppointmentCategoryCommand;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AppointmentCategoryUseCases.Commands.UpdateAppointmentCategoryCommandTests;

public class UpdateAppointmentCategoryCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly UpdateAppointmentCategoryCommandValidator _sut = new();

    private static UpdateAppointmentCategoryCommand UpdateAppointmentCategoryCommand() => new(
        Guid.NewGuid(),
        TestConstants.ValidUpdatedCategoryName,
        TestConstants.ValidUpdatedAbbreviation,
        TestConstants.ValidUpdatedColor);

    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyAppointmentCategoryId_HasValidationErrorForAppointmentCategoryId()
    {
        // Arrange
        var command = UpdateAppointmentCategoryCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCategoryCommand => updateAppointmentCategoryCommand.Id);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceName_HasValidationErrorForName(string? name)
    {
        // Arrange
        var command = UpdateAppointmentCategoryCommand() with { Name = name! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCategoryCommand => updateAppointmentCategoryCommand.Name);
    }

    [Fact]
    public void Validate_WithNameExceedingMaximumLength_HasValidationErrorForName()
    {
        // Arrange
        var command = UpdateAppointmentCategoryCommand() with { Name = new string(TestConstants.LengthTestPlaceholder, Lengths.CategoryName + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCategoryCommand => updateAppointmentCategoryCommand.Name);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceAbbreviation_HasValidationErrorForAbbreviation(string? abbreviation)
    {
        // Arrange
        var command = UpdateAppointmentCategoryCommand() with { Abbreviation = abbreviation! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCategoryCommand => updateAppointmentCategoryCommand.Abbreviation);
    }
    
    [Fact]
    public void Validate_WithAbbreviationExceedingMaximumLength_HasValidationErrorForAbbreviation()
    {
        // Arrange
        var command = UpdateAppointmentCategoryCommand() with { Abbreviation = new string(TestConstants.LengthTestPlaceholder, Lengths.Abbreviation + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCategoryCommand => updateAppointmentCategoryCommand.Abbreviation);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceColor_HasValidationErrorForColor(string? color)
    {
        // Arrange
        var command = UpdateAppointmentCategoryCommand() with { Color = color! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCategoryCommand => updateAppointmentCategoryCommand.Color);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidColorsNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithColorNotMatchingRegex_HasValidationErrorForColor(string color)
    {
        // Arrange
        var command = UpdateAppointmentCategoryCommand() with { Color = color };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCategoryCommand => updateAppointmentCategoryCommand.Color);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = UpdateAppointmentCategoryCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}