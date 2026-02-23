using MIS.API.Extensions;
using MIS.Application.Features.Auth.Commands;
using MIS.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// 1. ADD SERVICES TO THE CONTAINER
// ============================================================================

// Controllers
builder.Services.AddControllers();

// Database with Repositories
builder.Services.AddDatabaseWithRepositories<MISDbContext>(
    builder.Configuration,
    connectionStringName: "DefaultConnection");

// AppSettings Configuration
builder.AddAppSettingsConfigurations();

// MediatR (using LoginCommand as marker type from Application layer)
builder.Services.AddMediatRHandlers<LoginCommand>();

// JWT Authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

// Authentication Services (JWT, CurrentUser, PasswordHasher)
builder.Services.AddAuthenticationServices();

// Common Services (FileUpload, etc.)
builder.Services.AddCommonServices();

// Swagger with JWT support
builder.Services.AddSwaggerWithJwt(
    title: "MIS API",
    version: "v1",
    description: "MIS Application API Documentation");

// CORS (choose one based on your needs)
// Option 1: Allow all (Development only)
builder.Services.AddCorsAllowAll();

// Option 2: Specific origins (Recommended for Production)
//builder.Services.AddCorsWithOrigins(
//    "http://localhost:4200",
//    "https://yourdomain.com"
//);

// Option 3: Custom configuration
// builder.Services.AddCorsCustom("MyPolicy");

// ============================================================================
// 2. BUILD THE APP
// ============================================================================

var app = builder.Build();

// ============================================================================
// 3. CONFIGURE THE HTTP REQUEST PIPELINE (ORDER MATTERS!)
// ============================================================================

// Swagger (only in development or configure as needed)
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerWithUI(title: "MIS API", version: "v1");
}

// Global Exception Handler (MUST BE FIRST)
app.UseGlobalExceptionHandler();

// HTTPS Redirection
app.UseHttpsRedirection();

// Static Files
app.UseStaticFiles();

// Routing
app.UseRouting();

// CORS (must be after UseRouting and before UseAuthentication)
app.UseCustomCors("AllowAll");

// Authentication & Authorization (Authentication MUST be before Authorization)
app.UseAuthenticationAndAuthorization();

// Map Controllers
app.MapControllers();

// ============================================================================
// 4. RUN THE APPLICATION
// ============================================================================

app.Run();

/*
=============================================================================
ALTERNATIVE: Use the combined extension method
=============================================================================

You can also use this simplified version:

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerWithUI();
}

// This combines: Exception Handler, HTTPS, Routing, CORS, Auth
app.UseApplicationMiddleware();

app.MapControllers();
app.Run();

=============================================================================
*/