using Microsoft.AspNetCore.Mvc;
using desafio_tecnico_todo.Models;
using desafio_tecnico_todo.DTOs;
using Microsoft.EntityFrameworkCore;

namespace desafio_tecnico_todo.Controllers;

[ApiController]
[Route("[controller]")]
public class TodoController : ControllerBase
{

    private readonly AppDbContext _context;

    public TodoController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a Todo by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the Todo.</param>
    /// <returns>The requested Todo.</returns>
    /// <response code="200">Todo successfully retrieved.</response>
    /// <response code="404">Todo not found.</response>
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        Todo? todo = await _context.Todos.FindAsync(id);
        if (todo == null)
        {
            return NotFound();
        }
        return Ok(ToResponse(todo));
    }

    /// <summary>
    /// Retrieves all registered Todos.
    /// </summary>
    /// <returns>A collection of Todos.</returns>
    /// <response code="200">Todos successfully retrieved.</response>
    [HttpGet]
    public async Task<IActionResult> List()
    {
        List<Todo> todos = await _context.Todos.ToListAsync();
        return Ok(todos.Select(ToResponse));
    }

    /// <summary>
    /// Creates a new Todo.
    /// </summary>
    /// <param name="todoDto">The data required to create a Todo.</param>
    /// <returns>The newly created Todo.</returns>
    /// <response code="201">Todo successfully created.</response>
    /// <response code="400">Invalid Todo data.</response>
    [HttpPost]
    public async Task<ActionResult<Todo>> Post(TodoCreateDto todoDto)
    {
        Todo todo = new Todo
        {
            Title = todoDto.Title,
            Description = todoDto.Description,
            Status = TodoStatus.Pending
        };
        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = todo.Id }, ToResponse(todo));
    }

    /// <summary>
    /// Replaces an existing Todo with the provided data.
    /// </summary>
    /// <param name="id">The unique identifier of the Todo.</param>
    /// <param name="todoDto">The updated Todo data.</param>
    /// <returns>The updated Todo.</returns>
    /// <response code="200">Todo successfully updated.</response>
    /// <response code="400">Invalid Todo data or status.</response>
    /// <response code="404">Todo not found.</response>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TodoUpdateDto todoDto)
    {
        Todo? todo = await _context.Todos.FindAsync(id);
        if (todo == null)
        {
            return NotFound();
        }
        todo.Title = todoDto.Title;
        todo.Description = todoDto.Description;
        if (!Enum.TryParse<TodoStatus>(todoDto.Status, true, out var status) || !Enum.IsDefined(status))
        {
            return BadRequest("Invalid status.");
        }
        todo.Status = status;

        await _context.SaveChangesAsync();
        return Ok(ToResponse(todo));
    }

    /// <summary>
    /// Partially updates an existing Todo.
    /// </summary>
    /// <param name="id">The unique identifier of the Todo.</param>
    /// <param name="todoDto">The fields to be updated.</param>
    /// <returns>The updated Todo.</returns>
    /// <response code="200">Todo successfully updated.</response>
    /// <response code="400">Invalid Todo data or status.</response>
    /// <response code="404">Todo not found.</response>
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchTodo(int id, TodoPatchDto todoDto)
    {
        Todo? todo = await _context.Todos.FindAsync(id);
        if (todo == null)
        {
            return NotFound();
        }
        todo.Title = todoDto.Title ?? todo.Title;
        todo.Description = todoDto.Description ?? todo.Description;
        if (todoDto.Status != null)
        {
            if (!Enum.TryParse<TodoStatus>(todoDto.Status, true, out var status) || !Enum.IsDefined(status))
            {
                return BadRequest("Invalid status.");
            }
            todo.Status = status;
        }

        await _context.SaveChangesAsync();
        return Ok(ToResponse(todo));

    }

    /// <summary>
    /// Deletes an existing Todo.
    /// </summary>
    /// <param name="id">The unique identifier of the Todo.</param>
    /// <response code="204">Todo successfully deleted.</response>
    /// <response code="404">Todo not found.</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        Todo? todo = await _context.Todos.FindAsync(id);
        if (todo == null)
        {
            return NotFound();
        }
        _context.Remove(todo);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private TodoResponseDto ToResponse(Todo todo)
    {
        return new TodoResponseDto(
            todo.Id,
            todo.Title,
            todo.Description,
            todo.Status.ToString(),
            todo.CreatedAt
        );
    }
}
