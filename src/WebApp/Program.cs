using Services.MailParserService;
using Services.Repositories;
using WebApp.AppConfig;

var builder = WebApplication.CreateBuilder(args);

// Configure application
builder.LoadAppSettings().AddHttpSecurity();
builder.Services.AddDataProtection();

// Configure authentication and authorization
builder.ConfigureAuthentication();
builder.Services.AddAuthorization();

// Register AQA services
builder.Services.AddScoped<IMailParserService, MailParserService>();

// Register DB/repositories
builder.AddDatabase();
builder.AddRepositories();

// Configure the UI
builder.Services.AddRazorPages();
builder.AddWebOptimizer();

// Build the application
var app = builder.Build();

// Configure error handling
if (app.Environment.IsDevelopment()) app.UseDeveloperExceptionPage(); // Development
else app.UseExceptionHandler("/Error"); // Production or Staging

// Configure the HTTP request pipeline
app
    .UseStatusCodePages()
    .UseHttpsRedirection()
    .UseWebOptimizer()
    .UseStaticFiles()
    .UseRouting()
    .UseAuthentication()
    .UseAuthorization();

app.MapRazorPages();

// Make it so
await app.RunAsync();
