using CourseDemo.Application.Dtos;
using CourseDemo.Application.Events;
using CourseDemo.Application.Mapping;
using CourseDemo.Domain;

namespace CourseDemo.Application;

public sealed class WorkshopNotFoundException() : Exception("Майстер-клас не знайдено.");

public sealed class ConcurrentChangeException() : Exception("Дані майстер-класу змінилися паралельно. Оновіть сторінку та повторіть запит.");

public sealed class WorkshopService(
    IWorkshopRepository workshops,
    IUnitOfWork unitOfWork,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : IWorkshopService
{
    public async Task<IReadOnlyList<WorkshopResponseDto>> List(CancellationToken ct = default) =>
        (await workshops.ListAsync(ct)).Select(WorkshopMapper.ToResponse).ToArray();

    public async Task<WorkshopResponseDto> Get(Guid id, CancellationToken ct = default) =>
        WorkshopMapper.ToResponse(await workshops.FindAsync(id, ct) ?? throw new WorkshopNotFoundException());

    public async Task<WorkshopResponseDto> Create(CreateWorkshopRequestDto request, CancellationToken ct = default)
    {
        var workshop = WorkshopMapper.ToDomain(request);
        await workshops.AddAsync(workshop, ct);
        await unitOfWork.SaveChangesAsync(ct);
        await eventPublisher.Publish(new WorkshopCreatedEvent(workshop.Id, workshop.Title.Value,
            workshop.Capacity, timeProvider.GetUtcNow()), ct);
        return WorkshopMapper.ToResponse(workshop);
    }

    public async Task<WorkshopResponseDto> Register(Guid workshopId, RegisterAttendeeRequestDto request, CancellationToken ct = default)
    {
        var workshop = await workshops.FindAsync(workshopId, ct) ?? throw new WorkshopNotFoundException();
        workshop.RegisterAttendee(request.AttendeeId);
        await unitOfWork.SaveChangesAsync(ct);
        await eventPublisher.Publish(new AttendeeRegisteredToWorkshopEvent(workshop.Id, request.AttendeeId,
            timeProvider.GetUtcNow()), ct);
        return WorkshopMapper.ToResponse(workshop);
    }
}
