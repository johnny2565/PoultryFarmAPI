using PoultryFarmAPI.Application.Extensions;
using PoultryFarmAPI.Infrastructure.Extensions;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//This are Services from a Class Library I added 
builder.Services.AddApplicationService(builder.Configuration);
builder.Services.AddInfrastructureLayer(builder.Configuration);



// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(policy =>
{
    //opt.AddDefaultPolicy(builder => 
    //{
    //    builder.AllowAnyOrigin();
    //    builder.AllowAnyMethod();
    //});

    policy.AddPolicy("CorsPolicy", opt => 
    {
        opt.WithOrigins("https://localhost:7044/");
        //opt.AllowAnyOrigin();
        opt.AllowAnyHeader();
        opt.AllowAnyMethod();
        opt.AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "My Scalar UI, PoultryFarm API";
        options.Theme = ScalarTheme.BluePlanet;
        options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
        options.CustomCss = "";
        options.ShowSidebar = true;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseCors("CorsPolicy");

app.Run();
