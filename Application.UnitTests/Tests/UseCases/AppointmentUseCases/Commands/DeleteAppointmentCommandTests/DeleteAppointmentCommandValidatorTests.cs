using Application.UseCases.AppointmentUseCases.Commands.DeleteAppointmentCommand;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.AppointmentUseCases.Commands.DeleteAppointmentCommandTests;

public class DeleteAppointmentCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly DeleteAppointmentCommandValidator _sut = new();
    
    private static DeleteAppointmentCommand DeleteAppointmentCommand() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyAppointmentId_HasValidationErrorForAppointmentId()
    {
        // Arrange
        var command = DeleteAppointmentCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(deleteAppointmentCommand => deleteAppointmentCommand.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = DeleteAppointmentCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}