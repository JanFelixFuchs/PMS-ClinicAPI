using Application.UseCases.AppointmentCategoryUseCases.Queries.ReadAppointmentCategoryQuery;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.AppointmentCategoryUseCases.Queries.ReadAppointmentCategoryQueryTests;

public class ReadAppointmentCategoryQueryValidatorTests
{
    /* - - - Preparation - - - */
    private readonly ReadAppointmentCategoryQueryValidator _sut = new();
    
    private static ReadAppointmentCategoryQuery ReadAppointmentCategoryQuery() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyAppointmentCategoryId_HasValidationErrorForAppointmentCategoryId()
    {
        // Arrange
        var query = ReadAppointmentCategoryQuery() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldHaveValidationErrorFor(readAppointmentCategoryQuery => readAppointmentCategoryQuery.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var query = ReadAppointmentCategoryQuery();
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}