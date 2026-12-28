using Application.UseCases.ClinicianCategoryUseCases.Commands.UpdateClinicianCategoryCommand;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.ClinicianCategoryUseCases.Commands.UpdateClinicianCategoryCommandTests;

public class UpdateClinicianCategoryCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly UpdateClinicianCategoryCommandValidator _sut = new();

    private static UpdateClinicianCategoryCommand UpdateClinicianCategoryCommand() => new(
        Guid.NewGuid(),
        TestConstants.ValidUpdatedCategoryName,
        TestConstants.ValidUpdatedAbbreviation,
        TestConstants.ValidUpdatedColor,
        [Guid.NewGuid()]);

    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyClinicianCategoryId_HasValidationErrorForClinicianCategoryId()
    {
        // Arrange
        var command = UpdateClinicianCategoryCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCategoryCommand => updateClinicianCategoryCommand.Id);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceName_HasValidationErrorForName(string? name)
    {
        // Arrange
        var command = UpdateClinicianCategoryCommand() with { Name = name! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCategoryCommand => updateClinicianCategoryCommand.Name);
    }

    [Fact]
    public void Validate_WithNameExceedingMaximumLength_HasValidationErrorForName()
    {
        // Arrange
        var command = UpdateClinicianCategoryCommand() with { Name = new string(TestConstants.LengthTestPlaceholder, Lengths.CategoryName + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCategoryCommand => updateClinicianCategoryCommand.Name);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceAbbreviation_HasValidationErrorForAbbreviation(string? abbreviation)
    {
        // Arrange
        var command = UpdateClinicianCategoryCommand() with { Abbreviation = abbreviation! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCategoryCommand => updateClinicianCategoryCommand.Abbreviation);
    }
    
    [Fact]
    public void Validate_WithAbbreviationExceedingMaximumLength_HasValidationErrorForAbbreviation()
    {
        // Arrange
        var command = UpdateClinicianCategoryCommand() with { Abbreviation = new string(TestConstants.LengthTestPlaceholder, Lengths.Abbreviation + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCategoryCommand => updateClinicianCategoryCommand.Abbreviation);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceColor_HasValidationErrorForColor(string? color)
    {
        // Arrange
        var command = UpdateClinicianCategoryCommand() with { Color = color! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCategoryCommand => updateClinicianCategoryCommand.Color);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidColorsNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithColorNotMatchingRegex_HasValidationErrorForColor(string color)
    {
        // Arrange
        var command = UpdateClinicianCategoryCommand() with { Color = color };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCategoryCommand => updateClinicianCategoryCommand.Color);
    }

    [Fact]
    public void Validate_WithNullClinicianIds_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var command = UpdateClinicianCategoryCommand() with { ClinicianIds = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCategoryCommand => updateClinicianCategoryCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithDuplicateClinicianId_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var clinicianId = Guid.NewGuid();
        var command = UpdateClinicianCategoryCommand() with { ClinicianIds = [clinicianId, clinicianId] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCategoryCommand => updateClinicianCategoryCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithEmptyClinicianId_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var command = UpdateClinicianCategoryCommand() with { ClinicianIds = [Guid.Empty] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCategoryCommand => updateClinicianCategoryCommand.ClinicianIds);
    }

    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = UpdateClinicianCategoryCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}