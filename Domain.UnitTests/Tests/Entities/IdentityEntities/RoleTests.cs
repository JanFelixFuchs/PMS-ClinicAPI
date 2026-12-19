using Domain.Common.Utils.Constants;
using Domain.Common.Utils.Helper;
using Domain.Entities.IdentityEntities;
using FluentAssertions;
using TestUtils.Builders.AuthBuilders;
using TestUtils.Constants;
using TestUtils.Helper;
using Utils.Exceptions.CustomExceptions;
using Utils.Exceptions.Errors.Codes;
using InvalidOperationException = Domain.Common.Exceptions.InvalidOperationException;

namespace Domain.UnitTests.Tests.Entities.IdentityEntities;

public class RoleTests
{
    /* - - - Constructor - - - */
    [Fact]
    public void Constructor_WithNullClinic_ThrowsValidationException()
    {
        // Act
        var act = () => TestRoleBuilder
            .Create()
            .WithClinic(null)
            .Build();
        
        // Assert
        var exception = act.Should().Throw<ValidationException>().Which;
        exception.FieldErrors.Should().ContainEquivalentOf(new
        {
            Field = nameof(Role.Clinic),
            ErrorCode = ErrorCode.MISSING_VALUE
        });
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Constructor_WithNullEmptyOrWhitespaceName_ThrowsValidationException(string? name)
    {
        // Act
        var act = () => TestRoleBuilder
            .Create()
            .WithName(name)
            .Build();
        
        // Assert
        var exception = act.Should().Throw<ValidationException>().Which;
        exception.FieldErrors.Should().ContainEquivalentOf(new
        {
            Field = nameof(Role.Name),
            ErrorCode = ErrorCode.MISSING_VALUE
        });  
    }

    [Fact]
    public void Constructor_WithNameExceedingMaximumLength_ThrowsValidationException()
    {
        // Arrange
        var name = new string(TestConstants.LengthTestPlaceholder, Lengths.RoleName + 1);
        
        // Act
        var act = () => TestRoleBuilder
            .Create()
            .WithName(name)
            .Build();
        
        // Assert
        var exception = act.Should().Throw<ValidationException>().Which;
        exception.FieldErrors.Should().ContainEquivalentOf(new
        {
            Field = nameof(Role.Name),
            ErrorCode = ErrorCode.MAX_LENGTH_EXCEEDED
        });
    }
    
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Constructor_WithValidArguments_SetsAllProperties(bool isSystemRole)
    {
        // Arrange
        var roleBuilder = TestRoleBuilder.Create();
        
        // Act
        var sut = roleBuilder
            .WithIsSystemRole(isSystemRole)
            .Build();
        
        // Assert
        sut.Id.Should().NotBeEmpty();
        sut.Clinic.Should().Be(roleBuilder.Clinic);
        sut.ClinicId.Should().Be(roleBuilder.Clinic!.Id);
        sut.Name.Should().Be(roleBuilder.Name);
        sut.NormalizedName.Should().Be(StringHelper.Normalize(roleBuilder.Name!));
        sut.IsSystemRole.Should().Be(roleBuilder.IsSystemRole);
        sut.IsDeleted.Should().BeFalse();
    }
    
    
    /* - - - Method: Update - - - */
    [Fact]
    public void Update_WithDeletedRole_ThrowsInvalidOperationException()
    {
        // Arrange
        var roleBuilder = TestRoleBuilder.Create();
        var sut = roleBuilder.Build();
        sut.Delete([], []);
        
        // Act
        var act = roleBuilder
            .AsUpdate()
            .Apply(sut);
        
        // Assert
        act.Should().Throw<InvalidOperationException>();
    }
    
    [Theory]
    [MemberData(nameof(TestConstants.InvalidNullEmptyOrWhitespaceString), MemberType = typeof(TestConstants))]
    public void Update_WithNullEmptyOrWhitespaceName_ThrowsValidationException(string? name)
    {
        // Arrange
        var roleBuilder = TestRoleBuilder.Create();
        var sut = roleBuilder.Build();
        
        // Act
        var act = roleBuilder
            .AsUpdate()
            .WithName(name)
            .Apply(sut);
        
        // Assert
        var exception = act.Should().Throw<ValidationException>().Which;
        exception.FieldErrors.Should().ContainEquivalentOf(new
        {
            Field = nameof(Role.Name),
            ErrorCode = ErrorCode.MISSING_VALUE
        });  
    }

    [Fact]
    public void Update_WithNameExceedingMaximumLength_ThrowsValidationException()
    {
        // Arrange
        var name = new string(TestConstants.LengthTestPlaceholder, Lengths.RoleName + 1);
        var roleBuilder = TestRoleBuilder.Create();
        var sut = roleBuilder.Build();
        
        // Act
        var act = roleBuilder
            .AsUpdate()
            .WithName(name)
            .Apply(sut);
        
        // Assert
        var exception = act.Should().Throw<ValidationException>().Which;
        exception.FieldErrors.Should().ContainEquivalentOf(new
        {
            Field = nameof(Role.Name),
            ErrorCode = ErrorCode.MAX_LENGTH_EXCEEDED
        }); 
    }
    
    [Fact]
    public void Update_WithValidArguments_UpdatesAllProperties()
    {
        // Arrange
        var roleBuilder = TestRoleBuilder.Create();
        var sut = roleBuilder.Build();
        
        // Act
        roleBuilder.AsUpdate().Apply(sut)();
        
        // Assert
        sut.Name.Should().Be(roleBuilder.Name);
        sut.NormalizedName.Should().Be(StringHelper.Normalize(roleBuilder.Name!));
    }
    
    
    /* - - - Method: Delete - - - */
    [Fact]
    public void Delete_WithDeletedRole_ThrowsInvalidOperationException()
    {
        // Arrange
        var sut = TestRoleBuilder.Create().Build();
        sut.Delete([], []);
        
        // Act
        var act = () => sut.Delete([], []);
        
        // Assert
        act.Should().Throw<InvalidOperationException>();
    }
    
    [Fact]
    public void Delete_WithSystemRole_ThrowsInvalidOperationException()
    {
        // Arrange
        var sut = TestRoleBuilder
            .Create()
            .WithIsSystemRole(true)
            .Build();
        
        // Act
        var act = () => sut.Delete([], []);
        
        // Assert
        act.Should().Throw<InvalidOperationException>();
    }
    
    [Fact]
    public void Delete_WithUsers_ThrowsInvalidOperationException()
    {
        // Arrange
        var sut = TestRoleBuilder.Create().Build();
        
        // Act
        var act = () => sut.Delete([TestUserBuilder.Create().Build()], []);
        
        // Assert
        act.Should().Throw<InvalidOperationException>();
    }
    
    [Fact]
    public void Delete_WithDeletableRole_DeletesClaimsAndRole()
    {
        // Arrange
        var sut = TestRoleBuilder.Create().Build();
        var claim = TestClaimBuilder.Create().Build();
        
        // Act
        sut.Delete([], [claim]);
        
        // Assert
        claim.IsDeleted.Should().BeTrue();
        sut.IsDeleted.Should().BeTrue();
    }
    
    
    /* - - - Method: ToString - - - */
    [Fact]
    public void ToString_ReturnsStringContainingAllProperties()
    {
        // Arrange
        var sut = TestRoleBuilder.Create().Build();
    
        // Act
        var result = sut.ToString();
        
        // Assert
        result.Should()
            .Contain(sut.Id.ToString()).And
            .Contain(sut.ClinicId.ToString()).And
            .Contain(sut.Name).And
            .Contain(sut.NormalizedName).And
            .Contain(sut.IsSystemRole.ToString()).And
            .Contain(sut.IsDeleted.ToString());
    }
    
    
    /* - - - Method: Equals and GetHashCode - - - */
    [Fact]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange
        var sut = TestRoleBuilder.Create().Build();
        
        // Act
        var result = sut.Equals(null);
        
        // Assert
        result.Should().BeFalse();
    }
    
    [Fact]
    public void Equals_WithDifferentType_ReturnsFalse()
    {
        // Arrange
        var sut = TestRoleBuilder.Create().Build();
        
        // Act
        var result = sut.Equals(new object());
        
        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentId_ReturnsFalse()
    {
        // Arrange
        var roleOne = TestRoleBuilder.Create().Build();
        var roleTwo = TestRoleBuilder.Create().Build();
        
        // Act
        var result = roleOne.Equals(roleTwo);
        
        // Assert
        result.Should().BeFalse();
    }
    
    [Fact]
    public void Equals_WithSameId_ReturnsTrue()
    {
        // Arrange
        var roleOne = TestRoleBuilder.Create().Build();
        var roleTwo = TestRoleBuilder.Create().Build();
        ReflectionEntityHelper.SetPropertyWithGetterOnly(roleTwo, nameof(Role.Id), roleOne.Id);
        
        // Act
        var equalsResult = roleOne.Equals(roleTwo);
        var getHashCodeRoleOneResult = roleOne.GetHashCode();
        var getHashCodeRoleTwoResult = roleTwo.GetHashCode();
        
        // Assert
        equalsResult.Should().BeTrue();
        getHashCodeRoleOneResult.Should().Be(getHashCodeRoleTwoResult);
    }
}