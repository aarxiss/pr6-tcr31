using CourseDemo.Application;
using CourseDemo.Application.Dtos;

namespace CourseDemo.WebApi.Endpoints;

public static class WorkshopEndpoints
{
    public static IEndpointRouteBuilder MapWorkshopEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/", () => Results.Content(
            "<html lang='uk'><meta charset='utf-8'><title>WorkshopDemo</title><h1>Майстер-класи</h1><p>API для реєстрації учасників на практичні майстер-класи.</p><a href='/workshops'>Переглянути майстер-класи (JSON)</a></html>",
            "text/html; charset=utf-8"));
        endpoints.MapGet("/workshops", (IWorkshopService service, CancellationToken ct) => service.List(ct));
        endpoints.MapGet("/workshops/{id:guid}", (Guid id, IWorkshopService service, CancellationToken ct) => service.Get(id, ct));
        endpoints.MapPost("/workshops", async (CreateWorkshopRequestDto request, IWorkshopService service, CancellationToken ct) =>
        {
            var workshop = await service.Create(request, ct);
            return Results.Created($"/workshops/{workshop.Id}", workshop);
        });
        endpoints.MapPost("/workshops/{id:guid}/registrations", (Guid id, RegisterAttendeeRequestDto request, IWorkshopService service, CancellationToken ct) =>
            service.Register(id, request, ct));
        return endpoints;
    }
}
