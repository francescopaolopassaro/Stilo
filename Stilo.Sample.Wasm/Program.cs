using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Stilo.Calc;
using Stilo.Editor;
using Stilo.Maestro;
using Stilo.Diagrams;
using Stilo.Pdf;
using Stilo.Presentation.Ui;
using Stilo.Reports;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Stilo.Sample.Wasm.App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddStiloMaestro();
builder.Services.AddStiloEditor();
builder.Services.AddStiloReports();
builder.Services.AddStiloCalc();
builder.Services.AddStiloPdf();
builder.Services.AddStiloDiagrams();
builder.Services.AddStiloPresentation();

await builder.Build().RunAsync();
