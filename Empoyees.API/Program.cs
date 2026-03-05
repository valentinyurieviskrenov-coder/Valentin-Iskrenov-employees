using Employees.Application.Handlers;
using Employees.Infrastructure.Parsers;
using Empoyees.Application.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IEmployeeFileParser, CsvEmployeeFileParser>();
builder.Services.AddScoped<GetLongestWorkingPairHandler>();

// ⭐ CORS FULL OPEN (development only)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// ⭐ ORDER IS IMPORTANT
app.UseCors("AllowFrontend");

// ❌ Disable HTTPS redirect for dev
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();