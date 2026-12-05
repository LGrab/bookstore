using BookStore.Application.Common;

namespace BookStore.Application.UnitTests.Common;

public class PagedListTest
{
    [Theory]
    [InlineData(0, 10, 0)]
    [InlineData(1, 10, 1)]
    [InlineData(20, 10, 2)]
    [InlineData(21, 10, 3)]
    [InlineData(95, 10, 10)]
    [InlineData(100, 10, 10)]
    public void TotalPages_ShouldReturnCorrectNumberOfPages(int totalCount, int pageSize, int expected)
    {
        var pagedList = new PagedList<string>(
            Items: [],
            PageNumber: 1,
            PageSize: pageSize,
            TotalCount: totalCount
        );

        var result = pagedList.TotalPages;

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1, 0, false)]
    [InlineData(1, 1, false)]
    [InlineData(1, 3, true)]
    [InlineData(2, 3, true)]
    [InlineData(3, 3, false)]
    public void HasNextPage_ShouldReturnCorrectResult(int pageNumber, int totalPages, bool expected)
    {
        var pagedList = new PagedList<string>(
            Items: [],
            PageNumber: pageNumber,
            PageSize: 10,
            TotalCount: totalPages * 10
        );

        var result = pagedList.HasNextPage;

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(3, true)]
    public void HasPreviousPage_ShouldReturnCorrectResult(int pageNumber, bool expected)
    {
        var pagedList = new PagedList<string>(
            Items: [],
            PageNumber: pageNumber,
            PageSize: 10,
            TotalCount: 100
        );

        var result = pagedList.HasPreviousPage;

        Assert.Equal(expected, result);
    }
}