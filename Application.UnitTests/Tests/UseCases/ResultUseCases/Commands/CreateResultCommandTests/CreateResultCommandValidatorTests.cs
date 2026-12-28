using Application.Common.Providers;
using Application.UnitTests.Utils.Helper;
using Application.UseCases.ResultUseCases.Commands.CreateResultCommand;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.ResultUseCases.Commands.CreateResultCommandTests;

public class CreateResultCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly IDateTimeProvider _dateTimeProvider = SubstituteCreationHelper.CreateDateTimeProviderSubstitute();
    private readonly CreateResultCommandValidator _sut;

    private CreateResultCommand CreateResultCommand() => new(
        TestConstants.ValidInitialResultTitle,
        _dateTimeProvider.UtcNow,
        TestConstants.ValidInitialAppendix,
        TestConstants.ValidInitialResultRemarks,
        Guid.NewGuid(),
        Guid.NewGuid(),
        Guid.NewGuid());

    public CreateResultCommandValidatorTests()
    {
        _sut = new CreateResultCommandValidator(_dateTimeProvider);
    }
    
    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceTitle_HasValidationErrorForTitle(string? title)
    {
        // Arrange
        var command = CreateResultCommand() with { Title = title! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.Title);
    }

    [Fact]
    public void Validate_WithTitleExceedingMaximumLength_HasValidationErrorForTitle()
    {
        // Arrange
        var command = CreateResultCommand() with { Title = new string(TestConstants.LengthTestPlaceholder, Lengths.ResultTitle + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.Title);
    }
    
    [Fact]
    public void Validate_WithEmptyDateOfCreation_HasValidationErrorForDateOfCreation()
    {
        // Arrange
        var command = CreateResultCommand() with { DateOfCreation = default };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.DateOfCreation);
    }

    [Fact]
    public void Validate_WithFutureDateOfCreation_HasValidationErrorForDateOfCreation()
    {
        // Arrange
        var command = CreateResultCommand() with { DateOfCreation = _dateTimeProvider.UtcNow.AddDays(1) };
            
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.DateOfCreation);
    }
    
    [Fact]
    public void Validate_WithNullAppendix_HasValidationErrorForAppendix()
    {
        // Arrange
        var command = CreateResultCommand() with { Appendix = null! };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.Appendix);
    }
    
    [Fact]
    public void Validate_WithEmptyAppendix_HasValidationErrorForAppendix()
    {
        // Arrange
        var command = CreateResultCommand() with { Appendix = [] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.Appendix);
    }
    
    [Fact]
    public void Validate_WithAppendixExceedingMaximumLength_HasValidationErrorForAppendix()
    {
        // Arrange
        var command = CreateResultCommand() with { Appendix = new byte[Lengths.Appendix + 1] };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.Appendix);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithEmptyOrWhitespaceRemarks_HasValidationErrorForRemarks(string? remarks)
    {
        // Arrange
        var command = CreateResultCommand() with { Remarks = remarks };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.Remarks);
    }
    
    [Fact]
    public void Validate_WithRemarksExceedingMaximumLength_HasValidationErrorForRemarks()
    {
        // Arrange
        var command = CreateResultCommand() with { Remarks = new string(TestConstants.LengthTestPlaceholder, Lengths.ResultRemarks + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.Remarks);
    }
    
    [Fact]
    public void Validate_WithEmptyPatientId_HasValidationErrorForPatientId()
    {
        // Arrange
        var command = CreateResultCommand() with { PatientId = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.PatientId);
    }
    
    [Fact]
    public void Validate_WithEmptyClinicianId_HasValidationErrorForClinicianId()
    {
        // Arrange
        var command = CreateResultCommand() with { ClinicianId = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.ClinicianId);
    }
    
    [Fact]
    public void Validate_WithEmptyDeviceId_HasValidationErrorForDeviceId()
    {
        // Arrange
        var command = CreateResultCommand() with { DeviceId = Guid.Empty };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(createResultCommand => createResultCommand.DeviceId);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = CreateResultCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}