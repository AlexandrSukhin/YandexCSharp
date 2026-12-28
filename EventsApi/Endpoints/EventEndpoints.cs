using EventsApi.Dtos;
using EventsApi.Exceptions;
using EventsApi.Services;

namespace EventsApi.Endpoints
{
    public static class EventEndpoints
    {
        public static IEndpointRouteBuilder MapEventsEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/events").WithTags("Events");

            group.MapGet("/", (IEventService service) => Results.Ok(service.GetAll()))
                .WithSummary("Получить список мероприятий");

            group.MapGet("/{id:guid}", (Guid id, IEventService service) =>
                    service.GetById(id) is { } ev ? Results.Ok(ev) : NotFoundProblem(id))
                .WithSummary("Получить мероприятие по идентификатору")
                .WithName("GetEventById");

            group.MapPost("/", (CreateEventRequest request, IEventService service) =>
            {
                try
                {
                    var created = service.Create(request);
                    return Results.CreatedAtRoute("GetEventById", new { id = created.Id }, created);
                }
                catch (EventValidationException ex)
                {
                    return Results.ValidationProblem(ex.Errors);
                }
            })
                .WithSummary("Создать мероприятие");

            group.MapPut("/{id:guid}", (Guid id, UpdateEventRequest request, IEventService service) =>
            {
                try
                {                    
                    return service.Update(id, request) is { } updated
                        ? Results.Ok(updated)
                        : NotFoundProblem(id);
                }
                catch (EventValidationException ex)
                {
                    return Results.ValidationProblem(ex.Errors);
                }
            })
                .WithSummary("Полностью обновить мероприятие");

            group.MapDelete("/{id:guid}", (Guid id, IEventService service) =>
                    service.Delete(id) ? Results.NoContent() : NotFoundProblem(id))
                .WithSummary("Удалить мероприятие");

            return app;
        }

        private static IResult NotFoundProblem(Guid id) =>
            Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Not Found",
                detail: $"Event with id '{id}' was not found.");
    }
}
