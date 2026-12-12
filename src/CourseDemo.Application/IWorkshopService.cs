using CourseDemo.Application.Dtos;

namespace CourseDemo.Application;

public interface IWorkshopService
{
    Task<IReadOnlyList<WorkshopResponseDto>> List(CancellationToken ct = default);
    Task<WorkshopResponseDto> Get(Guid id, CancellationToken ct = default);
    Task<WorkshopResponseDto> Create(CreateWorkshopRequestDto request, CancellationToken ct = default);
    Task<WorkshopResponseDto> Register(Guid workshopId, RegisterAttendeeRequestDto request, CancellationToken ct = default);
}
