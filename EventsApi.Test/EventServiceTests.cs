using EventsApi.Dtos;
using EventsApi.Exceptions;
using Xunit;

namespace EventApi.Tests;

public class EventServiceTests
{
    private static CreateEventRequest ValidRequest(
        string title = "Test event",
        string? description = "Description",
        DateTime? startAt = null,
        DateTime? endAt = null) => new(
            title,
            description,
            startAt ?? new DateTime(2027, 1, 10, 10, 0, 0, DateTimeKind.Utc),
            endAt ?? new DateTime(2027, 1, 10, 12, 0, 0, DateTimeKind.Utc));

     [Fact]
    public void Create_ThrowsValidationException_WhenTitleEmpty()
    {
        var service = new EventsApi.Services.EventService();

        Assert.Throws<EventValidationException>(() => service.Create(ValidRequest(title: "")));
    }

    [Fact]
    public void Create_ThrowsValidationException_WhenEndNotAfterStart()
    {
        var service = new EventsApi.Services.EventService();
        var request = ValidRequest(
            startAt: new DateTime(2027, 1, 10, 12, 0, 0),
            endAt: new DateTime(2027, 1, 10, 12, 0, 0));

        Assert.Throws<EventValidationException>(() => service.Create(request));
    }

    [Fact]
    public void GetById_ReturnsCreatedEvent()
    {
        var service = new EventsApi.Services.EventService();
        var created = service.Create(ValidRequest());

        var found = service.GetById(created.Id);

        Assert.NotNull(found);
        Assert.Equal(created.Id, found!.Id);
    }

    [Fact]
    public void GetById_ReturnsNull_WhenNotExists()
    {
        var service = new EventsApi.Services.EventService();

        Assert.Null(service.GetById(Guid.NewGuid()));
    }

    [Fact]
    public void Update_ChangesEvent_WhenExists()
    {
        var service = new EventsApi.Services.EventService();
        var createRequest = ValidRequest();

        var created = service.Create(ValidRequest());
        UpdateEventRequest updateEventRequest = new(Title: "Updated", createRequest.Description, createRequest.StartAt, createRequest.EndAt);

        var updated = service.Update(created.Id, updateEventRequest);

        Assert.Equal("Updated", updated!.Title);
    }

    [Fact]
    public void Update_ReturnsNull_WhenNotExists()
    {
        var service = new EventsApi.Services.EventService();
        var createRequest = ValidRequest();
        UpdateEventRequest updateEventRequest = new(createRequest.Title, createRequest.Description, createRequest.StartAt, createRequest.EndAt);

        Assert.Null(service.Update(Guid.NewGuid(), updateEventRequest));
    }

    [Fact]
    public void Delete_ReturnsTrueThenFalse()
    {
        var service = new EventsApi.Services.EventService();
        var created = service.Create(ValidRequest());

        Assert.True(service.Delete(created.Id));
        Assert.False(service.Delete(created.Id));
    }
}
