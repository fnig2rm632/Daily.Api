namespace Daily.Application.CQRS.Responses.Common;

public class PagedResponse<T>
{
    public List<T> Items { get; private set; } = [];
    public int Page { get; private set; }
    public int PageSize { get; private set; }
    public long Total { get; private set; }

    public static PagedResponse<T> From(List<T> items, int page, int pageSize, long total)
    {
        return new PagedResponse<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            Total = total
        };
    }
}
