using EventsApi.Dtos;
using EventsApi.Exceptions;
using OrderService.Models;
using System.Collections.Concurrent;

namespace EventsApi.Services
{
    public class EventService : IEventService
    {
        private readonly ConcurrentDictionary<Guid, Event> _events = new();

        public IReadOnlyCollection<EventResponse> GetAll() =>
            _events.Values
                .OrderBy(e => e.StartAt)
                .Select(MapToResponse)
                .ToList();

        public EventResponse? GetById(Guid id) =>
            _events.TryGetValue(id, out var ev) ? MapToResponse(ev) : null;

        public EventResponse Create(CreateEventRequest request)
        {
            Validate(request.Title, request.StartAt, request.EndAt);

            var ev = new Event
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                StartAt = request.StartAt,
                EndAt = request.EndAt
            };

            _events[ev.Id] = ev;
            return MapToResponse(ev);
        }

        public EventResponse? Update(Guid id, UpdateEventRequest request)
        {
            Validate(request.Title, request.StartAt, request.EndAt);

            if (_events.TryGetValue(id, out var ev))
            {
                ev.Title = request.Title;
                ev.Description = request.Description;
                ev.StartAt = request.StartAt;
                ev.EndAt = request.EndAt;
                return MapToResponse(ev);
            }

            return null;
        }

        public bool Delete(Guid id) => _events.TryRemove(id, out _);

        private static void Validate(string? title, DateTime startAt, DateTime endAt)
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(title))
            {
                errors["title"] = ["Title is required."];
            }

            if (endAt <= startAt)
            {
                errors["endAt"] = ["EndAt must be later than StartAt."];
            }

            if (errors.Count > 0)
            {
                throw new EventValidationException(errors);
            }
        }
        private static EventResponse MapToResponse(Event ev) =>
            new(ev.Id, ev.Title, ev.Description, ev.StartAt, ev.EndAt);
    }
}
