# Stilo Suite — Demo

![Stilo Banner](/assets/StiloNero.png)

Live demo of the **Stilo suite**: a family of Blazor components and .NET libraries for documents, spreadsheets, presentations, PDFs and reports. Everything is managed C#, with no native binaries and no external services, and runs in Blazor Server and Blazor WebAssembly.

This repository contains the runnable sample apps. They use the official **NuGet packages**.

> **Live demo:** try every component in your browser at **[stilo.digitalsolutions.it/demo](https://stilo.digitalsolutions.it/demo)**. It runs in Blazor WebAssembly, nothing to install; opening and saving files are turned off there. The site also presents the components, the AI integration with Kodinn and Stilo Office: [stilo.digitalsolutions.it](https://stilo.digitalsolutions.it).

| Component | Package | Accent |
|---|---|---|
| Word processor | Stilo.Editor | blue |
| Presentations | Stilo.Presentation | red |
| Spreadsheets | Stilo.Calc | green |
| PDF workbench | Stilo.Pdf | orange |
| Diagrams (Visio and Mermaid) | Stilo.Diagrams | violet |
| Reports (designer and viewer) | Stilo.Reports | dark yellow |

Supporting packages: Stilo.Documents (document and PDF engine), Stilo.Maestro (spell check), Stilo.Calc.Engine, Stilo.Presentation.Engine and Stilo.Theme.

![Stilo.Pdf in the dark theme](assets/screenshots/pdf-dark.png)

All components share the same look: an Office-style ribbon, a header with theme, language and accessibility tools on the right, light and dark themes, and six interface languages (English, Italian, French, German, Spanish, Portuguese).

---

## Run the demo

```shell
cd Stilo.Sample.Server
dotnet run
```

| Page | Component |
|---|---|
| `/` | Stilo.Editor |
| `/presentation` | Stilo.Presentation |
| `/calc` | Stilo.Calc, with a customized ribbon: a *Recent* menu in the File tab and an *AI* tab added by the host |
| `/pdf` | Stilo.Pdf, opened on a sample form to fill and sign |
| `/diagrams` | Stilo.Diagrams: shapes, connectors, Visio import/export and a live Mermaid script panel |
| `/report-designer` | Stilo.Reports designer |
| `/report-viewer` | Stilo.Reports viewer |

Requirements: .NET 10 SDK. The Blazor WebAssembly sample (`Stilo.Sample.Wasm`) has the same pages, running entirely in the browser.

---

## Stilo.Editor

![Stilo.Editor](assets/screenshots/editor.png)

![Stilo.Editor, Insert tab](assets/screenshots/editor-insert.png)

A word processor in the browser, with the ribbon tabs File, Home, Insert, Layout, Review, View, Source and Markdown.

**Home**
- Clipboard, undo and redo, paragraph styles and headings, style presets.
- Fonts and sizes, bold, italic, underline, strikethrough, subscript and superscript, text and highlight colors, remove formatting.
- Bullet and numbered lists, indents, alignment, text direction, language markup for accessibility.

**Insert**
- Tables with a visual grid picker, column resize, merge and split cells, styles and borders.
- Images with resize handles, filters, captions, alt text and replace.
- Links, bookmarks, cross references, page breaks, special characters, emoji, code snippets, LaTeX formulas, HTML embed, barcodes and QR codes.

**Layout and View**
- A4 pages with millimeter rulers, orientation and paper format.
- Zoom from 25% to 200%, minimap, print preview, full screen, formatting marks, dark theme.

**Review**
- Comments, tracked changes, find and replace, document properties.
- Inline spell check with suggestions and a personal dictionary, offline, many languages.

**Source and Markdown**
- Edit the HTML source or the document as Markdown (GitHub flavored) and apply it back.

**File and productivity**
- Import and export DOCX, HTML and Markdown; import PDFs as editable positioned text and graphics.
- Autosave, status bar with word count, Markdown shortcuts, paste cleanup from Word and Google Docs, restricted editing regions, tag whitelist for pasted HTML.

---

## Stilo.Presentation

![Stilo.Presentation](assets/screenshots/presentation.png)

![Stilo.Presentation, Insert tab](assets/screenshots/presentation-insert.png)

A slide editor in the browser, with the ribbon tabs File, Home, Insert, Design, Transitions, Animations, Master and View.

**Home**
- New slide with layouts, duplicate, delete, move.
- Font, paragraph, object, align and arrange groups; find and replace; undo and redo.

**Insert**
- Text boxes, pictures (including SVG), tables and charts.
- Shapes: rectangle, ellipse, arrow, line and star.
- Header and footer, photo album.

**Design and Master**
- Themes and color schemes, backgrounds, slide size.
- Slide masters and layouts, with a master view and placeholders.

**Transitions and Animations**
- Transitions between slides (fade and more) and per-object animations.

**View and slide show**
- Slide canvas with thumbnails, properties panel and speaker notes.
- Outline view and slide sorter.
- Slide show with presenter view; hide slides.

**File**
- PPTX import and export, and a native deck format.

---

## Stilo.Calc

![Stilo.Calc](assets/screenshots/calc.png)

![Stilo.Calc, Formulas tab](assets/screenshots/calc-formulas.png)

A spreadsheet in the browser, with the ribbon tabs File, Home, Insert, Formulas, Data and View.

**Home**
- Clipboard, undo and redo, fonts, colors, borders, alignment, wrap and merge.
- Number formats (general, currency, percent, decimals), conditional formatting, insert and delete cells.
- Sum, sort, find and clear.

**Insert**
- Charts from the selected data: column, bar, line, pie and more, updated live.

**Formulas**
- Function library with more than 500 functions: math, statistics, finance, dates, text, logic, lookup, engineering, information, databases and dynamic arrays (including GROUPBY, PIVOTBY and FORECAST.ETS).
- Insert function dialog, most used functions, formula bar and name box.

**Data**
- Sort and filter, data validation, pivot tables that can be refreshed.
- Guided CSV import with preview.

**View**
- Freeze panes, outline, print setup, light and dark themes.

**File**
- XLSX import and export, with undo and redo and find and replace.

---

## Stilo.Diagrams

A diagram editor in the browser, with the ribbon tabs File, Home, Insert, Design, Data, Shape, View and Help.

- Shape docks by category (basic shapes, flowchart, arrows, UML and more) plus thousands of icons loaded on demand: Azure, Microsoft 365, Office symbols and IT stencils. Drag a shape onto the page and connect it with routed, rounded connectors.
- Opens and saves Visio files: VSDX, VDX and binary VSD (Visio 2003 and later), plus stencils (VSSX, VSS).
- Mermaid script panel with live rendering: flowchart, sequence, state, class, ER, pie, mindmap, gantt, timeline, journey, quadrant, XY chart and git graph.
- Export to VSDX, Mermaid, SVG and PNG; print preview and printing like the other components.

## Stilo.Pdf

![Stilo.Pdf, form filling](assets/screenshots/pdf-forms.png)

![Stilo.Pdf, Edit tab](assets/screenshots/pdf-edit.png)

A PDF workbench in the browser, with the ribbon tabs File, Home, Organize, Edit, Annotate, Forms and View. The demo opens a registration form to fill and sign.

**Home and View**
- Accurate rendering of text, vector graphics and images, scanned pages (including JBIG2) and rotated pages.
- Continuous, single and two-page layouts, zoom, fit width, full screen, read mode.
- Thumbnails, bookmarks with filter, text search, panels for comments, attachments and layers.

**Organize**
- Rotate, delete, duplicate, reorder with drag and drop, insert blank pages or pages from another file.
- Merge, extract, split, crop; page numbers, headers and footers, watermark, optimize.

**Edit**
- Change existing text (font, size, bold, italic, underline, color), add text, insert, paste, replace and remove images, move and resize.

**Annotate**
- Highlight, underline, strikethrough, shapes, pen, text boxes, sticky notes, comment replies, redaction boxes.

**Forms**
- Fill fields, required fields, next empty field, create text, check box, drop-down, radio, date and signature fields, calculation scripts, import and export JSON and XFDF.
- Draw or type a signature, reuse it, place it on the page or in a signature field.

**File**
- Document properties, compare two PDFs, export text or a page as an image, password protected files, save and save optimized. Light and dark themes.

---

## Stilo.Reports

![Report designer](assets/screenshots/report-designer.png)

![Report viewer](assets/screenshots/report-viewer.png)

A report designer and viewer compatible with RDL and RDLC definitions. No report server is needed.

**Designer**
- Drag and drop items, rulers and grid, header, body and footer bands.
- Report explorer, properties panel, data sets, parameters, undo and redo, open and save RDL.

**Items**
- Text boxes with rich text, images, lines and rectangles, 1D and 2D barcodes.
- Tablix: tables, lists and matrices with row and column groups.
- Charts (column, bar, stacked and more), sub-reports, indicators, data bars and sparklines.

**Expressions**
- Fields, parameters, aggregates and built-in functions.

**Viewer**
- Pagination, page navigation, zoom, search, parameter prompts, print and PDF export.
- Light and dark themes, language selector and accessibility options.

---

## Stilo.Documents and Stilo.Maestro

The engines behind the components, also usable on their own.

- **Stilo.Documents**: HTML to DOCX and DOCX to HTML, PDF reading, writing, merging and splitting, PDF to HTML, Markdown conversion, PPTX, managed image library (PNG, JPEG, GIF, BMP, TGA), QR Code, Code128, EAN-13 and Code39 barcodes.
- **Stilo.Maestro**: offline spell checking with embedded dictionaries, suggestions ranked by edit distance and a personal dictionary.

---

## Use the packages in your own app

```shell
dotnet add package Stilo.Editor
dotnet add package Stilo.Calc
dotnet add package Stilo.Presentation
dotnet add package Stilo.Pdf
dotnet add package Stilo.Reports
```

```csharp
builder.Services.AddStiloEditor();
builder.Services.AddStiloMaestro();      // optional spell check
builder.Services.AddStiloCalc();
builder.Services.AddStiloPresentation();
builder.Services.AddStiloPdf();
builder.Services.AddStiloReports();
```

Load the shared theme script once in `App.razor`:

```html
<script type="module">import('./_content/Stilo.Theme/js/stilo-theme.js').then(m => m.init());</script>
```

Then place the components:

```razor
<StiloEditor @bind-Value="_html" />
<StiloCalc Height="80vh" />
<StiloPresentation Height="90vh" />
<StiloPdf Height="85vh" />
<StiloReportViewer ReportDefinition="_report" DataSources="_dataSources" />
```

Each package has its own README on NuGet with the full setup and parameters. Every component can be driven from the host application: `ShowThemeButton`, `ShowLanguageSelector`, `ShowAccessibilityButton`, `DarkMode` and `DarkModeChanged`.

### Customize the ribbon

Every ribbon can be changed from code: hide tabs, groups or buttons by id, and add your own tabs and buttons with an icon, label, description, dropdown menu or flyout. Print preview and Print are always the last group of the File tab.

```razor
@using Stilo.Theme.Ribbon

<StiloCalc Height="80vh" Ribbon="_ribbon" />

@code {
    private readonly StiloRibbonOptions _ribbon = new StiloRibbonOptions()
        .AddTab(StiloRibbonOptions.TabAi, "AI")
        .Add(new StiloRibbonItem
        {
            Id = "app.summary", Tab = StiloRibbonOptions.TabAi, Group = "app.ai", GroupLabel = "Assistant",
            Icon = "sparkles", Label = "Summarize", Description = "Summarize the current sheet",
            OnClick = () => Task.CompletedTask,
        });
}
```

`StiloCalc`, `StiloPdf` and `StiloPresentation` take `Ribbon`; `StiloEditor` uses `EditorOptions.Ribbon` with the same features.

### Print

Print preview and printing work in Blazor Server, Blazor WebAssembly and Razor pages with no setup. In a .NET MAUI Blazor Hybrid app, add `<StiloPrintHost OnPrint="..." />` (namespace `Stilo.Theme.Printing`) to the layout: the preview stays inside Stilo and the paginated document is handed to your native print dialog.

---

## License

MIT. See [LICENSE](LICENSE).
