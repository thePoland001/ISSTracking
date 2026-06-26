using ISSTracking.Components;

var builder = WebApplication.CreateBuilder(args);

// ALL service registration goes here, before Build()
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient("OpenNotify", client =>
{
    client.BaseAddress = new Uri("http://api.open-notify.org/");
});

var app = builder.Build(); // <-- nothing new gets registered after this line


app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
