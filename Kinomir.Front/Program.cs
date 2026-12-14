using Kinomir.Front.Components;
var b=WebApplication.CreateBuilder(args);
b.Services.AddRazorComponents().AddInteractiveServerComponents();
b.Services.AddHttpClient("api",c=>c.BaseAddress=new Uri("http://localhost:5080/api/"));
var app=b.Build();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run("http://localhost:5081");
