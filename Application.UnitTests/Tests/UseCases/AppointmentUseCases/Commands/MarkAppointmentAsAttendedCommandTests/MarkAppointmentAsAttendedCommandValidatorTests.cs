using Application.UseCases.AppointmentUseCases.Commands.MarkAppointmentAsAttendedCommand;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.AppointmentUseCases.Commands.MarkAppointmentAsAttendedCommandTests;

public class MarkAppointmentAsAttendedCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly MarkAppointmentAsAttendedCommandValidator _sut = new();
    
    private static MarkAppointmentAsAttendedCommand MarkAppointmentAsAttendedCommand() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyAppointmentId_HasValidationErrorForAppointmentId()
    {
        // Arrange
        var command = MarkAppointmentAsAttendedCommand() with { Id = Guid.Empty };

    // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(markAppointmentAsAttendedCommand => markAppointmentAsAttendedCommand.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = MarkAppointmentAsAttendedCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}