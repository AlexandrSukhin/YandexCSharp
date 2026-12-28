using EventsApi.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace EventApi.Tests;

public class EventsApiTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public EventsApiTests()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    private static CreateEventRequest ValidRequest(
        string title = "Test event",
        DateTime? startAt = null,
        DateTime? endAt = null) => new(
            title,
            "Some description",
            startAt ?? new DateTime(2027, 1, 10, 10, 0, 0, DateTimeKind.Utc),
            endAt ?? new DateTime(2027, 1, 10, 12, 0, 0, DateTimeKind.Utc));

    private async Task<EventResponse> CreateEventAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/events", ValidRequest(), JsonOptions);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<EventResponse>(JsonOptions))!;
    }

    [Fact]
    public async Task GetAll_Returns200WithEmptyList_WhenStoreIsEmpty()
    {
        var response = await _client.GetAsync("/events");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var events = await response.Content.ReadFromJsonAsync<List<EventResponse>>(JsonOptions);
        Assert.NotNull(events);
        Assert.Empty(events);
    }

    [Fact]
    public async Task Create_Returns201WithLocationHeaderAndBody()
    {
        var response = await _client.PostAsJsonAsync("/events", ValidRequest(), JsonOptions);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<EventResponse>(JsonOptions);
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created!.Id);
        Assert.Equal("Test event", created.Title);
        Assert.Contains($"/events/{created.Id}", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Create_Returns400_WhenEndAtIsNotLaterThanStartAt()
    {
        var request = ValidRequest(
            startAt: new DateTime(2027, 1, 10, 12, 0, 0),
            endAt: new DateTime(2027, 1, 10, 10, 0, 0));

        var response = await _client.PostAsJsonAsync("/events", request, JsonOptions);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertValidationProblemContainsAsync(response, "endAt");
    }

    [Fact]
    public async Task Create_Returns400_WhenTitleIsMissing()
    {
        var request = ValidRequest(title: "");

        var response = await _client.PostAsJsonAsync("/events", request, JsonOptions);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertValidationProblemContainsAsync(response, "title");
    }

    [Fact]
    public async Task GetById_Returns200WithEvent_WhenEventExists()
    {
        var created = await CreateEventAsync(_client);

        var response = await _client.GetAsync($"/events/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var ev = await response.Content.ReadFromJsonAsync<EventResponse>(JsonOptions);
        Assert.NotNull(ev);
        Assert.Equal(created.Id, ev!.Id);
    }

    [Fact]
    public async Task GetById_Returns404_WhenEventDoesNotExist()
    {
        var response = await _client.GetAsync($"/events/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_Returns200WithUpdatedEvent()
    {
        var created = await CreateEventAsync(_client);
        var request = ValidRequest(title: "Updated title");

        var response = await _client.PutAsJsonAsync($"/events/{created.Id}", request, JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<EventResponse>(JsonOptions);
        Assert.Equal("Updated title", updated!.Title);
        Assert.Equal(created.Id, updated.Id);
    }

    [Fact]
    public async Task Update_Returns404_WhenEventDoesNotExist()
    {
        var response = await _client.PutAsJsonAsync($"/events/{Guid.NewGuid()}", ValidRequest(), JsonOptions);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_Returns400_WhenValidationFails()
    {
        var created = await CreateEventAsync(_client);
        var request = ValidRequest(
            startAt: new DateTime(2027, 1, 10, 12, 0, 0),
            endAt: new DateTime(2027, 1, 10, 10, 0, 0));

        var response = await _client.PutAsJsonAsync($"/events/{created.Id}", request, JsonOptions);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertValidationProblemContainsAsync(response, "endAt");
    }

    [Fact]
    public async Task Delete_Returns204AndRemovesEvent()
    {
        var created = await CreateEventAsync(_client);

        var deleteResponse = await _client.DeleteAsync($"/events/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/events/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_Returns404_WhenEventDoesNotExist()
    {
        var response = await _client.DeleteAsync($"/events/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task AssertValidationProblemContainsAsync(HttpResponseMessage response, string field)
    {
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.True(problem.TryGetProperty("errors", out var errors), "Ответ должен содержать поле errors");
        Assert.True(errors.TryGetProperty(field, out _), $"Ответ должен содержать ошибку для поля {field}");
    }
}
