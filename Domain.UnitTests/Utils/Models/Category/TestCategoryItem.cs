using Domain.Common.Interfaces;

namespace Domain.UnitTests.Utils.Models.Category;

public class TestCategoryItem : IEntity
{
    public Guid Id { get; } = Guid.NewGuid();
}