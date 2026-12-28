using Application.UseCases.ClinicianUseCases.Commands.DeleteClinicianCommand;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.ClinicianUseCases.Commands.DeleteClinicianCommandTests;

public class DeleteClinicianCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly DeleteClinicianCommandValidator _sut = new();
    
    private static DeleteClinicianCommand DeleteClinicianCommand() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyClinicianId_HasValidationErrorForClinicianId()
    {
        // Arrange
        var command = DeleteClinicianCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(deleteClinicianCommand => deleteClinicianCommand.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = DeleteClinicianCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}