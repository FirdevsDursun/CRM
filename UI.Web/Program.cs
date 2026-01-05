using Business;
using Core.Abstracts.IServices;
using Core.Concretes.Enums;
using System.Security.Claims;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();
builder.Services.AddCustomServices(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/api/leads/pick/{id}", async (ILeadService Service, ClaimsPrincipal user, int id) => await Service.PickLeadAsync(id, user));

app.MapPost("/api/leads/addactivity/{type}/{lead_id}", async (ILeadService Service, ClaimsPrincipal user, ActivityType type, int lead_id) => await Service.AddActivityAsync(type, lead_id, user));
app.MapGet("/api/leads/detail/{lead_id}", async (ILeadService service, int lead_id) => await service.GetDetailAsync(lead_id));



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
