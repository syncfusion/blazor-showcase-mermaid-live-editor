using MermaidLiveEditor.Components;
using Syncfusion.Blazor;
using MermaidLiveEditor.Shared;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using Syncfusion.Blazor.Popups;
using Microsoft.Extensions.Options;
using MermaidLiveEditor;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<ThemeService>();
builder.Services.AddSignalR(e =>
{
    e.MaximumReceiveMessageSize = 1102400000;
});
builder.Services.AddScoped<SfDialogService>();
builder.Services.AddSyncfusionBlazor();
builder.Services.AddScoped<SampleService>(); 
var app = builder.Build();

// Container hosting: the app is served under a sub-path (set by the PathBase environment variable)
var pathBase = app.Configuration["PathBase"];
if (!string.IsNullOrEmpty(pathBase))
{
    app.UsePathBase(pathBase);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Behind Cloudflare the container only receives HTTP, so skip the redirect there
if (string.IsNullOrEmpty(pathBase))
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
