namespace CourseDemo.Application.Dtos;

public sealed record CreateWorkshopRequestDto(string? Title, string? Description, int Capacity);
