using Application.UseCases.ClinicianUseCases.Commands.ArchiveClinicianCommand;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.ClinicianUseCases.Commands.ArchiveClinicianCommandTests;

public class ArchiveClinicianCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly ArchiveClinicianCommandValidator _sut = new();
    
    private static ArchiveClinicianCommand ArchiveClinicianCommand() => new(Guid.NewGuid());
        
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyClinicianId_HasValidationErrorForClinicianId()
    {
        // Arrange
        var command = ArchiveClinicianCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(archiveClinicianCommand => archiveClinicianCommand.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = ArchiveClinicianCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}