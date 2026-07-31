using SolicitorScraper.Api.Features.Locations;
using SolicitorScraper.Api.Features.Shared;
using SolicitorScraper.Api.Features.Solicitors;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpLogging(options =>
{
    builder.Configuration.GetSection("Logging:HttpLogging").Bind(options);
});
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions.TryAdd("requestId", context.HttpContext.TraceIdentifier);
    };
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddValidation();
builder.Services.AddLocationServices();
builder.Services.AddSolicitorsDotComClient(builder.Configuration);
builder.Services.AddSolicitorServices(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpLogging();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGroup("/api/locations").MapLocationEndpoints();
app.MapGroup("/api/solicitors").MapSolicitorEndpoints();

app.Run();
