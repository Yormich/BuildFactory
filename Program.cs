using BuildFactory;
using BuildFactory.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.ConfigureServices(builder.Configuration);

var app = builder.Build();
app.ConfigureMiddlewares();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.Map("/", (HttpContext context) =>
{
    context.Response.Redirect("Authentication/Login");
});

app.MapControllerRoute(
    name: "main",
    pattern: "BuildFactory/{controller}/{action}");

app.Run();
