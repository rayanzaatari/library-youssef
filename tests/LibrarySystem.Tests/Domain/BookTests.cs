using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Tests.Domain;

public class BookTests
{
    private static Book CreateBook()
    {
        return new Book("9781234567890", "Test Book", 1, 1);
    }

    [Fact]
    public void AddCopies_ShouldIncreaseTotalAndAvailableCopies()
    {
        var book = CreateBook();

        book.AddCopies(5);

        Assert.Equal(5, book.TotalCopies);
        Assert.Equal(5, book.AvailableCopies);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddCopies_ShouldRejectZeroOrNegativeQuantity(int quantity)
    {
        var book = CreateBook();

        Assert.Throws<DomainException>(() => book.AddCopies(quantity));
    }

    [Fact]
    public void RemoveCopies_ShouldDecreaseTotalAndAvailableCopies()
    {
        var book = CreateBook();
        book.AddCopies(5);

        book.RemoveCopies(2);

        Assert.Equal(3, book.TotalCopies);
        Assert.Equal(3, book.AvailableCopies);
    }

    [Fact]
    public void RemoveCopies_ShouldRejectQuantityGreaterThanAvailableCopies()
    {
        var book = CreateBook();
        book.AddCopies(2);
        book.CheckOut();

        Assert.Throws<DomainException>(() => book.RemoveCopies(2));
    }

    [Fact]
    public void CheckOut_ShouldDecreaseAvailableCopies()
    {
        var book = CreateBook();
        book.AddCopies(3);

        book.CheckOut();

        Assert.Equal(2, book.AvailableCopies);
        Assert.Equal(3, book.TotalCopies);
    }

    [Fact]
    public void CheckOut_ShouldRejectWhenNoCopiesAreAvailable()
    {
        var book = CreateBook();

        Assert.Throws<DomainException>(() => book.CheckOut());
    }

    [Fact]
    public void CheckIn_ShouldIncreaseAvailableCopies()
    {
        var book = CreateBook();
        book.AddCopies(3);
        book.CheckOut();

        book.CheckIn();

        Assert.Equal(3, book.AvailableCopies);
    }

    [Fact]
    public void CheckIn_ShouldRejectWhenAllCopiesAreAlreadyAvailable()
    {
        var book = CreateBook();
        book.AddCopies(2);

        Assert.Throws<DomainException>(() => book.CheckIn());
    }
}
