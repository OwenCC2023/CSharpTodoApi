namespace CSharpTodoApi.Dtos;

public class CreateTodoDto
{
    public required string Title { get; set; }

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }
}
