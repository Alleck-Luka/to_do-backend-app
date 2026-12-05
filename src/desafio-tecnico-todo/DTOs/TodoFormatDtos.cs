
namespace desafio_tecnico_todo.DTOs;

public record TodoCreateDto(
    string Title,
    string? Description
);

public record TodoUpdateDto(
    string Title,
    string Description,
    string Status
);


public record TodoPatchDto(
    string? Title,
    string? Description,
    string? Status
);


public record TodoResponseDto(
    int Id,
    string Title,
    string? Description,
    string Status,
    DateTime CreatedAt
);