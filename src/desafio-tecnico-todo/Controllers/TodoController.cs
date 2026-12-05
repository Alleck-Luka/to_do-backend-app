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

    [HttpGet]
    public async Task<IActionResult> List()
    {
        List<Todo> todos = await _context.Todos.ToListAsync();
        return Ok(todos.Select(ToResponse));
    }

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
