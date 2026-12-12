using CourseDemo.Domain;
using CourseDemo.Application.Dtos;

namespace CourseDemo.Application.Mapping;

public static class WorkshopMapper
{
    public static Workshop ToDomain(CreateWorkshopRequestDto request) =>
        new(new WorkshopTitle(request.Title), request.Description, request.Capacity);

    public static WorkshopResponseDto ToResponse(Workshop workshop) =>
        new(workshop.Id, workshop.Title.Value, workshop.Description, workshop.Capacity,
            workshop.Registrations.Select(registration => registration.AttendeeId).ToArray());
}
