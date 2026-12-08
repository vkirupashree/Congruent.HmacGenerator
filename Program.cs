
using Congruent.HmacGenerator.Services;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<CanonicalRequestBuilder>();
builder.Services.AddSingleton<HmacSigningService>();
builder.Services.AddSingleton<HmacGeneratorService>();
builder.Services.AddSingleton<ApiClientSecretProvider>();
builder.Services.AddSingleton<RequestPayloadValidator>();

// Allow the local CBS.API Swagger UI to call the HMAC Generator.
builder.Services.AddCors(options =>
{
    options.AddPolicy("CbsSwagger", policy =>
    {
        policy
            .WithOrigins(
                "https://localhost:7270",
                "https://sandbox-cbs.coreretirementsolutions.com"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseHttpsRedirection();

// Enable CORS before controller endpoints.
app.UseCors("CbsSwagger");

// Serve the UI from our custom WebFiles folder.
var webFilesPath = Path.Combine(
    app.Environment.ContentRootPath,
    "WebFiles");

var webFilesProvider = new PhysicalFileProvider(webFilesPath);

app.UseDefaultFiles(new DefaultFilesOptions
{
    FileProvider = webFilesProvider,
    RequestPath = ""
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = webFilesProvider,
    RequestPath = ""
});

app.MapControllers();

app.Run();
