using Application.UseCases.ClinicianCategoryUseCases.Commands.CreateClinicianCategoryCommand;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.ClinicianCategoryUseCases.Commands.CreateClinicianCategoryCommandTests;

public class CreateClinicianCategoryCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly CreateClinicianCategoryCommandValidator _sut = new();

    private static CreateClinicianCategoryCommand CreateClinicianCategoryCommand() => new(
        TestConstants.ValidInitialCategoryName,
        TestConstants.ValidInitialAbbreviation,
        TestConstants.ValidInitialColor,
        [Guid.NewGuid()]);

    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceName_HasValidationErrorForName(string? name)
    {
        // Arrange
        var command = CreateClinicianCategoryCommand() with { Name = name! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCategoryCommand => createClinicianCategoryCommand.Name);
    }

    [Fact]
    public void Validate_WithNameExceedingMaximumLength_HasValidationErrorForName()
    {
        // Arrange
        var command = CreateClinicianCategoryCommand() with { Name = new string(TestConstants.LengthTestPlaceholder, Lengths.CategoryName + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCategoryCommand => createClinicianCategoryCommand.Name);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceAbbreviation_HasValidationErrorForAbbreviation(string? abbreviation)
    {
        // Arrange
        var command = CreateClinicianCategoryCommand() with { Abbreviation = abbreviation! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCategoryCommand => createClinicianCategoryCommand.Abbreviation);
    }
    
    [Fact]
    public void Validate_WithAbbreviationExceedingMaximumLength_HasValidationErrorForAbbreviation()
    {
        // Arrange
        var command = CreateClinicianCategoryCommand() with { Abbreviation = new string(TestConstants.LengthTestPlaceholder, Lengths.Abbreviation + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCategoryCommand => createClinicianCategoryCommand.Abbreviation);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceColor_HasValidationErrorForColor(string? color)
    {
        // Arrange
        var command = CreateClinicianCategoryCommand() with { Color = color! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCategoryCommand => createClinicianCategoryCommand.Color);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidColorsNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithColorNotMatchingRegex_HasValidationErrorForColor(string color)
    {
        // Arrange
        var command = CreateClinicianCategoryCommand() with { Color = color };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCategoryCommand => createClinicianCategoryCommand.Color);
    }

    [Fact]
    public void Validate_WithNullClinicianIds_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var command = CreateClinicianCategoryCommand() with { ClinicianIds = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCategoryCommand => createClinicianCategoryCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithDuplicateClinicianId_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var clinicianId = Guid.NewGuid();
        var command = CreateClinicianCategoryCommand() with { ClinicianIds = [clinicianId, clinicianId] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCategoryCommand => createClinicianCategoryCommand.ClinicianIds);
    }

    [Fact]
    public void Validate_WithEmptyClinicianId_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var command = CreateClinicianCategoryCommand() with { ClinicianIds = [Guid.Empty] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCategoryCommand => createClinicianCategoryCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = CreateClinicianCategoryCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}