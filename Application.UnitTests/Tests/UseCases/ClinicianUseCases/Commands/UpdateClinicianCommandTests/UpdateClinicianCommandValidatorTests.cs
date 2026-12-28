using Application.UseCases.ClinicianUseCases.Commands.UpdateClinicianCommand;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.ClinicianUseCases.Commands.UpdateClinicianCommandTests;

public class UpdateClinicianCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly UpdateClinicianCommandValidator _sut = new();

    private static UpdateClinicianCommand UpdateClinicianCommand() => new(
        Guid.NewGuid(),
        TestConstants.ValidUpdatedClinicianLastName,
        [Guid.NewGuid()]);
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyClinicianId_HasValidationErrorForClinicianId()
    {
        // Arrange
        var command = UpdateClinicianCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCommand => updateClinicianCommand.Id);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceLastName_HasValidationErrorForLastName(string? lastName)
    {
        // Arrange
        var command = UpdateClinicianCommand() with { LastName = lastName! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCommand => updateClinicianCommand.LastName);
    }
    
    [Fact]
    public void Validate_WithLastNameExceedingMaximumLength_HasValidationErrorForLastName()
    {
        // Arrange
        var command = UpdateClinicianCommand() with { LastName = new string(TestConstants.LengthTestPlaceholder, Lengths.LastName + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCommand => updateClinicianCommand.LastName);
    }
    
    [Fact]
    public void Validate_WithNullClinicianCategoryIds_HasValidationErrorForClinicianCategoryIds()
    {
        // Arrange
        var command = UpdateClinicianCommand() with { ClinicianCategoryIds = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCommand => updateClinicianCommand.ClinicianCategoryIds);
    }
    
    [Fact]
    public void Validate_WithDuplicateClinicianCategoryId_HasValidationErrorForClinicianCategoryIds()
    {
        // Arrange
        var clinicianCategoryId = Guid.NewGuid();
        var command = UpdateClinicianCommand() with { ClinicianCategoryIds = [clinicianCategoryId, clinicianCategoryId] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCommand => updateClinicianCommand.ClinicianCategoryIds);
    }
    
    [Fact]
    public void Validate_WithEmptyClinicianCategoryId_HasValidationErrorForClinicianCategoryIds()
    {
        // Arrange
        var command = UpdateClinicianCommand() with { ClinicianCategoryIds = [Guid.Empty] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicianCommand => updateClinicianCommand.ClinicianCategoryIds);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = UpdateClinicianCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}