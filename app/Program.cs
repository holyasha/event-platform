using Microsoft.EntityFrameworkCore;
using event_platform.api;
using event_platform.database;
using event_platform.dto;
using event_platform.interfaces;
using event_platform.services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Event Platform API",
        Version = "v1",
        Description = "API платформы для организации мероприятий: управление площадками, мероприятиями, бронирование билетов."
    });
});

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Не найдена строка подключения ConnectionStrings:Postgres.");

builder.Services.AddDbContext<EventPlatformDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<IVenueService, VenueService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IOrganizerService, OrganizerService>();
builder.Services.AddScoped<IParticipantService, ParticipantService>();
builder.Services.AddScoped<ITicketCategoryService, TicketCategoryService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IBonusService, BonusService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IMapper, Mapper>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<EventPlatformDbContext>();
        await db.Database.EnsureCreatedAsync();
    }

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Event Platform API v1");
        options.RoutePrefix = "swagger";
    });
}

var api = app.MapGroup("/api");
api.MapVenuesEndpoints();
api.MapEventsEndpoints();
api.MapOrganizersEndpoints();
api.MapParticipantsEndpoints();
api.MapTicketCategoriesEndpoints();
api.MapBookingsEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    message = "Event Platform API работает. Откройте /swagger для документации.",
    endpoints = new[]
    {
        "/api/venues",
        "/api/events",
        "/api/organizers",
        "/api/participants",
        "/api/ticket-categories",
        "/api/bookings"
    }
}));

await app.RunAsync();
