namespace ExpenseTrackingSystemApiNet.Application.DTOs.Common;

public class PaginationDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class FilterDto
{
    public int? Month { get; set; }
    public int? Year { get; set; }
    public int? CategoryId { get; set; }
}

public class SearchDto
{
    public string? SearchTerm { get; set; }
}
