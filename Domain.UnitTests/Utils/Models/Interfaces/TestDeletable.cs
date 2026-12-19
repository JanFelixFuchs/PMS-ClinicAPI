using Domain.Common.Interfaces;

namespace Domain.UnitTests.Utils.Models.Interfaces;

public record TestDeletable(bool IsDeleted) : IDeletable
{
    public bool IsDeleted { get; } = IsDeleted;
}