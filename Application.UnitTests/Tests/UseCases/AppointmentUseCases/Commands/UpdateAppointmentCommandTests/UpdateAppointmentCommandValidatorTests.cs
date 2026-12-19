using Application.Common.Providers;
using Application.UnitTests.Utils.Helper;
using Application.UseCases.AppointmentUseCases.Commands.UpdateAppointmentCommand;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AppointmentUseCases.Commands.UpdateAppointmentCommandTests;

public class UpdateAppointmentCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly IDateTimeProvider _dateTimeProvider = SubstituteCreationHelper.CreateDateTimeProviderSubstitute();
    private readonly UpdateAppointmentCommandValidator _sut;
    
    private UpdateAppointmentCommand UpdateAppointmentCommand() => new(
        Guid.NewGuid(),
        TestConstants.ValidInitialAppointmentTitle,
        _dateTimeProvider.UtcNow,
        _dateTimeProvider.UtcNow.AddMinutes(30), 
        [Guid.NewGuid()],
        Guid.NewGuid(),
        Guid.NewGuid(),
        [Guid.NewGuid()],
        [Guid.NewGuid()]);

    public UpdateAppointmentCommandValidatorTests()
    {
        _sut = new UpdateAppointmentCommandValidator(_dateTimeProvider);
    }
    
    
    /* - - - Method: Validate - - - */
    [Fact]
    public void Validate_WithEmptyAppointmentId_HasValidationErrorForAppointmentId()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { Id = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.Id);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceTitle_HasValidationErrorForTitle(string? title)
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { Title = title! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.Title);
    }

    [Fact]
    public void Validate_WithTitleExceedingMaximumLength_HasValidationErrorForTitle()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { Title = new string(TestConstants.LengthTestPlaceholder, Lengths.AppointmentTitle + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.Title);
    }
    
    [Fact]
    public void Validate_WithEmptyStartTime_HasValidationErrorForStartTime()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with
        {
            StartTime = default,
            EndTime = _dateTimeProvider.UtcNow
        };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.StartTime);
    }
    
    [Fact]
    public void Validate_WithPastStartTime_HasValidationErrorForStartTime()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with
        {
            StartTime = _dateTimeProvider.UtcNow.AddMinutes(-30), 
            EndTime = _dateTimeProvider.UtcNow
        };
            
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.StartTime);
    }
    
    [Fact]
    public void Validate_WithEmptyEndTime_HasValidationErrorForEndTime()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with
        {
            StartTime = _dateTimeProvider.UtcNow,
            EndTime = default
        };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.EndTime);
    }
    
    [Fact]
    public void Validate_WithPastEndTime_HasValidationErrorForEndTime()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with
        {
            StartTime = _dateTimeProvider.UtcNow,
            EndTime= _dateTimeProvider.UtcNow.AddMinutes(-30), 
        };
            
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.EndTime);
    }
    
    [Fact]
    public void Validate_WithStartTimeAfterEndTime_HasValidationErrorForStartTimeAndEndTime()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with
        {
            StartTime = _dateTimeProvider.UtcNow.AddMinutes(30),
            EndTime = _dateTimeProvider.UtcNow
        };
     
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.StartTime);
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.EndTime);
    }
    
    [Fact]
    public void Validate_WithNullAppointmentCategoryIds_HasValidationErrorForAppointmentCategoryIds()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { AppointmentCategoryIds = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.AppointmentCategoryIds);
    }
    
    [Fact]
    public void Validate_WithDuplicateAppointmentCategoryId_HasValidationErrorForAppointmentCategoryIds()
    {
        // Arrange
        var appointmentCategoryId = Guid.NewGuid();
        var command = UpdateAppointmentCommand() with { AppointmentCategoryIds = [appointmentCategoryId, appointmentCategoryId] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.AppointmentCategoryIds);
    }
    
    [Fact]
    public void Validate_WithEmptyAppointmentCategoryId_HasValidationErrorForAppointmentCategoryIds()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { AppointmentCategoryIds = [Guid.Empty] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.AppointmentCategoryIds);
    }
    
    [Fact]
    public void Validate_WithEmptyPatientId_HasValidationErrorForPatientId()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { PatientId = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.PatientId);
    }
    
    [Fact]
    public void Validate_WithEmptyRoomId_HasValidationErrorForRoomId()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { RoomId = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.RoomId);
    }

    [Fact]
    public void Validate_WithNullDeviceIds_HasValidationErrorForDeviceIds()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { DeviceIds = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.DeviceIds);
    }
    
    [Fact]
    public void Validate_WithDuplicateDeviceId_HasValidationErrorForDeviceIds()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var command = UpdateAppointmentCommand() with { DeviceIds = [deviceId, deviceId] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.DeviceIds);
    }
    
    [Fact]
    public void Validate_WithEmptyDeviceId_HasValidationErrorForDeviceIds()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { DeviceIds = [Guid.Empty] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.DeviceIds);
    }
    
    [Fact]
    public void Validate_WithNullClinicianIds_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { ClinicianIds = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithDuplicateClinicianId_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var clinicianId = Guid.NewGuid();
        var command = UpdateAppointmentCommand() with { ClinicianIds = [clinicianId, clinicianId] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithEmptyClinicianId_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { ClinicianIds = [Guid.Empty] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithEmptyClinicianIds_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var command = UpdateAppointmentCommand() with { ClinicianIds = [] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateAppointmentCommand => updateAppointmentCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = UpdateAppointmentCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}