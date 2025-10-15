namespace toDoAppAsp.Services;

public class GetTasksOptions
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public List<int>? CategoryIds { get; set; }
    public bool IncludeNoCategory { get; set; }
    public string? TextSearch { get; set; }
}
