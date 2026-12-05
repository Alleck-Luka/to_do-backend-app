
namespace desafio_tecnico_todo.DTOs;

/// <summary>
/// Represents the data required to create a new Todo.
/// </summary>
/// <param name="Title">The title of the Todo.</param>
/// <param name="Description">An optional description of the Todo.</param>
public record TodoCreateDto(
    string Title,
    string? Description
);

/// <summary>
/// Represents the data required to fully update an existing Todo.
/// </summary>
/// <param name="Title">The updated title of the Todo.</param>
/// <param name="Description">The updated description of the Todo.</param>
/// <param name="Status">The updated status of the Todo.</param>
public record TodoUpdateDto(
    string Title,
    string Description,
    string Status
);

/// <summary>
/// Represents the optional fields that can be updated in an existing Todo.
/// </summary>
/// <param name="Title">The new title of the Todo, if provided.</param>
/// <param name="Description">The new description of the Todo, if provided.</param>
/// <param name="Status">The new status of the Todo, if provided.</param>
public record TodoPatchDto(
    string? Title,
    string? Description,
    string? Status
);

/// <summary>
/// Represents the data returned when retrieving a Todo.
/// </summary>
/// <param name="Id">The unique identifier of the Todo.</param>
/// <param name="Title">The title of the Todo.</param>
/// <param name="Description">The description of the Todo, if available.</param>
/// <param name="Status">The current status of the Todo.</param>
/// <param name="CreatedAt">The date and time when the Todo was created.</param>
public record TodoResponseDto(
    int Id,
    string Title,
    string? Description,
    string Status,
    DateTime CreatedAt
);