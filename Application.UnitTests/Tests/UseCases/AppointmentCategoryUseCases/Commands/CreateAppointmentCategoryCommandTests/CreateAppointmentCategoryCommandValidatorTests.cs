using Application.UseCases.AppointmentCategoryUseCases.Commands.CreateAppointmentCategoryCommand;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AppointmentCategoryUseCases.Commands.CreateAppointmentCategoryCommandTests;

public class CreateAppointmentCategoryCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly CreateAppointmentCategoryCommandValidator _sut = new();

    private static CreateAppointmentCategoryCommand CreateAppointmentCategoryCommand() => new(
        TestConstants.ValidInitialCategoryName,
        TestConstants.ValidInitialAbbreviation,
        TestConstants.ValidInitialColor);

    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceName_HasValidationErrorForName(string? name)
    {
        // Arrange
        var command = CreateAppointmentCategoryCommand() with { Name = name! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCategoryCommand => createAppointmentCategoryCommand.Name);
    }

    [Fact]
    public void Validate_WithNameExceedingMaximumLength_HasValidationErrorForName()
    {
        // Arrange
        var command = CreateAppointmentCategoryCommand() with { Name = new string(TestConstants.LengthTestPlaceholder, Lengths.CategoryName + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCategoryCommand => createAppointmentCategoryCommand.Name);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceAbbreviation_HasValidationErrorForAbbreviation(string? abbreviation)
    {
        // Arrange
        var command = CreateAppointmentCategoryCommand() with { Abbreviation = abbreviation! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCategoryCommand => createAppointmentCategoryCommand.Abbreviation);
    }
    
    [Fact]
    public void Validate_WithAbbreviationExceedingMaximumLength_HasValidationErrorForAbbreviation()
    {
        // Arrange
        var command = CreateAppointmentCategoryCommand() with { Abbreviation = new string(TestConstants.LengthTestPlaceholder, Lengths.Abbreviation + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCategoryCommand => createAppointmentCategoryCommand.Abbreviation);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceColor_HasValidationErrorForColor(string? color)
    {
        // Arrange
        var command = CreateAppointmentCategoryCommand() with { Color = color! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCategoryCommand => createAppointmentCategoryCommand.Color);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidColorsNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithColorNotMatchingRegex_HasValidationErrorForColor(string color)
    {
        // Arrange
        var command = CreateAppointmentCategoryCommand() with { Color = color };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCategoryCommand => createAppointmentCategoryCommand.Color);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = CreateAppointmentCategoryCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}