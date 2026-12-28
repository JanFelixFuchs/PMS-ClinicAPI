using Application.UseCases.ResultUseCases.Queries.ReadResultQuery;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.ResultUseCases.Queries.ReadResultQueryTests;

public class ReadResultQueryValidatorTests
{
    /* - - - Preparation - - - */
    private readonly ReadResultQueryValidator _sut = new();
    
    private static ReadResultQuery ReadResultQuery() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyResultId_HasValidationErrorForResultId()
    {
        // Arrange
        var query = ReadResultQuery() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldHaveValidationErrorFor(readResultQuery => readResultQuery.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var query = ReadResultQuery();
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}