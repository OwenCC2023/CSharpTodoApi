using CSharpTodoApi.Dtos;
using CSharpTodoApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CSharpTodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController(ITodoService todoService) : ControllerBase
{
    /// <summary>
    /// Get all todos
    /// </summary>
    /// <returns>List of all todos</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TodoDto>>> GetAllTodos()
    {
        var todos = await todoService.GetAllTodosAsync();
        return Ok(todos);
    }

    /// <summary>
    /// Get a specific todo by ID
    /// </summary>
    /// <param name="id">Todo ID</param>
    /// <returns>The todo if found</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoDto>> GetTodoById(int id)
    {
        var todo = await todoService.GetTodoByIdAsync(id);
        if (todo == null)
            return NotFound(new { message = $"Todo with ID {id} not found" });

        return Ok(todo);
    }

    /// <summary>
    /// Create a new todo
    /// </summary>
    /// <param name="dto">Todo creation data</param>
    /// <returns>The created todo</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TodoDto>> CreateTodo([FromBody] CreateTodoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest(new { message = "Title is required" });

        var todo = await todoService.CreateTodoAsync(dto);
        return CreatedAtAction(nameof(GetTodoById), new { id = todo.Id }, todo);
    }

    /// <summary>
    /// Update an existing todo
    /// </summary>
    /// <param name="id">Todo ID</param>
    /// <param name="dto">Updated todo data</param>
    /// <returns>The updated todo</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TodoDto>> UpdateTodo(int id, [FromBody] UpdateTodoDto dto)
    {
        var todo = await todoService.UpdateTodoAsync(id, dto);
        if (todo == null)
            return NotFound(new { message = $"Todo with ID {id} not found" });

        return Ok(todo);
    }

    /// <summary>
    /// Delete a todo
    /// </summary>
    /// <param name="id">Todo ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTodo(int id)
    {
        var success = await todoService.DeleteTodoAsync(id);
        if (!success)
            return NotFound(new { message = $"Todo with ID {id} not found" });

        return NoContent();
    }

    /// <summary>
    /// Mark a todo as complete
    /// </summary>
    /// <param name="id">Todo ID</param>
    /// <returns>The updated todo</returns>
    [HttpPatch("{id}/complete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoDto>> MarkComplete(int id)
    {
        var todo = await todoService.MarkCompleteAsync(id);
        if (todo == null)
            return NotFound(new { message = $"Todo with ID {id} not found" });

        return Ok(todo);
    }
}
