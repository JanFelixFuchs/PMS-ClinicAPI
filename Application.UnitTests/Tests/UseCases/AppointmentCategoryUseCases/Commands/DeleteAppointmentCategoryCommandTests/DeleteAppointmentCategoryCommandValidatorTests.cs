using Application.UseCases.AppointmentCategoryUseCases.Commands.DeleteAppointmentCategoryCommand;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.AppointmentCategoryUseCases.Commands.DeleteAppointmentCategoryCommandTests;

public class DeleteAppointmentCategoryCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly DeleteAppointmentCategoryCommandValidator _sut = new();
    
    private static DeleteAppointmentCategoryCommand DeleteAppointmentCategoryCommand() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyAppointmentCategoryId_HasValidationErrorForAppointmentCategoryId()
    {
        // Arrange
        var command = DeleteAppointmentCategoryCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(deleteAppointmentCategoryCommand => deleteAppointmentCategoryCommand.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var query = DeleteAppointmentCategoryCommand();
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}