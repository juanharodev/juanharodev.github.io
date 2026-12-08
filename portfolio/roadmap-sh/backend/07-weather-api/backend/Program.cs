DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: DotNetEnv.Env.GetString("LOCAL_CORS"),
        policy=>{
            policy.WithOrigins(DotNetEnv.Env.GetString("LOCAL_HOST_PORT"));
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors( DotNetEnv.Env.GetString("LOCAL_CORS"));

app.MapControllers();

app.Run();

