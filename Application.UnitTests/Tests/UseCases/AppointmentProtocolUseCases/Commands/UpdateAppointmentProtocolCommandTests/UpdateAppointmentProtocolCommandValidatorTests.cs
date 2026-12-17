using Application.UseCases.AppointmentProtocolUseCases.Commands.UpdateAppointmentProtocolCommand;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AppointmentProtocolUseCases.Commands.UpdateAppointmentProtocolCommandTests;

public class UpdateAppointmentProtocolCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly UpdateAppointmentProtocolCommandValidator _sut = new();

    private static UpdateAppointmentProtocolCommand UpdateAppointmentProtocolCommand() => new(
        Guid.NewGuid(),
        TestConstants.ValidUpdatedSymptoms,
        TestConstants.ValidUpdatedDiagnosis,
        TestConstants.ValidUpdatedTreatment,
        TestConstants.ValidUpdatedAppointmentProtocolRemarks,
        Guid.NewGuid(),
        Guid.NewGuid(),
        [Guid.NewGuid()]);
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyAppointmentProtocolId_HasValidationErrorForAppointmentProtocolId()
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.Id);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithEmptyOrWhitespaceSymptoms_HasValidationErrorForSymptoms(string? symptoms)
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { Symptoms = symptoms };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.Symptoms);
    }
    
    [Fact]
    public void Validate_WithSymptomsExceedingMaximumLength_HasValidationErrorForSymptoms()
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { Symptoms = new string(TestConstants.LengthTestPlaceholder, Lengths.Symptoms + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.Symptoms);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithEmptyOrWhitespaceDiagnosis_HasValidationErrorForDiagnosis(string? diagnosis)
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { Diagnosis = diagnosis };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.Diagnosis);
    }
    
    [Fact]
    public void Validate_WithDiagnosisExceedingMaximumLength_HasValidationErrorForDiagnosis()
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { Diagnosis = new string(TestConstants.LengthTestPlaceholder, Lengths.Diagnosis + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.Diagnosis);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithEmptyOrWhitespaceTreatment_HasValidationErrorForTreatment(string? treatment)
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { Treatment = treatment };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.Treatment);
    }
    
    [Fact]
    public void Validate_WithTreatmentExceedingMaximumLength_HasValidationErrorForTreatment()
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { Treatment = new string(TestConstants.LengthTestPlaceholder, Lengths.Treatment + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.Treatment);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithEmptyOrWhitespaceRemarks_HasValidationErrorForRemarks(string? remarks)
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { Remarks = remarks };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.Remarks);
    }
    
    [Fact]
    public void Validate_WithRemarksExceedingMaximumLength_HasValidationErrorForRemarks()
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { Remarks = new string(TestConstants.LengthTestPlaceholder, Lengths.AppointmentProtocolRemarks + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.Remarks);
    }

    [Fact]
    public void Validate_WithEmptyClinicianId_HasValidationErrorForClinicianId()
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { ClinicianId = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.ClinicianId);
    }
    
    [Fact]
    public void Validate_WithEmptyRoomId_HasValidationErrorForRoomId()
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { RoomId = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.RoomId);
    }
    
    [Fact]
    public void Validate_WithNullDeviceIds_HasValidationErrorForDeviceIds()
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { DeviceIds = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.DeviceIds);
    }
    
    [Fact]
    public void Validate_WithDuplicateDeviceId_HasValidationErrorForDeviceIds()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var command = UpdateAppointmentProtocolCommand() with { DeviceIds = [deviceId, deviceId] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.DeviceIds);
    }
    
    [Fact]
    public void Validate_WithEmptyDeviceId_HasValidationErrorForDeviceIds()
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand() with { DeviceIds = [Guid.Empty] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentProtocolCommand => updateAppointmentProtocolCommand.DeviceIds);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = UpdateAppointmentProtocolCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}