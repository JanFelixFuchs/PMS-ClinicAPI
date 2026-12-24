using Application.UseCases.ClinicianUseCases.Commands.UnarchiveClinicianCommand;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.ClinicianUseCases.Commands.UnarchiveClinicianCommandTests;

public class UnarchiveClinicianCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly UnarchiveClinicianCommandValidator _sut = new();
    
    private static UnarchiveClinicianCommand UnarchiveClinicianCommand() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyClinicianId_HasValidationErrorForClinicianId()
    {
        // Arrange
        var command = UnarchiveClinicianCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(unarchiveClinicianCommand => unarchiveClinicianCommand.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = UnarchiveClinicianCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}