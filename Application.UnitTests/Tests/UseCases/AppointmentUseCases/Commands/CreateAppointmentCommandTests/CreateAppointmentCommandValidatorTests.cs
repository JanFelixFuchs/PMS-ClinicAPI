using Application.Common.Providers;
using Application.UnitTests.Utils.Helper;
using Application.UseCases.AppointmentUseCases.Commands.CreateAppointmentCommand;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AppointmentUseCases.Commands.CreateAppointmentCommandTests;

public class CreateAppointmentCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly IDateTimeProvider _dateTimeProvider = SubstituteCreationHelper.CreateDateTimeProviderSubstitute();
    private readonly CreateAppointmentCommandValidator _sut;
    
    private CreateAppointmentCommand CreateAppointmentCommand() => new(
        TestConstants.ValidInitialAppointmentTitle,
        _dateTimeProvider.UtcNow,
        _dateTimeProvider.UtcNow.AddMinutes(30), 
        [Guid.NewGuid()],
        Guid.NewGuid(),
        Guid.NewGuid(),
        [Guid.NewGuid()],
        [Guid.NewGuid()]);

    public CreateAppointmentCommandValidatorTests()
    {
        _sut = new CreateAppointmentCommandValidator(_dateTimeProvider);
    }
    
    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceTitle_HasValidationErrorForTitle(string? title)
    {
        // Arrange
        var command = CreateAppointmentCommand() with { Title = title! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.Title);
    }

    [Fact]
    public void Validate_WithTitleExceedingMaximumLength_HasValidationErrorForTitle()
    {
        // Arrange
        var command = CreateAppointmentCommand() with { Title = new string(TestConstants.LengthTestPlaceholder, Lengths.AppointmentTitle + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.Title);
    }
    
    [Fact]
    public void Validate_WithEmptyStartTime_HasValidationErrorForStartTime()
    {
        // Arrange
        var command = CreateAppointmentCommand() with
        {
            StartTime = default,
            EndTime = _dateTimeProvider.UtcNow
        };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.StartTime);
    }
    
    [Fact]
    public void Validate_WithPastStartTime_HasValidationErrorForStartTime()
    {
        // Arrange
        var command = CreateAppointmentCommand() with
        {
            StartTime = _dateTimeProvider.UtcNow.AddMinutes(-30), 
            EndTime = _dateTimeProvider.UtcNow
        };
            
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.StartTime);
    }
    
    [Fact]
    public void Validate_WithEmptyEndTime_HasValidationErrorForEndTime()
    {
        // Arrange
        var command = CreateAppointmentCommand() with
        {
            StartTime = _dateTimeProvider.UtcNow,
            EndTime = default
        };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.EndTime);
    }
    
    [Fact]
    public void Validate_WithPastEndTime_HasValidationErrorForEndTime()
    {
        // Arrange
        var command = CreateAppointmentCommand() with
        {
            StartTime = _dateTimeProvider.UtcNow,
            EndTime= _dateTimeProvider.UtcNow.AddMinutes(-30), 
        };
            
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.EndTime);
    }
    
    [Fact]
    public void Validate_WithStartTimeAfterEndTime_HasValidationErrorForStartTimeAndEndTime()
    {
        // Arrange
        var command = CreateAppointmentCommand() with
        {
            StartTime = _dateTimeProvider.UtcNow.AddMinutes(30),
            EndTime = _dateTimeProvider.UtcNow
        };
     
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.StartTime);
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.EndTime);
    }
    
    [Fact]
    public void Validate_WithNullAppointmentCategoryIds_HasValidationErrorForAppointmentCategoryIds()
    {
        // Arrange
        var command = CreateAppointmentCommand() with { AppointmentCategoryIds = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.AppointmentCategoryIds);
    }
    
    [Fact]
    public void Validate_WithDuplicateAppointmentCategoryId_HasValidationErrorForAppointmentCategoryIds()
    {
        // Arrange
        var appointmentCategoryId = Guid.NewGuid();
        var command = CreateAppointmentCommand() with { AppointmentCategoryIds = [appointmentCategoryId, appointmentCategoryId] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.AppointmentCategoryIds);
    }
    
    [Fact]
    public void Validate_WithEmptyAppointmentCategoryId_HasValidationErrorForAppointmentCategoryIds()
    {
        // Arrange
        var command = CreateAppointmentCommand() with { AppointmentCategoryIds = [Guid.Empty] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.AppointmentCategoryIds);
    }
    
    [Fact]
    public void Validate_WithEmptyPatientId_HasValidationErrorForPatientId()
    {
        // Arrange
        var command = CreateAppointmentCommand() with { PatientId = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.PatientId);
    }
    
    [Fact]
    public void Validate_WithEmptyRoomId_HasValidationErrorForRoomId()
    {
        // Arrange
        var command = CreateAppointmentCommand() with { RoomId = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.RoomId);
    }

    [Fact]
    public void Validate_WithNullDeviceIds_HasValidationErrorForDeviceIds()
    {
        // Arrange
        var command = CreateAppointmentCommand() with { DeviceIds = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.DeviceIds);
    }
    
    [Fact]
    public void Validate_WithDuplicateDeviceId_HasValidationErrorForDeviceIds()
    {
        // Arrange
        var deviceId = Guid.NewGuid();
        var command = CreateAppointmentCommand() with { DeviceIds = [deviceId, deviceId] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.DeviceIds);
    }
    
    [Fact]
    public void Validate_WithEmptyDeviceId_HasValidationErrorForDeviceIds()
    {
        // Arrange
        var command = CreateAppointmentCommand() with { DeviceIds = [Guid.Empty] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.DeviceIds);
    }
    
    [Fact]
    public void Validate_WithNullClinicianIds_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var command = CreateAppointmentCommand() with { ClinicianIds = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithDuplicateClinicianId_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var clinicianId = Guid.NewGuid();
        var command = CreateAppointmentCommand() with { ClinicianIds = [clinicianId, clinicianId] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithEmptyClinicianId_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var command = CreateAppointmentCommand() with { ClinicianIds = [Guid.Empty] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithEmptyClinicianIds_HasValidationErrorForClinicianIds()
    {
        // Arrange
        var command = CreateAppointmentCommand() with { ClinicianIds = [] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createAppointmentCommand => createAppointmentCommand.ClinicianIds);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = CreateAppointmentCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}