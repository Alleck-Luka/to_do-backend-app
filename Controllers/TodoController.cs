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
    public async Task<IActionResult> Get()
    {
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        List<Todo> todos = await _context.Todos.ToListAsync();
        return Ok(todos.Select(ToResponse));
    }

    [HttpPost]
    public async Task<ActionResult<Todo>> Post(TodoRequestDto todoDto)
    {
        Todo todo = new Todo
        {
            Title = todoDto.Title,
            Description = todoDto.Description,
            Status = TodoStatus.Pending
        };
        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new {id = todo.Id}, ToResponse(todo));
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
