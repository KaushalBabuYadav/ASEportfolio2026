using BOOSE;
using BOOSE.BOOSEarchitecture;
using BOOSEWeb;

// The web version of BOOSE. It uses the same BOOSE library as the desktop app:
// the page sends the program to POST /api/run, ProgramRunner compiles and runs it,
// and the drawing comes back as an SVG image (see SvgRenderer) to show in the browser.
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(WebSettings.Url);

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

var runner = new ProgramRunner();

app.MapPost("/api/run", (RunRequest request) =>
{
    string program = request.Program ?? string.Empty;
    if (program.Length > WebSettings.MaxProgramLength)
    {
        return Results.BadRequest($"The program is too long (more than {WebSettings.MaxProgramLength} characters).");
    }

    return Results.Ok(RunResponse.From(runner.Run(program)));
});

app.MapGet("/api/about", () => Results.Text(AboutBOOSE.About()));

Console.WriteLine($"BOOSE web version running. Open {WebSettings.Url} in your browser. Press Ctrl+C to stop.");
app.Run();
