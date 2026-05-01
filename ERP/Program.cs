using ERP.Middleware;
using ERP.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using ERP.Controllers.RouteConstraints;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using System.Configuration;
using ERP.Models;
using Google.Api;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.CodeAnalysis.Text;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography.X509Certificates;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{ 
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});


builder.Services.Configure<KestrelServerOptions>(options =>
{
    options.AllowSynchronousIO = true;
});
 

builder.Services.AddOutputCache(options => { 
    options.AddPolicy("Expire_IN_1_minute", policy =>
    {
        policy.Expire(TimeSpan.FromMinutes(1));
    });
    options.AddPolicy("Expire_IN_5_minute", policy =>
    {
        policy.Expire(TimeSpan.FromMinutes(5));
    });
    options.AddPolicy("Expire_IN_3_sec", policy =>
    {
        policy.Expire(TimeSpan.FromSeconds(3));
    });
    options.AddPolicy("Expire_IN_10_sec", policy =>
    {
        policy.Expire(TimeSpan.FromSeconds(10));
    });
    options.AddPolicy("Expire_IN_5_sec", policy =>
    {
        policy.Expire(TimeSpan.FromSeconds(5));
    });
    options.AddPolicy("Expire_IN_6_sec", policy =>
    {
        policy.Expire(TimeSpan.FromSeconds(6));
    });
    options.AddPolicy("Expire_IN_5_minutes", policy =>
    {
        policy.Expire(TimeSpan.FromMinutes(5));
    });
    options.AddPolicy("Expire_IN_1_day", policy =>
    {
        policy.Expire(TimeSpan.FromDays(1));
    });
    options.AddPolicy("Expire_IN_1_Week", policy =>
    {
        policy.Expire(TimeSpan.FromDays(7));
    }); 
}); 



//var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins")
//                                        .GetChildren()
//                                        .Select(x => x.Value)
//                                        .ToArray(); 


//builder.Services.AddCors(o => o.AddPolicy("MyAllowSpecificOrigins", builder =>
//{
//    builder.WithOrigins(allowedOrigins).WithMethods("POST", "GET").AllowAnyHeader();
//}));

builder.Services.AddCors(o => o.AddPolicy("MyAllowSpecificOrigins", builder =>
{
    builder.AllowAnyOrigin()
           .AllowAnyMethod()
           .AllowAnyHeader();
}));

builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap.Add("integer", typeof(IntegerRouteConstraint));
});

builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 100 * 1024 * 1024;  // 100 MB in bytes
});

builder.Services.AddResponseCaching();

builder.Services.AddScoped<LoginService, LoginServiceImpt>();
builder.Services.AddScoped<DashboardInfoService, DashboardInfoImpt>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSingleton<FirebaseMessagingService>();
builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<CommonService>();
builder.Services.AddSingleton<WebsiteSettings>();
builder.Services.AddSingleton<AuditlogService>();
builder.Services.AddSingleton<APIService>();   
builder.Services.AddHttpContextAccessor();  

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("viewdashboard", policy => policy.RequireClaim("viewdashboard", "True"));
    options.AddPolicy("CanAdd", policy => policy.RequireClaim("CanAdd", "True"));
    options.AddPolicy("CanEdit", policy => policy.RequireClaim("CanEdit", "True"));
    options.AddPolicy("CanDelete", policy => policy.RequireClaim("CanDelete", "True"));
    options.AddPolicy("viewnavigation", policy => policy.RequireClaim("viewnavigation", "True"));
    options.AddPolicy("viewblog", policy => policy.RequireClaim("viewblog", "True"));
    options.AddPolicy("viewtopic", policy => policy.RequireClaim("viewtopic", "True"));
    options.AddPolicy("viewpromotion", policy => policy.RequireClaim("viewpromotion", "True"));
    options.AddPolicy("viewexchange", policy => policy.RequireClaim("viewexchange", "True"));
    options.AddPolicy("viewcategories", policy => policy.RequireClaim("viewcategories", "True"));
    options.AddPolicy("viewcategorydetail", policy => policy.RequireClaim("viewcategorydetail", "True"));
    options.AddPolicy("viewappconfig", policy => policy.RequireClaim("viewappconfig", "True"));
    options.AddPolicy("viewbranding", policy => policy.RequireClaim("viewbranding", "True"));
    options.AddPolicy("viewcasino", policy => policy.RequireClaim("viewcasino", "True"));
    options.AddPolicy("viewgames", policy => policy.RequireClaim("viewgames", "True"));
    options.AddPolicy("viewcampaign", policy => policy.RequireClaim("viewcampaign", "True"));
    options.AddPolicy("viewprovider", policy => policy.RequireClaim("viewprovider", "True"));
    options.AddPolicy("viewindiancasino", policy => policy.RequireClaim("viewindiancasino", "True"));
    options.AddPolicy("viewqtech", policy => policy.RequireClaim("viewqtech", "True"));
    options.AddPolicy("viewcampaignreport", policy => policy.RequireClaim("viewcampaignreport", "True"));
    options.AddPolicy("viewuserdetail", policy => policy.RequireClaim("viewuserdetail", "True"));
    options.AddPolicy("viewjetfair", policy => policy.RequireClaim("viewjetfair", "True"));
    options.AddPolicy("viewjetfairmarket", policy => policy.RequireClaim("viewjetfairmarket", "True")); 
    options.AddPolicy("viewmeta", policy => policy.RequireClaim("viewmeta", "True"));  
    options.AddPolicy("viewresettop", policy => policy.RequireClaim("viewresettop", "True")); 
    options.AddPolicy("viewtransferuser", policy => policy.RequireClaim("viewtransferuser", "True")); 
    options.AddPolicy("viewmasterpasswordchange", policy => policy.RequireClaim("viewmasterpasswordchange", "True")); 
    options.AddPolicy("viewpaymentlock", policy => policy.RequireClaim("viewpaymentlock", "True"));

});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, o =>
    {
        o.Cookie.HttpOnly = true;
        o.LoginPath = new PathString("/Login");
        o.SlidingExpiration = true;
        o.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        o.AccessDeniedPath = new PathString("/Dashboard");
        o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        o.Cookie.SameSite = SameSiteMode.Strict;
    });

builder.Services.AddAntiforgery(options =>
{ 
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});
 

var app = builder.Build();  

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseMiddleware<ExceptionLoggingMiddleware>();
app.UseTimeoutMiddleware(TimeSpan.FromSeconds(30), "/api");

app.UseSession(); 
app.UseRouting();
app.UseCors("MyAllowSpecificOrigins");
app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        context.Response.Headers.Remove("X-Powered-By");
        context.Response.Headers.Remove("Server");
        return Task.CompletedTask;
    });

    await next();
});

app.UseOutputCache();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}").CacheOutput(); 

app.MapGet("api/purge/{tag}", async (IOutputCacheStore cache, string tag) =>
{
    await cache.EvictByTagAsync(tag, default);
    return Results.Ok();
});

app.Run();