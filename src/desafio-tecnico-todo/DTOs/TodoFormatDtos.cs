
namespace desafio_tecnico_todo.DTOs;

public record TodoRequestDto(
    string Title,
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