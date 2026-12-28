using Application.UseCases.AuthUseCases.Commands.RegisterClinicCommand;
using Domain.Common.Enums;
using Domain.Common.Utils.Constants;
using FluentValidation.TestHelper;
using TestUtils.Constants;

namespace Application.UnitTests.Tests.UseCases.AuthUseCases.Commands.RegisterClinicCommandTests;

public class RegisterClinicCommandValidatorTests
{
    /* - - - Preparation - - - */
    private readonly RegisterClinicCommandValidator _sut = new();

    private static RegisterClinicCommand RegisterClinicCommand() => new(
        TestConstants.ValidInitialCode,
        TestConstants.ValidInitialClinicName,
        TestConstants.ValidInitialAbbreviation,
        TestConstants.ValidInitialOwner,
        TestConstants.ValidInitialMedicalField,
        TestConstants.ValidInitialStreet,
        TestConstants.ValidInitialHouseNumber,
        TestConstants.ValidInitialCity,
        TestConstants.ValidInitialZipCode,
        TestConstants.ValidInitialCountry, 
        TestConstants.ValidInitialEmail,
        TestConstants.ValidInitialPhoneNumber,
        TestConstants.ValidInitialUsername,
        TestConstants.ValidInitialPassword,
        TestConstants.ValidInitialRoleName,
        TestConstants.ValidInitialRoleName);
    
    
    /* - - - Method: Validate - - - */
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceCode_HasValidationErrorForCode(string? code)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Code = code! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Code);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidCodesNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithCodeNotMatchingRegex_HasValidationErrorForCode(string code)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Code = code };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Code);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceName_HasValidationErrorForName(string? name)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Name = name! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Name);
    }

    [Fact]
    public void Validate_WithNameExceedingMaximumLength_HasValidationErrorForName()
    {
        // Arrange
        var command = RegisterClinicCommand() with { Name = new string(TestConstants.LengthTestPlaceholder, Lengths.ClinicName + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Name);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceAbbreviation_HasValidationErrorForAbbreviation(string? abbreviation)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Abbreviation = abbreviation! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Abbreviation);
    }

    [Fact]
    public void Validate_WithAbbreviationExceedingMaximumLength_HasValidationErrorForAbbreviation()
    {
        // Arrange
        var command = RegisterClinicCommand() with { Abbreviation = new string(TestConstants.LengthTestPlaceholder, Lengths.Abbreviation + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Abbreviation);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceOwner_HasValidationErrorForOwner(string? owner)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Owner = owner! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Owner);
    }

    [Fact]
    public void Validate_WithOwnerExceedingMaximumLength_HasValidationErrorForOwner()
    {
        // Arrange
        var command = RegisterClinicCommand() with { Owner = new string(TestConstants.LengthTestPlaceholder, Lengths.Owner + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Owner);
    }
    
    [Fact]
    public void Validate_WithUndefinedMedicalField_HasValidationErrorForMedicalField()
    {
        // Arrange
        var command = RegisterClinicCommand() with { MedicalField = (MedicalField)999 };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.MedicalField);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceStreet_HasValidationErrorForStreet(string? street)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Street = street! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Street);
    }

    [Fact]
    public void Validate_WithStreetExceedingMaximumLength_HasValidationErrorForStreet()
    {
        // Arrange
        var command = RegisterClinicCommand() with { Street = new string(TestConstants.LengthTestPlaceholder, Lengths.Street + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Street);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceHouseNumber_HasValidationErrorForHouseNumber(string? houseNumber)
    {
        // Arrange
        var command = RegisterClinicCommand() with { HouseNumber = houseNumber! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.HouseNumber);
    }

    [Fact]
    public void Validate_WithHouseNumberExceedingMaximumLength_HasValidationErrorForHouseNumber()
    {
        // Arrange
        var command = RegisterClinicCommand() with { HouseNumber = new string(TestConstants.LengthTestPlaceholder, Lengths.HouseNumber + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.HouseNumber);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceCity_HasValidationErrorForCity(string? city)
    {
        // Arrange
        var command = RegisterClinicCommand() with { City = city! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.City);
    }

    [Fact]
    public void Validate_WithCityExceedingMaximumLength_HasValidationErrorForCity()
    {
        // Arrange
        var command = RegisterClinicCommand() with { City = new string(TestConstants.LengthTestPlaceholder, Lengths.City + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.City);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceZipCode_HasValidationErrorForZipCode(string? zipCode)
    {
        // Arrange
        var command = RegisterClinicCommand() with { ZipCode = zipCode! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.ZipCode);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidZipCodesNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithZipCodeNotMatchingRegex_HasValidationErrorForZipCode(string zipCode, Country country)
    {
        // Arrange
        var command = RegisterClinicCommand() with { ZipCode = zipCode, Country = country };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.ZipCode);
    }
    
    [Fact]
    public void Validate_WithUndefinedCountry_HasValidationErrorForCountry()
    {
        // Arrange
        var command = RegisterClinicCommand() with { Country = (Country)999 };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Country);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceEmail_HasValidationErrorForEmail(string? email)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Email = email! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Email);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidEmailsNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithEmailNotMatchingRegex_HasValidationErrorForEmail(string email)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Email = email };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Email);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespacePhoneNumber_HasValidationErrorForPhoneNumber(string? phoneNumber)
    {
        // Arrange
        var command = RegisterClinicCommand() with { PhoneNumber = phoneNumber! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.PhoneNumber);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidPhoneNumbersNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithPhoneNumberNotMatchingRegex_HasValidationErrorForPhoneNumber(string phoneNumber, Country country)
    {
        // Arrange
        var command = RegisterClinicCommand() with { PhoneNumber = phoneNumber, Country = country };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.PhoneNumber);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceUsername_HasValidationErrorForUsername(string? username)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Username = username! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Username);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidUsernamesNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithUsernameNotMatchingRegex_HasValidationErrorForUsername(string username)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Username = username };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Username);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespacePassword_HasValidationErrorForPassword(string? password)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Password = password! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Password);
    }

    [Theory]
    [MemberData(nameof(TestConstants.InvalidPasswordsNotMatchingRegex), MemberType = typeof(TestConstants))]
    public void Validate_WithPasswordNotMatchingRegex_HasValidationErrorForPassword(string password)
    {
        // Arrange
        var command = RegisterClinicCommand() with { Password = password };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.Password);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceRoleNameWithNoRights_HasValidationErrorForRoleNameWithNoRights(string? roleNameWithNoRights)
    {
        // Arrange
        var command = RegisterClinicCommand() with { RoleNameWithNoRights = roleNameWithNoRights! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.RoleNameWithNoRights);
    }

    [Fact]
    public void Validate_WithRoleNameWithNoRightsExceedingMaximumLength_HasValidationErrorForRoleNameWithNoRights()
    {
        // Arrange
        var command = RegisterClinicCommand() with { RoleNameWithNoRights = new string(TestConstants.LengthTestPlaceholder, Lengths.RoleName + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.RoleNameWithNoRights);
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Validate_WithNullEmptyOrWhitespaceRoleNameWithAllRights_HasValidationErrorForRoleNameWithAllRights(string? roleNameWithAllRights)
    {
        // Arrange
        var command = RegisterClinicCommand() with { RoleNameWithAllRights = roleNameWithAllRights! };

        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.RoleNameWithAllRights);
    }

    [Fact]
    public void Validate_WithRoleNameWithAllRightsExceedingMaximumLength_HasValidationErrorForRoleNameWithAllRights()
    {
        // Arrange
        var command = RegisterClinicCommand() with { RoleNameWithAllRights = new string(TestConstants.LengthTestPlaceholder, Lengths.RoleName + 1) };
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldHaveValidationErrorFor(registerClinicCommand => registerClinicCommand.RoleNameWithAllRights);
    }
    
    [Fact]
    public void Validate_WithValidProperties_HasNoValidationErrors()
    {
        // Arrange
        var command = RegisterClinicCommand();
        
        // Act
        var result = _sut.TestValidate(command);
        
        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    } 
}