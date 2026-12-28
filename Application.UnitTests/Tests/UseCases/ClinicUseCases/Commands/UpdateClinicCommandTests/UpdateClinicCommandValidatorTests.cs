using Application.UseCases.ClinicUseCases.Commands.UpdateClinicCommand;
using Domain.Common.Enums;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.ClinicUseCases.Commands.UpdateClinicCommandTests;

public class UpdateClinicCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly UpdateClinicCommandValidator _sut = new();

    private static UpdateClinicCommand UpdateClinicCommand() => new(
        TestConstants.ValidUpdatedClinicName,
        TestConstants.ValidUpdatedAbbreviation,
        TestConstants.ValidUpdatedOwner,
        TestConstants.ValidUpdatedMedicalField,
        TestConstants.ValidUpdatedStreet,
        TestConstants.ValidUpdatedHouseNumber,
        TestConstants.ValidUpdatedCity,
        TestConstants.ValidUpdatedZipCode,
        TestConstants.ValidUpdatedCountry,
        TestConstants.ValidUpdatedEmail,
        TestConstants.ValidUpdatedPhoneNumber);
    
    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceName_HasValidationErrorForName(string? name)
    {
        // Arrange
        var command = UpdateClinicCommand() with { Name = name! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.Name);
    }

    [Fact]
    public void Validate_WithNameExceedingMaximumLength_HasValidationErrorForName()
    {
        // Arrange
        var command = UpdateClinicCommand() with { Name = new string(TestConstants.LengthTestPlaceholder, Lengths.ClinicName + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.Name);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceAbbreviation_HasValidationErrorForAbbreviation(string? abbreviation)
    {
        // Arrange
        var command = UpdateClinicCommand() with { Abbreviation = abbreviation! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.Abbreviation);
    }

    [Fact]
    public void Validate_WithAbbreviationExceedingMaximumLength_HasValidationErrorForAbbreviation()
    {
        // Arrange
        var command = UpdateClinicCommand() with { Abbreviation = new string(TestConstants.LengthTestPlaceholder, Lengths.Abbreviation + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.Abbreviation);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceOwner_HasValidationErrorForOwner(string? owner)
    {
        // Arrange
        var command = UpdateClinicCommand() with { Owner = owner! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.Owner);
    }

    [Fact]
    public void Validate_WithOwnerExceedingMaximumLength_HasValidationErrorForOwner()
    {
        // Arrange
        var command = UpdateClinicCommand() with { Owner = new string(TestConstants.LengthTestPlaceholder, Lengths.Owner + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.Owner);
    }
    
    [Fact]
    public void Validate_WithUndefinedMedicalField_HasValidationErrorForMedicalField()
    {
        // Arrange
        var command = UpdateClinicCommand() with { MedicalField = (MedicalField)999 };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.MedicalField);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceStreet_HasValidationErrorForStreet(string? street)
    {
        // Arrange
        var command = UpdateClinicCommand() with { Street = street! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.Street);
    }

    [Fact]
    public void Validate_WithStreetExceedingMaximumLength_HasValidationErrorForStreet()
    {
        // Arrange
        var command = UpdateClinicCommand() with { Street = new string(TestConstants.LengthTestPlaceholder, Lengths.Street + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.Street);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceHouseNumber_HasValidationErrorForHouseNumber(string? houseNumber)
    {
        // Arrange
        var command = UpdateClinicCommand() with { HouseNumber = houseNumber! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.HouseNumber);
    }

    [Fact]
    public void Validate_WithHouseNumberExceedingMaximumLength_HasValidationErrorForHouseNumber()
    {
        // Arrange
        var command = UpdateClinicCommand() with { HouseNumber = new string(TestConstants.LengthTestPlaceholder, Lengths.HouseNumber + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.HouseNumber);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceCity_HasValidationErrorForCity(string? city)
    {
        // Arrange
        var command = UpdateClinicCommand() with { City = city! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.City);
    }

    [Fact]
    public void Validate_WithCityExceedingMaximumLength_HasValidationErrorForCity()
    {
        // Arrange
        var command = UpdateClinicCommand() with { City = new string(TestConstants.LengthTestPlaceholder, Lengths.City + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.City);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceZipCode_HasValidationErrorForZipCode(string? zipCode)
    {
        // Arrange
        var command = UpdateClinicCommand() with { ZipCode = zipCode! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.ZipCode);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidZipCodesNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithZipCodeNotMatchingRegex_HasValidationErrorForZipCode(string zipCode, Country country)
    {
        // Arrange
        var command = UpdateClinicCommand() with { ZipCode = zipCode, Country = country };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.ZipCode);
    }
    
    [Fact]
    public void Validate_WithUndefinedCountry_HasValidationErrorForCountry()
    {
        // Arrange
        var command = UpdateClinicCommand() with { Country = (Country)999 };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.Country);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceEmail_HasValidationErrorForEmail(string? email)
    {
        // Arrange
        var command = UpdateClinicCommand() with { Email = email! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.Email);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidEmailsNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithEmailNotMatchingRegex_HasValidationErrorForEmail(string email)
    {
        // Arrange
        var command = UpdateClinicCommand() with { Email = email };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.Email);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespacePhoneNumber_HasValidationErrorForPhoneNumber(string? phoneNumber)
    {
        // Arrange
        var command = UpdateClinicCommand() with { PhoneNumber = phoneNumber! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.PhoneNumber);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidPhoneNumbersNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithPhoneNumberNotMatchingRegex_HasValidationErrorForPhoneNumber(string phoneNumber, Country country)
    {
        // Arrange
        var command = UpdateClinicCommand() with { PhoneNumber = phoneNumber, Country = country };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(updateClinicCommand => updateClinicCommand.PhoneNumber);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = UpdateClinicCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}