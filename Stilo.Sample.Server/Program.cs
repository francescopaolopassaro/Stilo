using Stilo.Editor;
using Stilo.Maestro;
using Stilo.Reports;
using Stilo.Calc;
using Stilo.Diagrams;
using Stilo.Pdf;
using Stilo.Presentation.Ui;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();

builder.Services.AddSignalR(o => o.MaximumReceiveMessageSize = 50 * 1024 * 1024);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddStiloMaestro();
builder.Services.AddStiloEditor();
builder.Services.AddStiloReports();
builder.Services.AddStiloCalc();
builder.Services.AddStiloPdf();
builder.Services.AddStiloDiagrams();
builder.Services.AddStiloPresentation();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<Stilo.Sample.Server.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
