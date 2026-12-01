using Microsoft.EntityFrameworkCore;

namespace Wikitroid.Infrastructure;

public interface IPagedList
{
    int PageIndex { get; }
    int PageSize { get; }
    int TotalPages { get; }
    int TotalCount { get; }
    int Count { get; }
}

public class PaginatedList<T> : List<T>, IPagedList
{
    public const int DefaultPageSize = 10;

    public int PageIndex { get; }
    public int PageSize { get; }
    public int TotalPages { get; }
    public int TotalCount { get; }

    private PaginatedList(List<T> items, int totalCount, int pageIndex, int pageSize, int totalPages)
        : base(items)
    {
        TotalCount = totalCount;
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalPages = totalPages;
    }

    /// <summary>Pages an already-ordered query. Out-of-range page numbers are clamped.</summary>
    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize = DefaultPageSize)
    {
        var count = await source.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        pageIndex = Math.Clamp(pageIndex, 1, totalPages);
        var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PaginatedList<T>(items, count, pageIndex, pageSize, totalPages);
    }
}
