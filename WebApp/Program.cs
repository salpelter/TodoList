using DAL.Context;
using DAL.Entities.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApp.Services.TodoList;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("UserDB") ?? throw new InvalidOperationException("Connection string not found.")));

// 1: custom user class that inherits from IdentityUser, where you can add additional properties
// 2: IdentityRole is the default class used to represent roles such as "admin," "user," or "manager" within the application
builder.Services.AddIdentity<UserEntity, IdentityRole>()
    .AddEntityFrameworkStores<UserDbContext>(); // configures ASP.NET Identity to use EF to store identity data (like users, roles, and claims)

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<ITodoListApiService, TodoListApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    // TODO: add an exceptions page
    _ = app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days.
    _ = app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// TODO: how does this work?
app.UseEndpoints(endpoints =>
{
    _ = endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    _ = endpoints.MapGet("/", context =>
    {
        context.Response.Redirect("/welcome");
        return Task.CompletedTask;
    });
});

await app.RunAsync();
