using CSharpTodoApi.Data;
using CSharpTodoApi.Dtos;
using CSharpTodoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CSharpTodoApi.Services;

public interface ITodoService
{
    Task<List<TodoDto>> GetAllTodosAsync();
    Task<TodoDto?> GetTodoByIdAsync(int id);
    Task<TodoDto> CreateTodoAsync(CreateTodoDto dto);
    Task<TodoDto?> UpdateTodoAsync(int id, UpdateTodoDto dto);
    Task<bool> DeleteTodoAsync(int id);
    Task<TodoDto?> MarkCompleteAsync(int id);
}

public class TodoService(TodoDbContext context) : ITodoService
{
    public async Task<List<TodoDto>> GetAllTodosAsync()
    {
        var todos = await context.Todos
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return todos.Select(MapToDto).ToList();
    }

    public async Task<TodoDto?> GetTodoByIdAsync(int id)
    {
        var todo = await context.Todos.FirstOrDefaultAsync(t => t.Id == id);
        return todo == null ? null : MapToDto(todo);
    }

    public async Task<TodoDto> CreateTodoAsync(CreateTodoDto dto)
    {
        var todo = new Todo
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Todos.Add(todo);
        await context.SaveChangesAsync();

        return MapToDto(todo);
    }

    public async Task<TodoDto?> UpdateTodoAsync(int id, UpdateTodoDto dto)
    {
        var todo = await context.Todos.FirstOrDefaultAsync(t => t.Id == id);
        if (todo == null)
            return null;

        if (dto.Title != null)
            todo.Title = dto.Title;

        if (dto.Description != null)
            todo.Description = dto.Description;

        if (dto.IsCompleted.HasValue)
            todo.IsCompleted = dto.IsCompleted.Value;

        if (dto.DueDate != null)
            todo.DueDate = dto.DueDate;

        todo.UpdatedAt = DateTime.UtcNow;

        context.Todos.Update(todo);
        await context.SaveChangesAsync();

        return MapToDto(todo);
    }

    public async Task<bool> DeleteTodoAsync(int id)
    {
        var todo = await context.Todos.FirstOrDefaultAsync(t => t.Id == id);
        if (todo == null)
            return false;

        context.Todos.Remove(todo);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<TodoDto?> MarkCompleteAsync(int id)
    {
        var todo = await context.Todos.FirstOrDefaultAsync(t => t.Id == id);
        if (todo == null)
            return null;

        todo.IsCompleted = true;
        todo.UpdatedAt = DateTime.UtcNow;

        context.Todos.Update(todo);
        await context.SaveChangesAsync();

        return MapToDto(todo);
    }

    private static TodoDto MapToDto(Todo todo) => new()
    {
        Id = todo.Id,
        Title = todo.Title,
        Description = todo.Description,
        IsCompleted = todo.IsCompleted,
        CreatedAt = todo.CreatedAt,
        UpdatedAt = todo.UpdatedAt,
        DueDate = todo.DueDate
    };
}
