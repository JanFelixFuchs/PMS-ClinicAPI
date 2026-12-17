using Application.UseCases.AppointmentProtocolUseCases.Commands.CompleteAppointmentProtocolCommand;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.AppointmentProtocolUseCases.Commands.CompleteAppointmentProtocolCommandTests;

public class CompleteAppointmentProtocolCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly CompleteAppointmentProtocolCommandValidator _sut = new();
    
    private static CompleteAppointmentProtocolCommand CompleteAppointmentProtocolCommand() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyAppointmentProtocolId_HasValidationErrorForAppointmentProtocolId()
    {
        // Arrange
        var command = CompleteAppointmentProtocolCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(completeAppointmentProtocolCommand => completeAppointmentProtocolCommand.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = CompleteAppointmentProtocolCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}