using DataLayer;
using LogicLayer;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// services will be created once per request and shared across different components
// UserManager will automatically get the services they depend on (like IUserDbHelper),


builder.Services.AddScoped<UserManager>();
builder.Services.AddScoped<IUserDbHelper, UserDbHelper>();

builder.Services.AddScoped<ReviewManager>();
builder.Services.AddScoped<IReviewDbHelper, ReviewDbHelper>();

//builder.Services.AddScoped<IMovieDbHelper, MovieDbHelper>();
//builder.Services.AddScoped<ISerieDbHelper, SerieDbHelper>();

builder.Services.AddScoped<ContentManager>();
//builder.Services.AddScoped<IContentDbHelper, ContentDbHelper>();


builder.Services.AddScoped<IContentDbHelper, ContentDbHelper>();
builder.Services.AddScoped<IMovieDbHelper, MovieDbHelper>();
builder.Services.AddScoped<ISerieDbHelper, SerieDbHelper>();



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Error";
    });

//builder.Services.AddAuthorization(options =>
//{
//    options.AddPolicy("CreatorOnly", policy => policy.RequireClaim(ClaimTypes.Role, "Creator"));
//});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
