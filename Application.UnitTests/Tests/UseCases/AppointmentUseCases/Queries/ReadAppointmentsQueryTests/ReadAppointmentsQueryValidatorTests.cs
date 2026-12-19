using Application.UseCases.AppointmentUseCases.Queries.ReadAppointmentsQuery;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AppointmentUseCases.Queries.ReadAppointmentsQueryTests;

public class ReadAppointmentsQueryValidatorTests
{
    /* - - - Preparation - - - */
    private readonly ReadAppointmentsQueryValidator _sut = new();

    private static ReadAppointmentsQuery ReadAppointmentsQuery() => new(
        TestConstants.DefaultCurrentDateTime,
        TestConstants.DefaultCurrentDateTime.AddDays(7));
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyStartDateTime_HasValidationErrorForStartDateTime()
    {
        // Arrange
        var query = ReadAppointmentsQuery() with
        {
            StartDateTime = default,
            EndDateTime = TestConstants.DefaultCurrentDateTime
        };
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldHaveValidationErrorFor(readAppointmentsQuery => readAppointmentsQuery.StartDateTime);
    }
    
    [Fact]
    public void Validate_WithEmptyEndDateTime_HasValidationErrorForEndDateTime()
    {
        // Arrange
        var query = ReadAppointmentsQuery() with
        {
            StartDateTime = TestConstants.DefaultCurrentDateTime,
            EndDateTime = default
        };
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldHaveValidationErrorFor(readAppointmentsQuery => readAppointmentsQuery.EndDateTime);
    }

    [Fact]
    public void Validate_WithStartDateTimeAfterEndDateTime_HasValidationErrorForStartDateTimeAndEndDateTime()
    {
        // Arrange
        var query = ReadAppointmentsQuery() with
        {
            StartDateTime = TestConstants.DefaultCurrentDateTime.AddDays(7),
            EndDateTime = TestConstants.DefaultCurrentDateTime
        };
     
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldHaveValidationErrorFor(readAppointmentsQuery => readAppointmentsQuery.StartDateTime);
        result.ShouldHaveValidationErrorFor(readAppointmentsQuery => readAppointmentsQuery.EndDateTime);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var query = ReadAppointmentsQuery();
        
        // Act
        var result = _sut.TestValidate(query);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}