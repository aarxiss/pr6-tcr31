namespace CourseDemo.Application.Dtos;

public sealed record WorkshopResponseDto(Guid Id, string Title, string Description, int Capacity, Guid[] AttendeeIds);
