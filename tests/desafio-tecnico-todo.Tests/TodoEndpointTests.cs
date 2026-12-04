using Microsoft.AspNetCore.Mvc.Testing;

namespace desafio_tecnico_todo.Tests;

public class TodoEndpointTests : IClassFixture<TodoApplicationFactory>
{

    private readonly HttpClient _client;

    public TodoEndpointTests(TodoApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetTodos_ReturnsOkResponse()
    {
        // Act
        var response = await _client.GetAsync("/todo");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }
}
