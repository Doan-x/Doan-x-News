using Microsoft.AspNetCore.Authentication.Cookies;
using ReadNewsApp.DelegatingHandlers;
using ReadNewsApp.Services;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ApiService>();
builder.Services.AddControllersWithViews();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Login"; 
        options.LogoutPath = "/Logout"; 
        options.AccessDeniedPath = "/Auth/AccessDenied"; 
    });
// Đăng ký IHttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Đăng ký ITokenService
builder.Services.AddSingleton<ITokenService, TokenService>();

// Đăng ký HttpClient với AuthTokenHandler
builder.Services.AddHttpClient("AuthClient")
    .AddHttpMessageHandler<AuthTokenHandler>();

// Đăng ký AuthTokenHandler
builder.Services.AddTransient<AuthTokenHandler>();

var app = builder.Build();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
