namespace EventsApi.Dtos;

public record CreateEventRequest(string Title, string? Description, DateTime StartAt, DateTime EndAt);