using Translazor.ServicesRegisteration;
using Translazor.BlazorServer.MemoryCacheExample.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// Required when using MemoryCache as the Translazor cache provider.
builder.Services.AddMemoryCache();

// Registers Translazor services.
// Adjust the method name if your package uses a different registration method.
builder.Services.AddBlazorTranslation(options =>
{
    options.UseConfiguration(builder.Configuration);
    options.CacheSectionName = "CacheOptions";
    options.UseMemoryCache();
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();