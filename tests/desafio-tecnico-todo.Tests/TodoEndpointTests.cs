using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using desafio_tecnico_todo.Models;
using Microsoft.Extensions.DependencyInjection;
using desafio_tecnico_todo.DTOs;

namespace desafio_tecnico_todo.Tests;

public class TodoEndpointTests : IClassFixture<TodoApplicationFactory>
{

    private readonly TodoApplicationFactory _factory;
    private readonly HttpClient _client;

    public TodoEndpointTests(TodoApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }
    private async Task ClearDatabase()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Todos.RemoveRange(db.Todos);
        await db.SaveChangesAsync();
    }

    private async Task SeedDatabase(Todo[] todos)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Todos.AddRange(todos);
        await db.SaveChangesAsync();
    }

    private async Task<Todo?> AccessTodoRecord(int id)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        return await db.Todos.FindAsync(id);
    }

    private async Task<Todo[]> StandardDatabaseSeed()
    {
        Todo[] todos =
        [
            new Todo{Id=1, Title="Novo Todo 1", Description="Teste de todo 1", CreatedAt=DateTime.UtcNow, Status=TodoStatus.Pending},
            new Todo{Id=2, Title="Novo Todo 3", Description="Teste de todo 3", CreatedAt=DateTime.UtcNow, Status=TodoStatus.Completed},
            new Todo{Id=3, Title="Novo Todo 2", Description="Teste de todo 2", CreatedAt=DateTime.UtcNow, Status=TodoStatus.InProgress},
            new Todo{Id=4, Title="Novo Todo 4", Description="Teste de todo 4", CreatedAt=DateTime.UtcNow, Status=TodoStatus.Pending},
            new Todo{Id=5, Title="Novo Todo 5", Description="Teste de todo 5", CreatedAt=DateTime.UtcNow, Status=TodoStatus.Completed}
        ];

        await ClearDatabase();
        await SeedDatabase(todos);
        return todos;
    }

    [Fact]
    public async Task ListTodos_ReturnsEmptyOnEmpty()
    {
        // Arrange
        await ClearDatabase();

        // Act
        var response = await _client.GetAsync("/todo");
        var returned = await response.Content.ReadFromJsonAsync<List<TodoResponseDto>>();

        // Assert
        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(returned);
        Assert.Empty(returned);
    }

    [Fact]
    public async Task ListTodos_ReturnsTodos()
    {

        // Arrange
        var todos = await StandardDatabaseSeed();

        // Act
        var response = await _client.GetAsync("/todo");
        var returned = await response.Content.ReadFromJsonAsync<List<TodoResponseDto>>();

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(returned);
        for (int i = 0; i < returned.Count; i++)
        {
            Assert.Equal(returned[i].Id, todos[i].Id);
            Assert.Equal(returned[i].Title, todos[i].Title);
            Assert.Equal(returned[i].CreatedAt, todos[i].CreatedAt);
            Assert.Equal(Enum.Parse<TodoStatus>(returned[i].Status), todos[i].Status);
        }
        ;
    }

    [Fact]
    public async Task GetByExistingId()
    {
        // Arrange
        var todos = await StandardDatabaseSeed();
        // Act
        var response = await _client.GetAsync("/todo/1");
        var returned = await response.Content.ReadFromJsonAsync<TodoResponseDto>();
        // Assert
        Assert.True(response.IsSuccessStatusCode);
        Assert.NotNull(returned);
        Assert.Equal(todos[0].Id, returned.Id);
        Assert.Equal(todos[0].Title, returned.Title);
        Assert.Equal(todos[0].CreatedAt, returned.CreatedAt);
        Assert.Equal(todos[0].Status, Enum.Parse<TodoStatus>(returned.Status));

    }

    [Fact]
    public async Task GetByNonExistingIdShouldFail()
    {
        // Arrange
        var todos = await StandardDatabaseSeed();
        // Act
        var response = await _client.GetAsync("/todo/20");
        // Assert
        Assert.False(response.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteByExistingId()
    {
        // Arrange
        await StandardDatabaseSeed();
        // Act
        var response = await _client.DeleteAsync("/todo/1");
        var todo = await AccessTodoRecord(1);
        // Assert
        Assert.True(response.IsSuccessStatusCode);
        Assert.Null(todo);
    }

    [Fact]
    public async Task DeleteByNonExistingIdShouldFail()
    {
        // Arrange
        await StandardDatabaseSeed();
        // Act
        var response = await _client.DeleteAsync("/todo/20");
        // Assert
        Assert.False(response.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateByExistingId()
    {
        // Arrange
        await StandardDatabaseSeed();
        var updatedTodo = new TodoUpdateDto("Teste todo 50", "Descricao nova", TodoStatus.Completed.ToString());

        // Act
        var response = await _client.PutAsJsonAsync("/todo/1", updatedTodo);
        var todo = await AccessTodoRecord(1);

        Assert.True(response.IsSuccessStatusCode);
        Assert.NotNull(todo);
        Assert.Equal("Teste todo 50", todo.Title);
        Assert.Equal("Descricao nova", todo.Description);
        Assert.Equal(TodoStatus.Completed, todo.Status);
    }

    [Fact]
    public async Task UpdateByNonExistingIdShouldFail()
    {
        // Arrange
        await StandardDatabaseSeed();
        var updatedTodo = new TodoUpdateDto("Teste todo 50", "Descricao nova", TodoStatus.Completed.ToString());

        // Act
        var response = await _client.PutAsJsonAsync("/todo/20", updatedTodo);
        // Assert
        Assert.False(response.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostReturnsTodo()
    {
        // Arrange
        var newTodo = new TodoCreateDto("Teste todo 1", "Descricao nova");

        // Act
        var response = await _client.PostAsJsonAsync("/todo", newTodo);
        TodoResponseDto? todo = await response.Content.ReadFromJsonAsync<TodoResponseDto>();

        // Assert
        Assert.True(response.IsSuccessStatusCode);
        Assert.NotNull(todo);
        Assert.Equal("Teste todo 1", todo.Title);
        Assert.Equal("Descricao nova", todo.Description);
        Assert.Equal("Pending", todo.Status);
    }

    [Fact]
    public async Task PatchReturnsTodo()
    {
        // Arrange
        await StandardDatabaseSeed();
        var newTodo = new TodoUpdateDto(Description: null, Title: null, Status: TodoStatus.Completed.ToString());

        // Act
        var response = await _client.PatchAsJsonAsync("/todo/1", newTodo);
        var todo = await AccessTodoRecord(1);

        // Assert
        Assert.True(response.IsSuccessStatusCode);
        Assert.NotNull(response);
        Assert.NotNull(todo);

        Assert.Equal("Novo Todo 1", todo.Title);
        Assert.Equal("Teste de todo 1", todo.Description);
        Assert.Equal(TodoStatus.Completed, todo.Status);
    }

}

