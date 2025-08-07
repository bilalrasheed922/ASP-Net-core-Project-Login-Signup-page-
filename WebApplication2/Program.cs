var builder = WebApplication.CreateBuilder(args);

// ✅ Register services before Build()
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient(); // ✅ Correct placement
builder.Services.AddSwaggerGen();

var app = builder.Build(); // ❌ Don't add services after this

// Enable Swagger only for development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

// ✅ Default MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}");

app.Run();
