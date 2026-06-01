using IVR_CALL.Data;
using IVR_CALL.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<CandidateDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

//ADD CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        policy =>
        {
            policy.WithOrigins(
                    "http://localhost:3000",
                    "https://ivr-frontend.vercel.app"
                )
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

builder.Services.AddScoped<ExcelService>();
builder.Services.AddScoped<CallService>();
builder.Services.AddScoped<TwilioService>();
builder.Services.AddHostedService<CallBackgroundJob>();

var app = builder.Build();

app.UseDefaultFiles();

app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true
});

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();

app.UseCors("AllowReact");

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();