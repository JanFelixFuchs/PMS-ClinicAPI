using Application.UseCases.ClinicianUseCases.Commands.CreateClinicianCommand;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.ClinicianUseCases.Commands.CreateClinicianCommandTests;

public class CreateClinicianCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly CreateClinicianCommandValidator _sut = new();

    private static CreateClinicianCommand CreateClinicianCommand() => new(
        TestConstants.ValidInitialClinicianFirstName,
        TestConstants.ValidInitialClinicianLastName,
        [Guid.NewGuid()]);
    
    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceFirstName_HasValidationErrorForFirstName(string? firstName)
    {
        // Arrange
        var command = CreateClinicianCommand() with { FirstName = firstName! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCommand => createClinicianCommand.FirstName);
    }

    [Fact]
    public void Validate_WithFirstNameExceedingMaximumLength_HasValidationErrorForFirstName()
    {
        // Arrange
        var command = CreateClinicianCommand() with { FirstName = new string(TestConstants.LengthTestPlaceholder, Lengths.FirstName + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCommand => createClinicianCommand.FirstName);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceLastName_HasValidationErrorForLastName(string? lastName)
    {
        // Arrange
        var command = CreateClinicianCommand() with { LastName = lastName! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCommand => createClinicianCommand.LastName);
    }
    
    [Fact]
    public void Validate_WithLastNameExceedingMaximumLength_HasValidationErrorForLastName()
    {
        // Arrange
        var command = CreateClinicianCommand() with { LastName = new string(TestConstants.LengthTestPlaceholder, Lengths.LastName + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCommand => createClinicianCommand.LastName);
    }
    
    [Fact]
    public void Validate_WithNullClinicianCategoryIds_HasValidationErrorForClinicianCategoryIds()
    {
        // Arrange
        var command = CreateClinicianCommand() with { ClinicianCategoryIds = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCommand => createClinicianCommand.ClinicianCategoryIds);
    }
    
    [Fact]
    public void Validate_WithDuplicateClinicianCategoryId_HasValidationErrorForClinicianCategoryIds()
    {
        // Arrange
        var clinicianCategoryId = Guid.NewGuid();
        var command = CreateClinicianCommand() with { ClinicianCategoryIds = [clinicianCategoryId, clinicianCategoryId] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCommand => createClinicianCommand.ClinicianCategoryIds);
    }
    
    [Fact]
    public void Validate_WithEmptyClinicianCategoryId_HasValidationErrorForClinicianCategoryIds()
    {
        // Arrange
        var command = CreateClinicianCommand() with { ClinicianCategoryIds = [Guid.Empty] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createClinicianCommand => createClinicianCommand.ClinicianCategoryIds);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = CreateClinicianCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}