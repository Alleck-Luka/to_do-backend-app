using Microsoft.AspNetCore.Mvc;

namespace desafio_tecnico_todo.Controllers;

[ApiController]
[Route("[controller]")]
public class TodoController : ControllerBase
{

    [HttpGet(Name = "GetTodo")]
    public string Get()
    {
        return "Ok";
    }
}
