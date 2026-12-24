using Application.UseCases.ClinicianUseCases.Queries.ReadClinicianQuery;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.ClinicianUseCases.Queries.ReadClinicianQueryTests;

public class ReadClinicianQueryValidatorTests
{
    /* - - - Preparation - - - */
    private readonly ReadClinicianQueryValidator _sut = new();
    
    private static ReadClinicianQuery ReadClinicianQuery() => new(Guid.NewGuid());
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyClinicianId_HasValidationErrorForClinicianId()
    {
        // Arrange
        var query = ReadClinicianQuery() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldHaveValidationErrorFor(readClinicianQuery => readClinicianQuery.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var query = ReadClinicianQuery();
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}