using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models.Data;
using Models.DTOs;
using WebApi.Repositories;
using WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// TODO: move all Identity realted stuff to MVC?
builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("UserDB")));

// 1: custom user class that inherits from IdentityUser, where you can add additional properties
// 2: IdentityRole is the default class used to represent roles such as "admin," "user," or "manager" within the application
builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<UserDbContext>(); // configures ASP.NET Identity to use EF to store identity data (like users, roles, and claims)

builder.Services.AddDbContext<TodoListDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TodoListDB")));

builder.Services.AddScoped<ITodoListDbRepository, TodoListDbRepository>();
builder.Services.AddScoped<ITodoListDbService, TodoListDbService>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();

    _ = app.UseDeveloperExceptionPage();
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new { message = "An unexpected error occurred." });
    });
});

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
