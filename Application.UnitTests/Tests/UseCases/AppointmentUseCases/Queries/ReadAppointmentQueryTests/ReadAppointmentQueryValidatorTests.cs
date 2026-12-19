using Application.UseCases.AppointmentUseCases.Queries.ReadAppointmentQuery;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.AppointmentUseCases.Queries.ReadAppointmentQueryTests;

public class ReadAppointmentQueryValidatorTests
{
    /* - - - Preparation - - - */
    private readonly ReadAppointmentQueryValidator _sut = new();
    
    private static ReadAppointmentQuery ReadAppointmentQuery() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyAppointmentId_HasValidationErrorForAppointmentId()
    {
        // Arrange
        var query = ReadAppointmentQuery() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldHaveValidationErrorFor(readAppointmentQuery => readAppointmentQuery.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var query = ReadAppointmentQuery();
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}