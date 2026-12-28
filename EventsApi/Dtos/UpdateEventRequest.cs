namespace EventsApi.Dtos;

public record UpdateEventRequest(string Title, string? Description, DateTime StartAt, DateTime EndAt);
