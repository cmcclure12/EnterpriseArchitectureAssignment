using GLMS_Backend.Data;
using GLMS_Backend.Factories;
using GLMS_Backend.Observers;
using GLMS_Backend.Repositories;
using GLMS_Backend.Services;
using GLMS_Backend.Hubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "Data");

//var connectionString =
//builder.Configuration.GetConnectionString("DefaultConnection")?
//.Replace("[DataPath]", dataDirectory);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (connectionString != null && connectionString.Contains("[DataPath]"))
{
    var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "Data");
    connectionString = connectionString.Replace("[DataPath]", dataDirectory);
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(connectionString));
builder.Services.AddControllers().AddJsonOptions(options => { }).AddMvcOptions(options => { options.MaxModelBindingCollectionSize = int.MaxValue; });
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartBodyLengthLimit = int.MaxValue; 
    options.MultipartHeadersLengthLimit = int.MaxValue;
});
builder.Services.AddSignalR();

builder.Services.AddHttpClient<CurrencyConversionService>();

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IContractRepository, ContractRepository>();
builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();

builder.Services.AddScoped<IContractFactory, ContractFactory>();


builder.Services.AddScoped<IContractNotifier, ContractStatusNotifier>();
builder.Services.AddScoped<IContractObserver, ServiceRequestValidator>();

builder.Services.AddScoped<IFileService, FileService>();
//builder.Services.AddScoped<CurrencyConversionService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IContractService, ContractService>();
builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
        System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "https://localhost:7131",  
                "http://localhost:5081",
                "http://localhost:5000",
                "http://localhost:5001",        
                "http://glms-frontend-web:8080", 
                "http://frontend:8081")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); 
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//   // app.MapOpenApi();
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.MapHub<NotificationHub>("/notificationHub");


app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();
    var retries = 10;
    while (retries > 0)
    {
        try
        {
            db.Database.Migrate();
            break;
        }
        catch
        {
            retries--;
            Thread.Sleep(5000);
        }
    }
}

app.Run();
public partial class Program { }
