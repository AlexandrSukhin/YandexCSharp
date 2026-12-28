using EventsApi.Endpoints;
using EventsApi.Services;
using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

bool useSwagger = true;

if (useSwagger)
{
    builder.Services.AddEndpointsApiExplorer();          // метаданные для minimal API
    builder.Services.AddSwaggerGen();                    // генератор OpenAPI-документа
}
else
{
    builder.Services.AddOpenApi(); //nuget Microsoft.AspNetCore.OpenApi
}
builder.Services.AddSingleton<IEventService, EventService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
//Swashbuckle.AspNetCore
if (app.Environment.IsDevelopment())
{
    if (useSwagger)
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    else
    {
        app.MapOpenApi();            // nuget Microsoft.AspNetCore.OpenApi отдаёт /openapi/v1.json
        app.MapScalarApiReference(); // nuget Scalar.AspNetCore
    }
}

app.MapEventsEndpoints();

app.MapGet("/", () =>
{
    return "Это первое задание на курсе";
});


app.Run();