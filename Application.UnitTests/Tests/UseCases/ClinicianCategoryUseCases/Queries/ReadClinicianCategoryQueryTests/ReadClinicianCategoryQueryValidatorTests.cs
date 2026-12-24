using Application.UseCases.ClinicianCategoryUseCases.Queries.ReadClinicianCategoryQuery;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.ClinicianCategoryUseCases.Queries.ReadClinicianCategoryQueryTests;

public class ReadClinicianCategoryQueryValidatorTests
{
    /* - - - Preparation - - - */
    private readonly ReadClinicianCategoryQueryValidator _sut = new();
    
    private static ReadClinicianCategoryQuery ReadClinicianCategoryQuery() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyClinicianCategoryId_HasValidationErrorForClinicianCategoryId()
    {
        // Arrange
        var query = ReadClinicianCategoryQuery() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldHaveValidationErrorFor(readClinicianCategoryQuery => readClinicianCategoryQuery.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var query = ReadClinicianCategoryQuery();
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}