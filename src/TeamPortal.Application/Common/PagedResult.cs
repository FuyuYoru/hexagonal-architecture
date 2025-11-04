namespace TeamPortal.Application.Common;

public record PagedResult<T>(IEnumerable<T> Data, int Total);