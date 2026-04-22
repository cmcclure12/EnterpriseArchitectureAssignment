using GLMS_ST10435598_POE.Components;
using GLMS_ST10435598_POE.Data;
using GLMS_ST10435598_POE.Factories;
using GLMS_ST10435598_POE.Hubs;
using GLMS_ST10435598_POE.Observers;
using GLMS_ST10435598_POE.Repositories;
using GLMS_ST10435598_POE.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "Data");

var connectionString =
builder.Configuration.GetConnectionString("DefaultConnection")?
.Replace("[DataPath]", dataDirectory);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(connectionString));

builder.Services.AddSignalR();

builder.Services.AddHttpClient<CurrencyConversionService>();

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IContractRepository, ContractRepository>();
builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();

builder.Services.AddScoped<IContractFactory,  ContractFactory>();


//builder.Services.AddScoped<IContractNotifier, ContractStatusNotifier>();
//builder.Services.AddScoped<IContractObserver, ServiceRequestValidator>();

builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<CurrencyConversionService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IContractService, ContractService>();
builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();
builder.Services.AddScoped<NotificationService>();

builder.Services.AddControllers();

//builder.Services.AddScoped(sp =>
//{
//    var nav = sp.GetRequiredService<NavigationManager>();
//    return new HttpClient
//    {
//        BaseAddress = new Uri(nav.BaseUri)
//    };
//});
builder.Services.AddHttpContextAccessor(); // 1. Add this

builder.Services.AddScoped(sp =>
{
    var context = sp.GetRequiredService<IHttpContextAccessor>();
    var request = context.HttpContext?.Request;

    // 2. This grabs whatever URL the lecturer is actually using
    var host = request != null ? $"{request.Scheme}://{request.Host}/" : "https://localhost:7014/";

    return new HttpClient { BaseAddress = new Uri(host) };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapHub<NotificationHub>("/notificationHub");
app.MapControllers();

app.Run();
