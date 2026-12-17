using Application.UseCases.AppointmentProtocolUseCases.Commands.StartAppointmentProtocolCommand;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.AppointmentProtocolUseCases.Commands.StartAppointmentProtocolCommandTests;

public class StartAppointmentProtocolCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly StartAppointmentProtocolCommandValidator _sut = new();
    
    private static StartAppointmentProtocolCommand StartAppointmentProtocolCommand() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyAppointmentProtocolId_HasValidationErrorForAppointmentProtocolId()
    {
        // Arrange
        var command = StartAppointmentProtocolCommand() with { Id = Guid.Empty };

    // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(startAppointmentProtocolCommand => startAppointmentProtocolCommand.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = StartAppointmentProtocolCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}