using Application.UseCases.AppointmentProtocolUseCases.Queries.ReadAppointmentProtocolQuery;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Tests.UseCases.AppointmentProtocolUseCases.Queries.ReadAppointmentProtocolQueryTests;

public class ReadAppointmentProtocolQueryValidatorTests
{
    /* - - - Preparation - - - */
    private readonly ReadAppointmentProtocolQueryValidator _sut = new();
    
    private static ReadAppointmentProtocolQuery ReadAppointmentProtocolQuery() => new(Guid.NewGuid());
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyAppointmentProtocolId_HasValidationErrorForAppointmentProtocolId()
    {
        // Arrange
        var query = ReadAppointmentProtocolQuery() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldHaveValidationErrorFor(readAppointmentProtocolQuery => readAppointmentProtocolQuery.Id);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var query = ReadAppointmentProtocolQuery();
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}