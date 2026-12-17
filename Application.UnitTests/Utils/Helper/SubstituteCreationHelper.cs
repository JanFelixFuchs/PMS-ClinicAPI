using Application.Common.Providers;
using NSubstitute;
using TestUtils.Constants;

namespace Application.UnitTests.Utils.Helper;

public static class SubstituteCreationHelper
{
    public static IDateTimeProvider CreateDateTimeProviderSubstitute(DateTime? currentDateTime = null)
    {
        var dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(currentDateTime ?? TestConstants.DefaultCurrentDateTime);
        
        return dateTimeProvider;
    }
}