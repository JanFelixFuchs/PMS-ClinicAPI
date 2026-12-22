using Application.UseCases.ClinicianCategoryUseCases.Commands.DeleteClinicianCategoryCommand;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.ClinicianCategoryUseCases.Commands.DeleteClinicianCategoryCommandTests;

public class DeleteClinicianCategoryCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly DeleteClinicianCategoryCommandValidator _sut = new();
    
    private static DeleteClinicianCategoryCommand DeleteClinicianCategoryCommand() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyClinicianCategoryId_HasValidationErrorForClinicianCategoryId()
    {
        // Arrange
        var command = DeleteClinicianCategoryCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(deleteClinicianCategoryCommand => deleteClinicianCategoryCommand.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = DeleteClinicianCategoryCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}