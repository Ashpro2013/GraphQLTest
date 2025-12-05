using GraphQLTest.Client.Pages;
using GraphQLTest.Client.Services;
using GraphQLTest.Components;
using GraphQLTest.Data;
using GraphQLTest.Services;
using GraphQLTest.GraphQL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

// Add HttpContextAccessor for server-side rendering
builder.Services.AddHttpContextAccessor();

// Add HttpClient for server-side rendering
builder.Services.AddScoped(sp =>
{
    var httpContextAccessor = sp.GetRequiredService<IHttpContextAccessor>();
    var request = httpContextAccessor.HttpContext?.Request;
    
    var baseAddress = request != null
        ? $"{request.Scheme}://{request.Host}/"
        : "https://localhost:7122/";
    
    return new HttpClient
    {
        BaseAddress = new Uri(baseAddress)
    };
});

// Add GraphQL client for server-side pre-rendering
builder.Services.AddScoped<GraphQLClient>();

// Add EF Core with SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Data Source=students.db"));

// Add GraphQL services
builder.Services.AddScoped<StudentRepository>();
builder.Services.AddGraphQLServer().AddQueryType<Query>().AddMutationType<Mutation>();

var app = builder.Build();

// Ensure database is created and migrated
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapGraphQL();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(GraphQLTest.Client._Imports).Assembly);

app.Run();

