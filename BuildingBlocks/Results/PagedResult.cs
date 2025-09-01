namespace BuildingBlocks.Results;

public sealed class PagedResult<T>
{
    public required IReadOnlyList<T> Items { get; init; }
    public int Total { get; init; }
    public int Page { get; init; }
    public int Size { get; init; }
    public int TotalPages => (int)Math.Ceiling((double)Total / Math.Max(1, Size));
}
