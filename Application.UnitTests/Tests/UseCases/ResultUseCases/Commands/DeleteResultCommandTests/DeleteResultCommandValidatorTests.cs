using Application.UseCases.ResultUseCases.Commands.DeleteResultCommand;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.ResultUseCases.Commands.DeleteResultCommandTests;

public class DeleteResultCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly DeleteResultCommandValidator _sut = new();
    
    private static DeleteResultCommand DeleteResultCommand() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyResultId_HasValidationErrorForResultId()
    {
        // Arrange
        var command = DeleteResultCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(deleteResultCommand => deleteResultCommand.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = DeleteResultCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}