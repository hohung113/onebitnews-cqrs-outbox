using OneBitNews.Application;
using OneBitNews.Infrastructure;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Infrastructure(builder.Configuration);
builder.Services.AddApplication();


builder.Services.AddHostedService<OutboxProcessor>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

//builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);

builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowAll");
app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.Run();
