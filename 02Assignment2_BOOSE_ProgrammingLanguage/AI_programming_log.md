# AI Programming Log – Component 2: BOOSE Programming Language (compiler and runtime)

This log contains every programming prompt I sent to the AI and its full response (including all code generated), in the order they happened, with my explanation and critique of each response.

- **AI used:** Claude (Anthropic), model Claude Opus 5.5, via the Claude app (macOS) – the same AI as Component 1
- **Development environment:** macOS (MacBook Air), VS Code with C# Dev Kit, .NET SDK 10, Avalonia 11.3.23, MSTest 4.0.1
- **Domain (BOOSE language) questions** are kept separately in `AI_domainExpert_log.md`
- **Starting material given to the AI:** Dr Mullier's help video for the assignment, the BOOSE Quick Reference, the BOOSE Programming Language Guide, the BOOSE interface and exception source files and the BOOSE example programs (all linked from the module's Useful Links page)

Note: screenshots, videos and files I sent the AI are described in brackets, as they cannot be pasted into this file.

---

## Entry template (copy this for every prompt)

### Entry N – YYYY-MM-DD HH:MM – Branch: `branch-name`

**Prompt:**
```
(paste my exact prompt here)
```

**AI response (full, including code):**
````
(paste the AI's full response here)
````

**What I did with it:**

**Explanation of the code (drafted with AI help, checked and edited by me):**

**Critique (drafted with AI help, checked and edited by me):**

**Commit:**

---

## Log

### Entry 1 – 2026-12-20 23:08 – Branch: `main (no code)`

**Prompt:**
```
are you ready for component 2 ??
```

**AI response (full):**
````
Yes, I'm ready. I've checked your repo: Component 1 is still intact on `main`, and there's an empty `02Assignment2_BOOSE_ProgrammingLanguage` folder waiting for Component 2.

From the brief, Component 2 is the **BOOSE programming language**, worth 60% of the module. You build a program that reads and runs simple BOOSE commands that draw on screen. Here's how the marks split:

| Area | Marks |
|---|---|
| Version control | 10 |
| Unit tests | 10 |
| XML comments and a documentation website on GitHub Pages | 10 |
| Exceptions (using the BOOSE exception classes) | 5 |
| Design patterns (the Factory pattern, plus one more) | 10 |
| Using the BOOSE interfaces you're given | 10 |
| Drawing commands: `moveto`, `drawto`, `circle`, `rect`, `write`, `pencolour` | 10 |
| Variables: `int`, `real` | 10 |
| `if`, `while` and `for` | 10 |
| Methods | 5 |
| Something extra and substantial (agree it with your tutor) | 10 |

You also need an `AI_programming_log.md` for this part, and a demo video that follows a script Duncan releases nearer the deadline.

**Three things to check before we start:**

1. **The deadline.** The brief gives two dates for Component 2: **11 January 2027, 12pm** on the cover page and **5 January 2027, 12pm** further down. Check MyBeckett or ask Duncan which one is right. Until we know, we'll plan for **5 January**.
2. **The early commits.** The brief asked for "at least two documented commits… before 12pm 12th October". Your repo has nothing for Component 2 yet, so that point may already be lost. It's worth asking Duncan about.
3. **Your Mac.** The usual BOOSE setup is Windows Forms, which only runs on Windows. Do you have Windows (a lab PC, Parallels, a friend's laptop)? If you only have the Mac, we'll need to check first whether the BOOSE library works on it, and pick a different way to draw.

**What I need from you to start.** Please send these from the Assessment folder on MyBeckett:
- the **BOOSE library**, usually a `BOOSE.dll` or a NuGet package, and its **interface / specification document**
- the **example BOOSE programs**, in the folders BASICDrawingCommands, VARIABLES, IFSANDLOOPS and METHODS
- anything else Duncan has posted for Component 2, such as a tutorial, an assignment page or a demo script

Once I have those, I'll check exactly what the interfaces require, then give you a plan with one branch and one commit per part, the same way we did Component 1. As before, I'll only read your repo, and you'll run every git command yourself.
````

**What I did with it:** Read the summary of the marking scheme and checked the hand-in date in the assignment specification.

**Explanation (drafted with AI help, checked and edited by me):** No code. The AI read my repository (read-only) and the assignment specification in my Claude project, and summarised the Component 2 marking scheme.

**Critique (drafted with AI help, checked and edited by me):** The AI assumed that a ready-made BOOSE.dll would be provided, as in previous years, and asked me to send it. It also gave two possible hand-in dates. The help video (Entry 2) showed that there is no DLL this year, and I confirmed the hand-in date as 5 January 2027, 12pm. Its point about the early commits before 12 October was guesswork based on the specification.

**Commit:** None.

---

### Entry 2 – 2026-12-20 23:11 – Branch: `main (no code)`

**Prompt:**
```
[attached: Dr Mullier's 48-minute help video for Component 2, 1220_compressed.mp4]
watch this videoo ,as this lecture is done by our lecturer for component 
reAD EVERY STEP , WATCH HIS VIDEO PROPERLY 
LETS DO STEP BY STEP
```

**AI response (full):**
````
I've gone through the whole 48-minute lecture. One thing to know first: the recording only shows Duncan's webcam, never his screen. So I transcribed everything he says, then got the material he was showing (the BOOSE guide, interfaces, exception files and all the example programs) from the public course links.

**A correction to my last message:** there's **no BOOSE.dll this year**. Duncan says last year's students got a ready-made library. This year you write the whole thing yourself, with AI. You don't need to send me anything: I already have all the files from GitHub.

## What Duncan says, in simple words

1. **The job:** build a program that reads a BOOSE program, checks it, and runs it so it draws on screen.
2. **Errors in two stages.** When you press Run:
   - First it checks for **syntax errors**, like "pen needs 3 numbers, you gave 2" or "no such command xmoveto".
   - If there are none, it runs, and reports **runtime errors**, like "invalid colour" when a number goes over 255.
3. **Ignore "restricted" and "unrestricted".** Those names are left over from last year's library. Your program must run **all** the example programs.
4. **Follow his interfaces exactly** (IParser, ICommand, ICommandFactory, ICanvas, IStoredProgram). That way his code and yours fit together. If you don't follow them, you lose marks.
5. **Use his exception classes.** You can add your own on top of them.
6. **Design patterns:** you must use the **Factory** pattern to make the commands. He suggests **Singleton** for the factory as the second pattern.
7. **Unit tests** must be a real test project with ticks and crosses. If you test it your own way instead, you get **zero** for this part.
8. **Comments and documentation:** XML comments (`///`) on everything, plus a documentation website on GitHub Pages.
9. **Keep the BOOSE engine separate from the screen part.** Then the front end could be a form *or a web page*. He said a web page version could even count as your **extra feature**.
10. **The demo form is still marked DRAFT.** Don't record your demo until he removes that. It has one new question: "did you use the same AI model?" Type your **university** email on it.
11. **His tip for the AI:** give the coding AI the Quick Reference plus the interface and exception files. Talk to the "domain expert" AI about how the BOOSE language works.
12. **Start now.** Help from tutors stops over Christmas.

## The plan, step by step

| Step | What we do | Branch |
|---|---|---|
| 0 | Set up the solution: BOOSE library, test project, front end. Update the README. | main |
| 1 | Drawing: `moveto`, `drawto`, `circle`, `rect`, `write`, `pen`/`pencolour` | feature 1 |
| 2 | Variables: `int`, `real`, arrays, `peek`, `poke` | feature 2 |
| 3 | `if`/`else`, `while`, `for` | feature 3 |
| 4 | Methods | feature 4 |
| 5 | Extra feature (agree it with Duncan first) | feature 5 |
| 6 | Documentation site, final README, demo video, hand-in | main |

As before, each part gets its own commits, AI log entries and pull request. I'll prepare everything, and you run every git command yourself.

## Three questions before Step 0

1. **Windows or Mac?** Duncan's version is a Windows Form, and that only runs on Windows. Do you have a Windows computer you can use? If you only have your Mac, I'll build it to work on the Mac instead. That's fine, because he said the front end is up to you.
2. **The deadline.** Your assignment brief says **5 January 2027, 12pm**. Please check on MyBeckett that this is still the date.
3. **Which AI?** Will you use me (Claude) again, like Component 1? The form now asks if you used the same AI model.

I've saved all of this in a new handover note in your ASE project, so nothing gets lost.
````

**What I did with it:** Read the summary and the plan, and agreed to the step-by-step order.

**Explanation (drafted with AI help, checked and edited by me):** No code. The recording only showed the webcam, so the AI transcribed the speech with an offline speech-to-text model and downloaded the material the lecturer showed from the public links on the module's Useful Links page: the BOOSE interfaces (IParser, ICommand, ICommandFactory, ICanvas, IStoredProgram, IEvaluation), the exception hierarchy (BOOSEException and its subclasses), the guide, the quick reference and all the example programs.

**Critique (drafted with AI help, checked and edited by me):** The AI corrected its own mistake from Entry 1 (the DLL). The transcript was machine-made (e.g. "Booze" for BOOSE), so the summary depends on the AI understanding the speech correctly; I checked the main points against the assignment specification. The AI noticed that the example programs use `pen` while the specification says `pencolour`, and that `drawto` is in the specification but in none of the example programs, so both will need to be supported.

**Commit:** None.

---

### Entry 3 – 2026-12-20 23:26 – Branch: `main (no code)`

**Prompt:**
```
LETS START FOR COMPONENT 2
```

**AI response (full):**
````
[The AI first asked me three multiple-choice questions on a card:]
- Which computer will you build and record Component 2 on? Duncan's version is a Windows Form, which only runs on Windows. → I chose: "Only my Mac (Recommended)"
- Which AI will you use for the coding (the form asks if it's the same as Component 1)? → I chose: "Claude again (Recommended)"
- Did you check the hand-in date on MyBeckett? → I chose: "5 Jan 2027, 12pm"

[It then replied:]

Thanks. That's settled: **your Mac, Claude, and a 5 January deadline**. I'll start Step 0 by checking how Duncan wants projects set up inside the repo folder.

I've hit a blocker in my workspace, and you can fix it in about a minute.

**The problem:** C# projects download their add-on packages (the test framework, the window toolkit, the drawing library) from a site called **NuGet**. My workspace isn't allowed to reach NuGet right now. Without it I can't build or test your code before I send it to you, and I don't want to send you code I haven't run. For Component 1 this worked, so the setting has changed since then.

**What to do:**

1. Open **claude.ai** in a web browser (not the app).
2. Click your name or initials (bottom left), then **Settings**.
3. Open **Capabilities**.
4. Find the network / allowed domains setting and **add these two domains**:
   - `api.nuget.org`
   - `www.nuget.org`
5. Save, then come back here and type **"done"**.

If you're on a university Team or Enterprise account and can't see that setting, tell me. Your admin would have to allow it, and I'll find another way.

**Meanwhile, what's ready.** I've installed .NET 10 here and planned the Step 0 layout to match your Mac. It goes in your `02Assignment2_BOOSE_ProgrammingLanguage` folder:

```
02Assignment2_BOOSE_ProgrammingLanguage/
├── BOOSE.sln              ← the solution (opens in VS Code)
├── BOOSE/                 ← the BOOSE engine: parser, commands, canvas (no screen code)
├── BOOSE.Tests/           ← MSTest unit test project (ticks and crosses in VS Code's Testing tab)
├── BOOSEApp/              ← the Mac window: program text box, grey drawing area, Run button
├── AI_programming_log.md
└── AI_domainExpert_log.md
```

This is the separate-engine design Duncan recommended in the lecture. For the window I'll use **Avalonia**, a toolkit like Windows Forms that also runs on a Mac, so your app will look much like his.
````

**What I did with it:** Answered the three questions: Mac only, Claude again, and 5 January 2027.

**Explanation (drafted with AI help, checked and edited by me):** No code. Because I only have a Mac, the AI planned a separate BOOSE class library, an MSTest test project and an Avalonia desktop app (Windows Forms only runs on Windows).

**Critique (drafted with AI help, checked and edited by me):** The AI could not download NuGet packages in its own workspace, so it could not build the test project or the app before giving them to me. I had to test those parts on my Mac.

**Commit:** None.

---

### Entry 4 – 2026-12-20 23:31 – Branch: `main`

**Prompt:**
```
GO AHEAD
```

**AI response (full):**
````
NuGet is still blocked from my side, which can happen if the setting wasn't saved or doesn't apply to this session yet. Rather than wait, we'll do it the other way round: **you build on your Mac**, where NuGet works, and I check your results. I pinned the window toolkit to **Avalonia 11.3.23**, the latest stable 11.x release. Version 12 is newer than what I can check without building.

**What's in Step 0** (`step0.zip`):
- `BOOSE/`: the BOOSE library. For now it only has `AboutBOOSE.cs` (name and version). The engine comes in Feature 1.
- `BOOSE.Tests/`: an MSTest test project with 1 test.
- `BOOSEApp/`: the Mac window, with a program text box on the left, a grey drawing area on the right, a **Run** button and an error box.
- `AI_programming_log.md` (Entries 1–4) and `AI_domainExpert_log.md`.
- `README.md`: your current README plus a new **Assignment 2** section. Everything for Assignment 1 is unchanged.

Every file has XML comments (`///`), and the projects are set to produce the documentation file. I compiled the library here (0 warnings, 0 errors) and ran the test code against a stand-in for MSTest, and it passed. The window code has to be built on your Mac.

## Do this on your Mac (don't commit anything yet)

**1.** Open VS Code in your `ASEportfolio2026` folder, then open the terminal and run:
```
git checkout main
git pull
```

**2.** Download `step0.zip` into your **Downloads** folder, then run:
```
unzip -o ~/Downloads/step0.zip -d .
```
This adds the new files, and also replaces `README.md` with the updated one.

**3.** Make the solution and add the 3 projects:
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
dotnet new sln -n BOOSE --format sln
dotnet sln add BOOSE/BOOSE.csproj BOOSE.Tests/BOOSE.Tests.csproj BOOSEApp/BOOSEApp.csproj
```

**4.** Build everything:
```
dotnet build
```
You should see **Build succeeded**. 📸 Screenshot.

**5.** Run the tests:
```
dotnet test
```
You should see **Passed: 1**. 📸 Screenshot.

**6.** Start the app:
```
dotnet run --project BOOSEApp
```
A window called "BOOSE - Kaushal Babu Yadav" should open. Click **Run**. The bottom box should say "BOOSE compiler and runtime v0.1 by Kaushal Babu Yadav". 📸 Screenshot of the window.

Send me the 3 screenshots. If anything shows red errors, send that screenshot instead. Once it all works, I'll give you the commit and push commands for Step 0.

[Attached: step0.zip containing the files below, plus AI_programming_log.md, AI_domainExpert_log.md and README.md]

--- BOOSE/BOOSE.csproj ---
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <RootNamespace>BOOSE</RootNamespace>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
  </PropertyGroup>

</Project>
```

--- BOOSE/AboutBOOSE.cs ---
```csharp
namespace BOOSE
{
    /// <summary>
    /// Information about this implementation of the BOOSE compiler and runtime.
    /// </summary>
    public static class AboutBOOSE
    {
        /// <summary>
        /// The author of this BOOSE implementation.
        /// </summary>
        public const string Author = "Kaushal Babu Yadav";

        /// <summary>
        /// The version of this BOOSE implementation.
        /// </summary>
        public const string Version = "0.1";

        /// <summary>
        /// Returns a one-line description of this BOOSE implementation.
        /// </summary>
        /// <returns>The name, version and author, e.g. "BOOSE compiler and runtime v0.1 by Kaushal Babu Yadav".</returns>
        public static string About()
        {
            return $"BOOSE compiler and runtime v{Version} by {Author}";
        }
    }
}
```

--- BOOSE.Tests/BOOSE.Tests.csproj ---
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="MSTest" Version="4.0.1" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\BOOSE\BOOSE.csproj" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="Microsoft.VisualStudio.TestTools.UnitTesting" />
  </ItemGroup>

</Project>
```

--- BOOSE.Tests/MSTestSettings.cs ---
```csharp
[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]
```

--- BOOSE.Tests/AboutBOOSETests.cs ---
```csharp
namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="AboutBOOSE"/>. These check that the test project
    /// is set up correctly and can see the BOOSE library.
    /// </summary>
    [TestClass]
    public sealed class AboutBOOSETests
    {
        /// <summary>
        /// About() should contain the author's name and the version number.
        /// </summary>
        [TestMethod]
        public void About_ContainsAuthorAndVersion()
        {
            string text = AboutBOOSE.About();

            Assert.IsTrue(text.Contains(AboutBOOSE.Author), "About() should contain the author.");
            Assert.IsTrue(text.Contains(AboutBOOSE.Version), "About() should contain the version.");
        }
    }
}
```

--- BOOSEApp/BOOSEApp.csproj ---
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Avalonia" Version="11.3.23" />
    <PackageReference Include="Avalonia.Desktop" Version="11.3.23" />
    <PackageReference Include="Avalonia.Themes.Fluent" Version="11.3.23" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\BOOSE\BOOSE.csproj" />
  </ItemGroup>

</Project>
```

--- BOOSEApp/Program.cs ---
```csharp
using Avalonia;

namespace BOOSEApp
{
    /// <summary>
    /// Starts the BOOSE desktop application.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point: builds the Avalonia application and opens the main window.
        /// </summary>
        /// <param name="args">Command-line arguments (not used).</param>
        [STAThread]
        public static void Main(string[] args)
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        /// <summary>
        /// Configures Avalonia to use this <see cref="App"/> on the current platform (macOS, Windows or Linux).
        /// </summary>
        /// <returns>The configured application builder.</returns>
        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .LogToTrace();
        }
    }
}
```

--- BOOSEApp/App.cs ---
```csharp
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace BOOSEApp
{
    /// <summary>
    /// The Avalonia application: sets the visual theme and creates the main window.
    /// </summary>
    public class App : Application
    {
        /// <summary>
        /// Loads the Fluent theme in light mode.
        /// </summary>
        public override void Initialize()
        {
            Styles.Add(new FluentTheme());
            RequestedThemeVariant = ThemeVariant.Light;
        }

        /// <summary>
        /// Creates the <see cref="MainWindow"/> once Avalonia has started.
        /// </summary>
        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
```

--- BOOSEApp/MainWindow.cs ---
```csharp
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using BOOSE;

namespace BOOSEApp
{
    /// <summary>
    /// The main window: a text box for the BOOSE program, a grey drawing area,
    /// a Run button and a box for error messages.
    /// </summary>
    public class MainWindow : Window
    {
        /// <summary>Width of the drawing area in pixels.</summary>
        public const int CanvasWidth = 640;

        /// <summary>Height of the drawing area in pixels.</summary>
        public const int CanvasHeight = 480;

        private readonly TextBox _programBox;
        private readonly Border _canvasArea;
        private readonly Button _runButton;
        private readonly TextBox _messagesBox;

        /// <summary>
        /// Builds the window and its controls.
        /// </summary>
        public MainWindow()
        {
            Title = "BOOSE - Kaushal Babu Yadav";
            Width = 1150;
            Height = 720;

            _programBox = new TextBox
            {
                AcceptsReturn = true,
                AcceptsTab = true,
                TextWrapping = TextWrapping.NoWrap,
                FontFamily = new FontFamily("Menlo"),
                Text = "moveto 100,100\npen 0,255,0\ncircle 50"
            };

            _canvasArea = new Border
            {
                Background = Brushes.LightGray,
                Width = CanvasWidth,
                Height = CanvasHeight,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            };

            _runButton = new Button
            {
                Content = "Run",
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 8, 10, 0)
            };
            _runButton.Click += OnRunClicked;

            _messagesBox = new TextBox
            {
                IsReadOnly = true,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Height = 120,
                Margin = new Thickness(0, 8, 0, 0)
            };

            var grid = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("*,Auto"),
                RowDefinitions = new RowDefinitions("*,Auto,Auto"),
                Margin = new Thickness(10)
            };

            _programBox.Margin = new Thickness(0, 0, 10, 0);
            Grid.SetRow(_programBox, 0);
            Grid.SetColumn(_programBox, 0);

            Grid.SetRow(_canvasArea, 0);
            Grid.SetColumn(_canvasArea, 1);

            Grid.SetRow(_runButton, 1);
            Grid.SetColumn(_runButton, 0);

            Grid.SetRow(_messagesBox, 2);
            Grid.SetColumn(_messagesBox, 0);
            Grid.SetColumnSpan(_messagesBox, 2);

            grid.Children.Add(_programBox);
            grid.Children.Add(_canvasArea);
            grid.Children.Add(_runButton);
            grid.Children.Add(_messagesBox);

            Content = grid;
        }

        /// <summary>
        /// Called when Run is clicked. For now it only shows the BOOSE version;
        /// the BOOSE parser and runtime are connected in Feature 1.
        /// </summary>
        /// <param name="sender">The Run button.</param>
        /// <param name="e">Event details (not used).</param>
        private void OnRunClicked(object? sender, RoutedEventArgs e)
        {
            _messagesBox.Text = AboutBOOSE.About() + "\nThe BOOSE engine is not connected yet (it is added in Feature 1).";
        }
    }
}
```

````

**What I did with it:** Unzipped the files into my repo, created the solution, then built, tested and ran the app on my Mac (see the next entry for the results).

**Explanation (drafted with AI help, checked and edited by me):** `BOOSE` is a class library with only `AboutBOOSE` so far, a static class with the author, the version and an `About()` method. Duncan's documentation also has an AboutBOOSE class. `BOOSE.Tests` is an MSTest project that references the library. `AboutBOOSETests` checks that `About()` contains the author and the version, which proves the test project can see the library. `BOOSEApp` is an Avalonia desktop app. `Program.Main` starts Avalonia, `App` loads the light Fluent theme and creates `MainWindow`, and `MainWindow` builds a two-column grid in code: the program text box (monospaced Menlo font) on the left, a 640×480 grey drawing area on the right, then a Run button and a read-only messages box. Clicking Run shows the BOOSE version for now. `GenerateDocumentationFile` is on in all three projects so the XML comments go into the documentation site.

**Critique (drafted with AI help, checked and edited by me):** The library and the test logic were compiled by the AI (0 warnings, 0 errors), but the Avalonia app and the real MSTest project could only be built on my Mac because NuGet was blocked in the AI's workspace. The AI pinned Avalonia 11.3.23 instead of the newest 12.x, because it could not check the version 12 API. The window code has no XAML, which is simpler but different from a normal Avalonia template.

**Commit:** Step 0: solution set-up (pending).

---

### Entry 5 – 2026-12-20 23:40 – Branch: `main (no code)`

**Prompt:**
```
HERE?
```
[Screenshot: VS Code open with "No Folder Opened" in the Explorer]

**AI response (full):**
````
Not yet. VS Code is open, but it doesn't have your project folder open ("No Folder Opened"). Open it first:

1. Press **Ctrl + R** (that's **Open Recent**). If **ASEportfolio2026** is in the list, click it.
   - If it's not in the list, click the blue **Open Folder** button, find your **ASEportfolio2026** folder (the one you used for Component 1), select it, and click **Open**.
2. If VS Code asks "Do you trust the authors?", click **Yes, I trust the authors**.
3. On the left you should now see folders like `01Assignment1_AIprogramming_3DstarChart` and `02Assignment2_BOOSE_ProgrammingLanguage`.
4. Open the terminal: top menu **Terminal → New Terminal**, or press **Ctrl + `** (the key under Esc).

Then continue from **step 1** of my instructions, starting with `git checkout main`.

If you get stuck, send me a screenshot again.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI did not know where my repo folder was on my Mac, so it asked me to find it.

---

### Entry 6 – 2026-12-20 23:42 – Branch: `main (no code)`

**Prompt:**
```
HERE?
```
[Screenshot: the Open Recent list, which did not include ASEportfolio2026]

**AI response (full):**
````
`ASEportfolio2026` isn't in that list, but I know where it is: for Component 1 we used **`~/Desktop/ASEportfolio2026`**. Open it like this:

1. Press **Esc** to close that list.
2. Press **Cmd + O** (that's **Open File or Folder**).
3. In the window that opens, click **Desktop** on the left, click the **ASEportfolio2026** folder once, then click **Open**.
4. If VS Code asks "Do you trust the authors?", click **Yes, I trust the authors**.
5. Open the terminal: top menu **Terminal → New Terminal**.

Then run these commands one at a time, pressing **Enter** after each:
```
cd ~/Desktop/ASEportfolio2026
```
```
git checkout main
```
```
git pull
```

Send me a screenshot after `git pull`.
````

**Critique (drafted with AI help, checked and edited by me):** Useful: the AI looked up the folder path from my Component 1 log entries in the project instead of guessing.

---

### Entry 7 – 2026-12-20 23:44 – Branch: `main (no code)`

**Prompt:**
```
(no text)
```
[Screenshot: the macOS Open dialog showing my home folder (kaushalyadav)]

**AI response (full):**
````
You're nearly there. That window shows your home folder (**kaushalyadav**).

1. **Double-click** the **Desktop** folder in the list (it's near the bottom, above Pictures).
2. Find the **ASEportfolio2026** folder and **click it once** to select it.
3. Click the blue **Open** button (bottom right).
4. If VS Code asks "Do you trust the authors?", click **Yes, I trust the authors**.
5. Open the terminal: top menu **Terminal → New Terminal**.

Then run these commands one at a time, pressing **Enter** after each:
```
cd ~/Desktop/ASEportfolio2026
```
```
git checkout main
```
```
git pull
```

Send me a screenshot after `git pull`.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 8 – 2026-12-20 23:46 – Branch: `main (no code)`

**Prompt:**
```
HERE
```
[Screenshot: ASEportfolio2026 open in VS Code on branch main; the bottom panel showed the Output tab]

**AI response (full):**
````
The folder is open and you're already on the **main** branch (it says "main" at the bottom left). The bottom panel is showing **Output** at the moment, not the terminal.

1. Click **Terminal** in the bottom panel, next to Output.
2. Run these commands one at a time, pressing **Enter** after each:
```
cd ~/Desktop/ASEportfolio2026
```
```
git checkout main
```
```
git pull
```
3. Check that `step0.zip` is in your **Downloads** folder. If not, click the `step0.zip` card in this chat to download it.
4. Then run:
```
unzip -o ~/Downloads/step0.zip -d .
```

Send me a screenshot of the terminal after the `unzip`.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 9 – 2026-12-20 23:47 – Branch: `main (no code)`

**Prompt:**
```
HERE
```
[Screenshot: terminal – "Already on 'main'", "Your branch is up to date with 'origin/main'", git pull "Already up to date."]

**AI response (full):**
````
You're on **main** and it's **up to date**, which is exactly right.

Next, unzip Step 0. If `step0.zip` isn't in your **Downloads** folder yet, click the `step0.zip` card in this chat first to download it. Then run:
```
unzip -o ~/Downloads/step0.zip -d .
```

You should see a list of files ending with lines like `inflating: 02Assignment2_BOOSE_ProgrammingLanguage/BOOSEApp/App.cs`.

Then run these two commands, one at a time:
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
ls
```

The `ls` should show: `AI_domainExpert_log.md`, `AI_programming_log.md`, `BOOSE`, `BOOSE.Tests` and `BOOSEApp`.

Send me a screenshot.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 10 – 2026-12-20 23:49 – Branch: `main (no code)`

**Prompt:**
```
HERE
```
[Screenshot: "unzip: cannot find or open /Users/kaushalyadav/Downloads/step0.zip"; ls in the 02 folder printed nothing]

**AI response (full):**
````
`step0.zip` isn't in your Downloads folder yet: unzip says "cannot find or open". That also means the `ls` printed nothing, because the folder is still empty.

**1. Download the zip.** Scroll up in this chat to the **`step0.zip`** card and click it (or its download button). On a Mac it saves to **Downloads** automatically.

**2. Check it arrived:**
```
ls ~/Downloads/step0*
```
It should print `/Users/kaushalyadav/Downloads/step0.zip`. If it shows a slightly different name, like `step0 (1).zip`, send me a screenshot.

**3. Go back to the main repo folder.** You're inside `02Assignment2...` at the moment, and the unzip has to run from the repo root:
```
cd ~/Desktop/ASEportfolio2026
```

**4. Unzip:**
```
unzip -o ~/Downloads/step0.zip -d .
```

**5. Check:**
```
ls 02Assignment2_BOOSE_ProgrammingLanguage
```
It should show `AI_domainExpert_log.md`, `AI_programming_log.md`, `BOOSE`, `BOOSE.Tests` and `BOOSEApp`.

Send me a screenshot.
````

**Critique (drafted with AI help, checked and edited by me):** My mistake: I had not downloaded the zip yet. The AI read the error correctly and noticed I had already moved into the 02 folder, so it changed the unzip step to run from the repo root.

---

### Entry 11 – 2026-12-20 23:51 – Branch: `main (no code)`

**Prompt:**
```
HERE
```
[Screenshot: unzip "inflating" the Step 0 files; ls showed AI_domainExpert_log.md, AI_programming_log.md, BOOSE, BOOSE.Tests, BOOSEApp; README.md marked M]

**AI response (full):**
````
The unzip worked. All 5 items are there, and **README.md** shows **M** (modified), which is expected.

Next, create the solution and build. Run these commands one at a time, pressing **Enter** after each:

```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet new sln -n BOOSE --format sln
```
```
dotnet sln add BOOSE/BOOSE.csproj BOOSE.Tests/BOOSE.Tests.csproj BOOSEApp/BOOSEApp.csproj
```
```
dotnet build
```

The first build can take a minute, because it downloads Avalonia and MSTest. At the end you should see **Build succeeded** with **0 Error(s)**.

Send me a screenshot of the end of the build output. If you see red errors, scroll up so the first error is visible, and send that.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 12 – 2026-12-20 23:52 – Branch: `main`

**Prompt:**
```
HERE
```
[Screenshot: dotnet build – BOOSE succeeded, BOOSE.Tests succeeded with 2 warnings (MSTEST0037 at AboutBOOSETests.cs lines 18 and 19: "Use 'Assert.Contains' instead of 'Assert.IsTrue'"), BOOSEApp succeeded; "Build succeeded with 2 warning(s)"]

**AI response (full):**
````
**Build succeeded**: all three projects compile on your Mac, including the Avalonia window.

There are 2 warnings, both from the same thing in my test file. MSTest prefers `Assert.Contains(...)` over the older `Assert.IsTrue(text.Contains(...))` that I wrote. I'll give you the fixed file so the build is clean.

[Attached: AboutBOOSETests.cs]

The build worked on your Mac, so the window code compiles too. The 2 yellow warnings come from my test file, which used an older way of checking text. I've fixed that in `AboutBOOSETests.cs`.

1. Click the **`AboutBOOSETests.cs`** card in this chat to download it to Downloads.
2. Run these commands one at a time:
```
cp ~/Downloads/AboutBOOSETests.cs BOOSE.Tests/AboutBOOSETests.cs
```
```
dotnet build
```
This time it should say **Build succeeded** with **0 warning(s)**.
```
dotnet test
```
It should say **Passed: 1**, or "total: 1, failed: 0, succeeded: 1".
```
dotnet run --project BOOSEApp
```
A window called **"BOOSE - Kaushal Babu Yadav"** should open. Click **Run**.

Send me 2 screenshots: one of the terminal after `dotnet test`, and one of the app window after clicking Run.

--- BOOSE.Tests/AboutBOOSETests.cs (fixed) ---
```csharp
namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="AboutBOOSE"/>. These check that the test project
    /// is set up correctly and can see the BOOSE library.
    /// </summary>
    [TestClass]
    public sealed class AboutBOOSETests
    {
        /// <summary>
        /// About() should contain the author's name and the version number.
        /// </summary>
        [TestMethod]
        public void About_ContainsAuthorAndVersion()
        {
            string text = AboutBOOSE.About();

            Assert.Contains(AboutBOOSE.Author, text);
            Assert.Contains(AboutBOOSE.Version, text);
        }
    }
}
```
````

**Critique (drafted with AI help, checked and edited by me):** The AI introduced a code-quality issue: it wrote `Assert.IsTrue(text.Contains(...))`, which MSTest 4 flags with warning MSTEST0037. It could not see the warning itself because it had tested with a stand-in for MSTest, not the real package. `Assert.Contains(substring, value)` is better because a failing test shows both strings in its message. Fixed in the new file.

---

### Entry 13 – 2026-12-20 23:54 – Branch: `main`

**Prompt:**
```
HERE
```
[Screenshots: dotnet build – "Build succeeded" with no warnings; dotnet test – "Test summary: total: 1, failed: 0, succeeded: 1, skipped: 0"; the app window "BOOSE - Kaushal Babu Yadav" with the program text box, grey drawing area and Run button, before and after clicking Run; after Run the bottom box shows "BOOSE compiler and runtime v0.1 by Kaushal Babu Yadav / The BOOSE engine is not connected yet (it is added in Feature 1)."]

**AI response (full):**
````
Step 0 works on your Mac:
- **Build:** succeeded.
- **Tests:** total 1, failed 0, succeeded 1.
- **App:** the window opens, and clicking **Run** shows "BOOSE compiler and runtime v0.1 by Kaushal Babu Yadav".

Before you commit, the AI log needs the entries for everything since Entry 4 (opening the folder, the unzip, the warning fix and these results). I'll write those now.

[Attached: log_entries_5_13.md]

The rest of this reply gave me the commit steps: close the app, add log_entries_5_13.md to the log and check there are 14 headings, check with `git add --dry-run .` that exactly 13 files will be committed, then commit "Step 0: set up BOOSE solution (library, MSTest tests, Avalonia app), README Assignment 2 section, AI logs" and push to main.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. Step 0 is checked on my own Mac: the build has no warnings, the test passes, and the app opens and responds to Run.

---

### Entry 14 – 2026-12-20 23:56 – Branch: `main (no code)`

**Prompt:**
```
HERE
```
[Screenshot: `git add --dry-run .` listing README.md and the 12 files in 02Assignment2_BOOSE_ProgrammingLanguage; no bin or obj folders]

**AI response (full):**
````
The list is exactly right: **13 files**, with no `bin` or `obj` folders.

I can't see the entry count in your screenshot because it has scrolled off, so check it once more before committing:
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
- **If it prints 14:** go ahead with the commands below.
- **If it prints 5:** the log entries weren't added yet. Run `cat ~/Downloads/log_entries_5_13.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md` once, then check again.
- **If it prints any other number:** stop and send me a screenshot.

**Commit and push** (one command at a time):
```
git add .
```
```
git commit -m "Step 0: set up BOOSE solution (library, MSTest tests, Avalonia app), README Assignment 2 section, AI logs"
```
```
git push
```

The commit should report **13 files changed**, and the push should end with a line like `main -> main`.

📸 Send me a screenshot after `git push`. I'll then check GitHub (read-only) to confirm everything arrived, and we start **Feature 1** (the drawing commands).
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked the file list before I committed and noticed that the entry count was not visible in my screenshot.

---

### Entry 15 – 2026-12-20 23:57 – Branch: `main (no code)`

**Prompt:**
```
HERE
```
[Screenshot: grep -c "^### Entry" printed 14]

**AI response (full):**
````
The count is **14**, which is correct: the log has all 13 entries plus the template. Everything is ready to commit.

Run these one at a time:
```
git add .
```
```
git commit -m "Step 0: set up BOOSE solution (library, MSTest tests, Avalonia app), README Assignment 2 section, AI logs"
```
```
git push
```

After `git commit` you should see **13 files changed**. The push should end with `main -> main`.

📸 Send me a screenshot after `git push`.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 16 – 2026-12-20 23:58 – Branch: `main (no code)`

**Prompt:**
```
HERE
```
[Screenshot: git commit created the files; git push "5e3833b..515709e main -> main"]

**AI response (full):**
````
**Step 0 is done and on GitHub.** I checked it there (read-only), and everything matches what we built:

- **Commit:** `515709e`, "Step 0: set up BOOSE solution…", on **main**.
- **Files:** 13 files changed. Every code file and the README are exactly the versions I gave you.
- **AI log:** template plus Entries 1–13.
- **`BOOSE.sln`:** contains all 3 projects (BOOSE, BOOSE.Tests, BOOSEApp).

**Next is Feature 1, the drawing commands.** We'll do it on a new branch, in four commits:
1. Duncan's interfaces and exception files, plus the core of the engine: the command factory, the parser and the program that runs the commands.
2. The canvas, `moveto` and `drawto`, with unit tests that check the pen position (the brief asks for exactly these tests).
3. `circle`, `rect`, `write`, and `pen` / `pencolour`, with tests.
4. Connecting the Run button: syntax errors first, then runtime errors, like Duncan's version. Then we check that his BasicDrawing example programs draw correctly.

The next log entries (from Entry 14, covering this commit) will go into the first Feature 1 commit.

**One thing that would help a lot.** You're on the **Pro** plan, so you can let my workspace download packages: on **claude.ai in a web browser**, go to **Settings → Capabilities** and add **`api.nuget.org`** to the allowed domains. Then I can build and test the drawing code fully before sending it, instead of you finding problems on your Mac. If you can't find the setting, that's fine: we'll keep working the way we just did.

It's past midnight. Say **"start feature 1"** whenever you're ready, now or after some sleep. Everything is saved in your ASE project's handover note.
````

**AI actions:** The AI fetched my repo (read-only) and compared every committed file with its own copies: identical; the log has 14 "### Entry" headings; BOOSE.sln lists the 3 projects.

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked the real commit on GitHub instead of assuming the push worked.

---

### Entry 17 – 2026-12-21 12:15 – Branch: `feature1-basic-drawing-commands`

**Prompt:**
```
LETS CONTINUE
```


**AI response (full):**
````
NuGet is still blocked here, so I built and tested the engine in my workspace (it needs no packages), and you'll check it on your Mac.

**Feature 1, part 1 of 4: the core of the BOOSE engine** (`f1_part1.zip`)
- **Duncan's 6 interfaces and 8 exception classes**, copied from his BOOSE-Docs repo. I only added the XML comments that were missing; no names or signatures changed.
- **`Command`** and its family, following Duncan's API: `CanvasCommand`, `CommandOneParameter`, `CommandTwoParameters` and `CommandThreeParameters` (each adds one parameter). There's also `Evaluation`, ready for the variables in Feature 2.
- **`StoredProgram`**: holds the commands, the program counter (PC), the variables and the canvas. `Run()` stops at the first runtime error and reports its line number.
- **`Parser`**: skips blank lines and `*` comments, splits each line into command and parameters, and collects **every** syntax error with its line number into one `ParserException`.
- **`CommandFactory`**: the Factory pattern. It doesn't know any commands yet; they arrive in parts 2 and 3.
- **`Canvas`**: implements `ICanvas`. It keeps the pen position, the pen colour and a list of shapes, and the app will draw that list. This keeps the engine free of screen code, as Duncan recommended, and lets the tests check exactly what was drawn.
- **13 new unit tests** for the factory, parser, stored program and canvas, so 14 tests in total.

Here: 0 warnings, and all 14 tests passed against my stand-in for MSTest.

## On your Mac

**1.** In the VS Code terminal, run these one at a time:
```
cd ~/Desktop/ASEportfolio2026
```
```
git checkout main
```
```
git pull
```
```
git checkout -b feature1-basic-drawing-commands
```

**2.** Download **`f1_part1.zip`** to Downloads, then run:
```
unzip -o ~/Downloads/f1_part1.zip -d .
```

**3.** Build and test:
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
Expected: **Build succeeded** with no warnings, then **total: 14, failed: 0, succeeded: 14**.

📸 Send me a screenshot of the end of `dotnet test`. Don't commit yet. Once I've seen it pass, I'll give you the log step and the commit commands.

[Attached: f1_part1.zip containing the files below]

--- BOOSE/Interfaces/ICanvas.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Interfaces
{
    /// <summary>
    /// Implement ICanvas for your BOOSE renderer. It has an Xpos and Ypos of the current cursor position and a pen colour.
    /// Your class should implement the methods below to draw on its "bitmap" (i.e. it may not be a bitmap, it could draw in ASCII text for example).
    /// </summary>
    public interface ICanvas
    {
        /// <summary>
        /// Set output display size. This method should create whatever drawing display you intend to use of the size specified.
        /// </summary>
        /// <param name="width">x size of output display</param>
        /// <param name="height">y size of output display</param>
        abstract void Set(int width, int height);

        /// <summary>
        /// X position of next drawing operation.
        /// </summary>
        abstract int Xpos { get; set; }

        /// <summary>
        /// Y position of next drawing operation.
        /// </summary>
        abstract int Ypos { get; set; }


        /// <summary>
        /// Set the pen colour using rgb values.
        /// </summary>
        /// <param name="red">Red part of the colour (0-255).</param>
        /// <param name="green">Green part of the colour (0-255).</param>
        /// <param name="blue">Blue part of the colour (0-255).</param>
        abstract void SetColour(int red, int green, int blue);

        /// <summary>
        /// Move the X and Y of the next drawing operation.
        /// </summary>
        /// <param name="x">X position of cursor.</param>
        /// <param name="y">Y position of cursor.</param>
        abstract public void MoveTo(int x, int y);

        /// <summary>
        /// Draw a line using the current pen from the last drawing position to the specified position and move the cursor position to the provided x,y
        /// </summary>
        /// <param name="x">specified X position.</param>
        /// <param name="y">specified Y position.</param>
        abstract public void DrawTo(int x, int y);

        /// <summary>
        /// Fill the background in the default colour.
        /// </summary>
        abstract public void Clear();

        /// <summary>
        /// Reset drawing cursor to 0,0 and reset pen to default colour.
        /// </summary>
        abstract public void Reset();

        /// <summary>
        /// Draw a circle so that the center is the current X,Y position of radius privided. If filled is true then cursor is solid, otherwise it is just an outline.
        /// </summary>
        /// <param name="radius">Radius of circle.</param>
        /// <param name="filled">If True circle is drawn filled, outline if false.</param>
        abstract void Circle(int radius, bool filled);

       /// <summary>
       /// Draw a rectangle so that the top-left corner is the current cursor position of width and height.
       /// </summary>
       /// <param name="width">Width of the rectangle.</param>
       /// <param name="height">Height of the rectangle.</param>
       /// <param name="filled">If True rectangle is drawn filled, outline if false.</param>
        abstract void Rect(int width, int height, bool filled);
        
        /// <summary>
        /// Draw a triangle in the bounding rectangle, top-left corner is the current cursor position.
        /// </summary>
        /// <param name="width">Width of bounding rectangle.</param>
        /// <param name="height">Height of bounding rectangle.</param>
        abstract void Tri(int width, int height);
        /// <summary>
        /// Draws text on the output window at the cursor position.
        /// </summary>
        /// <param name="text">String to output</param>
        abstract void WriteText(String text);

        /// <summary>
        /// Get the drawing Object of whatever native type.
        /// Returned a Object so it can be cast to native type.
        /// Use this to get native drawing type so that it can be displayed or output.
        /// </summary>
        /// <returns>The native drawing object.</returns>
        abstract Object getBitmap();

    }
}
```

--- BOOSE/Interfaces/ICommand.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Interfaces
{
    /// <summary>
    /// Interface for BOOSE commands. Any Command class should implement this interface and be generated by a CommandFactory that implements the ICommandFactory interface.
    /// Contains methods to set the Command up after its creation, manage its parameters when it is compiled and execute it when it is called.
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// Set a Command Object to work with the BOOSE compile and execute system.
        /// </summary>
        /// <param name="Program">Reference to valid StoredProgram</param>
        /// <param name="Params">Original parameter list e.g. "num1,num2"</param>
        void Set(StoredProgram Program, String Params);
        /// <summary>
        /// Called by a BOOSE Parser when after the command has been created by a CommandFactory. parameter list is passed to the object. 
        /// Object should Add() itself to the provided StoredProgram,
        /// </summary>

        void Compile();
        /// <summary>
        /// Called by a BOOSE Parser after it has called Set(). Any Command should set up its parameters in this method. i.e. string parameterlist is broken up and parsed. The command then does what it is designed to do.
        /// </summary>
        void Execute();

        /// <summary>
        /// Checks that a Command has the right number of parameters and throws a CommandException if not. 
        /// </summary>
        /// <param name="Parameters">The parameters, already split at the commas.</param>
        void CheckParameters(String[] Parameters);

    }
}
```

--- BOOSE/Interfaces/ICommandFactory.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Interfaces
{
    /// <summary>
    /// To add commands to BOOSE you must create a CommandFactory that uses this interface.
    /// You should extend the existing BOOSE:CommandFactory (which implements this interface) and then
    /// implement the MakeCommand() method. It shoudld create a new command object based on the string passed.
    /// Any standard BOOSE commands can then be made by calling base.MakeCommand();
    /// If you do not extend the existing CommandFactory you must implement this interface and create a MakeCommand() method that creates all commands, including the standard BOOSE commands.
    /// </summary>
    public interface ICommandFactory
    {
        /// <summary>
        /// Make a BOOSE Command based on the string passed to it. It should throw a Factory exception if the command does not exist.
        /// </summary>
        /// <param name="commandType">Name of the command, e.g. "moveto".</param>
        /// <returns>Reference to new Command object.</returns>
        ICommand MakeCommand(String commandType);
    }
}
```

--- BOOSE/Interfaces/IEvaluation.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Interfaces
{
    /// <summary>
    /// IEvaluation adds properties to get and set an Evaluations name, value and expression.
    /// An evaluation can be a variable declaration, such as "int total" or "real area".
    /// It can be change an exprerssion to change the value of a variable, such as "total = total + 1", the part after the "=" is an referred to as an "expression".
    /// In the first two cases the parser will generate an Int object and a Real Object. In the third case it will generate a "Evaluation" object.
    /// Not currently used in the standard implementation of BOOSE.
    /// </summary>
    public interface IEvaluation : ICommand
    {
        /// <summary>
        /// Name of the variable, e.g. "total".
        /// </summary>
        string VarName { get; set; }

        /// <summary>
        /// Current value of the variable.
        /// </summary>
        Object Value { get; set; }

        /// <summary>
        /// The expression after the "=", e.g. "total + 1".
        /// </summary>
        string Expression { get; set; }
    }
}
```

--- BOOSE/Interfaces/IParser.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Interfaces
{
    /// <summary>
    /// The Parser Class takes a BOOSE program as a String with each line seperated by '\n'
    /// and creates command objects for each valid command and stores them in the passed in StoredProgram.
    /// Exceptions shoulod bee generated for any syntax errors by the comand objects themselves. The parser should catch these exceptions and add them to an error list.
    /// When each valid command is generated its Compile() method is called.
    /// The valid command will have its parameters processed and any variables identified.
    /// It is the role of StoredProgram to run the commands.
    /// </summary>
    public interface IParser
    {
        
        /// <summary>
        /// Parse a single command.
        /// Takes a single line of a BOOSE program "-command- -parameterlist-" or "-variable- = -expression-"
        /// It seperates the command from the parameter list or the variable from the expression.
        /// An Object of the command is made. its parameter list/expression is set and its Compile() method is called.
        /// The command object is added to the StoredProgram.  
        /// </summary>
        /// <param name="Line">"-command- -parameterlist-" or "-variable- = -expression-"</param>
        /// <returns>ICommand Object which can then be executed</returns>
        ICommand ParseCommand(string Line);

        /// <summary>Parse the entrire program, by calling ParseCommand for every line An errorlist string is generated containing any systax error messages.</summary>
        /// <param name="program">big string of a complete program seperated by newlines</param>
        /// <exception>Complete list of sysntax errors seperated by a return character</exception>
        void ParseProgram(String program);


    }
}
```

--- BOOSE/Interfaces/IStoredProgram.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Interfaces
{
    /// <summary>
    /// Runtime interface for a StoredProgram. A StoredProgram is a collection of commands that can be executed in order. It has a program counter (PC) that keeps track of the current command being executed. It also has a collection of variables that can be used in expressions. The StoredProgram can be reset, and it can be run until there are no more commands left to execute.
    /// </summary>
    public interface IStoredProgram 
    {
        /// <summary>
        /// Property the program counter, which points to the next command in the StoredProgram to be executed.
        /// </summary>
        int PC { get; set; }
           
        /// <summary>
        /// Add a Var object to the StoredProgram.
        /// </summary>
        /// <param name="Variable">The variable to add.</param>
        void AddVariable(Evaluation Variable);

        /// <summary>
        /// Returns true if variable has been defined in this program, false if not.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if variable exists.</returns>

        bool VariableExists(String varName);

        /// <summary>
        /// Return the String value of a variable. It should throw a StoredProgramException if an attampt is made to retrieve a non-existant variable. i.e. don't try, check first.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>The value of the variable as a String.</returns>
        String GetVarValue(String varName);

        /// <summary>
        /// Determine if the passed in string is an evaluatable expression and not a literal value.
        /// </summary>
        /// <param name="expression">Expression to be tested.</param>
        /// <returns>true if it is an expression.</returns>
        bool IsExpression(String expression);

        /// <summary>
        /// Evaluate the given expression by finding the values of any variables and passing the result as a String
        /// </summary>
        /// <param name="Exp">The expression to evaluate.</param>
        /// <returns>The result as a String.</returns>
        /// <exception cref="StoredProgramException">Throws StoredProgramException is it cannot be evaluated. Use IsExpression() before calling to prevent this exception being thrown.</exception>

        String EvaluateExpression(String Exp);

        /// <summary>
        /// Adds Command to the StoredProgram
        /// </summary>
        /// <param name="C">Object representing a program command</param>
        /// <returns>index at which member was added</returns>
        public int Add(Command C);

        /// <summary>
        /// Once a program has finished executing it needs to be reset (Program Counter set to zero)
        /// </summary>
        void ResetProgram();

        /// <summary>
        /// Are there any commands left to execute in the program?
        /// i.e. pc (Program Counter) has not yet reached the end of the program
        /// </summary>
        /// <returns>true if commands left to execute, false if the end has been reached</returns>
        bool Commandsleft();

        /// <summary>
        /// Attempt to execute the program, throws a StoredProgramException if it cannot run. 
        /// The parser object should have generated a runnable program before running.
        /// </summary>
        /// <exception cref="StoredProgramException"></exception>
        void Run();


    }
}
```

--- BOOSE/Exceptions/BOOSEException.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Exceptions
{
    /// <summary>
    /// Generic BOOSE Language exception
    /// Extends Exception
    /// </summary>
    public class BOOSEException : Exception
    {
        /// <summary>
        /// Creates a new BOOSEException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public BOOSEException(String msg) : base(msg)
        {

            
        }
    }
}
```

--- BOOSE/Exceptions/CanvasException.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Exceptions
{
    /// <summary>
    /// Exception that should be thrown by operations that fail on the Canvas.
    /// </summary>
    /// <seealso cref="BOOSEException" />
    public class CanvasException : BOOSEException
    {

        /// <summary>
        /// Creates a new CanvasException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public CanvasException(String msg) : base(msg)
        {

            
        }
    }
}
```

--- BOOSE/Exceptions/CommandException.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Exceptions
{
    /// <summary>
    /// Exception genereted by the StoredProgram class when a command fails. This represents a run-time error.
    /// Any StoredProgram class should catch such an exception and report the problem to the user.
    /// </summary>
    public class CommandException : BOOSEException
    {
        /// <summary>
        /// Creates a new CommandException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public CommandException(String msg) : base(msg)
        {


        }
    }
}
```

--- BOOSE/Exceptions/FactoryException.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Exceptions
{
    /// <summary>
    /// Exception genereted by the a CommandFactory. It represents a command not being part of BOOSE.
    /// </summary>
    public class FactoryException : BOOSEException
    {
        /// <summary>
        /// Creates a new FactoryException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public FactoryException(String msg) : base(msg)
        {


        }
    }
}
```

--- BOOSE/Exceptions/ParserException.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Exceptions
{
    /// <summary>
    /// Exception genereted by the Parser class to denote syntax errors. ANy systax error should proivide information about what the error is.
    /// A Parser shoudl catch these exceptions, append a line number and generate a syntax error list.
    /// </summary>
    public class ParserException : BOOSEException
    {
        /// <summary>
        /// Creates a new ParserException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public ParserException(String msg) : base(msg)
        {


        }
    }
}
```

--- BOOSE/Exceptions/RestrictionException.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Exceptions
{
    /// <summary>
    /// Exception thrown when restrictions are breached.
    /// If you get this you need to write your own code for the facility.
    /// This only occurs when using the library code from a DLL. If you are writing your own classes this exception is irrelevant.
    /// </summary>
    public class RestrictionException : BOOSEException
    {
        /// <summary>
        /// Creates a new RestrictionException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public RestrictionException(String msg) : base(msg)
        {


        }
    }
}
```

--- BOOSE/Exceptions/StoredProgramException.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Exceptions
{
    /// <summary>
    /// Exception genereted by the StoredProgram class. This excption should be thrown by a StoredProgram if an operation like returning the value of a non-existant variable or attempt to call a non-existant method happens.
    /// </summary>
    public class StoredProgramException : BOOSEException
    {
        /// <summary>
        /// Creates a new StoredProgramException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public StoredProgramException(String msg) : base(msg)
        {


        }
    }
}
```

--- BOOSE/Exceptions/VarException.cs ---
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Exceptions
{
    /// <summary>
    /// Exception raised by variable commands.if their expressions cannot be evaluated.
    /// </summary>
    public class VarException : BOOSEException
    {
        /// <summary>
        /// Creates a new VarException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public VarException(String msg) : base(msg)
        {


        }
    }
}
```

--- BOOSE/Drawing/Colour.cs ---
```csharp
namespace BOOSE.Drawing
{
    /// <summary>
    /// A colour made of red, green and blue parts, each from 0 to 255.
    /// </summary>
    /// <param name="Red">Red part (0-255).</param>
    /// <param name="Green">Green part (0-255).</param>
    /// <param name="Blue">Blue part (0-255).</param>
    public readonly record struct Colour(int Red, int Green, int Blue)
    {
        /// <summary>Black (0,0,0), the default pen colour.</summary>
        public static readonly Colour Black = new(0, 0, 0);

        /// <summary>Mid grey (128,128,128), the default background colour.</summary>
        public static readonly Colour Grey = new(128, 128, 128);

        /// <summary>
        /// Returns true if every part is between 0 and 255.
        /// </summary>
        /// <param name="red">Red part.</param>
        /// <param name="green">Green part.</param>
        /// <param name="blue">Blue part.</param>
        /// <returns>True if all three parts are valid.</returns>
        public static bool IsValid(int red, int green, int blue)
        {
            return InRange(red) && InRange(green) && InRange(blue);
        }

        private static bool InRange(int value)
        {
            return value >= 0 && value <= 255;
        }
    }
}
```

--- BOOSE/Drawing/Shapes.cs ---
```csharp
namespace BOOSE.Drawing
{
    /// <summary>
    /// Base type for everything drawn on a <see cref="BOOSEarchitecture.Canvas"/>.
    /// The canvas keeps a list of shapes; a front end (desktop, web or text) draws them
    /// in its own way, so the BOOSE library does not depend on any graphics library.
    /// </summary>
    /// <param name="Colour">Pen colour used for the shape.</param>
    public abstract record Shape(Colour Colour);

    /// <summary>
    /// A straight line from (X1,Y1) to (X2,Y2), made by drawto.
    /// </summary>
    /// <param name="X1">Start x.</param>
    /// <param name="Y1">Start y.</param>
    /// <param name="X2">End x.</param>
    /// <param name="Y2">End y.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record LineShape(int X1, int Y1, int X2, int Y2, Colour Colour) : Shape(Colour);

    /// <summary>
    /// A circle centred on (CentreX,CentreY), made by circle.
    /// </summary>
    /// <param name="CentreX">Centre x (the pen position).</param>
    /// <param name="CentreY">Centre y (the pen position).</param>
    /// <param name="Radius">Radius in pixels.</param>
    /// <param name="Filled">True for a solid circle, false for an outline.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record CircleShape(int CentreX, int CentreY, int Radius, bool Filled, Colour Colour) : Shape(Colour);

    /// <summary>
    /// A rectangle whose top-left corner is (X,Y), made by rect.
    /// </summary>
    /// <param name="X">Left (the pen x position).</param>
    /// <param name="Y">Top (the pen y position).</param>
    /// <param name="Width">Width in pixels.</param>
    /// <param name="Height">Height in pixels.</param>
    /// <param name="Filled">True for a solid rectangle, false for an outline.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record RectShape(int X, int Y, int Width, int Height, bool Filled, Colour Colour) : Shape(Colour);

    /// <summary>
    /// A triangle inside the bounding rectangle whose top-left corner is (X,Y):
    /// its points are top-middle, bottom-left and bottom-right.
    /// </summary>
    /// <param name="X">Left of the bounding rectangle.</param>
    /// <param name="Y">Top of the bounding rectangle.</param>
    /// <param name="Width">Width of the bounding rectangle.</param>
    /// <param name="Height">Height of the bounding rectangle.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record TriangleShape(int X, int Y, int Width, int Height, Colour Colour) : Shape(Colour);

    /// <summary>
    /// Text written at (X,Y), made by write.
    /// </summary>
    /// <param name="X">Left of the text (the pen x position).</param>
    /// <param name="Y">Top of the text (the pen y position).</param>
    /// <param name="Text">The text to show.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record TextShape(int X, int Y, string Text, Colour Colour) : Shape(Colour);
}
```

--- BOOSE/Commands/CanvasCommand.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for commands that draw on a canvas. The canvas is taken from
    /// the <see cref="StoredProgram"/> when the command is set up.
    /// </summary>
    public abstract class CanvasCommand : Command
    {
        /// <summary>The canvas this command draws on.</summary>
        protected ICanvas? canvas;

        /// <summary>
        /// Blank constructor for the factory; the canvas comes from the program in <see cref="Set"/>.
        /// </summary>
        protected CanvasCommand()
        {
        }

        /// <summary>
        /// Creates a command that draws on the given canvas.
        /// </summary>
        /// <param name="c">The canvas to draw on.</param>
        protected CanvasCommand(ICanvas c)
        {
            canvas = c;
        }

        /// <summary>The canvas this command draws on.</summary>
        /// <exception cref="CanvasException">Thrown if no canvas has been set.</exception>
        public ICanvas Canvas
        {
            get => canvas ?? throw new CanvasException($"{Name} has no canvas to draw on");
            set => canvas = value;
        }

        /// <summary>
        /// Connects the command to its program and uses the program's canvas
        /// (unless a canvas was given to the constructor).
        /// </summary>
        /// <param name="Program">The program this command belongs to.</param>
        /// <param name="Params">The text after the command word.</param>
        public override void Set(StoredProgram Program, string Params)
        {
            base.Set(Program, Params);
            canvas ??= Program.Canvas;
        }
    }
}
```

--- BOOSE/Commands/Command.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for all BOOSE commands (the Command design pattern: each line
    /// of a program becomes an object that the <see cref="StoredProgram"/> can execute later).
    /// It stores the command's parameter list, splits it into separate parameters,
    /// checks them when the program is compiled, and adds itself to the program.
    /// </summary>
    public abstract class Command : ICommand
    {
        /// <summary>The program this command belongs to.</summary>
        protected StoredProgram? program;

        /// <summary>The raw parameter list, e.g. "100,150".</summary>
        protected string parameterList = string.Empty;

        /// <summary>The parameters after splitting at the commas, e.g. { "100", "150" }.</summary>
        protected string[] parameters = Array.Empty<string>();

        /// <summary>
        /// Blank constructor; commands are made by a <see cref="CommandFactory"/>.
        /// </summary>
        protected Command()
        {
            Name = GetType().Name.ToLowerInvariant();
        }

        /// <summary>
        /// The command word used in the program, e.g. "moveto" or "pen".
        /// Set by the <see cref="CommandFactory"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Line number of this command in the program text (1 for the first line).
        /// Set by the <see cref="Parser"/> and used in error messages.
        /// </summary>
        public int LineNumber { get; set; }

        /// <summary>The program this command belongs to.</summary>
        /// <exception cref="CommandException">Thrown if Set() has not been called yet.</exception>
        public StoredProgram Program
        {
            get => program ?? throw new CommandException($"{Name} has not been added to a program");
            set => program = value;
        }

        /// <summary>The raw parameter list, e.g. "100,150".</summary>
        public string ParameterList => parameterList;

        /// <summary>The parameters after splitting at the commas.</summary>
        public string[] Parameters
        {
            get => parameters;
            set => parameters = value ?? Array.Empty<string>();
        }

        /// <summary>
        /// Connects the command to its program and stores its parameter list.
        /// </summary>
        /// <param name="Program">The program this command belongs to.</param>
        /// <param name="Params">The text after the command word, e.g. "100,150".</param>
        public virtual void Set(StoredProgram Program, string Params)
        {
            program = Program;
            parameterList = (Params ?? string.Empty).Trim();
        }

        /// <summary>
        /// Splits the parameter list, checks the parameters (a syntax check, so errors are
        /// found before the program runs) and adds this command to its program.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the parameters are wrong.</exception>
        public virtual void Compile()
        {
            ProcessParameters(parameterList);
            CheckParameters(parameters);
            Program.Add(this);
        }

        /// <summary>
        /// Carries out the command. Derived commands override this to do their job.
        /// </summary>
        public abstract void Execute();

        /// <summary>
        /// Checks the parameters and throws a <see cref="CommandException"/> if they are wrong.
        /// </summary>
        /// <param name="parameter">The parameters after splitting.</param>
        public abstract void CheckParameters(string[] parameter);

        /// <summary>
        /// Splits a comma-separated parameter list into separate, trimmed parameters
        /// and stores them in <see cref="Parameters"/>. An empty list gives no parameters.
        /// </summary>
        /// <param name="ParameterList">The raw parameter list, e.g. "100, 150".</param>
        /// <returns>The number of parameters.</returns>
        public virtual int ProcessParameters(string ParameterList)
        {
            if (string.IsNullOrWhiteSpace(ParameterList))
            {
                parameters = Array.Empty<string>();
            }
            else
            {
                parameters = ParameterList.Split(',').Select(p => p.Trim()).ToArray();
            }

            return parameters.Length;
        }

        /// <summary>
        /// Checks at compile time that a parameter can become a whole number.
        /// In Feature 1 only literal numbers are allowed (variables come in Feature 2).
        /// </summary>
        /// <param name="parameter">One parameter, e.g. "150".</param>
        /// <exception cref="CommandException">Thrown if the parameter is not a whole number.</exception>
        protected virtual void CheckIntegerParameter(string parameter)
        {
            if (!int.TryParse(parameter, out _))
            {
                throw new CommandException($"Invalid parameter \"{parameter}\" in {Name}: it must be a whole number");
            }
        }

        /// <summary>
        /// Works out the whole-number value of a parameter when the command runs.
        /// </summary>
        /// <param name="parameter">One parameter, e.g. "150".</param>
        /// <returns>Its value.</returns>
        /// <exception cref="CommandException">Thrown if the value is not a whole number.</exception>
        protected virtual int EvaluateInteger(string parameter)
        {
            if (int.TryParse(parameter, out int value))
            {
                return value;
            }

            throw new CommandException($"Invalid parameter \"{parameter}\" in {Name}: it must be a whole number");
        }

        /// <summary>
        /// The command as it would appear in a program, e.g. "moveto 100,150".
        /// </summary>
        /// <returns>The command word and its parameter list.</returns>
        public override string ToString()
        {
            return $"{Name} {parameterList}".Trim();
        }
    }
}
```

--- BOOSE/Commands/CommandOneParameter.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for canvas commands with one whole-number parameter (e.g. circle r).
    /// <see cref="CommandTwoParameters"/> and <see cref="CommandThreeParameters"/> build on it,
    /// each adding one parameter (the Template Method pattern: the checking and evaluating
    /// steps are written once here and extended by the derived classes).
    /// </summary>
    public abstract class CommandOneParameter : CanvasCommand
    {
        /// <summary>The first parameter's value, worked out when the command runs.</summary>
        protected int param1;

        /// <summary>The first parameter as written in the program.</summary>
        protected string param1unprocessed = string.Empty;

        /// <summary>How many parameters this command needs.</summary>
        protected virtual int ParameterCount => 1;

        /// <summary>
        /// Checks there is the right number of parameters and that each one is a whole number.
        /// </summary>
        /// <param name="parameterList">The parameters after splitting.</param>
        /// <exception cref="CommandException">Thrown if the number of parameters is wrong or one is not a whole number.</exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameterList.Length != ParameterCount)
            {
                string plural = ParameterCount == 1 ? string.Empty : "s";
                throw new CommandException($"Invalid number of parameters in {Name}, should have {ParameterCount} parameter{plural} but has {parameterList.Length}");
            }

            foreach (string parameter in parameterList)
            {
                CheckIntegerParameter(parameter);
            }

            param1unprocessed = parameterList[0];
        }

        /// <summary>
        /// Works out the value of the first parameter. Derived commands call
        /// base.Execute() first and then use <see cref="param1"/>.
        /// </summary>
        public override void Execute()
        {
            param1 = EvaluateInteger(param1unprocessed);
        }
    }
}
```

--- BOOSE/Commands/CommandThreeParameters.cs ---
```csharp
namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for canvas commands with three whole-number parameters (e.g. pen r,g,b).
    /// </summary>
    public abstract class CommandThreeParameters : CommandTwoParameters
    {
        /// <summary>The third parameter's value, worked out when the command runs.</summary>
        protected int param3;

        /// <summary>The third parameter as written in the program.</summary>
        protected string param3unprocessed = string.Empty;

        /// <summary>How many parameters this command needs.</summary>
        protected override int ParameterCount => 3;

        /// <summary>
        /// Checks the parameters (see <see cref="CommandOneParameter.CheckParameters"/>)
        /// and stores the third one.
        /// </summary>
        /// <param name="parameterList">The parameters after splitting.</param>
        public override void CheckParameters(string[] parameterList)
        {
            base.CheckParameters(parameterList);
            param3unprocessed = parameterList[2];
        }

        /// <summary>
        /// Works out the values of all three parameters.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            param3 = EvaluateInteger(param3unprocessed);
        }
    }
}
```

--- BOOSE/Commands/CommandTwoParameters.cs ---
```csharp
namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for canvas commands with two whole-number parameters (e.g. moveto x,y).
    /// </summary>
    public abstract class CommandTwoParameters : CommandOneParameter
    {
        /// <summary>The second parameter's value, worked out when the command runs.</summary>
        protected int param2;

        /// <summary>The second parameter as written in the program.</summary>
        protected string param2unprocessed = string.Empty;

        /// <summary>How many parameters this command needs.</summary>
        protected override int ParameterCount => 2;

        /// <summary>
        /// Checks the parameters (see <see cref="CommandOneParameter.CheckParameters"/>)
        /// and stores the second one.
        /// </summary>
        /// <param name="parameterList">The parameters after splitting.</param>
        public override void CheckParameters(string[] parameterList)
        {
            base.CheckParameters(parameterList);
            param2unprocessed = parameterList[1];
        }

        /// <summary>
        /// Works out the values of the first two parameters.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            param2 = EvaluateInteger(param2unprocessed);
        }
    }
}
```

--- BOOSE/Commands/Evaluation.cs ---
```csharp
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for commands that work with variables (int, real, and "name = expression").
    /// The interfaces need it now; the variable commands are added in Feature 2.
    /// </summary>
    public abstract class Evaluation : Command, IEvaluation
    {
        /// <summary>Name of the variable, e.g. "total".</summary>
        public string VarName { get; set; } = string.Empty;

        /// <summary>Current value of the variable.</summary>
        public object Value { get; set; } = 0;

        /// <summary>The expression after the "=", e.g. "total + 1".</summary>
        public string Expression { get; set; } = string.Empty;
    }
}
```

--- BOOSE/BOOSEarchitecture/Canvas.cs ---
```csharp
using BOOSE.Drawing;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// The BOOSE drawing surface. It implements <see cref="ICanvas"/> by keeping the pen
    /// position, the pen colour and a list of <see cref="Shape"/> objects ("display list").
    /// <see cref="getBitmap"/> returns that list, and the front end draws it.
    /// Keeping drawing separate from the screen means the library works on any platform
    /// and the drawing can be checked in unit tests.
    /// </summary>
    public class Canvas : ICanvas
    {
        /// <summary>Default width of the drawing area in pixels.</summary>
        public const int DefaultWidth = 640;

        /// <summary>Default height of the drawing area in pixels.</summary>
        public const int DefaultHeight = 480;

        private readonly List<Shape> shapes = new List<Shape>();

        /// <summary>
        /// Creates a canvas of the default size (640 x 480) with the pen at 0,0 and the colour black.
        /// </summary>
        public Canvas()
        {
            Set(DefaultWidth, DefaultHeight);
            Reset();
        }

        /// <summary>Width of the drawing area in pixels.</summary>
        public int Width { get; private set; }

        /// <summary>Height of the drawing area in pixels.</summary>
        public int Height { get; private set; }

        /// <summary>Background colour (mid grey by default).</summary>
        public Colour BackgroundColour { get; set; } = Colour.Grey;

        /// <summary>The current pen colour.</summary>
        public Colour PenColour { get; private set; } = Colour.Black;

        /// <summary>X position of next drawing operation.</summary>
        public int Xpos { get; set; }

        /// <summary>Y position of next drawing operation.</summary>
        public int Ypos { get; set; }

        /// <summary>Everything drawn so far, in the order it was drawn.</summary>
        public IReadOnlyList<Shape> Shapes => shapes;

        /// <summary>
        /// Sets the size of the drawing area and clears it.
        /// </summary>
        /// <param name="width">Width in pixels (must be more than 0).</param>
        /// <param name="height">Height in pixels (must be more than 0).</param>
        /// <exception cref="CanvasException">Thrown if width or height is 0 or less.</exception>
        public void Set(int width, int height)
        {
            if (width <= 0 || height <= 0)
            {
                throw new CanvasException($"Invalid canvas size {width},{height}: width and height must be more than 0");
            }

            Width = width;
            Height = height;
            Clear();
        }

        /// <summary>
        /// Sets the pen colour.
        /// </summary>
        /// <param name="red">Red part (0-255).</param>
        /// <param name="green">Green part (0-255).</param>
        /// <param name="blue">Blue part (0-255).</param>
        /// <exception cref="CanvasException">Thrown if any part is outside 0-255.</exception>
        public void SetColour(int red, int green, int blue)
        {
            if (!Colour.IsValid(red, green, blue))
            {
                throw new CanvasException($"Invalid colour {red},{green},{blue}: each value must be from 0 to 255");
            }

            PenColour = new Colour(red, green, blue);
        }

        /// <summary>
        /// Moves the pen to x,y without drawing.
        /// </summary>
        /// <param name="x">New x position.</param>
        /// <param name="y">New y position.</param>
        public void MoveTo(int x, int y)
        {
            Xpos = x;
            Ypos = y;
        }

        /// <summary>
        /// Draws a line from the pen position to x,y and moves the pen to x,y.
        /// </summary>
        /// <param name="x">End x position.</param>
        /// <param name="y">End y position.</param>
        public void DrawTo(int x, int y)
        {
            shapes.Add(new LineShape(Xpos, Ypos, x, y, PenColour));
            Xpos = x;
            Ypos = y;
        }

        /// <summary>
        /// Removes everything drawn, leaving the background colour.
        /// </summary>
        public void Clear()
        {
            shapes.Clear();
        }

        /// <summary>
        /// Moves the pen to 0,0 and sets the pen colour back to black.
        /// </summary>
        public void Reset()
        {
            Xpos = 0;
            Ypos = 0;
            PenColour = Colour.Black;
        }

        /// <summary>
        /// Draws a circle centred on the pen position.
        /// </summary>
        /// <param name="radius">Radius in pixels (must be more than 0).</param>
        /// <param name="filled">True for a solid circle, false for an outline.</param>
        /// <exception cref="CanvasException">Thrown if the radius is 0 or less.</exception>
        public void Circle(int radius, bool filled)
        {
            if (radius <= 0)
            {
                throw new CanvasException($"Invalid circle radius {radius}: it must be more than 0");
            }

            shapes.Add(new CircleShape(Xpos, Ypos, radius, filled, PenColour));
        }

        /// <summary>
        /// Draws a rectangle with its top-left corner at the pen position.
        /// </summary>
        /// <param name="width">Width in pixels (must be more than 0).</param>
        /// <param name="height">Height in pixels (must be more than 0).</param>
        /// <param name="filled">True for a solid rectangle, false for an outline.</param>
        /// <exception cref="CanvasException">Thrown if the width or height is 0 or less.</exception>
        public void Rect(int width, int height, bool filled)
        {
            if (width <= 0 || height <= 0)
            {
                throw new CanvasException($"Invalid rectangle size {width},{height}: width and height must be more than 0");
            }

            shapes.Add(new RectShape(Xpos, Ypos, width, height, filled, PenColour));
        }

        /// <summary>
        /// Draws a triangle inside a bounding rectangle whose top-left corner is the pen position.
        /// </summary>
        /// <param name="width">Width of the bounding rectangle (must be more than 0).</param>
        /// <param name="height">Height of the bounding rectangle (must be more than 0).</param>
        /// <exception cref="CanvasException">Thrown if the width or height is 0 or less.</exception>
        public void Tri(int width, int height)
        {
            if (width <= 0 || height <= 0)
            {
                throw new CanvasException($"Invalid triangle size {width},{height}: width and height must be more than 0");
            }

            shapes.Add(new TriangleShape(Xpos, Ypos, width, height, PenColour));
        }

        /// <summary>
        /// Writes text with its top-left corner at the pen position.
        /// </summary>
        /// <param name="text">The text to write.</param>
        public void WriteText(string text)
        {
            shapes.Add(new TextShape(Xpos, Ypos, text ?? string.Empty, PenColour));
        }

        /// <summary>
        /// Returns the list of shapes drawn so far (an <see cref="IReadOnlyList{Shape}"/>),
        /// for the front end to display.
        /// </summary>
        /// <returns>The display list.</returns>
        public object getBitmap()
        {
            return shapes;
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/CommandFactory.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Makes BOOSE command objects from their names (the Factory design pattern). The
    /// parser only asks for "a command called X" and does not need to know the command classes.
    /// To add commands, extend this class, override <see cref="CreateCommand"/> for the new
    /// names and call base.CreateCommand() for the rest.
    /// </summary>
    public class CommandFactory : ICommandFactory
    {
        /// <summary>
        /// Makes a command from its name. Case and surrounding spaces are ignored.
        /// </summary>
        /// <param name="commandType">The command word, e.g. "moveto".</param>
        /// <returns>A new, blank command object.</returns>
        /// <exception cref="FactoryException">Thrown if there is no such command.</exception>
        public virtual ICommand MakeCommand(string commandType)
        {
            string name = (commandType ?? string.Empty).Trim().ToLowerInvariant();
            Command command = CreateCommand(name)
                ?? throw new FactoryException($"No such command \"{(commandType ?? string.Empty).Trim()}\"");
            command.Name = name;
            return command;
        }

        /// <summary>
        /// Creates the command object for a lower-case command name.
        /// </summary>
        /// <param name="name">The command name in lower case.</param>
        /// <returns>The new command, or null if there is no such command.</returns>
        protected virtual Command? CreateCommand(string name)
        {
            switch (name)
            {
                default:
                    return null;
            }
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/Parser.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Turns BOOSE program text into a <see cref="StoredProgram"/>. Each line is split into
    /// a command word and a parameter list, the <see cref="ICommandFactory"/> makes the
    /// command object, and the command's Compile() checks its parameters and adds it to
    /// the program. Syntax errors from every line are collected, so the user sees them all at once.
    /// </summary>
    public class Parser : IParser
    {
        private readonly ICommandFactory factory;
        private readonly StoredProgram program;
        private readonly List<string> errors = new List<string>();

        /// <summary>
        /// Creates a parser that uses the given factory and adds commands to the given program.
        /// </summary>
        /// <param name="Factory">The factory that makes command objects.</param>
        /// <param name="Program">The program to add the commands to.</param>
        /// <exception cref="ArgumentNullException">Thrown if either argument is null.</exception>
        public Parser(ICommandFactory Factory, StoredProgram Program)
        {
            factory = Factory ?? throw new ArgumentNullException(nameof(Factory));
            program = Program ?? throw new ArgumentNullException(nameof(Program));
        }

        /// <summary>The line being parsed (1 for the first line).</summary>
        public int CurrentLine { get; private set; }

        /// <summary>Syntax errors found by the last call to <see cref="ParseProgram"/>.</summary>
        public IReadOnlyList<string> Errors => errors;

        /// <summary>
        /// Parses one line, e.g. "moveto 100,150": makes the command, sets it up and compiles it
        /// (which adds it to the program).
        /// </summary>
        /// <param name="Line">One line of a BOOSE program.</param>
        /// <returns>The new command.</returns>
        /// <exception cref="ParserException">Thrown if the line is empty.</exception>
        /// <exception cref="FactoryException">Thrown if the command word is not a BOOSE command.</exception>
        /// <exception cref="CommandException">Thrown if the parameters are wrong.</exception>
        public virtual ICommand ParseCommand(string Line)
        {
            string line = CleanLine(Line);
            if (line.Length == 0)
            {
                throw new ParserException("Empty line: there is no command to parse");
            }

            int split = line.IndexOfAny(new[] { ' ', '\t' });
            string commandWord = split < 0 ? line : line.Substring(0, split);
            string parameterList = split < 0 ? string.Empty : line.Substring(split + 1).Trim();

            ICommand command = factory.MakeCommand(commandWord);
            if (command is Command c)
            {
                c.LineNumber = CurrentLine;
            }

            command.Set(program, parameterList);
            command.Compile();
            return command;
        }

        /// <summary>
        /// Parses a whole program, one line at a time. Blank lines and comment lines
        /// (starting with *) are skipped.
        /// </summary>
        /// <param name="program">The program text, with lines separated by new lines.</param>
        /// <exception cref="ParserException">Thrown after the last line if any line had a syntax error;
        /// the message lists every error with its line number, one per line.</exception>
        public virtual void ParseProgram(string program)
        {
            errors.Clear();
            string[] lines = (program ?? string.Empty).Replace("\r\n", "\n").Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                CurrentLine = i + 1;
                string line = CleanLine(lines[i]);
                if (line.Length == 0 || line.StartsWith('*'))
                {
                    continue;
                }

                try
                {
                    ParseCommand(line);
                }
                catch (BOOSEException e)
                {
                    errors.Add($"Line {CurrentLine}: {e.Message}");
                }
            }

            if (errors.Count > 0)
            {
                throw new ParserException(string.Join("\n", errors));
            }
        }

        /// <summary>
        /// Removes spaces, tabs and the invisible byte-order mark that some files start with.
        /// </summary>
        /// <param name="line">The raw line.</param>
        /// <returns>The cleaned line.</returns>
        private static string CleanLine(string line)
        {
            return (line ?? string.Empty).Replace("\uFEFF", string.Empty).Trim();
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/StoredProgram.cs ---
```csharp
using System.Collections;
using System.Globalization;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// A compiled BOOSE program: the list of <see cref="Command"/> objects made by the
    /// <see cref="Parser"/>, a program counter (PC) pointing at the next command, the
    /// program's variables, and the canvas it draws on. <see cref="Run"/> executes the commands.
    /// </summary>
    public class StoredProgram : IStoredProgram, IEnumerable<Command>
    {
        private readonly List<Command> commands = new List<Command>();
        private readonly Dictionary<string, Evaluation> variables = new Dictionary<string, Evaluation>();

        /// <summary>
        /// Creates an empty program that draws on the given canvas.
        /// </summary>
        /// <param name="canvas">The canvas the program's drawing commands use.</param>
        /// <exception cref="ArgumentNullException">Thrown if canvas is null.</exception>
        public StoredProgram(ICanvas canvas)
        {
            Canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>The canvas the program draws on.</summary>
        public ICanvas Canvas { get; }

        /// <summary>Program counter: the index of the next command to execute.</summary>
        public virtual int PC { get; set; }

        /// <summary>Number of commands in the program.</summary>
        public int Count => commands.Count;

        /// <summary>
        /// Gets the command at the given index.
        /// </summary>
        /// <param name="index">Index from 0.</param>
        /// <returns>The command.</returns>
        public Command this[int index] => commands[index];

        /// <summary>
        /// Adds a command to the end of the program.
        /// </summary>
        /// <param name="C">The command to add.</param>
        /// <returns>The index at which it was added.</returns>
        public virtual int Add(Command C)
        {
            commands.Add(C);
            return commands.Count - 1;
        }

        /// <summary>
        /// Adds (or replaces) a variable.
        /// </summary>
        /// <param name="Variable">The variable to add.</param>
        public virtual void AddVariable(Evaluation Variable)
        {
            variables[Variable.VarName] = Variable;
        }

        /// <summary>
        /// Returns true if a variable with this name has been declared.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool VariableExists(string varName)
        {
            return variables.ContainsKey(varName.Trim());
        }

        /// <summary>
        /// Returns the value of a variable as a string.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>Its value, e.g. "42".</returns>
        /// <exception cref="StoredProgramException">Thrown if the variable does not exist.</exception>
        public virtual string GetVarValue(string varName)
        {
            if (!variables.TryGetValue(varName.Trim(), out Evaluation? variable))
            {
                throw new StoredProgramException($"Variable \"{varName.Trim()}\" does not exist");
            }

            return Convert.ToString(variable.Value, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        /// <summary>
        /// Returns true if the text is something to work out (not just a literal number).
        /// </summary>
        /// <param name="expression">The text to test.</param>
        /// <returns>True if it is an expression.</returns>
        public virtual bool IsExpression(string expression)
        {
            return !double.TryParse(expression.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        }

        /// <summary>
        /// Works out the value of an expression. In Feature 1 this handles a literal number
        /// or a single variable name; full expressions are added in Feature 2.
        /// </summary>
        /// <param name="Exp">The expression.</param>
        /// <returns>The result as a string.</returns>
        /// <exception cref="StoredProgramException">Thrown if it cannot be worked out.</exception>
        public virtual string EvaluateExpression(string Exp)
        {
            string expression = Exp.Trim();
            if (!IsExpression(expression))
            {
                return expression;
            }

            if (VariableExists(expression))
            {
                return GetVarValue(expression);
            }

            throw new StoredProgramException($"Cannot evaluate \"{expression}\"");
        }

        /// <summary>
        /// Sets the program counter back to the first command.
        /// </summary>
        public virtual void ResetProgram()
        {
            PC = 0;
        }

        /// <summary>
        /// Returns true if there are commands left to execute.
        /// </summary>
        /// <returns>True if the program counter has not reached the end.</returns>
        public virtual bool Commandsleft()
        {
            return PC < commands.Count;
        }

        /// <summary>
        /// Runs the program from the first command to the end. If a command fails, the
        /// program stops and a <see cref="StoredProgramException"/> reports the line number
        /// and the problem (a run-time error).
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown when a command fails at run time.</exception>
        public virtual void Run()
        {
            ResetProgram();
            while (Commandsleft())
            {
                Command command = commands[PC];
                PC++;
                try
                {
                    command.Execute();
                }
                catch (StoredProgramException)
                {
                    throw;
                }
                catch (BOOSEException e)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): {e.Message}");
                }
            }
        }

        /// <summary>
        /// Removes all commands and variables and resets the program counter.
        /// </summary>
        public virtual void Clear()
        {
            commands.Clear();
            variables.Clear();
            PC = 0;
        }

        /// <summary>
        /// Returns an enumerator over the commands in order.
        /// </summary>
        /// <returns>The enumerator.</returns>
        public IEnumerator<Command> GetEnumerator()
        {
            return commands.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
```

--- BOOSE.Tests/CommandFactoryTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="CommandFactory"/>.
    /// </summary>
    [TestClass]
    public sealed class CommandFactoryTests
    {
        /// <summary>
        /// Asking for a command that is not part of BOOSE throws a FactoryException that names it.
        /// </summary>
        [TestMethod]
        public void MakeCommand_UnknownCommand_ThrowsFactoryException()
        {
            var factory = new CommandFactory();

            FactoryException e = Assert.ThrowsExactly<FactoryException>(() => factory.MakeCommand("xmoveto"));

            Assert.Contains("xmoveto", e.Message);
        }
    }
}
```

--- BOOSE.Tests/ParserTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="Parser"/>: comments, blank lines and the syntax error list.
    /// </summary>
    [TestClass]
    public sealed class ParserTests
    {
        /// <summary>
        /// Every unknown command is reported, each with its own line number, in one ParserException.
        /// </summary>
        [TestMethod]
        public void ParseProgram_UnknownCommands_ListsEveryErrorWithLineNumber()
        {
            var program = new StoredProgram(new Canvas());
            var parser = new Parser(new CommandFactory(), program);

            ParserException e = Assert.ThrowsExactly<ParserException>(
                () => parser.ParseProgram("* a comment\nxmoveto 1,2\n\nfoo"));

            Assert.Contains("Line 2", e.Message);
            Assert.Contains("Line 4", e.Message);
            Assert.HasCount(2, parser.Errors);
        }

        /// <summary>
        /// A program with only comments, blank lines and a byte-order mark has no errors and no commands.
        /// </summary>
        [TestMethod]
        public void ParseProgram_CommentsAndBlankLinesOnly_NoErrorsAndNoCommands()
        {
            var program = new StoredProgram(new Canvas());
            var parser = new Parser(new CommandFactory(), program);

            parser.ParseProgram("\uFEFF*comment one\r\n\r\n   \n*comment two");

            Assert.IsEmpty(parser.Errors);
            Assert.IsEmpty(program);
        }

        /// <summary>
        /// Parsing an empty line on its own throws a ParserException.
        /// </summary>
        [TestMethod]
        public void ParseCommand_EmptyLine_ThrowsParserException()
        {
            var parser = new Parser(new CommandFactory(), new StoredProgram(new Canvas()));

            Assert.ThrowsExactly<ParserException>(() => parser.ParseCommand("   "));
        }
    }
}
```

--- BOOSE.Tests/StoredProgramTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="StoredProgram"/>.
    /// </summary>
    [TestClass]
    public sealed class StoredProgramTests
    {
        /// <summary>
        /// A new program is empty, so there are no commands left and running it does nothing.
        /// </summary>
        [TestMethod]
        public void NewProgram_HasNoCommandsLeftAndRuns()
        {
            var program = new StoredProgram(new Canvas());

            Assert.IsFalse(program.Commandsleft());
            program.Run();
            Assert.AreEqual(0, program.PC);
        }

        /// <summary>
        /// Asking for a variable that does not exist throws a StoredProgramException.
        /// </summary>
        [TestMethod]
        public void GetVarValue_MissingVariable_ThrowsStoredProgramException()
        {
            var program = new StoredProgram(new Canvas());

            Assert.IsFalse(program.VariableExists("total"));
            Assert.ThrowsExactly<StoredProgramException>(() => program.GetVarValue("total"));
        }

        /// <summary>
        /// A literal number is not an expression and evaluates to itself.
        /// </summary>
        [TestMethod]
        public void EvaluateExpression_LiteralNumber_ReturnsTheNumber()
        {
            var program = new StoredProgram(new Canvas());

            Assert.IsFalse(program.IsExpression("150"));
            Assert.AreEqual("150", program.EvaluateExpression(" 150 "));
        }

        /// <summary>
        /// A program cannot be created without a canvas.
        /// </summary>
        [TestMethod]
        public void Constructor_NullCanvas_ThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => new StoredProgram(null!));
        }
    }
}
```

--- BOOSE.Tests/CanvasTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="Canvas"/>: size, pen position, pen colour and its error checks.
    /// </summary>
    [TestClass]
    public sealed class CanvasTests
    {
        /// <summary>
        /// A new canvas is 640 x 480, with the pen at 0,0, a black pen and nothing drawn.
        /// </summary>
        [TestMethod]
        public void NewCanvas_HasDefaultSizePenAndColour()
        {
            var canvas = new Canvas();

            Assert.AreEqual(640, canvas.Width);
            Assert.AreEqual(480, canvas.Height);
            Assert.AreEqual(0, canvas.Xpos);
            Assert.AreEqual(0, canvas.Ypos);
            Assert.AreEqual(Colour.Black, canvas.PenColour);
            Assert.IsEmpty(canvas.Shapes);
        }

        /// <summary>
        /// A colour value outside 0-255 throws a CanvasException and leaves the pen colour unchanged.
        /// </summary>
        [TestMethod]
        public void SetColour_OutOfRange_ThrowsCanvasException()
        {
            var canvas = new Canvas();

            Assert.ThrowsExactly<CanvasException>(() => canvas.SetColour(256, 0, 0));
            Assert.ThrowsExactly<CanvasException>(() => canvas.SetColour(0, -1, 0));
            Assert.AreEqual(Colour.Black, canvas.PenColour);
        }

        /// <summary>
        /// A canvas size of 0 or less throws a CanvasException.
        /// </summary>
        [TestMethod]
        public void Set_InvalidSize_ThrowsCanvasException()
        {
            var canvas = new Canvas();

            Assert.ThrowsExactly<CanvasException>(() => canvas.Set(0, 100));
        }

        /// <summary>
        /// Reset puts the pen back at 0,0 in black; Clear removes everything drawn.
        /// </summary>
        [TestMethod]
        public void ResetAndClear_RestorePenAndRemoveShapes()
        {
            var canvas = new Canvas();
            canvas.SetColour(255, 0, 0);
            canvas.MoveTo(10, 20);
            canvas.DrawTo(30, 40);

            canvas.Reset();
            canvas.Clear();

            Assert.AreEqual(0, canvas.Xpos);
            Assert.AreEqual(0, canvas.Ypos);
            Assert.AreEqual(Colour.Black, canvas.PenColour);
            Assert.IsEmpty(canvas.Shapes);
        }

        /// <summary>
        /// A circle with a radius of 0 throws a CanvasException.
        /// </summary>
        [TestMethod]
        public void Circle_ZeroRadius_ThrowsCanvasException()
        {
            var canvas = new Canvas();

            Assert.ThrowsExactly<CanvasException>(() => canvas.Circle(0, false));
        }
    }
}
```

````

**AI actions:** The AI checked my repo on GitHub (read-only; main still at 515709e), found NuGet still blocked, re-read Duncan's interface and exception files, his BasicDrawing example programs and his API documentation (StoredProgram(ICanvas), Parser(CommandFactory, StoredProgram), the Command → CanvasCommand → CommandOneParameter → CommandTwoParameters chain), built the library (0 warnings) and ran the 14 tests against a stand-in for MSTest (14 passed).

**Explanation of the code (drafted with AI help, checked and edited by me):**
- *Interfaces and exceptions:* Duncan's files are copied into `BOOSE/Interfaces` and `BOOSE/Exceptions` with the same namespaces (`BOOSE.Interfaces`, `BOOSE.Exceptions`), so my classes must fit his interfaces. Only XML comments were added.
- *Command (Command pattern):* every line of a program becomes a `Command` object. `Set()` stores the program and the parameter text, `Compile()` splits the parameters at the commas, calls `CheckParameters()` (a syntax check, before the program runs) and adds the command to the `StoredProgram`. `Execute()` does the work later. `Name` is the word used in the program (so `pen` errors say "pen"), and `LineNumber` is used in error messages.
- *CommandOneParameter / Two / Three (Template Method pattern):* `CheckParameters()` checks the number of parameters using the virtual `ParameterCount` (1, 2 or 3) and that each is a whole number. Each class stores one more parameter and its `Execute()` calls `base.Execute()` first, so moveto, circle and pen will only need a few lines each.
- *CanvasCommand:* gets its canvas from the program in `Set()`.
- *StoredProgram:* a list of commands plus a program counter. `Run()` resets PC to 0, executes commands in order, and if one throws a BOOSEException it stops with a StoredProgramException "Runtime error on line N (command): problem". Variables are kept in a dictionary; `EvaluateExpression` only handles numbers and single variables for now (expressions come in Feature 2).
- *Parser:* `ParseProgram()` splits the text into lines, removes the invisible byte-order mark that Duncan's example files start with, skips blank lines and `*` comments, and calls `ParseCommand()` for each line. Errors from every line are collected as "Line N: message" and thrown together in one ParserException, so all syntax errors are shown before anything runs.
- *CommandFactory (Factory pattern):* `MakeCommand(name)` lower-cases the name, asks `CreateCommand()` for the object and throws a FactoryException "No such command" if there is none. A subclass can add commands by overriding `CreateCommand()`.
- *Canvas:* implements ICanvas without any graphics library. It keeps the pen position and colour and a list of `Shape` records (line, circle, rectangle, triangle, text). `getBitmap()` returns that list and the app draws it. Colours outside 0–255, and sizes of 0 or less, throw a CanvasException.

**Critique (drafted with AI help, checked and edited by me):**
- At first the AI inserted the XML comments into Duncan's exception files in the wrong place (inside a blank line), which gave a "badly formed XML" warning. It saw the warning, re-copied the original files and fixed its script. It then checked that only comment lines had changed.
- Design choice to question: the canvas stores shapes instead of drawing pixels. This keeps the library cross-platform and testable, but the app must draw the shapes itself (part 4), so "what you see" depends on the app's drawing code.
- The AI did not make the factory a Singleton (Duncan's suggestion), because the tests run in parallel and a shared object could make them interfere. The patterns so far are Factory, Command and Template Method.
- Again, the tests were only run against a stand-in for MSTest, so the real result must come from my Mac.

**Commit:** Feature 1 part 1 (see below).

---

### Entry 18 – 2026-12-21 12:35 – Branch: `feature1-basic-drawing-commands` (no code)

**Prompt:**
```
HERE
```
[Screenshot: unzip of f1_part1.zip on branch feature1-basic-drawing-commands; dotnet build – BOOSE, BOOSE.Tests and BOOSEApp succeeded with no warnings; dotnet test – "Test summary: total: 14, failed: 0, succeeded: 14, skipped: 0"]

**AI response (full):**
````
It all works on your Mac:
- **Build:** succeeded, no warnings.
- **Tests:** total 14, failed 0, succeeded 14.
- **Branch:** `feature1-basic-drawing-commands` (bottom left).

Now commit part 1. Run these one at a time.

**1.** Go back to the repo folder and add log entries 14–17:
```
cd ~/Desktop/ASEportfolio2026
```
```
cat ~/Downloads/log_entries_14_17.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
It must print **18**.

**2.** Count the files that will be committed:
```
git add --dry-run . | wc -l
```
It must print **31**: the 30 new files plus `AI_programming_log.md`.

**3.** If both numbers are right (18 and 31), commit and push:
```
git add .
```
```
git commit -m "Feature 1 part 1: BOOSE interfaces, exceptions and core engine (Command, StoredProgram, Parser, CommandFactory, Canvas) with unit tests"
```
```
git push -u origin feature1-basic-drawing-commands
```
This is the first push of the new branch, so `-u origin feature1-basic-drawing-commands` is needed this time only.

If either number is different, **stop** and send me a screenshot. Otherwise, send me a screenshot after the push, and I'll check GitHub and send part 2 (`moveto` and `drawto`).
````

**Critique (drafted with AI help, checked and edited by me):** No issues. Part 1 is confirmed on my own Mac with the real MSTest: 14 of 14 tests pass and there are no warnings. Counting the files with `git add --dry-run . | wc -l` before committing is a quick check that nothing extra (such as bin or obj folders) gets committed.

---

### Entry 19 – 2026-12-21 12:37 – Branch: `feature1-basic-drawing-commands`

**Prompt:**
```
HERE!
```
[Screenshot: git commit created the 30 files; git push -u origin feature1-basic-drawing-commands – "* [new branch] feature1-basic-drawing-commands -> feature1-basic-drawing-commands", "branch 'feature1-basic-drawing-commands' set up to track 'origin/feature1-basic-drawing-commands'"]

**AI actions:** The AI fetched my repo (read-only) and checked commit 1e718ee: 31 files changed, every code file identical to its own copy, and 18 "### Entry" headings in the log. It then wrote part 2, built the library (0 warnings) and ran all 22 tests against its stand-in for MSTest (22 passed).

**AI response (full):**
````
Part 1 is on GitHub, and I've checked it read-only: commit `1e718ee` on `feature1-basic-drawing-commands`, with 31 files. Every file is identical to mine, and the log has 18 headings.

**Feature 1, part 2 of 4: `moveto` and `drawto`** (`f1_part2.zip`, 6 files)
- **`MoveTo.cs`**: `moveto x,y` moves the pen without drawing.
- **`DrawTo.cs`**: `drawto x,y` draws a line from the pen to x,y, then leaves the pen there.

  Both build on `CommandTwoParameters` from part 1, so each one only needs 2 lines of real code. The parameter checks and the error messages are already done.
- **`CommandFactory.cs`**: now makes `moveto` and `drawto`.
- **`TestHelper.cs`**: parses and runs a program the same way the app will, so each test is short.
- **`MoveToTests.cs`** (5 tests) and **`DrawToTests.cs`** (3 tests). These are the brief's "**Unit Test for moveto / drawTo command (variables storing pen position are correct)**". They check `Xpos`/`Ypos` after `moveto`, after `drawto`, and after two in a row. They also check the line that was drawn, and the syntax errors for a wrong number of parameters or a parameter that isn't a number.

Here: 0 warnings, **22 tests, all passed**.

## On your Mac (you're still on the feature 1 branch)

**1.** Download **`f1_part2.zip`** and **`log_entries_18_19.md`**, then run these one at a time:
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f1_part2.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
Expected: **Build succeeded** with no warnings, then **total: 22, failed: 0, succeeded: 22**.

**2.** If you got exactly that, add the log entries and check the counts:
```
cd ~/Desktop/ASEportfolio2026
```
```
cat ~/Downloads/log_entries_18_19.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
It must print **20**.
```
git add --dry-run . | wc -l
```
It must print **7**: the 6 files plus the log.

**3.** If both numbers are right, commit and push:
```
git add .
```
```
git commit -m "Feature 1 part 2: moveto and drawto commands with pen position unit tests"
```
```
git push
```

If anything is different (a warning, a failed test, or a wrong number), **stop** and send me a screenshot. Otherwise, send a screenshot of the test summary and the push.

[Attached: f1_part2.zip containing the files below, and log_entries_18_19.md]

--- BOOSE/Commands/MoveTo.cs ---
```csharp
namespace BOOSE.Commands
{
    /// <summary>
    /// moveto x,y – moves the pen to x,y without drawing.
    /// </summary>
    public class MoveTo : CommandTwoParameters
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public MoveTo()
        {
        }

        /// <summary>
        /// Works out x and y, then moves the canvas pen there.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            Canvas.MoveTo(param1, param2);
        }
    }
}
```

--- BOOSE/Commands/DrawTo.cs ---
```csharp
namespace BOOSE.Commands
{
    /// <summary>
    /// drawto x,y – draws a line in the pen colour from the pen position to x,y,
    /// then leaves the pen at x,y.
    /// </summary>
    public class DrawTo : CommandTwoParameters
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public DrawTo()
        {
        }

        /// <summary>
        /// Works out x and y, then draws the line on the canvas.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            Canvas.DrawTo(param1, param2);
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/CommandFactory.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Makes BOOSE command objects from their names (the Factory design pattern). The
    /// parser only asks for "a command called X" and does not need to know the command classes.
    /// To add commands, extend this class, override <see cref="CreateCommand"/> for the new
    /// names and call base.CreateCommand() for the rest.
    /// </summary>
    public class CommandFactory : ICommandFactory
    {
        /// <summary>
        /// Makes a command from its name. Case and surrounding spaces are ignored.
        /// </summary>
        /// <param name="commandType">The command word, e.g. "moveto".</param>
        /// <returns>A new, blank command object.</returns>
        /// <exception cref="FactoryException">Thrown if there is no such command.</exception>
        public virtual ICommand MakeCommand(string commandType)
        {
            string name = (commandType ?? string.Empty).Trim().ToLowerInvariant();
            Command command = CreateCommand(name)
                ?? throw new FactoryException($"No such command \"{(commandType ?? string.Empty).Trim()}\"");
            command.Name = name;
            return command;
        }

        /// <summary>
        /// Creates the command object for a lower-case command name.
        /// </summary>
        /// <param name="name">The command name in lower case.</param>
        /// <returns>The new command, or null if there is no such command.</returns>
        protected virtual Command? CreateCommand(string name)
        {
            switch (name)
            {
                case "moveto":
                    return new MoveTo();
                case "drawto":
                    return new DrawTo();
                default:
                    return null;
            }
        }
    }
}
```

--- BOOSE.Tests/TestHelper.cs ---
```csharp
using BOOSE.BOOSEarchitecture;

namespace BOOSE.Tests
{
    /// <summary>
    /// Shared code for the unit tests: compiles and runs a BOOSE program the same way the app does.
    /// </summary>
    internal static class TestHelper
    {
        /// <summary>
        /// Parses and runs a BOOSE program on a new canvas.
        /// </summary>
        /// <param name="programText">The program, with lines separated by "\n".</param>
        /// <returns>The canvas after the program has run, to check the pen and the shapes.</returns>
        public static Canvas Run(string programText)
        {
            var canvas = new Canvas();
            var program = new StoredProgram(canvas);
            var parser = new Parser(new CommandFactory(), program);

            parser.ParseProgram(programText);
            program.Run();

            return canvas;
        }
    }
}
```

--- BOOSE.Tests/MoveToTests.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="MoveTo"/> command.
    /// </summary>
    [TestClass]
    public sealed class MoveToTests
    {
        /// <summary>
        /// moveto stores the new pen position in the canvas Xpos and Ypos and draws nothing.
        /// </summary>
        [TestMethod]
        public void MoveTo_SetsPenPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 100,150");

            Assert.AreEqual(100, canvas.Xpos);
            Assert.AreEqual(150, canvas.Ypos);
            Assert.IsEmpty(canvas.Shapes);
        }

        /// <summary>
        /// Two movetos in a row leave the pen at the second position.
        /// </summary>
        [TestMethod]
        public void MoveTo_Twice_PenIsAtSecondPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 100,150\nmoveto 20,30");

            Assert.AreEqual(20, canvas.Xpos);
            Assert.AreEqual(30, canvas.Ypos);
        }

        /// <summary>
        /// The factory makes a MoveTo object for "moveto", whatever the case.
        /// </summary>
        [TestMethod]
        public void Factory_MakesMoveTo_IgnoringCase()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<MoveTo>(factory.MakeCommand("MoveTo"));
        }

        /// <summary>
        /// moveto with one parameter is a syntax error that names the command and the line.
        /// </summary>
        [TestMethod]
        public void MoveTo_WrongNumberOfParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("moveto 100"));

            Assert.Contains("Line 1", e.Message);
            Assert.Contains("moveto", e.Message);
            Assert.Contains("should have 2", e.Message);
        }

        /// <summary>
        /// moveto with a parameter that is not a whole number is a syntax error.
        /// </summary>
        [TestMethod]
        public void MoveTo_ParameterNotANumber_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("moveto 100,abc"));

            Assert.Contains("abc", e.Message);
        }
    }
}
```

--- BOOSE.Tests/DrawToTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="DrawTo"/> command.
    /// </summary>
    [TestClass]
    public sealed class DrawToTests
    {
        /// <summary>
        /// drawto draws a line from the old pen position to x,y and moves the pen (Xpos, Ypos) to x,y.
        /// </summary>
        [TestMethod]
        public void DrawTo_DrawsLineAndMovesPen()
        {
            Canvas canvas = TestHelper.Run("moveto 10,20\ndrawto 100,150");

            Assert.AreEqual(100, canvas.Xpos);
            Assert.AreEqual(150, canvas.Ypos);
            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new LineShape(10, 20, 100, 150, Colour.Black), canvas.Shapes[0]);
        }

        /// <summary>
        /// Two drawtos join up: the second line starts where the first one ended.
        /// </summary>
        [TestMethod]
        public void DrawTo_Twice_SecondLineStartsAtEndOfFirst()
        {
            Canvas canvas = TestHelper.Run("drawto 50,0\ndrawto 50,50");

            Assert.AreEqual(50, canvas.Xpos);
            Assert.AreEqual(50, canvas.Ypos);
            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new LineShape(0, 0, 50, 0, Colour.Black), canvas.Shapes[0]);
            Assert.AreEqual(new LineShape(50, 0, 50, 50, Colour.Black), canvas.Shapes[1]);
        }

        /// <summary>
        /// drawto with three parameters is a syntax error.
        /// </summary>
        [TestMethod]
        public void DrawTo_WrongNumberOfParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("drawto 1,2,3"));

            Assert.Contains("drawto", e.Message);
            Assert.Contains("should have 2", e.Message);
        }
    }
}
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `MoveTo` and `DrawTo` extend `CommandTwoParameters`, so the checks for "exactly two whole numbers" and the error messages come from part 1. Their `Execute()` calls `base.Execute()` (which works out `param1` and `param2`) and then `Canvas.MoveTo()` or `Canvas.DrawTo()`.
- `Canvas.DrawTo()` (from part 1) adds a `LineShape` from the old pen position to the new one and then updates `Xpos`/`Ypos`, which is why the second line in `DrawTo_Twice_SecondLineStartsAtEndOfFirst` starts at 50,0.
- `CommandFactory.CreateCommand()` now returns `new MoveTo()` for "moveto" and `new DrawTo()` for "drawto"; `MakeCommand()` lower-cases the name first, so "MoveTo" also works.
- `TestHelper.Run()` makes a Canvas, a StoredProgram and a Parser, parses the program and runs it, then returns the canvas so the test can check the pen position (`Xpos`, `Ypos`) and the shapes.
- The pen position tests required by the brief are `MoveTo_SetsPenPosition`, `MoveTo_Twice_PenIsAtSecondPosition`, `DrawTo_DrawsLineAndMovesPen` and `DrawTo_Twice_SecondLineStartsAtEndOfFirst`. The other tests check that wrong parameters are reported as syntax errors with the command name and line number.

**Critique (drafted with AI help, checked and edited by me):**
- `drawto` is in the specification but is not used in any of Duncan's example programs, so its behaviour (the pen moves to the end of the line) comes from the ICanvas documentation ("move the cursor position to the provided x,y").
- Negative coordinates and positions outside the 640×480 canvas are allowed; the shape is simply partly or fully off screen. The AI chose this so that example programs that draw near the edge still run, but it could be questioned.
- The tests were again run against a stand-in for MSTest first; the real result comes from my Mac.

**Commit:** Feature 1 part 2: moveto and drawto commands with pen position unit tests

---

### Entry 20 – 2026-12-21 12:41 – Branch: `feature1-basic-drawing-commands`

**Prompt:**
```
HERE!
```
[Screenshot: dotnet build with no warnings; dotnet test "total: 22, failed: 0, succeeded: 22"; grep count 20; dry run 7; git commit "Feature 1 part 2…" (7 files changed, 632 insertions); git push "1e718ee..c4618b7 feature1-basic-drawing-commands -> feature1-basic-drawing-commands"]

**AI actions:** The AI fetched my repo (read-only) and checked commit c4618b7: the 6 files are identical to its copies and the log has 20 "### Entry" headings. It re-read the BOOSE guide and cheat sheet for the syntax of circle, rect, pen and write, wrote part 3, built the library (0 warnings) and ran all 38 tests against its stand-in for MSTest (38 passed). It then changed two asserts to safer forms (an explicit cast instead of using the return value of Assert.IsInstanceOfType, and Assert.HasCount instead of comparing Count) and re-ran them.

**AI response (full):**
````
Part 2 is on GitHub, and I've checked it read-only: commit `c4618b7`, with all 6 files identical to mine and 20 log headings.

**Feature 1, part 3 of 4: `circle`, `rect`, `pen`/`pencolour` and `write`.** It's in `f1_part3.zip` (10 files).

**The commands:**
- **`Circle.cs`**: `circle r` draws an outline circle centred on the pen.
- **`Rect.cs`**: `rect w,h` draws an outline rectangle with its top-left corner at the pen.
- **`PenColour.cs`**: `pen r,g,b` changes the colour. **`pencolour r,g,b`** does the same thing, because the examples say `pen` and the brief says `pencolour`.
- **`Write.cs`**: `write "text"` or `write 42` writes at the pen position. It keeps commas inside the text. Writing expressions like `write "£" + y` is part of Feature 2.
- **`CommandFactory.cs`**: now makes all 7 command names.

**Syntax errors and runtime errors work like Duncan's version:**
- `pen 255,0` is a **syntax** error: "Invalid number of parameters in pen, should have 3…".
- `pen 256,0,0` is a **runtime** error: "Runtime error on line 1 … Invalid colour…".
- `circle 0` and `rect -5,10` are also runtime errors.

**The tests (16 new, 38 in total):**
- `CircleTests`, `RectTests`, `PenColourTests` and `WriteTests`.
- `MultiLineProgramTests`, for the brief's "**Unit Test for a multiline program**". It runs both of Duncan's BasicDrawing example programs and checks every shape: its position, its size, and its colour. It also checks that a program with mistakes on lines 2, 3 and 5 reports all 3 errors and draws nothing.

Here: 0 warnings, and **38 tests, all passed**.

## On your Mac

**1.** Download **`f1_part3.zip`** and **`log_entries_20.md`**, then run these one at a time:
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f1_part3.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings**, then **total: 38, failed: 0, succeeded: 38**.

**2.** If that's what you see:
```
cd ~/Desktop/ASEportfolio2026
```
```
cat ~/Downloads/log_entries_20.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
It must print **21**.
```
git add --dry-run . | wc -l
```
It must print **11** (the 10 files plus the log).

**3.** If both numbers are right:
```
git add .
```
```
git commit -m "Feature 1 part 3: circle, rect, pen/pencolour and write commands with unit tests and multi-line program tests"
```
```
git push
```

If anything is different, **stop** and send me a screenshot. Otherwise, send a screenshot of the test summary and the push. Part 4 is the last one: it makes the app actually draw.

[Attached: f1_part3.zip containing the files below, and log_entries_20.md]

--- BOOSE/Commands/Circle.cs ---
```csharp
namespace BOOSE.Commands
{
    /// <summary>
    /// circle r – draws an outline circle of radius r centred on the pen position.
    /// </summary>
    public class Circle : CommandOneParameter
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Circle()
        {
        }

        /// <summary>
        /// Works out the radius, then draws the circle on the canvas.
        /// A radius of 0 or less is a run-time error (a CanvasException from the canvas).
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            Canvas.Circle(param1, false);
        }
    }
}
```

--- BOOSE/Commands/Rect.cs ---
```csharp
namespace BOOSE.Commands
{
    /// <summary>
    /// rect w,h – draws an outline rectangle of width w and height h with its
    /// top-left corner at the pen position.
    /// </summary>
    public class Rect : CommandTwoParameters
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Rect()
        {
        }

        /// <summary>
        /// Works out the width and height, then draws the rectangle on the canvas.
        /// A width or height of 0 or less is a run-time error.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            Canvas.Rect(param1, param2, false);
        }
    }
}
```

--- BOOSE/Commands/PenColour.cs ---
```csharp
namespace BOOSE.Commands
{
    /// <summary>
    /// pen r,g,b (or pencolour r,g,b) – sets the colour for the drawing commands that follow.
    /// The example programs use "pen" and the specification uses "pencolour", so the
    /// <see cref="BOOSEarchitecture.CommandFactory"/> makes this command for both names.
    /// </summary>
    public class PenColour : CommandThreeParameters
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public PenColour()
        {
        }

        /// <summary>
        /// Works out red, green and blue, then sets the canvas pen colour.
        /// A value outside 0-255 is a run-time error (a CanvasException from the canvas).
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            Canvas.SetColour(param1, param2, param3);
        }
    }
}
```

--- BOOSE/Commands/Write.cs ---
```csharp
using System.Globalization;
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// write text – writes text at the pen position, in the pen colour.
    /// Everything after the command word is one parameter, so commas are kept.
    /// Text in double quotes is written without the quotes; a number is written as it is.
    /// (Writing the result of expressions such as write "£" + y is added in Feature 2.)
    /// </summary>
    public class Write : CanvasCommand
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Write()
        {
        }

        /// <summary>
        /// Keeps the whole parameter list as one parameter instead of splitting it at the commas.
        /// </summary>
        /// <param name="ParameterList">The text after "write".</param>
        /// <returns>1 if there is something to write, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList)
                ? Array.Empty<string>()
                : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks there is something to write.
        /// </summary>
        /// <param name="parameter">The parameter list as one item.</param>
        /// <exception cref="CommandException">Thrown if there is nothing after "write".</exception>
        public override void CheckParameters(string[] parameter)
        {
            if (parameter.Length != 1)
            {
                throw new CommandException($"Invalid number of parameters in {Name}, should have something to write");
            }
        }

        /// <summary>
        /// Works out the text and writes it on the canvas.
        /// </summary>
        public override void Execute()
        {
            Canvas.WriteText(EvaluateText(parameters[0]));
        }

        /// <summary>
        /// Turns the parameter into the text to show: quoted text loses its quotes,
        /// a number stays as it is, and anything else is worked out by the program
        /// (in Feature 1 that is a variable name).
        /// </summary>
        /// <param name="text">The parameter as written in the program.</param>
        /// <returns>The text to write.</returns>
        /// <exception cref="StoredProgramException">Thrown if it cannot be worked out.</exception>
        protected virtual string EvaluateText(string text)
        {
            if (text.Length >= 2 && text.StartsWith('"') && text.EndsWith('"'))
            {
                return text.Substring(1, text.Length - 2);
            }

            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            {
                return text;
            }

            return Program.EvaluateExpression(text);
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/CommandFactory.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Makes BOOSE command objects from their names (the Factory design pattern). The
    /// parser only asks for "a command called X" and does not need to know the command classes.
    /// To add commands, extend this class, override <see cref="CreateCommand"/> for the new
    /// names and call base.CreateCommand() for the rest.
    /// </summary>
    public class CommandFactory : ICommandFactory
    {
        /// <summary>
        /// Makes a command from its name. Case and surrounding spaces are ignored.
        /// </summary>
        /// <param name="commandType">The command word, e.g. "moveto".</param>
        /// <returns>A new, blank command object.</returns>
        /// <exception cref="FactoryException">Thrown if there is no such command.</exception>
        public virtual ICommand MakeCommand(string commandType)
        {
            string name = (commandType ?? string.Empty).Trim().ToLowerInvariant();
            Command command = CreateCommand(name)
                ?? throw new FactoryException($"No such command \"{(commandType ?? string.Empty).Trim()}\"");
            command.Name = name;
            return command;
        }

        /// <summary>
        /// Creates the command object for a lower-case command name.
        /// </summary>
        /// <param name="name">The command name in lower case.</param>
        /// <returns>The new command, or null if there is no such command.</returns>
        protected virtual Command? CreateCommand(string name)
        {
            switch (name)
            {
                case "moveto":
                    return new MoveTo();
                case "drawto":
                    return new DrawTo();
                case "circle":
                    return new Circle();
                case "rect":
                    return new Rect();
                case "pen":
                case "pencolour":
                    return new PenColour();
                case "write":
                    return new Write();
                default:
                    return null;
            }
        }
    }
}
```

--- BOOSE.Tests/CircleTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Circle"/> command.
    /// </summary>
    [TestClass]
    public sealed class CircleTests
    {
        /// <summary>
        /// circle draws an outline circle centred on the pen position and does not move the pen.
        /// </summary>
        [TestMethod]
        public void Circle_DrawsOutlineCircleAtPenPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 100,150\ncircle 50");

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 150, 50, false, Colour.Black), canvas.Shapes[0]);
            Assert.AreEqual(100, canvas.Xpos);
            Assert.AreEqual(150, canvas.Ypos);
        }

        /// <summary>
        /// circle with two parameters is a syntax error.
        /// </summary>
        [TestMethod]
        public void Circle_WrongNumberOfParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 10,20"));

            Assert.Contains("circle", e.Message);
            Assert.Contains("should have 1", e.Message);
        }

        /// <summary>
        /// circle 0 passes the syntax check but is a run-time error that gives the line number.
        /// </summary>
        [TestMethod]
        public void Circle_ZeroRadius_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(
                () => TestHelper.Run("moveto 10,10\ncircle 0"));

            Assert.Contains("line 2", e.Message);
            Assert.Contains("radius", e.Message);
        }
    }
}
```

--- BOOSE.Tests/RectTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Rect"/> command.
    /// </summary>
    [TestClass]
    public sealed class RectTests
    {
        /// <summary>
        /// rect draws an outline rectangle with its top-left corner at the pen position.
        /// </summary>
        [TestMethod]
        public void Rect_DrawsOutlineRectangleFromPenPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 150,50\nrect 150,100");

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new RectShape(150, 50, 150, 100, false, Colour.Black), canvas.Shapes[0]);
        }

        /// <summary>
        /// rect with one parameter is a syntax error.
        /// </summary>
        [TestMethod]
        public void Rect_WrongNumberOfParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("rect 150"));

            Assert.Contains("rect", e.Message);
            Assert.Contains("should have 2", e.Message);
        }

        /// <summary>
        /// A negative width is a run-time error.
        /// </summary>
        [TestMethod]
        public void Rect_NegativeWidth_IsRuntimeError()
        {
            Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("rect -5,10"));
        }
    }
}
```

--- BOOSE.Tests/PenColourTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="PenColour"/> command (pen / pencolour).
    /// </summary>
    [TestClass]
    public sealed class PenColourTests
    {
        /// <summary>
        /// pen sets the colour used by the shapes drawn after it.
        /// </summary>
        [TestMethod]
        public void Pen_SetsColourOfFollowingShapes()
        {
            Canvas canvas = TestHelper.Run("pen 255,0,0\ncircle 10");

            Assert.AreEqual(new Colour(255, 0, 0), canvas.PenColour);
            Assert.AreEqual(new Colour(255, 0, 0), canvas.Shapes[0].Colour);
        }

        /// <summary>
        /// pencolour (the name in the specification) does the same as pen.
        /// </summary>
        [TestMethod]
        public void PenColour_IsTheSameAsPen()
        {
            Canvas canvas = TestHelper.Run("pencolour 0,0,255");

            Assert.AreEqual(new Colour(0, 0, 255), canvas.PenColour);
        }

        /// <summary>
        /// pen with two parameters is a syntax error that says it needs 3, using the name typed.
        /// </summary>
        [TestMethod]
        public void Pen_WrongNumberOfParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("pen 255,0"));

            Assert.Contains("pen,", e.Message);
            Assert.Contains("should have 3", e.Message);
        }

        /// <summary>
        /// A colour value over 255 is a run-time error (not a syntax error), as in Dr Mullier's version.
        /// </summary>
        [TestMethod]
        public void Pen_ValueOver255_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("pen 256,0,0"));

            Assert.Contains("line 1", e.Message);
            Assert.Contains("colour", e.Message);
        }
    }
}
```

--- BOOSE.Tests/WriteTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Write"/> command.
    /// </summary>
    [TestClass]
    public sealed class WriteTests
    {
        /// <summary>
        /// write with quoted text writes the text, without the quotes and keeping commas, at the pen position.
        /// </summary>
        [TestMethod]
        public void Write_QuotedText_WritesTextAtPenPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 20,30\npen 0,255,0\nwrite \"Hello, BOOSE\"");

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new TextShape(20, 30, "Hello, BOOSE", new Colour(0, 255, 0)), canvas.Shapes[0]);
        }

        /// <summary>
        /// write with a number writes the number.
        /// </summary>
        [TestMethod]
        public void Write_Number_WritesTheNumber()
        {
            Canvas canvas = TestHelper.Run("write 42");

            Assert.IsInstanceOfType<TextShape>(canvas.Shapes[0]);
            Assert.AreEqual("42", ((TextShape)canvas.Shapes[0]).Text);
        }

        /// <summary>
        /// write with nothing after it is a syntax error.
        /// </summary>
        [TestMethod]
        public void Write_Nothing_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("write"));

            Assert.Contains("write", e.Message);
        }
    }
}
```

--- BOOSE.Tests/MultiLineProgramTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for whole multi-line programs, using Dr Mullier's BasicDrawing example programs.
    /// </summary>
    [TestClass]
    public sealed class MultiLineProgramTests
    {
        /// <summary>The example program 1BasicDrawing/1restrictedDrawing.boose.</summary>
        private const string RestrictedDrawing =
            "*demonstrate BOOSE working with no commands that violate restrictions\n" +
            "moveto 100,100\n" +
            "pen 0,255,0\n" +
            "circle 50\n" +
            "pen 255,0,0\n" +
            "moveto 150,50\n" +
            "rect 50,100\n";

        /// <summary>The example program 1BasicDrawing/1unrestrictedDrawing.boose.</summary>
        private const string UnrestrictedDrawing =
            "*to run this program you will need to replace several drawing methods and facilities.\n" +
            "moveto 100,150\n" +
            "pen 0,0,255\n" +
            "circle 150\n" +
            "pen 255,0,0\n" +
            "moveto 150,50\n" +
            "rect 150,100\n" +
            "moveto 150,200\n" +
            "pen 0,0,255\n" +
            "circle 150\n" +
            "pen 255,0,0\n" +
            "moveto 150,50\n" +
            "rect 150,100\n";

        /// <summary>
        /// The first example compiles to 6 commands and draws a green circle and a red rectangle,
        /// leaving the pen at 150,50 in red.
        /// </summary>
        [TestMethod]
        public void RestrictedDrawingExample_DrawsGreenCircleAndRedRectangle()
        {
            var canvas = new Canvas();
            var program = new StoredProgram(canvas);
            new Parser(new CommandFactory(), program).ParseProgram(RestrictedDrawing);

            program.Run();

            Assert.HasCount(6, program);
            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 100, 50, false, new Colour(0, 255, 0)), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(150, 50, 50, 100, false, new Colour(255, 0, 0)), canvas.Shapes[1]);
            Assert.AreEqual(150, canvas.Xpos);
            Assert.AreEqual(50, canvas.Ypos);
            Assert.AreEqual(new Colour(255, 0, 0), canvas.PenColour);
        }

        /// <summary>
        /// The second example draws two blue circles and two red rectangles, in program order.
        /// </summary>
        [TestMethod]
        public void UnrestrictedDrawingExample_DrawsTwoCirclesAndTwoRectangles()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedDrawing);

            Assert.HasCount(4, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 150, 150, false, new Colour(0, 0, 255)), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(150, 50, 150, 100, false, new Colour(255, 0, 0)), canvas.Shapes[1]);
            Assert.AreEqual(new CircleShape(150, 200, 150, false, new Colour(0, 0, 255)), canvas.Shapes[2]);
            Assert.AreEqual(new RectShape(150, 50, 150, 100, false, new Colour(255, 0, 0)), canvas.Shapes[3]);
        }

        /// <summary>
        /// A program with mistakes on several lines reports every syntax error with its line
        /// number, and nothing is run.
        /// </summary>
        [TestMethod]
        public void ProgramWithSeveralErrors_ReportsEveryLine()
        {
            var canvas = new Canvas();
            var program = new StoredProgram(canvas);
            var parser = new Parser(new CommandFactory(), program);

            ParserException e = Assert.ThrowsExactly<ParserException>(
                () => parser.ParseProgram("moveto 100,100\npen 255,0\nxmoveto 10,10\ncircle 50\nrect 10"));

            Assert.HasCount(3, parser.Errors);
            Assert.Contains("Line 2", e.Message);
            Assert.Contains("Line 3", e.Message);
            Assert.Contains("Line 5", e.Message);
            Assert.IsEmpty(canvas.Shapes);
        }
    }
}
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `Circle` extends `CommandOneParameter`, `Rect` extends `CommandTwoParameters` and `PenColour` extends `CommandThreeParameters`, so the parameter count and "whole number" checks (syntax errors) come from part 1. Each `Execute()` calls `base.Execute()` to work out the numbers, then one Canvas method: `Circle(r, false)`, `Rect(w, h, false)` or `SetColour(r, g, b)`. `false` means outline, as in Dr Mullier's screenshot.
- Range checks (radius or size of 0 or less, colour outside 0–255) are done by the Canvas when the command runs, so they become run-time errors. `StoredProgram.Run()` turns the CanvasException into a StoredProgramException that names the line and the command.
- The factory maps both "pen" and "pencolour" to `PenColour`, and stores the name that was typed in `Command.Name`, so the error for `pen 255,0` says "pen".
- `Write` extends `CanvasCommand` directly, because its parameter is text, not numbers. It overrides `ProcessParameters()` so the whole text is one parameter (commas are kept). `EvaluateText()` removes the quotes from quoted text, keeps numbers as they are, and passes anything else to `Program.EvaluateExpression()`; that method will handle real expressions in Feature 2.
- `MultiLineProgramTests` uses Dr Mullier's two BasicDrawing programs, copied exactly, and checks each shape with record equality (position, size, filled and colour). The third test checks that all syntax errors are reported together, with line numbers, and that nothing is drawn.

**Critique (drafted with AI help, checked and edited by me):**
- At first the AI used `Assert.IsInstanceOfType<TextShape>(...).Text`, which only compiles if that method returns the object. The AI was not sure MSTest 4 does this, so it changed it to an explicit cast before giving me the code.
- In Feature 1, `write hello` without quotes is accepted by the parser but fails at run time ("Cannot evaluate"), because a variable called hello might exist in Feature 2. This is a deliberate choice, but it means a typo is only found when the program runs.
- `circle` and `rect` always draw outlines. ICanvas supports filled shapes, but BOOSE has no command for them, so there is no way to use that yet.
- `tri` (ICanvas.Tri) is implemented in the Canvas but has no BOOSE command, because the specification does not ask for it.

**Commit:** Feature 1 part 3: circle, rect, pen/pencolour and write commands with unit tests and multi-line program tests

---

### Entry 21 – 2026-12-21 12:46 – Branch: `feature1-basic-drawing-commands`

**Prompt:**
```
HERE
```
[Screenshot: dotnet test "total: 38, failed: 0, succeeded: 38"; grep count 21; dry run 11; git commit "Feature 1 part 3…" (11 files changed, 1136 insertions); git push "c4618b7..22ad954"]

**AI actions:** The AI fetched my repo (read-only) and checked commit 22ad954: the 10 files are identical to its copies and the log has 21 headings. It wrote the app code, then compiled CanvasView.cs and MainWindow.cs against a small stand-in for the Avalonia classes they use (0 errors, 0 warnings), because the real Avalonia package could not be downloaded in its workspace. It copied Dr Mullier's two BasicDrawing example programs unchanged into ExamplePrograms/.

**AI response (full):**
````
Part 3 is on GitHub, and I've checked it read-only: commit `22ad954`, all 10 files identical to mine, and 21 log headings.

**Feature 1, part 4 of 4: the app draws** (`f1_part4.zip`, 5 files)
- **`BOOSEApp/CanvasView.cs`** (new): the drawing area. It draws the engine's list of shapes with Avalonia: a grey background, a 3-pixel pen like Duncan's screenshot, lines, circles, rectangles, triangles and text.
- **`BOOSEApp/MainWindow.cs`** (changed):
  - **Run** makes a new canvas, program and parser.
    - If there are **syntax errors**, it lists them all with line numbers in red, and **nothing runs**.
    - Otherwise it runs the program. If there's a **runtime error**, it shows it in red, along with whatever was drawn before the error.
    - If everything works, it says how many commands ran and how many shapes were drawn.
  - **Load...** opens a `.boose` file into the program box.
  - **Clear** empties the drawing area.
  - The app starts with Duncan's first example already typed in.
- **`ExamplePrograms/`**: Duncan's two BasicDrawing programs, unchanged, plus a short README that credits him.

I can't build Avalonia here (NuGet is blocked). Instead I compiled the window code against a stand-in for the Avalonia classes it uses: 0 errors. **Your Mac is the real test.**

## On your Mac

**1.** Download **`f1_part4.zip`**, then run these one at a time:
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f1_part4.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings**, then **38 tests passed**.
```
dotnet run --project BOOSEApp
```

**2.** Try these 4 things in the app, and take a **screenshot after each one**:

1. Click **Run**. You should see a **green circle** and a **red rectangle**.
2. Click **Load...**, go to `Desktop → ASEportfolio2026 → 02Assignment2_BOOSE_ProgrammingLanguage → ExamplePrograms → 1BasicDrawing`, open **`1unrestrictedDrawing.boose`**, then click **Run**. It should look like Duncan's picture: **two blue circles** and **a red rectangle**.
3. Replace the program with these 3 lines, then click **Run**:
   ```
   pen 255,0
   xmoveto 10,10
   circle 50
   ```
   You should see **2 syntax errors**, for lines 1 and 2, in red.
4. Replace the program with:
   ```
   moveto 100,100
   circle 40
   pen 256,0,0
   ```
   You should see a **runtime error on line 3** (invalid colour), with the circle still drawn.

Send me the 4 screenshots (and the build/test one if there's any problem). **Don't commit yet.** I want to see that it really draws before we commit and open the pull request.

[Attached: f1_part4.zip containing the files below]

--- BOOSEApp/CanvasView.cs ---
```csharp
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using BOOSE.Drawing;
using BooseCanvas = BOOSE.BOOSEarchitecture.Canvas;

namespace BOOSEApp
{
    /// <summary>
    /// Shows a BOOSE <see cref="BooseCanvas"/> on screen. The BOOSE library only keeps a list
    /// of shapes (see <see cref="BooseCanvas.getBitmap"/>); this control draws that list with
    /// Avalonia every time the window is painted.
    /// </summary>
    public class CanvasView : Control
    {
        /// <summary>Thickness of the pen in pixels.</summary>
        public const double PenThickness = 3;

        /// <summary>Font size used by the write command.</summary>
        public const double FontSize = 16;

        private BooseCanvas _canvas = new BooseCanvas();

        /// <summary>
        /// Creates the view with an empty canvas of the default size.
        /// </summary>
        public CanvasView()
        {
            ClipToBounds = true;
            Width = _canvas.Width;
            Height = _canvas.Height;
        }

        /// <summary>
        /// The BOOSE canvas to show. Setting it resizes the view and redraws it.
        /// </summary>
        public BooseCanvas BooseCanvas
        {
            get => _canvas;
            set
            {
                _canvas = value ?? new BooseCanvas();
                Width = _canvas.Width;
                Height = _canvas.Height;
                InvalidateVisual();
            }
        }

        /// <summary>
        /// Draws the background and then every shape, in the order the program drew them.
        /// </summary>
        /// <param name="context">The Avalonia drawing context.</param>
        public override void Render(DrawingContext context)
        {
            var area = new Rect(0, 0, _canvas.Width, _canvas.Height);
            context.DrawRectangle(new SolidColorBrush(ToColor(_canvas.BackgroundColour)), null, area);

            using (context.PushClip(area))
            {
                foreach (Shape shape in _canvas.Shapes)
                {
                    DrawShape(context, shape);
                }
            }
        }

        /// <summary>
        /// Draws one shape.
        /// </summary>
        /// <param name="context">The Avalonia drawing context.</param>
        /// <param name="shape">The shape to draw.</param>
        private static void DrawShape(DrawingContext context, Shape shape)
        {
            var brush = new SolidColorBrush(ToColor(shape.Colour));
            var pen = new Pen(brush, PenThickness);

            switch (shape)
            {
                case LineShape line:
                    context.DrawLine(pen, new Point(line.X1, line.Y1), new Point(line.X2, line.Y2));
                    break;

                case CircleShape circle:
                    context.DrawEllipse(circle.Filled ? brush : null, pen,
                        new Point(circle.CentreX, circle.CentreY), circle.Radius, circle.Radius);
                    break;

                case RectShape rect:
                    context.DrawRectangle(rect.Filled ? brush : null, pen,
                        new Rect(rect.X, rect.Y, rect.Width, rect.Height));
                    break;

                case TriangleShape tri:
                    var geometry = new StreamGeometry();
                    using (StreamGeometryContext g = geometry.Open())
                    {
                        g.BeginFigure(new Point(tri.X + (tri.Width / 2.0), tri.Y), false);
                        g.LineTo(new Point(tri.X, tri.Y + tri.Height));
                        g.LineTo(new Point(tri.X + tri.Width, tri.Y + tri.Height));
                        g.EndFigure(true);
                    }

                    context.DrawGeometry(null, pen, geometry);
                    break;

                case TextShape text:
                    var formatted = new FormattedText(text.Text, CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight, Typeface.Default, FontSize, brush);
                    context.DrawText(formatted, new Point(text.X, text.Y));
                    break;
            }
        }

        /// <summary>
        /// Converts a BOOSE colour to an Avalonia colour.
        /// </summary>
        /// <param name="colour">The BOOSE colour (each part 0-255).</param>
        /// <returns>The Avalonia colour.</returns>
        private static Color ToColor(Colour colour)
        {
            return Color.FromRgb((byte)colour.Red, (byte)colour.Green, (byte)colour.Blue);
        }
    }
}
```

--- BOOSEApp/MainWindow.cs ---
```csharp
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using BOOSE;
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BooseCanvas = BOOSE.BOOSEarchitecture.Canvas;

namespace BOOSEApp
{
    /// <summary>
    /// The main window: a text box for the BOOSE program, the drawing area,
    /// Run / Load / Clear buttons and a box for messages and errors.
    /// </summary>
    public class MainWindow : Window
    {
        /// <summary>The program shown when the app starts (Dr Mullier's first BasicDrawing example).</summary>
        public const string StartProgram =
            "*demonstrate BOOSE working with no commands that violate restrictions\n" +
            "moveto 100,100\n" +
            "pen 0,255,0\n" +
            "circle 50\n" +
            "pen 255,0,0\n" +
            "moveto 150,50\n" +
            "rect 50,100\n";

        private readonly TextBox _programBox;
        private readonly CanvasView _canvasView;
        private readonly TextBox _messagesBox;

        /// <summary>
        /// Builds the window and its controls.
        /// </summary>
        public MainWindow()
        {
            Title = "BOOSE - Kaushal Babu Yadav";
            Width = 1200;
            Height = 760;

            _programBox = new TextBox
            {
                AcceptsReturn = true,
                AcceptsTab = true,
                TextWrapping = TextWrapping.NoWrap,
                FontFamily = new FontFamily("Menlo"),
                Text = StartProgram,
                Margin = new Thickness(0, 0, 10, 0)
            };

            _canvasView = new CanvasView();
            var canvasBorder = new Border
            {
                Child = _canvasView,
                BorderBrush = Brushes.DimGray,
                BorderThickness = new Thickness(1),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            };

            var runButton = new Button { Content = "Run", Width = 100, HorizontalContentAlignment = HorizontalAlignment.Center };
            runButton.Click += OnRunClicked;
            var loadButton = new Button { Content = "Load...", Width = 100, HorizontalContentAlignment = HorizontalAlignment.Center };
            loadButton.Click += OnLoadClicked;
            var clearButton = new Button { Content = "Clear", Width = 100, HorizontalContentAlignment = HorizontalAlignment.Center };
            clearButton.Click += OnClearClicked;

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                Margin = new Thickness(0, 8, 0, 0)
            };
            buttons.Children.Add(runButton);
            buttons.Children.Add(loadButton);
            buttons.Children.Add(clearButton);

            _messagesBox = new TextBox
            {
                IsReadOnly = true,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Height = 140,
                Margin = new Thickness(0, 8, 0, 0),
                Text = AboutBOOSE.About()
            };

            var grid = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("*,Auto"),
                RowDefinitions = new RowDefinitions("*,Auto,Auto"),
                Margin = new Thickness(10)
            };

            Grid.SetRow(_programBox, 0);
            Grid.SetColumn(_programBox, 0);
            Grid.SetRow(canvasBorder, 0);
            Grid.SetColumn(canvasBorder, 1);
            Grid.SetRow(buttons, 1);
            Grid.SetColumn(buttons, 0);
            Grid.SetRow(_messagesBox, 2);
            Grid.SetColumn(_messagesBox, 0);
            Grid.SetColumnSpan(_messagesBox, 2);

            grid.Children.Add(_programBox);
            grid.Children.Add(canvasBorder);
            grid.Children.Add(buttons);
            grid.Children.Add(_messagesBox);

            Content = grid;
        }

        /// <summary>
        /// Compiles and runs the program in the text box. Syntax errors (a
        /// <see cref="ParserException"/>) are all listed and nothing runs; otherwise the
        /// program runs and any run-time error (a <see cref="BOOSEException"/>) is shown,
        /// with whatever was drawn before it.
        /// </summary>
        /// <param name="sender">The Run button.</param>
        /// <param name="e">Event details (not used).</param>
        private void OnRunClicked(object? sender, RoutedEventArgs e)
        {
            var canvas = new BooseCanvas();
            var program = new StoredProgram(canvas);
            var parser = new Parser(new CommandFactory(), program);

            try
            {
                parser.ParseProgram(_programBox.Text ?? string.Empty);
            }
            catch (ParserException ex)
            {
                _canvasView.BooseCanvas = canvas;
                ShowMessage($"Syntax errors ({parser.Errors.Count}) - the program was not run:\n{ex.Message}", true);
                return;
            }

            try
            {
                program.Run();
                ShowMessage($"Program ran successfully: {program.Count} commands, {canvas.Shapes.Count} shapes drawn.", false);
            }
            catch (BOOSEException ex)
            {
                ShowMessage(ex.Message, true);
            }
            catch (Exception ex)
            {
                ShowMessage($"Unexpected error: {ex.Message}", true);
            }

            _canvasView.BooseCanvas = canvas;
        }

        /// <summary>
        /// Lets the user pick a .boose file and puts its text in the program box.
        /// </summary>
        /// <param name="sender">The Load button.</param>
        /// <param name="e">Event details (not used).</param>
        private async void OnLoadClicked(object? sender, RoutedEventArgs e)
        {
            try
            {
                var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "Open a BOOSE program",
                    AllowMultiple = false,
                    FileTypeFilter = new[]
                    {
                        new FilePickerFileType("BOOSE programs") { Patterns = new[] { "*.boose", "*.txt" } }
                    }
                });

                if (files.Count == 0)
                {
                    return;
                }

                await using Stream stream = await files[0].OpenReadAsync();
                using var reader = new StreamReader(stream);
                _programBox.Text = await reader.ReadToEndAsync();
                ShowMessage($"Loaded {files[0].Name}. Click Run to run it.", false);
            }
            catch (Exception ex)
            {
                ShowMessage($"Could not load the file: {ex.Message}", true);
            }
        }

        /// <summary>
        /// Clears the drawing area and the messages (the program text is kept).
        /// </summary>
        /// <param name="sender">The Clear button.</param>
        /// <param name="e">Event details (not used).</param>
        private void OnClearClicked(object? sender, RoutedEventArgs e)
        {
            _canvasView.BooseCanvas = new BooseCanvas();
            ShowMessage(AboutBOOSE.About(), false);
        }

        /// <summary>
        /// Shows a message in the bottom box, in red for errors.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="isError">True for an error.</param>
        private void ShowMessage(string message, bool isError)
        {
            _messagesBox.Text = message;
            _messagesBox.Foreground = isError ? Brushes.DarkRed : Brushes.Black;
        }
    }
}
```

--- ExamplePrograms/README.md ---
```markdown
# BOOSE example programs

These are Dr Duncan Mullier's example BOOSE programs, copied unchanged from
https://github.com/dmullier/BOOSE-Docs (folder `BOOSEexamplePrograms`), so they can be opened with the
**Load...** button in BOOSEApp. More folders are added with each feature.

| Folder | Feature |
|---|---|
| `1BasicDrawing` | Feature 1 – basic drawing commands |
```

--- ExamplePrograms/1BasicDrawing/1restrictedDrawing.boose ---
```text
*demonstrate BOOSE working with no commands that violate restrictions
moveto 100,100
pen 0,255,0
circle 50
pen 255,0,0
moveto 150,50
rect 50,100
```

--- ExamplePrograms/1BasicDrawing/1unrestrictedDrawing.boose ---
```text
*to run this program you will need to replace several drawing methods and facilities.
moveto 100,150
pen 0,0,255
circle 150
pen 255,0,0
moveto 150,50
rect 150,100
moveto 150,200
pen 0,0,255
circle 150
pen 255,0,0
moveto 150,50
rect 150,100
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `CanvasView` is an Avalonia `Control`. Its `BooseCanvas` property holds the BOOSE canvas; setting it resizes the control to the canvas size and calls `InvalidateVisual()` so it is redrawn. `Render()` fills the background with the canvas background colour, clips to the canvas area, then draws each `Shape` with a `switch` on its type: `DrawLine` for lines, `DrawEllipse` for circles (centre and radius), `DrawRectangle`, a `StreamGeometry` for triangles, and `FormattedText` for text. The pen is 3 pixels wide, and `ToColor()` converts the BOOSE `Colour` into an Avalonia `Color`.
- `MainWindow.OnRunClicked()` makes a new Canvas, StoredProgram and Parser for every run, so nothing is left over from the last run. It calls `ParseProgram()` first; a `ParserException` means syntax errors, so they are listed and the program is not run. Otherwise it calls `Run()`; a `BOOSEException` is a run-time error and is shown in red, and the shapes drawn before the error are still shown. A general `Exception` catch shows any unexpected error instead of crashing the app.
- `OnLoadClicked()` uses Avalonia's `StorageProvider.OpenFilePickerAsync()` to choose a `.boose` file and reads it into the program box. `OnClearClicked()` shows an empty canvas.
- The `BooseCanvas` alias (`using BooseCanvas = BOOSE.BOOSEarchitecture.Canvas`) is needed because Avalonia also has a class called `Canvas`.

**Critique (drafted with AI help, checked and edited by me):** The AI could not build or run the real app, so it said clearly that my Mac was the real test and asked for 4 test screenshots before committing. The stand-in only proves that the AI's own code is consistent, not that the Avalonia methods exist exactly as used. All 4 tests passed on my Mac (Entries 22–27), so in this case they did.

**Commit:** Feature 1 part 4 (see Entry 27).

---

### Entry 22 – 2026-12-21 12:53 – Branch: `feature1-basic-drawing-commands` (no code)

**Prompt:**
```
HERE
```
[Screenshots: the BOOSE app after clicking Run on the start-up program – a green circle and a red rectangle, message "Program ran successfully: 6 commands, 2 shapes drawn."; the terminal showing dotnet build with no warnings and dotnet test 38/38]

**AI response (full):**
````
Test 1 works:
- **App:** the green circle and the red rectangle are both in the right place.
- **Message:** "Program ran successfully: 6 commands, 2 shapes drawn."
- **Build and tests:** no warnings, and 38 out of 38 tests passed.

The app is still open, so please do the other 3 tests and send a screenshot after each one.

**Test 2:** Click **Load...** and go to **Desktop → ASEportfolio2026 → 02Assignment2_BOOSE_ProgrammingLanguage → ExamplePrograms → 1BasicDrawing**. Open **`1unrestrictedDrawing.boose`**, then click **Run**.
You should see two blue circles and a red rectangle.

**Test 3:** Click in the program box and press **Cmd + A** to select everything. Then type these 3 lines and click **Run**:
```
pen 255,0
xmoveto 10,10
circle 50
```
You should see **2 syntax errors** in red, for lines 1 and 2.

**Test 4:** Press **Cmd + A** again, type these 3 lines and click **Run**:
```
moveto 100,100
circle 40
pen 256,0,0
```
You should see a red **runtime error on line 3**, with the circle still drawn.
````

**Critique (drafted with AI help, checked and edited by me):** No issues: test 1 confirms that the real Avalonia app builds and draws on my Mac.

---

### Entry 23 – 2026-12-21 12:55 – Branch: `feature1-basic-drawing-commands` (no code)

**Prompt:**
```
I DONT UNDERSTAND TEST 2!!??
```


**AI response (full):**
````
Test 2 checks that the **Load...** button can open one of Duncan's example files. Here it is step by step:

1. In the BOOSE window, click the **Load...** button, under the program box, next to **Run**.
2. A window opens so you can choose a file, just like opening any document on your Mac.
3. On the left side of that window, click **Desktop**.
4. Double-click these folders, one after the other:
   - **ASEportfolio2026**
   - **02Assignment2_BOOSE_ProgrammingLanguage**
   - **ExamplePrograms**
   - **1BasicDrawing**
5. You'll see 2 files. Click **`1unrestrictedDrawing.boose`** once, then click **Open**.
6. The program box now shows Duncan's program. It starts with `*to run this program...`.
7. Click **Run**.

You should see **two blue circles** and **a red rectangle**.

Take a screenshot and send it to me. If anything looks different from what I describe, send a screenshot of where you are and I'll tell you the next click.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. My first instructions packed too much into one line, and the step-by-step version was clearer.

---

### Entry 24 – 2026-12-21 12:57 – Branch: `feature1-basic-drawing-commands` (no code)

**Prompt:**
```
THIS ONE?
```
[Screenshot: the BOOSE app with an empty drawing area, the start-up program still in the box, and the message "BOOSE compiler and runtime v0.1 by Kaushal Babu Yadav"]

**AI response (full):**
````
Not yet. This screen shows what the **Clear** button does: the drawing area is empty and the bottom box shows the version line again. The program box still has the first example (`*demonstrate BOOSE...`), so nothing has been loaded yet.

Try this:

1. Click the **middle** button, **Load...**. (Clear is the one on the right.)
2. A file window should open over the BOOSE window. If it doesn't appear, check whether it opened **behind** the BOOSE window.
3. In that file window, click **Desktop** on the left. Then double-click **ASEportfolio2026** → **02Assignment2_BOOSE_ProgrammingLanguage** → **ExamplePrograms** → **1BasicDrawing**.
4. Click **`1unrestrictedDrawing.boose`**, then click **Open**.
5. The first line in the program box should now be `*to run this program you will need...`. Click **Run**.

If no file window opens at all after clicking **Load...**, tell me. I'll know the button has a problem on the Mac, and I'll fix it.
````

**Critique (drafted with AI help, checked and edited by me):** Useful: the AI recognised from the message in the box that I had pressed Clear, not Load, and did not assume the Load button was broken.

---

### Entry 25 – 2026-12-21 12:58 – Branch: `feature1-basic-drawing-commands` (no code)

**Prompt:**
```
HERE
```
[Screenshot: 1unrestrictedDrawing.boose loaded and run – two blue circles (the first one cut off at the top and left edges) and a red rectangle; message "Program ran successfully: 12 commands, 4 shapes drawn."]

**AI response (full):**
````
Test 2 passed. The output matches Duncan's picture:
- **Shapes:** two blue circles and a red rectangle, in the same places.
- **Edges:** the first circle runs off the top and left edges, just like in his picture.
- **Message:** "Program ran successfully: 12 commands, 4 shapes drawn." That's 4 shapes because the program draws the rectangle twice in the same place.

So the **Load...** button works too.

**Test 3:** click in the program box, press **Cmd + A**, and type these 3 lines:
```
pen 255,0
xmoveto 10,10
circle 50
```
Click **Run**. You should see **2 syntax errors** in red, for lines 1 and 2. 📸 Take a screenshot.

**Test 4:** click in the program box, press **Cmd + A**, and type these 3 lines:
```
moveto 100,100
circle 40
pen 256,0,0
```
Click **Run**. You should see a red **runtime error on line 3**, with the circle still drawn. 📸 Take a screenshot.

Send me both screenshots.
````

**Critique (drafted with AI help, checked and edited by me):** No issues: my app draws the same picture as Dr Mullier's screenshot of 1unrestrictedDrawing.png.

---

### Entry 26 – 2026-12-21 12:59 – Branch: `feature1-basic-drawing-commands` (no code)

**Prompt:**
```
HERE
```
[Screenshot: the three test lines were added after the 13 lines of the example program instead of replacing it; message in red: "Syntax errors (2) - the program was not run: / Line 14: Invalid number of parameters in pen, should have 3 parameters but has 2 / Line 15: No such command \"xmoveto\""; the drawing area is empty]

**AI response (full):**
````
Test 3 passed, and it's actually a better test than I planned. The 3 lines were added **after** Duncan's program, so they became lines 14, 15 and 16, and the app still got everything right:
- **Errors:** "Syntax errors (2) – the program was not run".
- **Line numbers:** line 14 is `pen` with 2 parameters instead of 3, and line 15 is `No such command "xmoveto"`, both reported correctly.
- **Nothing ran:** the drawing area is empty, even though lines 1–13 were fine. That's the right behaviour: it checks the whole program first.

**Test 4:** this time, empty the box first:
1. Click inside the program box.
2. Press **Cmd + A** (everything turns blue), then press **Delete** (⌫). The box should now be empty.
3. Type these 3 lines:
   ```
   moveto 100,100
   circle 40
   pen 256,0,0
   ```
4. Click **Run**.

You should see a red **runtime error on line 3** (invalid colour), with **the black circle still drawn**.

📸 Send me the screenshot.
````

**Critique (drafted with AI help, checked and edited by me):** My mistake: Cmd+A did not select the text before I typed, so my lines were added to the end. The result still showed that line numbers are correct and that nothing runs when there is a syntax error anywhere in the program.

---

### Entry 27 – 2026-12-21 13:00 – Branch: `feature1-basic-drawing-commands` (no code)

**Prompt:**
```
HERE
```
[Screenshot: program "moveto 100,100 / circle 40 / pen 256,0,0" – a black circle is drawn; message in red: "Runtime error on line 3 (pen 256,0,0): Invalid colour 256,0,0: each value must be from 0 to 255"]

**AI response (full):**
````
All 4 tests pass:
- **Test 4:** the black circle was drawn, and the run then stopped at line 3 with "**Runtime error on line 3 (pen 256,0,0): Invalid colour 256,0,0: each value must be from 0 to 255**", in red.

That's exactly how Duncan's version behaves. Next I'll write the log entries for this testing session (Entries 21–27) so you can commit part 4.

[Attached: log_entries_21_27.md]

The rest of this reply gave me the commit steps for part 4: close the app, add log_entries_21_27.md to the log and check there are 28 headings, check with `git add --dry-run . | wc -l` that 6 files will be committed, then commit "Feature 1 part 4: app draws BOOSE programs (CanvasView, Run with syntax and runtime errors, Load and Clear) and BasicDrawing example programs" and push.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. All four app tests passed on my Mac: drawing, loading a file, syntax errors (all listed, nothing run) and a runtime error (shapes before the error kept).

**Commit:** Feature 1 part 4: app draws BOOSE programs (CanvasView, Run with syntax and runtime errors, Load and Clear) and BasicDrawing example programs

---

### Entry 28 – 2026-12-21 13:03 – Branch: `feature1-basic-drawing-commands (no code)`

**Prompt:**
```
HERE
```
[Screenshot: grep count 28; dry run 6; git commit "Feature 1 part 4…" (6 files changed, 971 insertions, 37 deletions); git push "22ad954..9e16f62"]
**AI actions:** The AI fetched my repo (read-only) and checked commit 9e16f62: the 5 files are identical to its copies, the log has 28 headings, and the branch is 4 commits ahead of main.

**AI response (full):**
````
Part 4 is on GitHub. I checked it read-only:
- **Commit:** `9e16f62`, with all 5 files identical to mine.
- **AI log:** 28 headings.
- **Branch:** `feature1-basic-drawing-commands` now has 4 commits on top of main (50 files in total).

**Now the pull request for Feature 1.** Please stop at step 7 and send me a screenshot. In Component 1 the two message boxes got swapped every time, so I want to check them before you merge.

1. Open this page in your browser:
   **https://github.com/KaushalBabuYadav/ASEportfolio2026/compare/main...feature1-basic-drawing-commands**
2. At the top it should say **base: main ← compare: feature1-basic-drawing-commands**, with a green "**Able to merge**" message.
3. Click the green **Create pull request** button.
4. In the **Title** box, delete what's there and type:
   ```
   Feature 1 Basic Drawing Commands
   ```
5. In the big **Description** box, paste this:
   ```
   Feature 1: BOOSE basic drawing commands.
   - Part 1: BOOSE interfaces and exceptions, core engine (Command, StoredProgram, Parser, CommandFactory, Canvas)
   - Part 2: moveto, drawto + pen position unit tests
   - Part 3: circle, rect, pen/pencolour, write + multi-line program tests
   - Part 4: app draws programs, shows syntax and runtime errors, Load and Clear, BasicDrawing examples
   38 unit tests pass. Both BasicDrawing example programs run.
   ```
6. Click **Create pull request** (the green button under the boxes).
7. On the next page, click the green **Merge pull request** button. **Two boxes appear. STOP here: don't click "Confirm merge" yet.**

📸 Send me a screenshot of those two boxes. I'll tell you exactly what goes in each one.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked the commit on GitHub before starting the pull request.

---

### Entry 29 – 2026-12-21 13:05 – Branch: `feature1-basic-drawing-commands (no code)`

**Prompt:**
```
HERE
```
[Screenshot: GitHub "Comparing changes" – base: main ← compare: feature1-basic-drawing-commands, "Able to merge", 4 commits, 50 files changed]

**AI response (full):**
````
This page is correct:
- **Branches:** base main ← compare feature1-basic-drawing-commands.
- **Able to merge:** yes.
- **Content:** 4 commits, 50 files changed.

Now:

1. Click the green **Create pull request** button (on the right).
2. A form opens. In the **Title** box at the top, delete what's there and type:
   ```
   Feature 1 Basic Drawing Commands
   ```
3. Click in the big box below it (**Add a description**) and paste this:
   ```
   Feature 1: BOOSE basic drawing commands.
   - Part 1: BOOSE interfaces and exceptions, core engine (Command, StoredProgram, Parser, CommandFactory, Canvas)
   - Part 2: moveto, drawto + pen position unit tests
   - Part 3: circle, rect, pen/pencolour, write + multi-line program tests
   - Part 4: app draws programs, shows syntax and runtime errors, Load and Clear, BasicDrawing examples
   38 unit tests pass. Both BasicDrawing example programs run.
   ```
4. 📸 Take a screenshot **before** clicking the green **Create pull request** button under the boxes, so I can check the title.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 30 – 2026-12-21 13:05 – Branch: `feature1-basic-drawing-commands (no code)`

**Prompt:**
```
HERE
```
[Screenshot: "Open a pull request" form with the title "Feature 1 Basic Drawing Commands" and the description filled in]

**AI response (full):**
````
The title and the description are both correct.

1. Click the green **Create pull request** button at the bottom right. Click the main part of the button, not the small arrow ▾ next to it.
2. The pull request page opens. Scroll down until you see the green **Merge pull request** button, and click it.
3. Two boxes appear: a short one at the top and a bigger one below it.

**STOP there. Don't click "Confirm merge" yet.** 📸 Send me a screenshot of the two boxes.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The warning about the small arrow matters, because it can change the pull request into a draft.

---

### Entry 31 – 2026-12-21 13:06 – Branch: `feature1-basic-drawing-commands (no code)`

**Prompt:**
```
HERE
```
[Screenshot: pull request #5 merge form – Commit message "Merge pull request #5 from KaushalBabuYadav/feature1-basic-drawing-commands", Extended description "Feature 1 Basic Drawing Commands"]

**AI response (full):**
````
Pull request **#5** is open. These are the same two boxes as in Component 1. The top box is the one that becomes the merge message, so it needs your feature name. Swap them:

1. Click in the top box (**Commit message**), select everything (**Cmd + A**), and type:
   ```
   Feature 1 Basic Drawing Commands
   ```
2. Click in the big box (**Extended description**), select everything (**Cmd + A**), and type:
   ```
   Merge pull request #5 from KaushalBabuYadav/feature1-basic-drawing-commands
   ```
3. Check the boxes again:
   - The top box should say **Feature 1 Basic Drawing Commands**.
   - The big box should say **Merge pull request #5 from…**
4. Click **Confirm merge**.

The page should turn purple and say **Merged**. 📸 Send me a screenshot, and I'll check `main` on GitHub.
````

**Critique (drafted with AI help, checked and edited by me):** Useful: the same box order caused problems in all four Component 1 merges, and checking it before confirming means the merge commit on main has the feature title.

---

### Entry 32 – 2026-12-21 13:08 – Branch: `main (no code)`

**Prompt:**
```
HERE
```
[Screenshot: pull request #5 "Merged" – KaushalBabuYadav merged commit 46a6736 into main; "Pull request successfully merged and closed" with a Delete branch button]
**AI actions:** The AI fetched my repo (read-only): main = 46a6736 "Feature 1 Basic Drawing Commands" with the body "Merge pull request #5 from KaushalBabuYadav/feature1-basic-drawing-commands", and `git diff origin/main origin/feature1-basic-drawing-commands` is empty.

**AI response (full):**
````
**Feature 1 is finished and merged.** I've checked `main` on GitHub, read-only:
- **Merge commit:** `46a6736`. Its message is **"Feature 1 Basic Drawing Commands"**, with "Merge pull request #5 from KaushalBabuYadav/feature1-basic-drawing-commands" underneath, so the boxes were the right way round this time.
- **Contents:** `main` now contains exactly what was on the feature branch.

**Don't click "Delete branch".** We kept every branch in Component 1, and the branches show your history.

**Where you are now:**

| Part | Status |
|---|---|
| Step 0: setup | ✅ |
| **Feature 1: drawing commands** | ✅ merged (PR #5), 38 tests |
| Feature 2: variables (`int`, `real`, expressions, `write "£" + y`, arrays) | next |
| Feature 3: `if`, `while`, `for` | |
| Feature 4: methods | |
| Feature 5: extra feature | |
| Docs website, README, demo, hand-in | |

The log entries for the pull request steps (Entries 28–32) will go into the first Feature 2 commit.

You've done a lot today. Do you want to start **Feature 2** now, or take a break? Just say **"start feature 2"** when you're ready. Everything is saved in the handover note in your ASE project.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked the merge commit message and that main has exactly the same files as the feature branch.

---

### Entry 33 – 2026-12-21 13:09 – Branch: `main (no code)`

**Prompt:**
```
I NEED BREAK!
```


**AI response (full):**
````
That's a good point to stop. Everything is saved:
- **GitHub:** Feature 1 is merged into `main` (commit `46a6736`), and every branch is kept.
- **Your project:** the handover note in your ASE project says exactly where we stopped and what comes next.
- **Your Mac:** there's nothing left to commit, so you can close VS Code and the BOOSE app.

When you're back, just say **"start feature 2"**. I'll check GitHub first, then we'll begin with variables (`int`, `real`, expressions and `write "£" + y`).

You have two weeks until the 5 January deadline, and Feature 1 is already done.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 34 – 2026-12-22 12:36 – Branch: `feature2-boose-variables`

**Prompt:**
```
start feature 2
```

**AI actions:** The AI checked my repo (read-only; main still at 46a6736) and its own workspace, chose the branch name feature2-boose-variables because Component 1 already has feature2-visualising-star-chart, and read Dr Mullier's six 2Variables example programs, his three screenshots (1unrestrictedInts.png, 2unrestrictedReals.png, 3unrestrictedArrays.png) and the variables, arrays and expressions sections of the BOOSE guide. It wrote the expression engine, connected it to StoredProgram, Command and Write, built the library (0 warnings) and ran all tests against its stand-in for MSTest. One Feature 1 test failed (see the critique), it fixed its code, and then 49 of 49 passed.

**AI response (full):**
````
Everything is as we left it: `main` is at `46a6736`, and my workspace still has all the files. Component 1 already used names like `feature2-...`, so the new branch will be called `feature2-boose-variables`.

I've read all 6 of Duncan's Variables examples and his 3 screenshots. They show exactly what's needed:
- **Ints:** `int radius = 50`, `int width`, `width = 2*radius`, `pen colour,0,0`, `circle radius`.
- **Reals:** `write length * width` shows **155.0**, and `2 * pi * radius` shows **174.044086**. So reals always show a decimal point.
- **Arrays:** `array int nums 10`, `poke nums 5 = 99`, `peek x = nums 5`, then `write "£"+y` shows **£99.99**.

**Feature 2 in 3 parts:**
1. **The expression engine** (this part). It works out things like `2 * pi * radius` and `"£" + y`.
2. `int`, `real`, and assignment (`width = 2*radius`).
3. Arrays (`array`, `poke`, `peek`), plus Duncan's 6 Variables examples.

**Part 1** (`f2_part1.zip`, 12 files)
- **New folder `BOOSE/Expressions`:**
  - The **tokenizer** splits `2*pi*radius` into pieces.
  - The **parser** builds a tree that gets the order right (`*` before `+`, brackets first).
  - The **tree nodes** work out the answer. This is the **Interpreter design pattern**, a third pattern for the marks.
  - **`BooseValue`** holds the result (int, real, text or true/false). It also formats reals like Duncan's: `155.0`, `174.044086`.
- **New exception `ExpressionException`**, added under Duncan's `StoredProgramException`. He said in the video that we can add to his exception classes.
- **`StoredProgram`:**
  - `EvaluateExpression` now really works out expressions, and each expression is only parsed once.
  - `ValidateExpression` checks, before running, that every variable used has been declared. That makes an undeclared variable a **syntax error**.
- **`Command` and `Write`:** every number parameter, and `write`, now accepts an expression. For example, `circle 10 * 5` and `write "£" + 99.99` work.
- **Tests:** 11 new (`ExpressionTests` plus additions to `WriteTests` and `CircleTests`), 49 in total.

**I caught one mistake of mine before sending.** I had changed a missing variable to throw `VarException`, and one of the Feature 1 tests failed. Duncan's `IStoredProgram` says `GetVarValue` must throw a **StoredProgramException**, so I fixed my code to follow his interface. The test stays as it was.

Here the build has 0 warnings and **49 tests pass**.

## On your Mac

**1.** Make the new branch from `main`. Run these one at a time:
```
cd ~/Desktop/ASEportfolio2026
```
```
git checkout main
```
```
git pull
```
```
git checkout -b feature2-boose-variables
```

**2.** Download `f2_part1.zip` and `log_entries_28_34.md`, then run:
```
unzip -o ~/Downloads/f2_part1.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings** and **total: 49, failed: 0, succeeded: 49**.

**3.** If that's what you see:
```
cd ~/Desktop/ASEportfolio2026
```
```
cat ~/Downloads/log_entries_28_34.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
This must print **35**.
```
git add --dry-run . | wc -l
```
This must print **13**: the 12 files plus the log.

**4.** If both numbers are right:
```
git add .
```
```
git commit -m "Feature 2 part 1: expression engine (tokenizer, parser, Interpreter pattern), ExpressionException, expressions in commands and write"
```
```
git push -u origin feature2-boose-variables
```

If anything is different, **stop** and send me a screenshot. Otherwise, send a screenshot of the test summary and the push.

[Attached: f2_part1.zip containing the files below, and log_entries_28_34.md]

--- BOOSE/Exceptions/ExpressionException.cs ---
```csharp
namespace BOOSE.Exceptions
{
    /// <summary>
    /// Thrown when an expression is wrong, e.g. "2 +" (nothing after the +), a missing ")",
    /// dividing by zero, or adding a number to true/false.
    /// Added to the BOOSE exception hierarchy for Feature 2; it extends <see cref="StoredProgramException"/>
    /// because working out expressions is the stored program's job.
    /// </summary>
    /// <seealso cref="StoredProgramException" />
    public class ExpressionException : StoredProgramException
    {
        /// <summary>
        /// Creates a new ExpressionException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public ExpressionException(string msg) : base(msg)
        {
        }
    }
}
```

--- BOOSE/Expressions/BooseValue.cs ---
```csharp
using System.Globalization;
using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>The kinds of value a BOOSE expression can produce.</summary>
    public enum ValueKind
    {
        /// <summary>A whole number (int).</summary>
        Int,

        /// <summary>A number with a decimal part (real).</summary>
        Real,

        /// <summary>Text, e.g. "£".</summary>
        Text,

        /// <summary>true or false, from a comparison such as x &lt; 10.</summary>
        Bool
    }

    /// <summary>
    /// The result of working out a BOOSE expression: an int, a real, some text or true/false.
    /// </summary>
    public readonly struct BooseValue : IEquatable<BooseValue>
    {
        private readonly int intValue;
        private readonly double realValue;
        private readonly string? textValue;
        private readonly bool boolValue;

        private BooseValue(ValueKind kind, int i, double d, string? s, bool b)
        {
            Kind = kind;
            intValue = i;
            realValue = d;
            textValue = s;
            boolValue = b;
        }

        /// <summary>What kind of value this is.</summary>
        public ValueKind Kind { get; }

        /// <summary>True for an int or a real.</summary>
        public bool IsNumber => Kind == ValueKind.Int || Kind == ValueKind.Real;

        /// <summary>Makes an int value.</summary>
        /// <param name="value">The whole number.</param>
        /// <returns>The value.</returns>
        public static BooseValue FromInt(int value) => new BooseValue(ValueKind.Int, value, 0, null, false);

        /// <summary>Makes a real value.</summary>
        /// <param name="value">The number.</param>
        /// <returns>The value.</returns>
        public static BooseValue FromReal(double value) => new BooseValue(ValueKind.Real, 0, value, null, false);

        /// <summary>Makes a text value.</summary>
        /// <param name="value">The text.</param>
        /// <returns>The value.</returns>
        public static BooseValue FromText(string value) => new BooseValue(ValueKind.Text, 0, 0, value ?? string.Empty, false);

        /// <summary>Makes a true/false value.</summary>
        /// <param name="value">true or false.</param>
        /// <returns>The value.</returns>
        public static BooseValue FromBool(bool value) => new BooseValue(ValueKind.Bool, 0, 0, null, value);

        /// <summary>
        /// Converts a stored variable value (an int or a double) into a BooseValue.
        /// </summary>
        /// <param name="value">The stored value.</param>
        /// <returns>The BooseValue.</returns>
        /// <exception cref="ExpressionException">Thrown for any other type.</exception>
        public static BooseValue FromObject(object? value)
        {
            return value switch
            {
                int i => FromInt(i),
                double d => FromReal(d),
                string s => FromText(s),
                bool b => FromBool(b),
                _ => throw new ExpressionException($"A value of type {value?.GetType().Name ?? "null"} cannot be used in an expression")
            };
        }

        /// <summary>
        /// The value as a double. Works for ints and reals.
        /// </summary>
        /// <returns>The number.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is not a number.</exception>
        public double AsReal()
        {
            return Kind switch
            {
                ValueKind.Int => intValue,
                ValueKind.Real => realValue,
                _ => throw new ExpressionException($"{Describe()} is not a number")
            };
        }

        /// <summary>
        /// The value as a whole number. A real is cut down to its whole part (7.9 becomes 7).
        /// </summary>
        /// <returns>The whole number.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is not a number or is too big for an int.</exception>
        public int AsInt()
        {
            if (Kind == ValueKind.Int)
            {
                return intValue;
            }

            double d = AsReal();
            if (double.IsNaN(d) || d > int.MaxValue || d < int.MinValue)
            {
                throw new ExpressionException($"{Describe()} is too big for an int");
            }

            return (int)d;
        }

        /// <summary>
        /// The value as true/false.
        /// </summary>
        /// <returns>The boolean.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is not true/false.</exception>
        public bool AsBool()
        {
            if (Kind != ValueKind.Bool)
            {
                throw new ExpressionException($"{Describe()} is not true or false");
            }

            return boolValue;
        }

        /// <summary>
        /// The value as BOOSE shows it: ints as they are (50), reals always with a decimal
        /// point and at most 10 decimal places (155.0, 174.044086), text as it is, and true/false.
        /// </summary>
        /// <returns>The text form.</returns>
        public override string ToString()
        {
            return Kind switch
            {
                ValueKind.Int => intValue.ToString(CultureInfo.InvariantCulture),
                ValueKind.Real => FormatReal(realValue),
                ValueKind.Text => textValue ?? string.Empty,
                _ => boolValue ? "true" : "false"
            };
        }

        /// <summary>
        /// Formats a real so that it always has a decimal point, e.g. 155 → "155.0", 99.99 → "99.99".
        /// </summary>
        /// <param name="value">The number.</param>
        /// <returns>The formatted number.</returns>
        public static string FormatReal(double value)
        {
            return value.ToString("0.0#########", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Checks whether two values are the same kind and the same value.
        /// </summary>
        /// <param name="other">The other value.</param>
        /// <returns>True if they are equal.</returns>
        public bool Equals(BooseValue other)
        {
            return Kind == other.Kind && ToString() == other.ToString();
        }

        /// <summary>
        /// Checks whether an object is an equal BooseValue.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns>True if equal.</returns>
        public override bool Equals(object? obj) => obj is BooseValue other && Equals(other);

        /// <summary>
        /// Hash code based on the kind and the text form.
        /// </summary>
        /// <returns>The hash code.</returns>
        public override int GetHashCode() => HashCode.Combine(Kind, ToString());

        /// <summary>Describes the value for error messages, e.g. "the text \"£\"".</summary>
        /// <returns>The description.</returns>
        private string Describe()
        {
            return Kind == ValueKind.Text ? $"the text \"{textValue}\"" : $"the value {ToString()}";
        }
    }
}
```

--- BOOSE/Expressions/Token.cs ---
```csharp
using System.Globalization;
using System.Text;
using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>The kinds of token in a BOOSE expression.</summary>
    public enum TokenType
    {
        /// <summary>A number such as 50 or 15.5.</summary>
        Number,

        /// <summary>Text in double quotes, such as "£".</summary>
        Text,

        /// <summary>A variable name such as radius.</summary>
        Name,

        /// <summary>An operator such as + or &lt;=.</summary>
        Operator,

        /// <summary>An opening bracket.</summary>
        LeftBracket,

        /// <summary>A closing bracket.</summary>
        RightBracket,

        /// <summary>The end of the expression.</summary>
        End
    }

    /// <summary>
    /// One piece of an expression: a number, some text, a name, an operator or a bracket.
    /// </summary>
    /// <param name="Type">What kind of token it is.</param>
    /// <param name="Text">The characters of the token as written.</param>
    public readonly record struct Token(TokenType Type, string Text);

    /// <summary>
    /// Splits an expression such as 2*pi*radius into tokens: 2, *, pi, *, radius.
    /// </summary>
    public static class Tokenizer
    {
        private static readonly string[] TwoCharOperators = { "<=", ">=", "==", "!=", "<>", "&&", "||" };
        private const string OneCharOperators = "+-*/%<>=!";

        /// <summary>
        /// Splits the expression into tokens, ending with an <see cref="TokenType.End"/> token.
        /// </summary>
        /// <param name="expression">The expression, e.g. "\"£\" + y".</param>
        /// <returns>The tokens.</returns>
        /// <exception cref="ExpressionException">Thrown for a character that cannot be used, or text with no closing quote.</exception>
        public static List<Token> Tokenize(string expression)
        {
            var tokens = new List<Token>();
            string s = expression ?? string.Empty;
            int i = 0;

            while (i < s.Length)
            {
                char c = s[i];

                if (char.IsWhiteSpace(c))
                {
                    i++;
                }
                else if (char.IsDigit(c) || (c == '.' && i + 1 < s.Length && char.IsDigit(s[i + 1])))
                {
                    int start = i;
                    while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.'))
                    {
                        i++;
                    }

                    string number = s.Substring(start, i - start);
                    if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                    {
                        throw new ExpressionException($"\"{number}\" is not a valid number");
                    }

                    tokens.Add(new Token(TokenType.Number, number));
                }
                else if (char.IsLetter(c) || c == '_')
                {
                    int start = i;
                    while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '_'))
                    {
                        i++;
                    }

                    tokens.Add(new Token(TokenType.Name, s.Substring(start, i - start)));
                }
                else if (c == '"')
                {
                    int end = s.IndexOf('"', i + 1);
                    if (end < 0)
                    {
                        throw new ExpressionException("Text is missing its closing \"");
                    }

                    tokens.Add(new Token(TokenType.Text, s.Substring(i + 1, end - i - 1)));
                    i = end + 1;
                }
                else if (c == '(')
                {
                    tokens.Add(new Token(TokenType.LeftBracket, "("));
                    i++;
                }
                else if (c == ')')
                {
                    tokens.Add(new Token(TokenType.RightBracket, ")"));
                    i++;
                }
                else
                {
                    string? two = i + 1 < s.Length ? s.Substring(i, 2) : null;
                    if (two != null && TwoCharOperators.Contains(two))
                    {
                        tokens.Add(new Token(TokenType.Operator, two));
                        i += 2;
                    }
                    else if (OneCharOperators.Contains(c))
                    {
                        tokens.Add(new Token(TokenType.Operator, c.ToString()));
                        i++;
                    }
                    else
                    {
                        throw new ExpressionException($"The character '{c}' cannot be used in an expression");
                    }
                }
            }

            tokens.Add(new Token(TokenType.End, string.Empty));
            return tokens;
        }
    }
}
```

--- BOOSE/Expressions/ExpressionNodes.cs ---
```csharp
using System.Globalization;
using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>
    /// A part of a parsed expression (the Interpreter design pattern: each kind of part
    /// knows how to work out its own value). For example, 2 * radius becomes a
    /// <see cref="BinaryNode"/> with a <see cref="NumberNode"/> on the left and a
    /// <see cref="VariableNode"/> on the right.
    /// </summary>
    public abstract class ExpressionNode
    {
        /// <summary>
        /// Works out the value of this part of the expression.
        /// </summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The value.</returns>
        public abstract BooseValue Evaluate(Func<string, BooseValue> lookup);

        /// <summary>
        /// Adds the names of all variables used in this part to the list.
        /// </summary>
        /// <param name="names">The list to add to.</param>
        public abstract void CollectVariables(List<string> names);
    }

    /// <summary>A number written in the expression, e.g. 50 or 15.5.</summary>
    public sealed class NumberNode : ExpressionNode
    {
        private readonly BooseValue value;

        /// <summary>
        /// Creates the node. Numbers with a decimal point are reals, others are ints.
        /// </summary>
        /// <param name="text">The number as written.</param>
        /// <exception cref="ExpressionException">Thrown if a whole number is too big for an int.</exception>
        public NumberNode(string text)
        {
            if (text.Contains('.'))
            {
                value = BooseValue.FromReal(double.Parse(text, CultureInfo.InvariantCulture));
            }
            else if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int i))
            {
                value = BooseValue.FromInt(i);
            }
            else
            {
                throw new ExpressionException($"{text} is too big for an int");
            }
        }

        /// <summary>Returns the number.</summary>
        /// <param name="lookup">Not used.</param>
        /// <returns>The number.</returns>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup) => value;

        /// <summary>A number uses no variables.</summary>
        /// <param name="names">Not changed.</param>
        public override void CollectVariables(List<string> names)
        {
        }
    }

    /// <summary>Text written in double quotes, e.g. "£".</summary>
    public sealed class TextNode : ExpressionNode
    {
        private readonly BooseValue value;

        /// <summary>Creates the node.</summary>
        /// <param name="text">The text without its quotes.</param>
        public TextNode(string text)
        {
            value = BooseValue.FromText(text);
        }

        /// <summary>Returns the text.</summary>
        /// <param name="lookup">Not used.</param>
        /// <returns>The text.</returns>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup) => value;

        /// <summary>Text uses no variables.</summary>
        /// <param name="names">Not changed.</param>
        public override void CollectVariables(List<string> names)
        {
        }
    }

    /// <summary>A variable name, e.g. radius.</summary>
    public sealed class VariableNode : ExpressionNode
    {
        /// <summary>Creates the node.</summary>
        /// <param name="name">The variable name.</param>
        public VariableNode(string name)
        {
            Name = name;
        }

        /// <summary>The variable name.</summary>
        public string Name { get; }

        /// <summary>Gets the variable's current value.</summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The value.</returns>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup) => lookup(Name);

        /// <summary>Adds this variable's name.</summary>
        /// <param name="names">The list to add to.</param>
        public override void CollectVariables(List<string> names) => names.Add(Name);
    }

    /// <summary>An operator with one value after it: -x or !x.</summary>
    public sealed class UnaryNode : ExpressionNode
    {
        private readonly string op;
        private readonly ExpressionNode operand;

        /// <summary>Creates the node.</summary>
        /// <param name="op">The operator: -, + or !.</param>
        /// <param name="operand">The value it applies to.</param>
        public UnaryNode(string op, ExpressionNode operand)
        {
            this.op = op;
            this.operand = operand;
        }

        /// <summary>Works out -x, +x or !x.</summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is the wrong kind.</exception>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup)
        {
            BooseValue v = operand.Evaluate(lookup);
            switch (op)
            {
                case "!":
                    return BooseValue.FromBool(!v.AsBool());
                case "+":
                    v.AsReal();
                    return v;
                default:
                    return v.Kind == ValueKind.Int
                        ? BooseValue.FromInt(checked(-v.AsInt()))
                        : BooseValue.FromReal(-v.AsReal());
            }
        }

        /// <summary>Adds the variables used by the operand.</summary>
        /// <param name="names">The list to add to.</param>
        public override void CollectVariables(List<string> names) => operand.CollectVariables(names);
    }

    /// <summary>
    /// An operator between two values, e.g. 2 * radius, "£" + y, x &lt; 10, a &amp;&amp; b.
    /// </summary>
    public sealed class BinaryNode : ExpressionNode
    {
        private readonly string op;
        private readonly ExpressionNode left;
        private readonly ExpressionNode right;

        /// <summary>Creates the node.</summary>
        /// <param name="op">The operator.</param>
        /// <param name="left">The value on the left.</param>
        /// <param name="right">The value on the right.</param>
        public BinaryNode(string op, ExpressionNode left, ExpressionNode right)
        {
            this.op = op;
            this.left = left;
            this.right = right;
        }

        /// <summary>
        /// Works out the result. Rules: + with text joins text ("£" + 99.99 is "£99.99");
        /// int with int gives an int (7 / 2 is 3); anything with a real gives a real;
        /// comparisons give true/false; dividing by zero is an error.
        /// </summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown for division by zero, an int that becomes too big, or values of the wrong kind.</exception>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup)
        {
            if (op == "&&")
            {
                return BooseValue.FromBool(left.Evaluate(lookup).AsBool() && right.Evaluate(lookup).AsBool());
            }

            if (op == "||")
            {
                return BooseValue.FromBool(left.Evaluate(lookup).AsBool() || right.Evaluate(lookup).AsBool());
            }

            BooseValue a = left.Evaluate(lookup);
            BooseValue b = right.Evaluate(lookup);

            if (op == "+" && (a.Kind == ValueKind.Text || b.Kind == ValueKind.Text))
            {
                return BooseValue.FromText(a.ToString() + b.ToString());
            }

            switch (op)
            {
                case "=":
                case "==":
                    return BooseValue.FromBool(AreEqual(a, b));
                case "!=":
                case "<>":
                    return BooseValue.FromBool(!AreEqual(a, b));
                case "<":
                    return BooseValue.FromBool(a.AsReal() < b.AsReal());
                case ">":
                    return BooseValue.FromBool(a.AsReal() > b.AsReal());
                case "<=":
                    return BooseValue.FromBool(a.AsReal() <= b.AsReal());
                case ">=":
                    return BooseValue.FromBool(a.AsReal() >= b.AsReal());
            }

            if (a.Kind == ValueKind.Int && b.Kind == ValueKind.Int)
            {
                return BooseValue.FromInt(IntArithmetic(a.AsInt(), b.AsInt()));
            }

            return BooseValue.FromReal(RealArithmetic(a.AsReal(), b.AsReal()));
        }

        /// <summary>Adds the variables used on both sides.</summary>
        /// <param name="names">The list to add to.</param>
        public override void CollectVariables(List<string> names)
        {
            left.CollectVariables(names);
            right.CollectVariables(names);
        }

        private int IntArithmetic(int a, int b)
        {
            try
            {
                switch (op)
                {
                    case "+": return checked(a + b);
                    case "-": return checked(a - b);
                    case "*": return checked(a * b);
                    case "/":
                        if (b == 0)
                        {
                            throw new ExpressionException("Division by zero");
                        }

                        return a / b;
                    case "%":
                        if (b == 0)
                        {
                            throw new ExpressionException("Division by zero");
                        }

                        return a % b;
                    default:
                        throw new ExpressionException($"Unknown operator {op}");
                }
            }
            catch (OverflowException)
            {
                throw new ExpressionException($"The result of {a} {op} {b} is too big for an int");
            }
        }

        private double RealArithmetic(double a, double b)
        {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "*": return a * b;
                case "/":
                    if (b == 0)
                    {
                        throw new ExpressionException("Division by zero");
                    }

                    return a / b;
                case "%":
                    if (b == 0)
                    {
                        throw new ExpressionException("Division by zero");
                    }

                    return a % b;
                default:
                    throw new ExpressionException($"Unknown operator {op}");
            }
        }

        private static bool AreEqual(BooseValue a, BooseValue b)
        {
            if (a.IsNumber && b.IsNumber)
            {
                return a.AsReal() == b.AsReal();
            }

            return a.Kind == b.Kind && a.ToString() == b.ToString();
        }
    }
}
```

--- BOOSE/Expressions/ExpressionParser.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>
    /// Turns expression text into a tree of <see cref="ExpressionNode"/> objects, using
    /// recursive descent. Operator precedence, from lowest to highest:
    /// || ; &amp;&amp; ; comparisons (= == != &lt;&gt; &lt; &gt; &lt;= &gt;=) ; + - ; * / % ;
    /// unary - + ! ; numbers, "text", names and ( brackets ).
    /// </summary>
    public sealed class ExpressionParser
    {
        private readonly List<Token> tokens;
        private int position;

        private ExpressionParser(List<Token> tokens)
        {
            this.tokens = tokens;
        }

        /// <summary>
        /// Parses a whole expression.
        /// </summary>
        /// <param name="expression">The expression, e.g. "2 * pi * radius".</param>
        /// <returns>The root of the expression tree.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is empty or badly formed.</exception>
        public static ExpressionNode Parse(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                throw new ExpressionException("The expression is empty");
            }

            var parser = new ExpressionParser(Tokenizer.Tokenize(expression));
            ExpressionNode root = parser.ParseOr();
            if (parser.Current.Type != TokenType.End)
            {
                throw new ExpressionException($"Unexpected \"{parser.Current.Text}\" in \"{expression.Trim()}\"");
            }

            return root;
        }

        private Token Current => tokens[position];

        private bool IsOperator(params string[] ops)
        {
            return Current.Type == TokenType.Operator && ops.Contains(Current.Text);
        }

        private ExpressionNode ParseOr()
        {
            ExpressionNode node = ParseAnd();
            while (IsOperator("||"))
            {
                position++;
                node = new BinaryNode("||", node, ParseAnd());
            }

            return node;
        }

        private ExpressionNode ParseAnd()
        {
            ExpressionNode node = ParseComparison();
            while (IsOperator("&&"))
            {
                position++;
                node = new BinaryNode("&&", node, ParseComparison());
            }

            return node;
        }

        private ExpressionNode ParseComparison()
        {
            ExpressionNode node = ParseAdditive();
            while (IsOperator("=", "==", "!=", "<>", "<", ">", "<=", ">="))
            {
                string op = Current.Text;
                position++;
                node = new BinaryNode(op, node, ParseAdditive());
            }

            return node;
        }

        private ExpressionNode ParseAdditive()
        {
            ExpressionNode node = ParseMultiplicative();
            while (IsOperator("+", "-"))
            {
                string op = Current.Text;
                position++;
                node = new BinaryNode(op, node, ParseMultiplicative());
            }

            return node;
        }

        private ExpressionNode ParseMultiplicative()
        {
            ExpressionNode node = ParseUnary();
            while (IsOperator("*", "/", "%"))
            {
                string op = Current.Text;
                position++;
                node = new BinaryNode(op, node, ParseUnary());
            }

            return node;
        }

        private ExpressionNode ParseUnary()
        {
            if (IsOperator("-", "+", "!"))
            {
                string op = Current.Text;
                position++;
                return new UnaryNode(op, ParseUnary());
            }

            return ParsePrimary();
        }

        private ExpressionNode ParsePrimary()
        {
            Token token = Current;
            switch (token.Type)
            {
                case TokenType.Number:
                    position++;
                    return new NumberNode(token.Text);
                case TokenType.Text:
                    position++;
                    return new TextNode(token.Text);
                case TokenType.Name:
                    position++;
                    return new VariableNode(token.Text);
                case TokenType.LeftBracket:
                    position++;
                    ExpressionNode inside = ParseOr();
                    if (Current.Type != TokenType.RightBracket)
                    {
                        throw new ExpressionException("Missing \")\"");
                    }

                    position++;
                    return inside;
                case TokenType.End:
                    throw new ExpressionException("The expression ends too early");
                default:
                    throw new ExpressionException($"Unexpected \"{token.Text}\"");
            }
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/StoredProgram.cs ---
```csharp
using System.Collections;
using System.Globalization;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// A compiled BOOSE program: the list of <see cref="Command"/> objects made by the
    /// <see cref="Parser"/>, a program counter (PC) pointing at the next command, the
    /// program's variables, and the canvas it draws on. <see cref="Run"/> executes the commands.
    /// </summary>
    public class StoredProgram : IStoredProgram, IEnumerable<Command>
    {
        private readonly List<Command> commands = new List<Command>();
        private readonly Dictionary<string, Evaluation> variables = new Dictionary<string, Evaluation>();
        private readonly Dictionary<string, ExpressionNode> parsedExpressions = new Dictionary<string, ExpressionNode>();

        /// <summary>
        /// Creates an empty program that draws on the given canvas.
        /// </summary>
        /// <param name="canvas">The canvas the program's drawing commands use.</param>
        /// <exception cref="ArgumentNullException">Thrown if canvas is null.</exception>
        public StoredProgram(ICanvas canvas)
        {
            Canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>The canvas the program draws on.</summary>
        public ICanvas Canvas { get; }

        /// <summary>Program counter: the index of the next command to execute.</summary>
        public virtual int PC { get; set; }

        /// <summary>Number of commands in the program.</summary>
        public int Count => commands.Count;

        /// <summary>
        /// Gets the command at the given index.
        /// </summary>
        /// <param name="index">Index from 0.</param>
        /// <returns>The command.</returns>
        public Command this[int index] => commands[index];

        /// <summary>
        /// Adds a command to the end of the program.
        /// </summary>
        /// <param name="C">The command to add.</param>
        /// <returns>The index at which it was added.</returns>
        public virtual int Add(Command C)
        {
            commands.Add(C);
            return commands.Count - 1;
        }

        /// <summary>
        /// Adds (or replaces) a variable.
        /// </summary>
        /// <param name="Variable">The variable to add.</param>
        public virtual void AddVariable(Evaluation Variable)
        {
            variables[Variable.VarName] = Variable;
        }

        /// <summary>
        /// Returns true if a variable with this name has been declared.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool VariableExists(string varName)
        {
            return variables.ContainsKey(varName.Trim());
        }

        /// <summary>
        /// Returns the variable (the Int, Real or array command that declared it) with this name.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>The variable.</returns>
        /// <exception cref="VarException">Thrown if the variable does not exist.</exception>
        public virtual Evaluation GetVariable(string varName)
        {
            if (!variables.TryGetValue(varName.Trim(), out Evaluation? variable))
            {
                throw new VarException($"Variable \"{varName.Trim()}\" does not exist");
            }

            return variable;
        }

        /// <summary>
        /// Returns the value of a variable as a string, e.g. "50" or "155.0".
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>Its value as text.</returns>
        /// <exception cref="StoredProgramException">Thrown if the variable does not exist, as IStoredProgram requires.</exception>
        public virtual string GetVarValue(string varName)
        {
            if (!VariableExists(varName))
            {
                throw new StoredProgramException($"Variable \"{varName.Trim()}\" does not exist");
            }

            return GetVariable(varName).GetValue().ToString();
        }

        /// <summary>
        /// Returns true if the text is something to work out (not just a literal number).
        /// </summary>
        /// <param name="expression">The text to test.</param>
        /// <returns>True if it is an expression.</returns>
        public virtual bool IsExpression(string expression)
        {
            return !double.TryParse(expression.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        }

        /// <summary>
        /// Works out an expression and returns the result as text, e.g. "2 * radius" gives "100".
        /// </summary>
        /// <param name="Exp">The expression.</param>
        /// <returns>The result as text.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual string EvaluateExpression(string Exp)
        {
            return Evaluate(Exp).ToString();
        }

        /// <summary>
        /// Works out an expression and returns the typed result (int, real, text or true/false).
        /// Each expression is parsed once and the tree is kept, so loops do not parse it again.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual BooseValue Evaluate(string expression)
        {
            return GetParsed(expression).Evaluate(name => GetVariable(name).GetValue());
        }

        /// <summary>
        /// Checks an expression at compile time: it must be correctly written and every
        /// variable it uses must already have been declared. Nothing is worked out.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <exception cref="ExpressionException">Thrown if the expression is badly written.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that has not been declared.</exception>
        public virtual void ValidateExpression(string expression)
        {
            var names = new List<string>();
            GetParsed(expression).CollectVariables(names);
            foreach (string name in names)
            {
                if (!VariableExists(name))
                {
                    throw new VarException($"Variable \"{name}\" has not been declared");
                }
            }
        }

        private ExpressionNode GetParsed(string expression)
        {
            string key = (expression ?? string.Empty).Trim();
            if (!parsedExpressions.TryGetValue(key, out ExpressionNode? node))
            {
                node = ExpressionParser.Parse(key);
                parsedExpressions[key] = node;
            }

            return node;
        }

        /// <summary>
        /// Sets the program counter back to the first command.
        /// </summary>
        public virtual void ResetProgram()
        {
            PC = 0;
        }

        /// <summary>
        /// Returns true if there are commands left to execute.
        /// </summary>
        /// <returns>True if the program counter has not reached the end.</returns>
        public virtual bool Commandsleft()
        {
            return PC < commands.Count;
        }

        /// <summary>
        /// Runs the program from the first command to the end. If a command fails, the
        /// program stops and a <see cref="StoredProgramException"/> reports the line number
        /// and the problem (a run-time error).
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown when a command fails at run time.</exception>
        public virtual void Run()
        {
            ResetProgram();
            while (Commandsleft())
            {
                Command command = commands[PC];
                PC++;
                try
                {
                    command.Execute();
                }
                catch (BOOSEException e)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): {e.Message}");
                }
            }
        }

        /// <summary>
        /// Removes all commands and variables and resets the program counter.
        /// </summary>
        public virtual void Clear()
        {
            commands.Clear();
            variables.Clear();
            parsedExpressions.Clear();
            PC = 0;
        }

        /// <summary>
        /// Returns an enumerator over the commands in order.
        /// </summary>
        /// <returns>The enumerator.</returns>
        public IEnumerator<Command> GetEnumerator()
        {
            return commands.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
```

--- BOOSE/Commands/Command.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for all BOOSE commands (the Command design pattern: each line
    /// of a program becomes an object that the <see cref="StoredProgram"/> can execute later).
    /// It stores the command's parameter list, splits it into separate parameters,
    /// checks them when the program is compiled, and adds itself to the program.
    /// </summary>
    public abstract class Command : ICommand
    {
        /// <summary>The program this command belongs to.</summary>
        protected StoredProgram? program;

        /// <summary>The raw parameter list, e.g. "100,150".</summary>
        protected string parameterList = string.Empty;

        /// <summary>The parameters after splitting at the commas, e.g. { "100", "150" }.</summary>
        protected string[] parameters = Array.Empty<string>();

        /// <summary>
        /// Blank constructor; commands are made by a <see cref="CommandFactory"/>.
        /// </summary>
        protected Command()
        {
            Name = GetType().Name.ToLowerInvariant();
        }

        /// <summary>
        /// The command word used in the program, e.g. "moveto" or "pen".
        /// Set by the <see cref="CommandFactory"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Line number of this command in the program text (1 for the first line).
        /// Set by the <see cref="Parser"/> and used in error messages.
        /// </summary>
        public int LineNumber { get; set; }

        /// <summary>The program this command belongs to.</summary>
        /// <exception cref="CommandException">Thrown if Set() has not been called yet.</exception>
        public StoredProgram Program
        {
            get => program ?? throw new CommandException($"{Name} has not been added to a program");
            set => program = value;
        }

        /// <summary>The raw parameter list, e.g. "100,150".</summary>
        public string ParameterList => parameterList;

        /// <summary>The parameters after splitting at the commas.</summary>
        public string[] Parameters
        {
            get => parameters;
            set => parameters = value ?? Array.Empty<string>();
        }

        /// <summary>
        /// Connects the command to its program and stores its parameter list.
        /// </summary>
        /// <param name="Program">The program this command belongs to.</param>
        /// <param name="Params">The text after the command word, e.g. "100,150".</param>
        public virtual void Set(StoredProgram Program, string Params)
        {
            program = Program;
            parameterList = (Params ?? string.Empty).Trim();
        }

        /// <summary>
        /// Splits the parameter list, checks the parameters (a syntax check, so errors are
        /// found before the program runs) and adds this command to its program.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the parameters are wrong.</exception>
        public virtual void Compile()
        {
            ProcessParameters(parameterList);
            CheckParameters(parameters);
            Program.Add(this);
        }

        /// <summary>
        /// Carries out the command. Derived commands override this to do their job.
        /// </summary>
        public abstract void Execute();

        /// <summary>
        /// Checks the parameters and throws a <see cref="CommandException"/> if they are wrong.
        /// </summary>
        /// <param name="parameter">The parameters after splitting.</param>
        public abstract void CheckParameters(string[] parameter);

        /// <summary>
        /// Splits a comma-separated parameter list into separate, trimmed parameters
        /// and stores them in <see cref="Parameters"/>. An empty list gives no parameters.
        /// </summary>
        /// <param name="ParameterList">The raw parameter list, e.g. "100, 150".</param>
        /// <returns>The number of parameters.</returns>
        public virtual int ProcessParameters(string ParameterList)
        {
            if (string.IsNullOrWhiteSpace(ParameterList))
            {
                parameters = Array.Empty<string>();
            }
            else
            {
                parameters = ParameterList.Split(',').Select(p => p.Trim()).ToArray();
            }

            return parameters.Length;
        }

        /// <summary>
        /// Checks at compile time that a parameter is a correctly written expression whose
        /// variables have all been declared, e.g. "150", "radius" or "2 * radius".
        /// </summary>
        /// <param name="parameter">One parameter.</param>
        /// <exception cref="ExpressionException">Thrown if the expression is badly written.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that has not been declared.</exception>
        protected virtual void CheckIntegerParameter(string parameter)
        {
            if (string.IsNullOrWhiteSpace(parameter))
            {
                throw new CommandException($"A parameter of {Name} is empty");
            }

            Program.ValidateExpression(parameter);
        }

        /// <summary>
        /// Works out the whole-number value of a parameter when the command runs.
        /// A real value is cut down to its whole part (7.9 becomes 7).
        /// </summary>
        /// <param name="parameter">One parameter, e.g. "150" or "2 * radius".</param>
        /// <returns>Its value.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is not a number.</exception>
        protected virtual int EvaluateInteger(string parameter)
        {
            return Program.Evaluate(parameter).AsInt();
        }

        /// <summary>
        /// The command as it would appear in a program, e.g. "moveto 100,150".
        /// </summary>
        /// <returns>The command word and its parameter list.</returns>
        public override string ToString()
        {
            return $"{Name} {parameterList}".Trim();
        }
    }
}
```

--- BOOSE/Commands/Evaluation.cs ---
```csharp
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for commands that hold or change a variable (int, real, array and
    /// "name = expression"). The variable's current value is kept in <see cref="Value"/>.
    /// </summary>
    public abstract class Evaluation : Command, IEvaluation
    {
        /// <summary>Name of the variable, e.g. "total".</summary>
        public string VarName { get; set; } = string.Empty;

        /// <summary>Current value of the variable (an int or a double).</summary>
        public object Value { get; set; } = 0;

        /// <summary>The expression after the "=", e.g. "total + 1".</summary>
        public string Expression { get; set; } = string.Empty;

        /// <summary>
        /// Returns the variable's value so it can be used in an expression.
        /// </summary>
        /// <returns>The value.</returns>
        /// <exception cref="VarException">Thrown if this kind of variable cannot be used in an expression.</exception>
        public virtual BooseValue GetValue()
        {
            return BooseValue.FromObject(Value);
        }

        /// <summary>
        /// Stores a new value in the variable. Derived classes convert it to their own type.
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="VarException">Thrown if the value cannot be stored in this variable.</exception>
        public virtual void SetValue(BooseValue value)
        {
            throw new VarException($"\"{VarName}\" cannot be given a value");
        }

        /// <summary>
        /// Checks that a variable name is allowed: it starts with a letter or _ and then has
        /// only letters, digits or _.
        /// </summary>
        /// <param name="name">The name to check.</param>
        /// <exception cref="VarException">Thrown if the name is not allowed.</exception>
        protected static void CheckVariableName(string name)
        {
            bool valid = name.Length > 0
                && (char.IsLetter(name[0]) || name[0] == '_')
                && name.All(c => char.IsLetterOrDigit(c) || c == '_');
            if (!valid)
            {
                throw new VarException($"\"{name}\" is not a valid variable name");
            }
        }
    }
}
```

--- BOOSE/Commands/Write.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// write expression – writes the result of an expression at the pen position, in the pen colour,
    /// e.g. write 42, write "Hello", write length * width, write "£" + y.
    /// Everything after the command word is one expression, so commas inside text are kept.
    /// </summary>
    public class Write : CanvasCommand
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Write()
        {
        }

        /// <summary>
        /// Keeps the whole parameter list as one parameter instead of splitting it at the commas.
        /// </summary>
        /// <param name="ParameterList">The text after "write".</param>
        /// <returns>1 if there is something to write, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList)
                ? Array.Empty<string>()
                : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks there is something to write and that it is a correctly written expression
        /// whose variables have been declared.
        /// </summary>
        /// <param name="parameter">The parameter list as one item.</param>
        /// <exception cref="CommandException">Thrown if there is nothing after "write".</exception>
        public override void CheckParameters(string[] parameter)
        {
            if (parameter.Length != 1)
            {
                throw new CommandException($"Invalid number of parameters in {Name}, should have something to write");
            }

            Program.ValidateExpression(parameter[0]);
        }

        /// <summary>
        /// Works out the text and writes it on the canvas.
        /// </summary>
        public override void Execute()
        {
            Canvas.WriteText(EvaluateText(parameters[0]));
        }

        /// <summary>
        /// Works out the expression and returns it as text (reals always show a decimal point).
        /// </summary>
        /// <param name="text">The expression as written in the program.</param>
        /// <returns>The text to write.</returns>
        /// <exception cref="StoredProgramException">Thrown if it cannot be worked out.</exception>
        protected virtual string EvaluateText(string text)
        {
            return Program.EvaluateExpression(text);
        }
    }
}
```

--- BOOSE.Tests/ExpressionTests.cs ---
```csharp
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the expression engine (<see cref="ExpressionParser"/>, the expression
    /// nodes and <see cref="BooseValue"/>), without a program.
    /// </summary>
    [TestClass]
    public sealed class ExpressionTests
    {
        /// <summary>
        /// Works out an expression where a, b and pi are variables with fixed values.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The result as BOOSE shows it.</returns>
        private static string Eval(string expression)
        {
            var variables = new Dictionary<string, BooseValue>
            {
                ["a"] = BooseValue.FromInt(7),
                ["b"] = BooseValue.FromInt(2),
                ["pi"] = BooseValue.FromReal(3.14159)
            };

            return ExpressionParser.Parse(expression).Evaluate(name => variables[name]).ToString();
        }

        /// <summary>
        /// * and / are done before + and -, and brackets change the order.
        /// </summary>
        [TestMethod]
        public void Precedence_MultiplyBeforeAdd_AndBrackets()
        {
            Assert.AreEqual("14", Eval("2 + 3 * 4"));
            Assert.AreEqual("20", Eval("(2 + 3) * 4"));
            Assert.AreEqual("1", Eval("10 - 6 - 3"));
        }

        /// <summary>
        /// int with int gives an int (7 / 2 is 3); a real anywhere gives a real.
        /// </summary>
        [TestMethod]
        public void IntAndReal_Arithmetic()
        {
            Assert.AreEqual("3", Eval("a / b"));
            Assert.AreEqual("1", Eval("a % b"));
            Assert.AreEqual("3.5", Eval("7.0 / 2"));
            Assert.AreEqual("-5", Eval("-a + b"));
        }

        /// <summary>
        /// Reals always show a decimal point and at most 10 decimal places, as in
        /// Dr Mullier's 2unrestrictedReals example (155.0 and 174.044086).
        /// </summary>
        [TestMethod]
        public void Reals_FormattedLikeTheExamples()
        {
            Assert.AreEqual("155.0", Eval("15.5 * 10.0"));
            Assert.AreEqual("174.044086", Eval("2 * pi * 27.7"));
        }

        /// <summary>
        /// + with text joins the text and the value, e.g. "£" + 99.99 gives £99.99.
        /// </summary>
        [TestMethod]
        public void Text_PlusJoinsText()
        {
            Assert.AreEqual("£99.99", Eval("\"£\" + 99.99"));
            Assert.AreEqual("a is 7", Eval("\"a is \" + a"));
        }

        /// <summary>
        /// Comparisons give true or false; = and == both mean "equal to".
        /// </summary>
        [TestMethod]
        public void Comparisons_GiveTrueOrFalse()
        {
            Assert.AreEqual("true", Eval("a > b"));
            Assert.AreEqual("false", Eval("a < b"));
            Assert.AreEqual("true", Eval("a = 7"));
            Assert.AreEqual("true", Eval("b == 2.0"));
            Assert.AreEqual("true", Eval("a <> b && b <= 2"));
        }

        /// <summary>
        /// Dividing by zero is an ExpressionException.
        /// </summary>
        [TestMethod]
        public void DivisionByZero_ThrowsExpressionException()
        {
            ExpressionException e = Assert.ThrowsExactly<ExpressionException>(() => Eval("a / 0"));

            Assert.Contains("zero", e.Message);
        }

        /// <summary>
        /// Badly written expressions are ExpressionExceptions.
        /// </summary>
        [TestMethod]
        public void BadlyWrittenExpressions_ThrowExpressionException()
        {
            Assert.ThrowsExactly<ExpressionException>(() => ExpressionParser.Parse("2 +"));
            Assert.ThrowsExactly<ExpressionException>(() => ExpressionParser.Parse("(2 + 3"));
            Assert.ThrowsExactly<ExpressionException>(() => ExpressionParser.Parse("2 3"));
            Assert.ThrowsExactly<ExpressionException>(() => ExpressionParser.Parse("\"no end"));
            Assert.ThrowsExactly<ExpressionException>(() => ExpressionParser.Parse("2 # 3"));
        }
    }
}
```

--- BOOSE.Tests/WriteTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Write"/> command.
    /// </summary>
    [TestClass]
    public sealed class WriteTests
    {
        /// <summary>
        /// write with quoted text writes the text, without the quotes and keeping commas, at the pen position.
        /// </summary>
        [TestMethod]
        public void Write_QuotedText_WritesTextAtPenPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 20,30\npen 0,255,0\nwrite \"Hello, BOOSE\"");

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new TextShape(20, 30, "Hello, BOOSE", new Colour(0, 255, 0)), canvas.Shapes[0]);
        }

        /// <summary>
        /// write with a number writes the number.
        /// </summary>
        [TestMethod]
        public void Write_Number_WritesTheNumber()
        {
            Canvas canvas = TestHelper.Run("write 42");

            Assert.IsInstanceOfType<TextShape>(canvas.Shapes[0]);
            Assert.AreEqual("42", ((TextShape)canvas.Shapes[0]).Text);
        }

        /// <summary>
        /// write with nothing after it is a syntax error.
        /// </summary>
        [TestMethod]
        public void Write_Nothing_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("write"));

            Assert.Contains("write", e.Message);
        }

        /// <summary>
        /// write works out expressions: arithmetic, reals with a decimal point, and text joined with +.
        /// </summary>
        [TestMethod]
        public void Write_Expressions_WritesTheResult()
        {
            Canvas canvas = TestHelper.Run("write 2 + 3 * 4\nwrite 15.5 * 10.0\nwrite \"£\" + 99.99");

            Assert.HasCount(3, canvas.Shapes);
            Assert.AreEqual("14", ((TextShape)canvas.Shapes[0]).Text);
            Assert.AreEqual("155.0", ((TextShape)canvas.Shapes[1]).Text);
            Assert.AreEqual("£99.99", ((TextShape)canvas.Shapes[2]).Text);
        }

        /// <summary>
        /// write with a name that is not a declared variable is a syntax error.
        /// </summary>
        [TestMethod]
        public void Write_UndeclaredVariable_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("write total"));

            Assert.Contains("total", e.Message);
            Assert.Contains("not been declared", e.Message);
        }

        /// <summary>
        /// write 10 / 0 compiles but is a run-time error.
        /// </summary>
        [TestMethod]
        public void Write_DivisionByZero_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("write 10 / 0"));

            Assert.Contains("line 1", e.Message);
        }
    }
}
```

--- BOOSE.Tests/CircleTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Circle"/> command.
    /// </summary>
    [TestClass]
    public sealed class CircleTests
    {
        /// <summary>
        /// circle draws an outline circle centred on the pen position and does not move the pen.
        /// </summary>
        [TestMethod]
        public void Circle_DrawsOutlineCircleAtPenPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 100,150\ncircle 50");

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 150, 50, false, Colour.Black), canvas.Shapes[0]);
            Assert.AreEqual(100, canvas.Xpos);
            Assert.AreEqual(150, canvas.Ypos);
        }

        /// <summary>
        /// circle with two parameters is a syntax error.
        /// </summary>
        [TestMethod]
        public void Circle_WrongNumberOfParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 10,20"));

            Assert.Contains("circle", e.Message);
            Assert.Contains("should have 1", e.Message);
        }

        /// <summary>
        /// circle 0 passes the syntax check but is a run-time error that gives the line number.
        /// </summary>
        [TestMethod]
        public void Circle_ZeroRadius_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(
                () => TestHelper.Run("moveto 10,10\ncircle 0"));

            Assert.Contains("line 2", e.Message);
            Assert.Contains("radius", e.Message);
        }

        /// <summary>
        /// The radius can be an expression; a real is cut down to its whole part.
        /// </summary>
        [TestMethod]
        public void Circle_ExpressionRadius_IsWorkedOut()
        {
            Canvas canvas = TestHelper.Run("circle 10 * 5\ncircle 7.9");

            Assert.AreEqual(50, ((CircleShape)canvas.Shapes[0]).Radius);
            Assert.AreEqual(7, ((CircleShape)canvas.Shapes[1]).Radius);
        }
    }
}
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- *Tokenizer* (`Token.cs`): walks through the expression one character at a time and makes tokens: numbers (`15.5`), names (`radius`), text in quotes (`"£"`), operators (one or two characters such as `*`, `<=`, `&&`) and brackets. Unknown characters and text without a closing quote are ExpressionExceptions.
- *ExpressionParser* (recursive descent): one method per precedence level, from `ParseOr` (lowest) down to `ParsePrimary` (numbers, text, names, brackets). Each method calls the next one, so `*` binds tighter than `+`, and loops for operators of the same level, so `10 - 6 - 3` is worked out left to right. The result is a tree of nodes.
- *Expression nodes* (Interpreter pattern): `NumberNode`, `TextNode`, `VariableNode`, `UnaryNode` and `BinaryNode` each have `Evaluate()`, which works out their value (a `VariableNode` asks a lookup function for the variable's value), and `CollectVariables()`, which lists the variable names used. `BinaryNode` holds the type rules: text with `+` joins; int with int stays an int (with `checked` arithmetic so overflow is an error); any real gives a real; comparisons give true/false; division by zero is an error.
- *BooseValue*: a small struct holding an int, real, text or bool with its `Kind`. `ToString()` formats reals with the pattern `0.0#########`, so they always have a decimal point and at most 10 decimal places, which matches Dr Mullier's 155.0 and 174.044086.
- *StoredProgram*: `Evaluate()` parses an expression once (kept in a dictionary) and evaluates the tree, looking variables up with `GetVariable()`. `ValidateExpression()` parses the expression and checks that every variable name in it has been declared; commands call it at compile time, so an undeclared variable is reported as a syntax error before anything runs. `GetVarValue()` throws a StoredProgramException for a missing variable, as IStoredProgram requires. `Run()` now wraps every BOOSEException with the line number.
- *Command*: `CheckIntegerParameter()` now validates the expression, and `EvaluateInteger()` evaluates it and converts the result to an int (a real is cut down to its whole part). `Write` now validates and evaluates its whole parameter as one expression.
- *Evaluation*: gets `GetValue()`, `SetValue()` and `CheckVariableName()`, ready for int, real and arrays in parts 2 and 3.

**Critique (drafted with AI help, checked and edited by me):**
- The AI first made a missing variable in `GetVarValue()` throw VarException. The existing Feature 1 test `GetVarValue_MissingVariable_ThrowsStoredProgramException` failed, the AI checked Dr Mullier's IStoredProgram, which says it must throw a StoredProgramException, and changed the code instead of the test. This shows why tests written earlier are useful.
- Integer division (7 / 2 = 3) follows C#. BOOSE's own rule is not stated in the guide or the examples, so this is an assumption.
- Reals are cut down (not rounded) when used where a whole number is needed, e.g. `circle 7.9` draws radius 7. This is also an assumption.
- The engine already supports comparisons and `&&`/`||`, which are not used until Feature 3 (if and while), so part of this commit is ahead of the feature it belongs to.

**Commit:** Feature 2 part 1: expression engine (tokenizer, parser, Interpreter pattern), ExpressionException, expressions in commands and write

---

### Entry 35 – 2026-12-22 12:45 – Branch: `feature2-boose-variables`

**Prompt:**
```
HERE
```
[Screenshot: dotnet build with no warnings; dotnet test "total: 49, failed: 0, succeeded: 49"; grep count 35; dry run 13; git commit "Feature 2 part 1…" (13 files changed, 3071 insertions, 56 deletions); git push -u origin feature2-boose-variables "* [new branch]"]

**AI actions:** The AI fetched my repo (read-only) and checked commit 33a3617: all 12 files identical to its copies and 35 log headings. It wrote part 2, built the library (0 warnings) and ran all tests against its stand-in for MSTest (64 passed).

**AI response (full):**
````
Part 1 is on GitHub, and I've checked it read-only: commit `33a3617`, all 12 files identical to mine, and 35 log headings.

**Feature 2, part 2 of 3: `int`, `real` and assignment** (`f2_part2.zip`, 8 files)
- **`Int.cs`**: `int radius = 50` or `int width`, which starts at 0. A real value is cut down to a whole number, so 7.9 becomes 7.
- **`Real.cs`**: `real pi = 3.14159` or `real more`, which starts at 0.0.
- **`Assignment.cs`**: `width = 2*radius` gives a variable a new value. `count = count + 1` also works.
- **`Evaluation.cs`**: shared code for declaring a variable. It checks the name, catches a name declared twice, and checks the expression. Then it adds the variable to the program **while compiling**, so later lines can use it.
- **`Parser.cs`**: recognises a line like `width = 2*radius` as an assignment. It doesn't confuse it with `x == 5` or `peek x = nums 5`.
- **`CommandFactory.cs`**: now makes `int`, `real` and `=`.

**Tests: 15 new, 64 in total.**
- **`IntRealTests`** (11 tests): variables in drawing commands and in `pen colour,0,0`, `count = count + 1`, 7.9 becoming 7, and reals showing `.0`. It also covers the errors:
  - declaring a variable twice → syntax error on line 2
  - using an undeclared variable → syntax error
  - an invalid name like `2x` → syntax error
  - text stored in an int → runtime error
- **`VariableExampleTests`** (4 tests): runs Duncan's 4 int and real example programs, copied exactly. The results match his screenshots: a red circle and a green rectangle, then **155.0** and **174.044086** in blue.

Here: 0 warnings, and **all 64 tests pass**.

## On your Mac (you're still on `feature2-boose-variables`)

**1.** Download `f2_part2.zip` and `log_entries_35.md`, then run these one at a time:
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f2_part2.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings**, then **total: 64, failed: 0, succeeded: 64**.

**2.** If that's what you see:
```
cd ~/Desktop/ASEportfolio2026
```
```
cat ~/Downloads/log_entries_35.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
It must print **36**.
```
git add --dry-run . | wc -l
```
It must print **9**.

**3.** If both numbers are right:
```
git add .
```
```
git commit -m "Feature 2 part 2: int, real and assignment commands with unit tests and the int/real example programs"
```
```
git push
```

If anything is different, **stop** and send me a screenshot. Otherwise, send a screenshot of the test summary and the push.

[Attached: f2_part2.zip containing the files below, and log_entries_35.md]

--- BOOSE/Commands/Int.cs ---
```csharp
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// int name or int name = expression – declares a whole-number variable, e.g. int radius = 50.
    /// Without an expression the variable starts at 0. A real value is cut down to its whole part.
    /// </summary>
    public class Int : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Int()
        {
            Value = 0;
        }

        /// <summary>
        /// Keeps everything after "int" as one parameter (the name and the optional expression).
        /// </summary>
        /// <param name="ParameterList">The text after "int".</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks the declaration and adds the variable to the program (see <see cref="Evaluation.DeclareVariable"/>).
        /// </summary>
        /// <param name="parameter">The declaration as one item.</param>
        public override void CheckParameters(string[] parameter)
        {
            DeclareVariable(parameter.Length == 0 ? string.Empty : parameter[0]);
        }

        /// <summary>
        /// Gives the variable its starting value: the expression's value, or 0.
        /// </summary>
        public override void Execute()
        {
            SetValue(Expression.Length == 0 ? BooseValue.FromInt(0) : Program.Evaluate(Expression));
        }

        /// <summary>
        /// Stores a value as a whole number (7.9 becomes 7).
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the value is not a number.</exception>
        public override void SetValue(BooseValue value)
        {
            Value = value.AsInt();
        }
    }
}
```

--- BOOSE/Commands/Real.cs ---
```csharp
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// real name or real name = expression – declares a variable that can hold a number with
    /// a decimal part, e.g. real pi = 3.14159. Without an expression the variable starts at 0.0.
    /// </summary>
    public class Real : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Real()
        {
            Value = 0.0;
        }

        /// <summary>
        /// Keeps everything after "real" as one parameter (the name and the optional expression).
        /// </summary>
        /// <param name="ParameterList">The text after "real".</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks the declaration and adds the variable to the program (see <see cref="Evaluation.DeclareVariable"/>).
        /// </summary>
        /// <param name="parameter">The declaration as one item.</param>
        public override void CheckParameters(string[] parameter)
        {
            DeclareVariable(parameter.Length == 0 ? string.Empty : parameter[0]);
        }

        /// <summary>
        /// Gives the variable its starting value: the expression's value, or 0.0.
        /// </summary>
        public override void Execute()
        {
            SetValue(Expression.Length == 0 ? BooseValue.FromReal(0.0) : Program.Evaluate(Expression));
        }

        /// <summary>
        /// Stores a value as a real (5 becomes 5.0).
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the value is not a number.</exception>
        public override void SetValue(BooseValue value)
        {
            Value = value.AsReal();
        }
    }
}
```

--- BOOSE/Commands/Assignment.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// name = expression – gives a declared variable a new value, e.g. width = 2 * radius.
    /// The <see cref="BOOSEarchitecture.Parser"/> recognises these lines and asks the
    /// <see cref="BOOSEarchitecture.CommandFactory"/> for the command "=", passing the whole line.
    /// </summary>
    public class Assignment : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Assignment()
        {
        }

        /// <summary>
        /// Keeps the whole line ("width = 2 * radius") as one parameter.
        /// </summary>
        /// <param name="ParameterList">The whole assignment line.</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Splits the line at the first "=", and checks that the variable has been declared
        /// and that the expression is correctly written.
        /// </summary>
        /// <param name="parameter">The whole line as one item.</param>
        /// <exception cref="CommandException">Thrown if there is no "=" or nothing after it.</exception>
        /// <exception cref="VarException">Thrown if the variable has not been declared.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            int equals = text.IndexOf('=');
            if (equals < 0)
            {
                throw new CommandException("An assignment needs \"=\", e.g. width = 2 * radius");
            }

            string name = text.Substring(0, equals).Trim();
            string expression = text.Substring(equals + 1).Trim();
            if (expression.Length == 0)
            {
                throw new CommandException($"There is nothing after \"=\" in the assignment to \"{name}\"");
            }

            if (!Program.VariableExists(name))
            {
                throw new VarException($"Variable \"{name}\" has not been declared");
            }

            Program.ValidateExpression(expression);
            VarName = name;
            Expression = expression;
        }

        /// <summary>
        /// Works out the expression and stores it in the variable (which converts it to int or real).
        /// </summary>
        public override void Execute()
        {
            Program.GetVariable(VarName).SetValue(Program.Evaluate(Expression));
        }
    }
}
```

--- BOOSE/Commands/Evaluation.cs ---
```csharp
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for commands that hold or change a variable (int, real, array and
    /// "name = expression"). The variable's current value is kept in <see cref="Value"/>.
    /// </summary>
    public abstract class Evaluation : Command, IEvaluation
    {
        /// <summary>Name of the variable, e.g. "total".</summary>
        public string VarName { get; set; } = string.Empty;

        /// <summary>Current value of the variable (an int or a double).</summary>
        public object Value { get; set; } = 0;

        /// <summary>The expression after the "=", e.g. "total + 1".</summary>
        public string Expression { get; set; } = string.Empty;

        /// <summary>
        /// Returns the variable's value so it can be used in an expression.
        /// </summary>
        /// <returns>The value.</returns>
        /// <exception cref="VarException">Thrown if this kind of variable cannot be used in an expression.</exception>
        public virtual BooseValue GetValue()
        {
            return BooseValue.FromObject(Value);
        }

        /// <summary>
        /// Stores a new value in the variable. Derived classes convert it to their own type.
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="VarException">Thrown if the value cannot be stored in this variable.</exception>
        public virtual void SetValue(BooseValue value)
        {
            throw new VarException($"\"{VarName}\" cannot be given a value");
        }

        /// <summary>
        /// Splits the text after "int" or "real" into a name and an optional expression
        /// ("radius = 50" gives "radius" and "50"; "width" gives "width" and ""), checks them,
        /// and adds this variable to the program at compile time so that later lines can use it.
        /// The expression is checked first, so "int x = x + 1" is an error when x is new.
        /// </summary>
        /// <param name="declaration">The text after the command word.</param>
        /// <exception cref="CommandException">Thrown if the name is missing or "=" has nothing after it.</exception>
        /// <exception cref="VarException">Thrown if the name is not allowed or is already declared.</exception>
        protected void DeclareVariable(string declaration)
        {
            string text = (declaration ?? string.Empty).Trim();
            int equals = text.IndexOf('=');
            string name = (equals < 0 ? text : text.Substring(0, equals)).Trim();
            string expression = equals < 0 ? string.Empty : text.Substring(equals + 1).Trim();

            if (name.Length == 0)
            {
                throw new CommandException($"{Name} needs a variable name, e.g. {Name} total = 0");
            }

            CheckVariableName(name);
            if (equals >= 0 && expression.Length == 0)
            {
                throw new CommandException($"There is nothing after \"=\" in the declaration of \"{name}\"");
            }

            if (Program.VariableExists(name))
            {
                throw new VarException($"Variable \"{name}\" has already been declared");
            }

            if (expression.Length > 0)
            {
                Program.ValidateExpression(expression);
            }

            VarName = name;
            Expression = expression;
            Program.AddVariable(this);
        }

        /// <summary>
        /// Checks that a variable name is allowed: it starts with a letter or _ and then has
        /// only letters, digits or _.
        /// </summary>
        /// <param name="name">The name to check.</param>
        /// <exception cref="VarException">Thrown if the name is not allowed.</exception>
        protected static void CheckVariableName(string name)
        {
            bool valid = name.Length > 0
                && (char.IsLetter(name[0]) || name[0] == '_')
                && name.All(c => char.IsLetterOrDigit(c) || c == '_');
            if (!valid)
            {
                throw new VarException($"\"{name}\" is not a valid variable name");
            }
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/Parser.cs ---
```csharp
using System.Text.RegularExpressions;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Turns BOOSE program text into a <see cref="StoredProgram"/>. Each line is split into
    /// a command word and a parameter list, the <see cref="ICommandFactory"/> makes the
    /// command object, and the command's Compile() checks its parameters and adds it to
    /// the program. Syntax errors from every line are collected, so the user sees them all at once.
    /// </summary>
    public class Parser : IParser
    {
        /// <summary>
        /// Matches an assignment line such as "width = 2*radius": a name, then "=" (but not "==").
        /// </summary>
        private static readonly Regex AssignmentPattern = new Regex(@"^[A-Za-z_]\w*\s*=(?!=)", RegexOptions.Compiled);

        private readonly ICommandFactory factory;
        private readonly StoredProgram program;
        private readonly List<string> errors = new List<string>();

        /// <summary>
        /// Creates a parser that uses the given factory and adds commands to the given program.
        /// </summary>
        /// <param name="Factory">The factory that makes command objects.</param>
        /// <param name="Program">The program to add the commands to.</param>
        /// <exception cref="ArgumentNullException">Thrown if either argument is null.</exception>
        public Parser(ICommandFactory Factory, StoredProgram Program)
        {
            factory = Factory ?? throw new ArgumentNullException(nameof(Factory));
            program = Program ?? throw new ArgumentNullException(nameof(Program));
        }

        /// <summary>The line being parsed (1 for the first line).</summary>
        public int CurrentLine { get; private set; }

        /// <summary>Syntax errors found by the last call to <see cref="ParseProgram"/>.</summary>
        public IReadOnlyList<string> Errors => errors;

        /// <summary>
        /// Parses one line, e.g. "moveto 100,150": makes the command, sets it up and compiles it
        /// (which adds it to the program). A line such as "width = 2*radius" is an assignment:
        /// the factory is asked for the command "=" and given the whole line.
        /// </summary>
        /// <param name="Line">One line of a BOOSE program.</param>
        /// <returns>The new command.</returns>
        /// <exception cref="ParserException">Thrown if the line is empty.</exception>
        /// <exception cref="FactoryException">Thrown if the command word is not a BOOSE command.</exception>
        /// <exception cref="CommandException">Thrown if the parameters are wrong.</exception>
        public virtual ICommand ParseCommand(string Line)
        {
            string line = CleanLine(Line);
            if (line.Length == 0)
            {
                throw new ParserException("Empty line: there is no command to parse");
            }

            string commandWord;
            string parameterList;
            if (AssignmentPattern.IsMatch(line))
            {
                commandWord = "=";
                parameterList = line;
            }
            else
            {
                int split = line.IndexOfAny(new[] { ' ', '\t' });
                commandWord = split < 0 ? line : line.Substring(0, split);
                parameterList = split < 0 ? string.Empty : line.Substring(split + 1).Trim();
            }

            ICommand command = factory.MakeCommand(commandWord);
            if (command is Command c)
            {
                c.LineNumber = CurrentLine;
            }

            command.Set(program, parameterList);
            command.Compile();
            return command;
        }

        /// <summary>
        /// Parses a whole program, one line at a time. Blank lines and comment lines
        /// (starting with *) are skipped.
        /// </summary>
        /// <param name="program">The program text, with lines separated by new lines.</param>
        /// <exception cref="ParserException">Thrown after the last line if any line had a syntax error;
        /// the message lists every error with its line number, one per line.</exception>
        public virtual void ParseProgram(string program)
        {
            errors.Clear();
            string[] lines = (program ?? string.Empty).Replace("\r\n", "\n").Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                CurrentLine = i + 1;
                string line = CleanLine(lines[i]);
                if (line.Length == 0 || line.StartsWith('*'))
                {
                    continue;
                }

                try
                {
                    ParseCommand(line);
                }
                catch (BOOSEException e)
                {
                    errors.Add($"Line {CurrentLine}: {e.Message}");
                }
            }

            if (errors.Count > 0)
            {
                throw new ParserException(string.Join("\n", errors));
            }
        }

        /// <summary>
        /// Removes spaces, tabs and the invisible byte-order mark that some files start with.
        /// </summary>
        /// <param name="line">The raw line.</param>
        /// <returns>The cleaned line.</returns>
        private static string CleanLine(string line)
        {
            return (line ?? string.Empty).Replace("\uFEFF", string.Empty).Trim();
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/CommandFactory.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Makes BOOSE command objects from their names (the Factory design pattern). The
    /// parser only asks for "a command called X" and does not need to know the command classes.
    /// To add commands, extend this class, override <see cref="CreateCommand"/> for the new
    /// names and call base.CreateCommand() for the rest.
    /// </summary>
    public class CommandFactory : ICommandFactory
    {
        /// <summary>
        /// Makes a command from its name. Case and surrounding spaces are ignored.
        /// </summary>
        /// <param name="commandType">The command word, e.g. "moveto".</param>
        /// <returns>A new, blank command object.</returns>
        /// <exception cref="FactoryException">Thrown if there is no such command.</exception>
        public virtual ICommand MakeCommand(string commandType)
        {
            string name = (commandType ?? string.Empty).Trim().ToLowerInvariant();
            Command command = CreateCommand(name)
                ?? throw new FactoryException($"No such command \"{(commandType ?? string.Empty).Trim()}\"");
            command.Name = name;
            return command;
        }

        /// <summary>
        /// Creates the command object for a lower-case command name.
        /// </summary>
        /// <param name="name">The command name in lower case.</param>
        /// <returns>The new command, or null if there is no such command.</returns>
        protected virtual Command? CreateCommand(string name)
        {
            switch (name)
            {
                case "moveto":
                    return new MoveTo();
                case "drawto":
                    return new DrawTo();
                case "circle":
                    return new Circle();
                case "rect":
                    return new Rect();
                case "pen":
                case "pencolour":
                    return new PenColour();
                case "write":
                    return new Write();
                case "int":
                    return new Int();
                case "real":
                    return new Real();
                case "=":
                    return new Assignment();
                default:
                    return null;
            }
        }
    }
}
```

--- BOOSE.Tests/IntRealTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Int"/>, <see cref="Real"/> and <see cref="Assignment"/> commands.
    /// </summary>
    [TestClass]
    public sealed class IntRealTests
    {
        /// <summary>
        /// Runs a program and returns the text of the last thing written.
        /// </summary>
        /// <param name="program">The program.</param>
        /// <returns>The text of the last TextShape.</returns>
        private static string LastWritten(string program)
        {
            Canvas canvas = TestHelper.Run(program);
            return ((TextShape)canvas.Shapes[canvas.Shapes.Count - 1]).Text;
        }

        /// <summary>
        /// An int variable can be used as a drawing parameter.
        /// </summary>
        [TestMethod]
        public void Int_DeclaredWithValue_CanBeUsedInCommands()
        {
            Canvas canvas = TestHelper.Run("int radius = 50\nmoveto 100,100\ncircle radius");

            Assert.AreEqual(new CircleShape(100, 100, 50, false, Colour.Black), canvas.Shapes[0]);
        }

        /// <summary>
        /// An int without a value starts at 0, and an assignment changes it.
        /// </summary>
        [TestMethod]
        public void Int_WithoutValue_StartsAtZero_AndAssignmentChangesIt()
        {
            var canvas = new Canvas();
            var program = new StoredProgram(canvas);
            new Parser(new CommandFactory(), program).ParseProgram("int width\nint radius = 50\nwidth = 2*radius");

            program.Run();

            Assert.AreEqual("100", program.GetVarValue("width"));
            Assert.AreEqual("50", program.GetVarValue("radius"));
        }

        /// <summary>
        /// The factory makes Int, Real and Assignment objects for "int", "real" and "=".
        /// </summary>
        [TestMethod]
        public void Factory_MakesVariableCommands()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<Int>(factory.MakeCommand("int"));
            Assert.IsInstanceOfType<Real>(factory.MakeCommand("real"));
            Assert.IsInstanceOfType<Assignment>(factory.MakeCommand("="));
        }

        /// <summary>
        /// An assignment can use the variable's own value: count = count + 1.
        /// </summary>
        [TestMethod]
        public void Assignment_UsesOwnValue()
        {
            Assert.AreEqual("2", LastWritten("int count = 1\ncount = count + 1\nwrite count"));
        }

        /// <summary>
        /// A real value stored in an int is cut down to its whole part.
        /// </summary>
        [TestMethod]
        public void Int_RealValue_IsCutDown()
        {
            Assert.AreEqual("7", LastWritten("int x = 7.9\nwrite x"));
        }

        /// <summary>
        /// Reals keep their decimal part and are written with a decimal point.
        /// </summary>
        [TestMethod]
        public void Real_Values_WrittenWithDecimalPoint()
        {
            Assert.AreEqual("155.0", LastWritten("real length = 15.5\nreal width = 10.0\nwrite length * width"));
            Assert.AreEqual("5.0", LastWritten("real r = 5\nwrite r"));
            Assert.AreEqual("0.0", LastWritten("real another\nwrite another"));
        }

        /// <summary>
        /// Variables can be used for colours: pen colour,0,0.
        /// </summary>
        [TestMethod]
        public void Int_UsedInPen_SetsColour()
        {
            Canvas canvas = TestHelper.Run("int colour = 255\npen colour,0,0");

            Assert.AreEqual(new Colour(255, 0, 0), canvas.PenColour);
        }

        /// <summary>
        /// Declaring the same variable twice is a syntax error on the second line.
        /// </summary>
        [TestMethod]
        public void Int_DeclaredTwice_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int x\nreal x"));

            Assert.Contains("Line 2", e.Message);
            Assert.Contains("already been declared", e.Message);
        }

        /// <summary>
        /// Assigning to, or using, a variable that has not been declared is a syntax error.
        /// </summary>
        [TestMethod]
        public void UndeclaredVariables_AreSyntaxErrors()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("total = 5"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int x = y + 1"));

            Assert.Contains("total", e1.Message);
            Assert.Contains("\"y\"", e2.Message);
        }

        /// <summary>
        /// A variable name must start with a letter or _.
        /// </summary>
        [TestMethod]
        public void Int_InvalidName_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int 2x = 5"));

            Assert.Contains("not a valid variable name", e.Message);
        }

        /// <summary>
        /// Giving an int a text value compiles but is a run-time error.
        /// </summary>
        [TestMethod]
        public void Int_TextValue_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("int x = \"abc\""));

            Assert.Contains("line 1", e.Message);
        }
    }
}
```

--- BOOSE.Tests/VariableExampleTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSE.Tests
{
    /// <summary>
    /// Runs Dr Mullier's 2Variables example programs (copied exactly) and checks what they draw.
    /// </summary>
    [TestClass]
    public sealed class VariableExampleTests
    {
        /// <summary>The example program 2Variables/1restrictedInts.boose.</summary>
        private const string RestrictedInts =
            "*use of variables that won't violate restrictions\r\n" +
            "int radius = 50\r\n" +
            "int width\r\n" +
            "width = 2*radius\r\n" +
            "int height = 100\r\n" +
            "int colour = 255\r\n" +
            "pen colour,0,0\r\n" +
            "moveto 100, 100\r\n" +
            "circle radius\r\n" +
            "pen 0,colour,0\r\n" +
            "rect width, height\r\n";

        /// <summary>The example program 2Variables/1unrestrictedInts.boose.</summary>
        private const string UnrestrictedInts =
            "*use of variables that will violate restrictions, need to run replace int class to get this to run\r\n" +
            "int radius = 50\r\n" +
            "int width\r\n" +
            "int number\r\n" +
            "width = 2*radius\r\n" +
            "int height = 100\r\n" +
            "int red = 255\r\n" +
            "int green = 128\r\n" +
            "pen red,0,0\r\n" +
            "moveto 100, 100\r\n" +
            "circle radius\r\n" +
            "rect width, height\r\n" +
            "pen red,0,0\r\n" +
            "moveto 150, 150\r\n" +
            "circle radius\r\n" +
            "\r\n";

        /// <summary>The example program 2Variables/2restrictedReals.boose.</summary>
        private const string RestrictedReals =
            "*demonstrate use of real values with no restriction violations\r\n" +
            "pen 0,0,255\r\n" +
            "real length = 15.5\r\n" +
            "real width = 10.0\r\n" +
            "write length * width";

        /// <summary>The example program 2Variables/2unrestrictedReals.boose.</summary>
        private const string UnrestrictedReals =
            "*demonstrate use of real values which violates restrictions. You will need to replace the Real class to get this working\r\n" +
            "pen 0,0,255\r\n" +
            "real length = 15.5\r\n" +
            "real width = 10.0\r\n" +
            "real pi = 3.14159\r\n" +
            "real radius = 27.7\r\n" +
            "real circ = 2 * pi * radius\r\n" +
            "real another\r\n" +
            "real more\r\n" +
            "moveto 100,100\r\n" +
            "write length * width\r\n" +
            "moveto 100,125\r\n" +
            "write circ";

        /// <summary>
        /// 1restrictedInts draws a red circle of radius 50 and a green 100 x 100 rectangle at 100,100.
        /// </summary>
        [TestMethod]
        public void RestrictedInts_DrawsRedCircleAndGreenRectangle()
        {
            Canvas canvas = TestHelper.Run(RestrictedInts);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 100, 50, false, new Colour(255, 0, 0)), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(100, 100, 100, 100, false, new Colour(0, 255, 0)), canvas.Shapes[1]);
        }

        /// <summary>
        /// 1unrestrictedInts draws two red circles and a red rectangle.
        /// </summary>
        [TestMethod]
        public void UnrestrictedInts_DrawsTwoCirclesAndARectangle()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedInts);
            var red = new Colour(255, 0, 0);

            Assert.HasCount(3, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 100, 50, false, red), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(100, 100, 100, 100, false, red), canvas.Shapes[1]);
            Assert.AreEqual(new CircleShape(150, 150, 50, false, red), canvas.Shapes[2]);
        }

        /// <summary>
        /// 2restrictedReals writes 155.0 in blue.
        /// </summary>
        [TestMethod]
        public void RestrictedReals_Writes155Point0()
        {
            Canvas canvas = TestHelper.Run(RestrictedReals);

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new TextShape(0, 0, "155.0", new Colour(0, 0, 255)), canvas.Shapes[0]);
        }

        /// <summary>
        /// 2unrestrictedReals writes 155.0 and 174.044086, matching Dr Mullier's screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedReals_WritesLikeTheScreenshot()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedReals);
            var blue = new Colour(0, 0, 255);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new TextShape(100, 100, "155.0", blue), canvas.Shapes[0]);
            Assert.AreEqual(new TextShape(100, 125, "174.044086", blue), canvas.Shapes[1]);
        }
    }
}
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `Int` and `Real` extend `Evaluation` (as in Dr Mullier's class tree). They keep everything after the command word as one parameter, and `CheckParameters()` calls `DeclareVariable()`.
- `DeclareVariable()` (in Evaluation) splits "radius = 50" at the first "=", checks the name with `CheckVariableName()`, rejects a name that already exists (VarException), checks the expression with `ValidateExpression()` before the variable exists (so `int x = x + 1` is an error), then calls `Program.AddVariable(this)`. Because this happens at compile time, the later lines that use the variable pass their own compile-time checks.
- At run time, `Execute()` evaluates the expression (or uses 0 / 0.0) and calls `SetValue()`. `Int.SetValue()` uses `AsInt()` (cuts reals down to whole numbers) and `Real.SetValue()` uses `AsReal()`. Text or true/false cannot be converted, so that is a run-time error.
- `Assignment` gets the whole line, splits it at the first "=", checks that the variable already exists and that the expression is valid. `Execute()` evaluates the expression and calls `SetValue()` on the variable, so the variable's own type decides how the value is stored.
- `Parser` uses the regular expression `^[A-Za-z_]\w*\s*=(?!=)`: a name at the start of the line followed by "=" but not "==". Only then does it ask the factory for the command "=". `peek x = nums 5` does not match because "peek" is followed by a space and "x", not "=".
- `VariableExampleTests` contains Dr Mullier's four int/real programs exactly, with their \r\n line endings, and checks every shape, colour and written value.

**Critique (drafted with AI help, checked and edited by me):**
- Variables are added to the program when the line is compiled, not when it runs. This makes undeclared variables a syntax error (as in Dr Mullier's video), but it means a variable can be used on a later line even if the declaring line would never run (for example inside an if in Feature 3). That is the same in many simple interpreters, but it is a limitation.
- Re-running a declaration (for example inside a loop in Feature 3) resets the variable to its starting value, which is what the BOOSE examples expect but should be checked in Feature 3.
- Variable names are not checked against command names, so `int circle` is allowed. It cannot cause a wrong result, because the command word is always the first word of the line, but it could be confusing.
- The factory key "=" for assignments is not a word a user would type, which keeps the Factory pattern for every command, including assignments.

**Commit:** Feature 2 part 2: int, real and assignment commands with unit tests and the int/real example programs

---

### Entry 36 – 2026-12-22 12:50 – Branch: `feature2-boose-variables`

**Prompt:**
```
HERE
```
[Screenshot: dotnet build with no warnings; dotnet test "total: 64, failed: 0, succeeded: 64"; grep count 36; dry run 9; git commit "Feature 2 part 2…" (9 files changed, 1421 insertions, 4 deletions); git push "33a3617..f56a0c7"]

**AI actions:** The AI fetched my repo (read-only) and checked commit f56a0c7: all 8 files identical to its copies and 36 log headings. It wrote the array commands. The first build failed with 7 errors "'Array' does not contain a definition for 'Empty'" because the new class BOOSE.Commands.Array hides .NET's System.Array inside the BOOSE.Commands namespace; the AI changed `Array.Empty` to `System.Array.Empty` in the 5 older files that used it, rebuilt (0 warnings), ran all tests against its stand-in for MSTest (76 passed), copied Dr Mullier's six 2Variables programs into ExamplePrograms/2Variables, and compiled the app code against its Avalonia stand-in.

**AI response (full):**
````
Part 2 is on GitHub, and I've checked it read-only: commit `f56a0c7`, all 8 files identical to mine, and 36 log headings.

**Feature 2, part 3 of 3: arrays** (`f2_part3.zip`, 18 files)

**New commands:**
- **`array int nums 10`** or **`array real prices 10`**: slots 0 to 9, all starting at 0.
- **`poke nums 5 = 99`**: stores a value in a slot.
- **`peek x = nums 5`**: copies a slot into a variable.
- The index and the value can be expressions, e.g. `poke nums i + 1 = i * 10`. `Peek` and `Poke` extend `Array`, as in Duncan's class design.

**How errors are reported:**
- An index outside the array is a **runtime** error: "Index 10 is outside array "nums" (0 to 9)".
- These are **syntax** errors, caught before the program runs:
  - an array that hasn't been declared
  - `poke` into something that isn't an array
  - `peek` into a variable that hasn't been declared
  - `array string …` (the type must be `int` or `real`)
- Using an array directly in an expression gives the message "use peek".

**Other changes:**
- **One fix of my own:** .NET has its own class called `Array`, so in 5 files I wrote `System.Array.Empty` in full. That's why `Command.cs`, `Int.cs`, `Real.cs`, `Assignment.cs` and `Write.cs` are in the zip too. Only that one line changed in each.
- **`ExamplePrograms/2Variables`:** Duncan's 6 Variables programs, unchanged, so the **Load...** button can open them.
- **Tests:** 12 new (10 in `ArrayTests`, plus Duncan's 2 array examples), **76 in total**.

Here: 0 warnings, and all 76 tests pass.

## On your Mac

**1.** Download `f2_part3.zip`, then run these one at a time:
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f2_part3.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings** and **total: 76, failed: 0, succeeded: 76**. 📸 Take a screenshot.

**2.** Start the app:
```
dotnet run --project BOOSEApp
```

**3. Test A.** Click **Load...**, then **Desktop → ASEportfolio2026 → 02Assignment2_BOOSE_ProgrammingLanguage → ExamplePrograms → 2Variables**. Open **`2unrestrictedReals.boose`** and click **Run**.
You should see **155.0** and **174.044086** in blue. 📸 Take a screenshot.

**4. Test B.** Click **Load...** again. Open **`3restrictedArrays.boose`** (same folder) and click **Run**.
You should see a **black circle at the top-left corner** (only a quarter shows) and **£99.99**. 📸 Take a screenshot.

Send me the 3 screenshots. **Don't commit yet.**

[Attached: f2_part3.zip containing the files below]

--- BOOSE/Commands/Array.cs ---
```csharp
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// array int name size or array real name size – declares an array with a fixed number
    /// of slots, numbered from 0, e.g. array int nums 10 has slots 0 to 9. Every slot starts at 0.
    /// Slots are read with peek and written with poke (<see cref="Peek"/> and <see cref="Poke"/>
    /// extend this class, as in Dr Mullier's class design).
    /// </summary>
    public class Array : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Array()
        {
        }

        /// <summary>True for an array of reals, false for an array of ints.</summary>
        public bool IsReal { get; private set; }

        /// <summary>The size as written in the program, e.g. "10".</summary>
        public string SizeExpression { get; private set; } = string.Empty;

        /// <summary>
        /// Keeps everything after the command word as one parameter.
        /// </summary>
        /// <param name="ParameterList">The text after the command word.</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? System.Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks "int|real name size" and adds the array to the program at compile time.
        /// </summary>
        /// <param name="parameter">The text after "array" as one item.</param>
        /// <exception cref="CommandException">Thrown if a part is missing or the type is not int or real.</exception>
        /// <exception cref="VarException">Thrown if the name is not allowed or already declared.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string[] parts = (parameter.Length == 0 ? string.Empty : parameter[0])
                .Split((char[]?)null, 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3)
            {
                throw new CommandException($"{Name} needs a type, a name and a size, e.g. {Name} int nums 10");
            }

            string type = parts[0].ToLowerInvariant();
            if (type != "int" && type != "real")
            {
                throw new CommandException($"The array type must be int or real, not \"{parts[0]}\"");
            }

            CheckVariableName(parts[1]);
            if (Program.VariableExists(parts[1]))
            {
                throw new VarException($"Variable \"{parts[1]}\" has already been declared");
            }

            Program.ValidateExpression(parts[2]);

            IsReal = type == "real";
            VarName = parts[1];
            SizeExpression = parts[2];
            Program.AddVariable(this);
        }

        /// <summary>
        /// Creates the array with every slot set to 0.
        /// </summary>
        /// <exception cref="VarException">Thrown if the size is less than 1.</exception>
        public override void Execute()
        {
            int size = EvaluateInteger(SizeExpression);
            if (size < 1)
            {
                throw new VarException($"The size of array \"{VarName}\" must be at least 1, not {size}");
            }

            Value = IsReal ? new double[size] : (object)new int[size];
        }

        /// <summary>
        /// An array cannot be used directly in an expression; peek must be used to read a slot.
        /// </summary>
        /// <returns>Never returns.</returns>
        /// <exception cref="VarException">Always thrown.</exception>
        public override BooseValue GetValue()
        {
            throw new VarException($"\"{VarName}\" is an array: use peek to read one of its slots");
        }

        /// <summary>
        /// Reads one slot.
        /// </summary>
        /// <param name="index">The slot number, from 0.</param>
        /// <returns>The value in the slot.</returns>
        /// <exception cref="VarException">Thrown if the index is outside the array or the array has not been created.</exception>
        public BooseValue GetElement(int index)
        {
            CheckIndex(index);
            return Value is double[] reals ? BooseValue.FromReal(reals[index]) : BooseValue.FromInt(((int[])Value)[index]);
        }

        /// <summary>
        /// Writes one slot. A real stored in an int array is cut down to its whole part.
        /// </summary>
        /// <param name="index">The slot number, from 0.</param>
        /// <param name="value">The value to store.</param>
        /// <exception cref="VarException">Thrown if the index is outside the array or the array has not been created.</exception>
        /// <exception cref="ExpressionException">Thrown if the value is not a number.</exception>
        public void SetElement(int index, BooseValue value)
        {
            CheckIndex(index);
            if (Value is double[] reals)
            {
                reals[index] = value.AsReal();
            }
            else
            {
                ((int[])Value)[index] = value.AsInt();
            }
        }

        /// <summary>
        /// Finds the array with the given name, for peek and poke.
        /// </summary>
        /// <param name="arrayName">The array's name.</param>
        /// <returns>The array.</returns>
        /// <exception cref="VarException">Thrown if there is no variable with that name or it is not an array.</exception>
        protected Array FindArray(string arrayName)
        {
            if (Program.GetVariable(arrayName) is not Array array)
            {
                throw new VarException($"\"{arrayName}\" is not an array");
            }

            return array;
        }

        /// <summary>
        /// Splits "nums 5" into the array name and the index expression, and checks both at compile time.
        /// </summary>
        /// <param name="text">The text, e.g. "nums i + 1".</param>
        /// <returns>The array name and the index expression.</returns>
        /// <exception cref="CommandException">Thrown if the index is missing.</exception>
        /// <exception cref="VarException">Thrown if the array has not been declared or is not an array.</exception>
        protected (string ArrayName, string Index) CheckArrayAndIndex(string text)
        {
            string[] parts = text.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                throw new CommandException($"{Name} needs an array name and an index, e.g. nums 5");
            }

            if (!Program.VariableExists(parts[0]))
            {
                throw new VarException($"Array \"{parts[0]}\" has not been declared");
            }

            FindArray(parts[0]);
            Program.ValidateExpression(parts[1]);
            return (parts[0], parts[1]);
        }

        private void CheckIndex(int index)
        {
            int length = Value switch
            {
                int[] ints => ints.Length,
                double[] reals => reals.Length,
                _ => throw new VarException($"Array \"{VarName}\" has not been created yet")
            };

            if (index < 0 || index >= length)
            {
                throw new VarException($"Index {index} is outside array \"{VarName}\" (0 to {length - 1})");
            }
        }
    }
}
```

--- BOOSE/Commands/Poke.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// poke arrayName index = value – stores a value in one slot of an array,
    /// e.g. poke nums 5 = 99. The index and the value can be expressions.
    /// </summary>
    public class Poke : Array
    {
        private string arrayName = string.Empty;
        private string indexExpression = string.Empty;

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Poke()
        {
        }

        /// <summary>
        /// Checks "arrayName index = value": the array must have been declared, and the
        /// index and value must be correctly written expressions.
        /// </summary>
        /// <param name="parameter">The text after "poke" as one item.</param>
        /// <exception cref="CommandException">Thrown if "=" or a part is missing.</exception>
        /// <exception cref="VarException">Thrown if the array has not been declared or is not an array.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            int equals = text.IndexOf('=');
            if (equals < 0 || text.Substring(equals + 1).Trim().Length == 0)
            {
                throw new CommandException($"{Name} needs \"array index = value\", e.g. {Name} nums 5 = 99");
            }

            (arrayName, indexExpression) = CheckArrayAndIndex(text.Substring(0, equals));
            Expression = text.Substring(equals + 1).Trim();
            Program.ValidateExpression(Expression);
        }

        /// <summary>
        /// Works out the index and the value and stores the value in that slot.
        /// </summary>
        public override void Execute()
        {
            FindArray(arrayName).SetElement(EvaluateInteger(indexExpression), Program.Evaluate(Expression));
        }
    }
}
```

--- BOOSE/Commands/Peek.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// peek variable = arrayName index – copies one slot of an array into a variable,
    /// e.g. peek x = nums 5. The index can be an expression.
    /// </summary>
    public class Peek : Array
    {
        private string arrayName = string.Empty;
        private string indexExpression = string.Empty;

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Peek()
        {
        }

        /// <summary>
        /// Checks "variable = arrayName index": the variable and the array must have been
        /// declared, and the index must be a correctly written expression.
        /// </summary>
        /// <param name="parameter">The text after "peek" as one item.</param>
        /// <exception cref="CommandException">Thrown if "=" or a part is missing.</exception>
        /// <exception cref="VarException">Thrown if the variable or array has not been declared, or the variable is an array.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            int equals = text.IndexOf('=');
            if (equals < 0)
            {
                throw new CommandException($"{Name} needs \"variable = array index\", e.g. {Name} x = nums 5");
            }

            string target = text.Substring(0, equals).Trim();
            if (!Program.VariableExists(target))
            {
                throw new VarException($"Variable \"{target}\" has not been declared");
            }

            if (Program.GetVariable(target) is Array)
            {
                throw new VarException($"\"{target}\" is an array: peek needs an int or real variable to copy into");
            }

            (arrayName, indexExpression) = CheckArrayAndIndex(text.Substring(equals + 1));
            VarName = target;
        }

        /// <summary>
        /// Works out the index and copies that slot into the variable.
        /// </summary>
        public override void Execute()
        {
            Program.GetVariable(VarName).SetValue(FindArray(arrayName).GetElement(EvaluateInteger(indexExpression)));
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/CommandFactory.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Makes BOOSE command objects from their names (the Factory design pattern). The
    /// parser only asks for "a command called X" and does not need to know the command classes.
    /// To add commands, extend this class, override <see cref="CreateCommand"/> for the new
    /// names and call base.CreateCommand() for the rest.
    /// </summary>
    public class CommandFactory : ICommandFactory
    {
        /// <summary>
        /// Makes a command from its name. Case and surrounding spaces are ignored.
        /// </summary>
        /// <param name="commandType">The command word, e.g. "moveto".</param>
        /// <returns>A new, blank command object.</returns>
        /// <exception cref="FactoryException">Thrown if there is no such command.</exception>
        public virtual ICommand MakeCommand(string commandType)
        {
            string name = (commandType ?? string.Empty).Trim().ToLowerInvariant();
            Command command = CreateCommand(name)
                ?? throw new FactoryException($"No such command \"{(commandType ?? string.Empty).Trim()}\"");
            command.Name = name;
            return command;
        }

        /// <summary>
        /// Creates the command object for a lower-case command name.
        /// </summary>
        /// <param name="name">The command name in lower case.</param>
        /// <returns>The new command, or null if there is no such command.</returns>
        protected virtual Command? CreateCommand(string name)
        {
            switch (name)
            {
                case "moveto":
                    return new MoveTo();
                case "drawto":
                    return new DrawTo();
                case "circle":
                    return new Circle();
                case "rect":
                    return new Rect();
                case "pen":
                case "pencolour":
                    return new PenColour();
                case "write":
                    return new Write();
                case "int":
                    return new Int();
                case "real":
                    return new Real();
                case "=":
                    return new Assignment();
                case "array":
                    return new Commands.Array();
                case "poke":
                    return new Poke();
                case "peek":
                    return new Peek();
                default:
                    return null;
            }
        }
    }
}
```

--- BOOSE/Commands/Command.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for all BOOSE commands (the Command design pattern: each line
    /// of a program becomes an object that the <see cref="StoredProgram"/> can execute later).
    /// It stores the command's parameter list, splits it into separate parameters,
    /// checks them when the program is compiled, and adds itself to the program.
    /// </summary>
    public abstract class Command : ICommand
    {
        /// <summary>The program this command belongs to.</summary>
        protected StoredProgram? program;

        /// <summary>The raw parameter list, e.g. "100,150".</summary>
        protected string parameterList = string.Empty;

        /// <summary>The parameters after splitting at the commas, e.g. { "100", "150" }.</summary>
        protected string[] parameters = System.Array.Empty<string>();

        /// <summary>
        /// Blank constructor; commands are made by a <see cref="CommandFactory"/>.
        /// </summary>
        protected Command()
        {
            Name = GetType().Name.ToLowerInvariant();
        }

        /// <summary>
        /// The command word used in the program, e.g. "moveto" or "pen".
        /// Set by the <see cref="CommandFactory"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Line number of this command in the program text (1 for the first line).
        /// Set by the <see cref="Parser"/> and used in error messages.
        /// </summary>
        public int LineNumber { get; set; }

        /// <summary>The program this command belongs to.</summary>
        /// <exception cref="CommandException">Thrown if Set() has not been called yet.</exception>
        public StoredProgram Program
        {
            get => program ?? throw new CommandException($"{Name} has not been added to a program");
            set => program = value;
        }

        /// <summary>The raw parameter list, e.g. "100,150".</summary>
        public string ParameterList => parameterList;

        /// <summary>The parameters after splitting at the commas.</summary>
        public string[] Parameters
        {
            get => parameters;
            set => parameters = value ?? System.Array.Empty<string>();
        }

        /// <summary>
        /// Connects the command to its program and stores its parameter list.
        /// </summary>
        /// <param name="Program">The program this command belongs to.</param>
        /// <param name="Params">The text after the command word, e.g. "100,150".</param>
        public virtual void Set(StoredProgram Program, string Params)
        {
            program = Program;
            parameterList = (Params ?? string.Empty).Trim();
        }

        /// <summary>
        /// Splits the parameter list, checks the parameters (a syntax check, so errors are
        /// found before the program runs) and adds this command to its program.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the parameters are wrong.</exception>
        public virtual void Compile()
        {
            ProcessParameters(parameterList);
            CheckParameters(parameters);
            Program.Add(this);
        }

        /// <summary>
        /// Carries out the command. Derived commands override this to do their job.
        /// </summary>
        public abstract void Execute();

        /// <summary>
        /// Checks the parameters and throws a <see cref="CommandException"/> if they are wrong.
        /// </summary>
        /// <param name="parameter">The parameters after splitting.</param>
        public abstract void CheckParameters(string[] parameter);

        /// <summary>
        /// Splits a comma-separated parameter list into separate, trimmed parameters
        /// and stores them in <see cref="Parameters"/>. An empty list gives no parameters.
        /// </summary>
        /// <param name="ParameterList">The raw parameter list, e.g. "100, 150".</param>
        /// <returns>The number of parameters.</returns>
        public virtual int ProcessParameters(string ParameterList)
        {
            if (string.IsNullOrWhiteSpace(ParameterList))
            {
                parameters = System.Array.Empty<string>();
            }
            else
            {
                parameters = ParameterList.Split(',').Select(p => p.Trim()).ToArray();
            }

            return parameters.Length;
        }

        /// <summary>
        /// Checks at compile time that a parameter is a correctly written expression whose
        /// variables have all been declared, e.g. "150", "radius" or "2 * radius".
        /// </summary>
        /// <param name="parameter">One parameter.</param>
        /// <exception cref="ExpressionException">Thrown if the expression is badly written.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that has not been declared.</exception>
        protected virtual void CheckIntegerParameter(string parameter)
        {
            if (string.IsNullOrWhiteSpace(parameter))
            {
                throw new CommandException($"A parameter of {Name} is empty");
            }

            Program.ValidateExpression(parameter);
        }

        /// <summary>
        /// Works out the whole-number value of a parameter when the command runs.
        /// A real value is cut down to its whole part (7.9 becomes 7).
        /// </summary>
        /// <param name="parameter">One parameter, e.g. "150" or "2 * radius".</param>
        /// <returns>Its value.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is not a number.</exception>
        protected virtual int EvaluateInteger(string parameter)
        {
            return Program.Evaluate(parameter).AsInt();
        }

        /// <summary>
        /// The command as it would appear in a program, e.g. "moveto 100,150".
        /// </summary>
        /// <returns>The command word and its parameter list.</returns>
        public override string ToString()
        {
            return $"{Name} {parameterList}".Trim();
        }
    }
}
```

--- BOOSE/Commands/Int.cs ---
```csharp
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// int name or int name = expression – declares a whole-number variable, e.g. int radius = 50.
    /// Without an expression the variable starts at 0. A real value is cut down to its whole part.
    /// </summary>
    public class Int : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Int()
        {
            Value = 0;
        }

        /// <summary>
        /// Keeps everything after "int" as one parameter (the name and the optional expression).
        /// </summary>
        /// <param name="ParameterList">The text after "int".</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? System.Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks the declaration and adds the variable to the program (see <see cref="Evaluation.DeclareVariable"/>).
        /// </summary>
        /// <param name="parameter">The declaration as one item.</param>
        public override void CheckParameters(string[] parameter)
        {
            DeclareVariable(parameter.Length == 0 ? string.Empty : parameter[0]);
        }

        /// <summary>
        /// Gives the variable its starting value: the expression's value, or 0.
        /// </summary>
        public override void Execute()
        {
            SetValue(Expression.Length == 0 ? BooseValue.FromInt(0) : Program.Evaluate(Expression));
        }

        /// <summary>
        /// Stores a value as a whole number (7.9 becomes 7).
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the value is not a number.</exception>
        public override void SetValue(BooseValue value)
        {
            Value = value.AsInt();
        }
    }
}
```

--- BOOSE/Commands/Real.cs ---
```csharp
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// real name or real name = expression – declares a variable that can hold a number with
    /// a decimal part, e.g. real pi = 3.14159. Without an expression the variable starts at 0.0.
    /// </summary>
    public class Real : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Real()
        {
            Value = 0.0;
        }

        /// <summary>
        /// Keeps everything after "real" as one parameter (the name and the optional expression).
        /// </summary>
        /// <param name="ParameterList">The text after "real".</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? System.Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks the declaration and adds the variable to the program (see <see cref="Evaluation.DeclareVariable"/>).
        /// </summary>
        /// <param name="parameter">The declaration as one item.</param>
        public override void CheckParameters(string[] parameter)
        {
            DeclareVariable(parameter.Length == 0 ? string.Empty : parameter[0]);
        }

        /// <summary>
        /// Gives the variable its starting value: the expression's value, or 0.0.
        /// </summary>
        public override void Execute()
        {
            SetValue(Expression.Length == 0 ? BooseValue.FromReal(0.0) : Program.Evaluate(Expression));
        }

        /// <summary>
        /// Stores a value as a real (5 becomes 5.0).
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the value is not a number.</exception>
        public override void SetValue(BooseValue value)
        {
            Value = value.AsReal();
        }
    }
}
```

--- BOOSE/Commands/Assignment.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// name = expression – gives a declared variable a new value, e.g. width = 2 * radius.
    /// The <see cref="BOOSEarchitecture.Parser"/> recognises these lines and asks the
    /// <see cref="BOOSEarchitecture.CommandFactory"/> for the command "=", passing the whole line.
    /// </summary>
    public class Assignment : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Assignment()
        {
        }

        /// <summary>
        /// Keeps the whole line ("width = 2 * radius") as one parameter.
        /// </summary>
        /// <param name="ParameterList">The whole assignment line.</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? System.Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Splits the line at the first "=", and checks that the variable has been declared
        /// and that the expression is correctly written.
        /// </summary>
        /// <param name="parameter">The whole line as one item.</param>
        /// <exception cref="CommandException">Thrown if there is no "=" or nothing after it.</exception>
        /// <exception cref="VarException">Thrown if the variable has not been declared.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            int equals = text.IndexOf('=');
            if (equals < 0)
            {
                throw new CommandException("An assignment needs \"=\", e.g. width = 2 * radius");
            }

            string name = text.Substring(0, equals).Trim();
            string expression = text.Substring(equals + 1).Trim();
            if (expression.Length == 0)
            {
                throw new CommandException($"There is nothing after \"=\" in the assignment to \"{name}\"");
            }

            if (!Program.VariableExists(name))
            {
                throw new VarException($"Variable \"{name}\" has not been declared");
            }

            Program.ValidateExpression(expression);
            VarName = name;
            Expression = expression;
        }

        /// <summary>
        /// Works out the expression and stores it in the variable (which converts it to int or real).
        /// </summary>
        public override void Execute()
        {
            Program.GetVariable(VarName).SetValue(Program.Evaluate(Expression));
        }
    }
}
```

--- BOOSE/Commands/Write.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// write expression – writes the result of an expression at the pen position, in the pen colour,
    /// e.g. write 42, write "Hello", write length * width, write "£" + y.
    /// Everything after the command word is one expression, so commas inside text are kept.
    /// </summary>
    public class Write : CanvasCommand
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Write()
        {
        }

        /// <summary>
        /// Keeps the whole parameter list as one parameter instead of splitting it at the commas.
        /// </summary>
        /// <param name="ParameterList">The text after "write".</param>
        /// <returns>1 if there is something to write, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList)
                ? System.Array.Empty<string>()
                : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks there is something to write and that it is a correctly written expression
        /// whose variables have been declared.
        /// </summary>
        /// <param name="parameter">The parameter list as one item.</param>
        /// <exception cref="CommandException">Thrown if there is nothing after "write".</exception>
        public override void CheckParameters(string[] parameter)
        {
            if (parameter.Length != 1)
            {
                throw new CommandException($"Invalid number of parameters in {Name}, should have something to write");
            }

            Program.ValidateExpression(parameter[0]);
        }

        /// <summary>
        /// Works out the text and writes it on the canvas.
        /// </summary>
        public override void Execute()
        {
            Canvas.WriteText(EvaluateText(parameters[0]));
        }

        /// <summary>
        /// Works out the expression and returns it as text (reals always show a decimal point).
        /// </summary>
        /// <param name="text">The expression as written in the program.</param>
        /// <returns>The text to write.</returns>
        /// <exception cref="StoredProgramException">Thrown if it cannot be worked out.</exception>
        protected virtual string EvaluateText(string text)
        {
            return Program.EvaluateExpression(text);
        }
    }
}
```

--- BOOSE.Tests/ArrayTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="BOOSE.Commands.Array"/>, <see cref="Poke"/> and <see cref="Peek"/> commands.
    /// </summary>
    [TestClass]
    public sealed class ArrayTests
    {
        /// <summary>
        /// Runs a program and returns the text of the last thing written.
        /// </summary>
        /// <param name="program">The program.</param>
        /// <returns>The text of the last TextShape.</returns>
        private static string LastWritten(string program)
        {
            Canvas canvas = TestHelper.Run(program);
            return ((TextShape)canvas.Shapes[canvas.Shapes.Count - 1]).Text;
        }

        /// <summary>
        /// A value poked into an int array can be peeked back out.
        /// </summary>
        [TestMethod]
        public void IntArray_PokeThenPeek_GivesTheValue()
        {
            Assert.AreEqual("99", LastWritten("int x\narray int nums 10\npoke nums 5 = 99\npeek x = nums 5\nwrite x"));
        }

        /// <summary>
        /// Real arrays keep the decimal part: "£" + y gives £99.99, as in Dr Mullier's screenshot.
        /// </summary>
        [TestMethod]
        public void RealArray_PokeThenPeek_KeepsDecimals()
        {
            Assert.AreEqual("£99.99", LastWritten("real y\narray real prices 10\npoke prices 5 = 99.99\npeek y = prices 5\nwrite \"£\"+y"));
        }

        /// <summary>
        /// Every slot starts at 0.
        /// </summary>
        [TestMethod]
        public void NewArray_SlotsStartAtZero()
        {
            Assert.AreEqual("0", LastWritten("int x = 7\narray int nums 3\npeek x = nums 2\nwrite x"));
        }

        /// <summary>
        /// The index and the value can be expressions.
        /// </summary>
        [TestMethod]
        public void IndexAndValue_CanBeExpressions()
        {
            Assert.AreEqual("20", LastWritten("int i = 2\nint x\narray int nums 5\npoke nums i + 1 = i * 10\npeek x = nums 3\nwrite x"));
        }

        /// <summary>
        /// A real stored in an int array is cut down to its whole part.
        /// </summary>
        [TestMethod]
        public void IntArray_RealValue_IsCutDown()
        {
            Assert.AreEqual("7", LastWritten("int x\narray int nums 2\npoke nums 0 = 7.9\npeek x = nums 0\nwrite x"));
        }

        /// <summary>
        /// The factory makes Array, Poke and Peek objects.
        /// </summary>
        [TestMethod]
        public void Factory_MakesArrayCommands()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<BOOSE.Commands.Array>(factory.MakeCommand("array"));
            Assert.IsInstanceOfType<Poke>(factory.MakeCommand("poke"));
            Assert.IsInstanceOfType<Peek>(factory.MakeCommand("peek"));
        }

        /// <summary>
        /// An index outside the array is a run-time error that names the line and the range.
        /// </summary>
        [TestMethod]
        public void IndexOutsideArray_IsRuntimeError()
        {
            StoredProgramException e1 = Assert.ThrowsExactly<StoredProgramException>(
                () => TestHelper.Run("array int nums 10\npoke nums 10 = 1"));
            StoredProgramException e2 = Assert.ThrowsExactly<StoredProgramException>(
                () => TestHelper.Run("int x\narray int nums 10\npeek x = nums -1"));

            Assert.Contains("line 2", e1.Message);
            Assert.Contains("0 to 9", e1.Message);
            Assert.Contains("line 3", e2.Message);
        }

        /// <summary>
        /// An array size of 0 is a run-time error.
        /// </summary>
        [TestMethod]
        public void ArraySizeZero_IsRuntimeError()
        {
            Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("array int nums 0"));
        }

        /// <summary>
        /// Using an array that has not been declared, poking into an int, peeking into an
        /// undeclared variable and an unknown array type are all syntax errors.
        /// </summary>
        [TestMethod]
        public void WrongArrayCommands_AreSyntaxErrors()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run(
                "poke nums 5 = 99\nint x\npoke x 1 = 5\npeek total = nums 1\narray string words 10"));

            Assert.HasCount(4, e.Message.Split('\n'));
            Assert.Contains("Line 1: Array \"nums\" has not been declared", e.Message);
            Assert.Contains("Line 3: \"x\" is not an array", e.Message);
            Assert.Contains("Line 4: Variable \"total\" has not been declared", e.Message);
            Assert.Contains("Line 5: The array type must be int or real", e.Message);
        }

        /// <summary>
        /// An array cannot be used directly in an expression (peek must be used), which is a run-time error.
        /// </summary>
        [TestMethod]
        public void ArrayInExpression_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(
                () => TestHelper.Run("array int nums 3\nwrite nums"));

            Assert.Contains("use peek", e.Message);
        }
    }
}
```

--- BOOSE.Tests/VariableExampleTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSE.Tests
{
    /// <summary>
    /// Runs Dr Mullier's 2Variables example programs (copied exactly) and checks what they draw.
    /// </summary>
    [TestClass]
    public sealed class VariableExampleTests
    {
        /// <summary>The example program 2Variables/1restrictedInts.boose.</summary>
        private const string RestrictedInts =
            "*use of variables that won't violate restrictions\r\n" +
            "int radius = 50\r\n" +
            "int width\r\n" +
            "width = 2*radius\r\n" +
            "int height = 100\r\n" +
            "int colour = 255\r\n" +
            "pen colour,0,0\r\n" +
            "moveto 100, 100\r\n" +
            "circle radius\r\n" +
            "pen 0,colour,0\r\n" +
            "rect width, height\r\n";

        /// <summary>The example program 2Variables/1unrestrictedInts.boose.</summary>
        private const string UnrestrictedInts =
            "*use of variables that will violate restrictions, need to run replace int class to get this to run\r\n" +
            "int radius = 50\r\n" +
            "int width\r\n" +
            "int number\r\n" +
            "width = 2*radius\r\n" +
            "int height = 100\r\n" +
            "int red = 255\r\n" +
            "int green = 128\r\n" +
            "pen red,0,0\r\n" +
            "moveto 100, 100\r\n" +
            "circle radius\r\n" +
            "rect width, height\r\n" +
            "pen red,0,0\r\n" +
            "moveto 150, 150\r\n" +
            "circle radius\r\n" +
            "\r\n";

        /// <summary>The example program 2Variables/2restrictedReals.boose.</summary>
        private const string RestrictedReals =
            "*demonstrate use of real values with no restriction violations\r\n" +
            "pen 0,0,255\r\n" +
            "real length = 15.5\r\n" +
            "real width = 10.0\r\n" +
            "write length * width";

        /// <summary>The example program 2Variables/2unrestrictedReals.boose.</summary>
        private const string UnrestrictedReals =
            "*demonstrate use of real values which violates restrictions. You will need to replace the Real class to get this working\r\n" +
            "pen 0,0,255\r\n" +
            "real length = 15.5\r\n" +
            "real width = 10.0\r\n" +
            "real pi = 3.14159\r\n" +
            "real radius = 27.7\r\n" +
            "real circ = 2 * pi * radius\r\n" +
            "real another\r\n" +
            "real more\r\n" +
            "moveto 100,100\r\n" +
            "write length * width\r\n" +
            "moveto 100,125\r\n" +
            "write circ";


        /// <summary>The example program 2Variables/3restrictedArrays.boose.</summary>
        private const string RestrictedArrays =
            "int x = 0\r\n" +
            "real y\r\n" +
            "array int nums 10\r\n" +
            "poke nums 5 = 99\r\n" +
            "peek x = nums 5\r\n" +
            "circle x\r\n" +
            "array real prices 10\r\n" +
            "poke prices 5 = 99.99\r\n" +
            "peek y = prices 5\r\n" +
            "write \"£\"+y";

        /// <summary>The example program 2Variables/3unrestrictedArrays.boose.</summary>
        private const string UnrestrictedArrays =
            "*unrestricted array example, you will need to replace the Array class to get this to run.\r\n" +
            "int x\r\n" +
            "real y\r\n" +
            "array int nums 10\r\n" +
            "array real prices 10\r\n" +
            "array real logs 10\r\n" +
            "poke nums 5 = 99\r\n" +
            "peek x = nums 5\r\n" +
            "circle x\r\n" +
            "poke prices 5 = 99.99\r\n" +
            "peek y = prices 5\r\n" +
            "write \"£\"+y";

        /// <summary>
        /// 1restrictedInts draws a red circle of radius 50 and a green 100 x 100 rectangle at 100,100.
        /// </summary>
        [TestMethod]
        public void RestrictedInts_DrawsRedCircleAndGreenRectangle()
        {
            Canvas canvas = TestHelper.Run(RestrictedInts);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 100, 50, false, new Colour(255, 0, 0)), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(100, 100, 100, 100, false, new Colour(0, 255, 0)), canvas.Shapes[1]);
        }

        /// <summary>
        /// 1unrestrictedInts draws two red circles and a red rectangle.
        /// </summary>
        [TestMethod]
        public void UnrestrictedInts_DrawsTwoCirclesAndARectangle()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedInts);
            var red = new Colour(255, 0, 0);

            Assert.HasCount(3, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 100, 50, false, red), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(100, 100, 100, 100, false, red), canvas.Shapes[1]);
            Assert.AreEqual(new CircleShape(150, 150, 50, false, red), canvas.Shapes[2]);
        }

        /// <summary>
        /// 2restrictedReals writes 155.0 in blue.
        /// </summary>
        [TestMethod]
        public void RestrictedReals_Writes155Point0()
        {
            Canvas canvas = TestHelper.Run(RestrictedReals);

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new TextShape(0, 0, "155.0", new Colour(0, 0, 255)), canvas.Shapes[0]);
        }

        /// <summary>
        /// 2unrestrictedReals writes 155.0 and 174.044086, matching Dr Mullier's screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedReals_WritesLikeTheScreenshot()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedReals);
            var blue = new Colour(0, 0, 255);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new TextShape(100, 100, "155.0", blue), canvas.Shapes[0]);
            Assert.AreEqual(new TextShape(100, 125, "174.044086", blue), canvas.Shapes[1]);
        }
        /// <summary>
        /// 3restrictedArrays draws a circle of radius 99 (peeked from nums) and writes £99.99 (peeked from prices).
        /// </summary>
        [TestMethod]
        public void RestrictedArrays_DrawsCircle99AndWritesPrice()
        {
            Canvas canvas = TestHelper.Run(RestrictedArrays);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 99, false, Colour.Black), canvas.Shapes[0]);
            Assert.AreEqual(new TextShape(0, 0, "£99.99", Colour.Black), canvas.Shapes[1]);
        }

        /// <summary>
        /// 3unrestrictedArrays (three arrays) draws the same circle and writes the same price.
        /// </summary>
        [TestMethod]
        public void UnrestrictedArrays_DrawsCircle99AndWritesPrice()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedArrays);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 99, false, Colour.Black), canvas.Shapes[0]);
            Assert.AreEqual(new TextShape(0, 0, "£99.99", Colour.Black), canvas.Shapes[1]);
        }
    }
}
```

--- ExamplePrograms/README.md ---
```markdown
# BOOSE example programs

These are Dr Duncan Mullier's example BOOSE programs, copied unchanged from
https://github.com/dmullier/BOOSE-Docs (folder `BOOSEexamplePrograms`), so they can be opened with the
**Load...** button in BOOSEApp. More folders are added with each feature.

| Folder | Feature |
|---|---|
| `1BasicDrawing` | Feature 1 – basic drawing commands |
| `2Variables` | Feature 2 – int, real and array variables |
```

--- ExamplePrograms/2Variables/1restrictedInts.boose ---
```text
*use of variables that won't violate restrictions
int radius = 50
int width
width = 2*radius
int height = 100
int colour = 255
pen colour,0,0
moveto 100, 100
circle radius
pen 0,colour,0
rect width, height
```

--- ExamplePrograms/2Variables/1unrestrictedInts.boose ---
```text
*use of variables that will violate restrictions, need to run replace int class to get this to run
int radius = 50
int width
int number
width = 2*radius
int height = 100
int red = 255
int green = 128
pen red,0,0
moveto 100, 100
circle radius
rect width, height
pen red,0,0
moveto 150, 150
circle radius
```

--- ExamplePrograms/2Variables/2restrictedReals.boose ---
```text
*demonstrate use of real values with no restriction violations
pen 0,0,255
real length = 15.5
real width = 10.0
write length * width
```

--- ExamplePrograms/2Variables/2unrestrictedReals.boose ---
```text
*demonstrate use of real values which violates restrictions. You will need to replace the Real class to get this working
pen 0,0,255
real length = 15.5
real width = 10.0
real pi = 3.14159
real radius = 27.7
real circ = 2 * pi * radius
real another
real more
moveto 100,100
write length * width
moveto 100,125
write circ
```

--- ExamplePrograms/2Variables/3restrictedArrays.boose ---
```text
int x = 0
real y
array int nums 10
poke nums 5 = 99
peek x = nums 5
circle x
array real prices 10
poke prices 5 = 99.99
peek y = prices 5
write "£"+y
```

--- ExamplePrograms/2Variables/3unrestrictedArrays.boose ---
```text
*unrestricted array example, you will need to replace the Array class to get this to run.
int x
real y
array int nums 10
array real prices 10
array real logs 10
poke nums 5 = 99
peek x = nums 5
circle x
poke prices 5 = 99.99
peek y = prices 5
write "£"+y
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `Array` extends `Evaluation`. `CheckParameters()` splits "int nums 10" into a type, a name and a size expression (the size can be an expression, so it takes everything after the name), checks the type is int or real, checks the name and that it is new, validates the size, and adds the array to the program at compile time like int and real. `Execute()` evaluates the size (at least 1) and creates an `int[]` or `double[]`, so every slot starts at 0.
- `GetElement()` and `SetElement()` check the index first (`CheckIndex()`), and convert the value to the array's type (`AsInt()` cuts reals down, `AsReal()`). `GetValue()` always throws a VarException, so an array name used directly in an expression gives the message "use peek".
- `Poke` and `Peek` extend `Array` (as in Dr Mullier's class tree) and reuse `FindArray()` and `CheckArrayAndIndex()`. `Poke` splits "nums 5 = 99" at "=" into the array and index on the left and the value on the right. `Peek` splits "x = nums 5" into the target variable on the left and the array and index on the right; the target must be an int or real, not another array. At run time, `Poke` evaluates the index and value and calls `SetElement()`; `Peek` calls `GetElement()` and passes the result to the target's `SetValue()`.
- `WrongArrayCommands_AreSyntaxErrors` puts four mistakes in one program and checks that all four are reported with the right line numbers, which also tests that the parser carries on after an error.

**Critique (drafted with AI help, checked and edited by me):**
- Calling the class `Array` follows Dr Mullier's design but clashes with .NET's `System.Array`. The AI only found this when the build failed, and fixing it changed five files that had nothing to do with arrays. Naming it `ArrayCommand` would have avoided this, but would not match the design in the BOOSE documentation.
- Peek and Poke extend Array even though they are not arrays themselves (they never call `DeclareVariable()`), which is inheritance for code reuse rather than an "is a" relationship. It matches Dr Mullier's class tree, but composition (using a helper) would be cleaner.
- An array used in an expression is only found at run time, not at compile time, because `ValidateExpression()` only checks that the name exists.

**Commit:** Feature 2 part 3 (see Entry 39).

---

### Entry 37 – 2026-12-22 12:55 – Branch: `feature2-boose-variables` (no code)

**Prompt:**
```
HERE
```
[Screenshot: the BOOSE app just after starting, with the start-up program in the box and the window title greyed out; nothing loaded yet]

**AI response (full):**
````
The app has opened, but nothing is loaded yet: the box still shows the start-up program. The window title is also grey, which on a Mac means the window isn't active. A file window may already be open behind it.

**Test A:**
1. Click once anywhere on the BOOSE window to bring it to the front.
2. Click **Load...**. A file window opens. If you don't see it, press **Cmd + Tab** to find it.
3. In the file window, click **Desktop** on the left. Then double-click these folders, one at a time:
   **ASEportfolio2026** → **02Assignment2_BOOSE_ProgrammingLanguage** → **ExamplePrograms** → **2Variables**
4. Click **`2unrestrictedReals.boose`** once, then click **Open**.
5. The program box should now start with `*demonstrate use of real values...`. Click **Run**.

You should see **155.0** and **174.044086** in blue. 📸 Take a screenshot.

Also send me the screenshot of the terminal showing **`dotnet test`** (total: 76).
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI noticed from the grey title bar that the window was not active.

---

### Entry 38 – 2026-12-22 12:57 – Branch: `feature2-boose-variables` (no code)

**Prompt:**
```
HERE
```
[Screenshot: 2unrestrictedReals.boose loaded and run – "155.0" and "174.044086" in blue; message "Program ran successfully: 12 commands, 2 shapes drawn."]

**AI response (full):**
````
Test A passed. It shows **155.0** and **174.044086** in blue, the same numbers as Duncan's screenshot, and the message reads "Program ran successfully: 12 commands, 2 shapes drawn."

**Test B:**
1. Click **Load...**. The file window should open in the same **2Variables** folder.
2. Click **`3restrictedArrays.boose`** once, then click **Open**.
3. Click **Run**.

You should see a **black quarter-circle in the top-left corner** and **£99.99** written in the top-left. 📸 Take a screenshot.

After that, please also send the terminal screenshot showing **`dotnet test`** (total: 76). You can scroll up in the terminal to find it.
````

**Critique (drafted with AI help, checked and edited by me):** No issues: the values match Dr Mullier's 2unrestrictedReals.png exactly.

---

### Entry 39 – 2026-12-22 12:58 – Branch: `feature2-boose-variables` (no code)

**Prompt:**
```
HERE
```
[Screenshot: 3restrictedArrays.boose loaded and run – a black quarter-circle of radius 99 in the top-left corner and "£99.99" in the top-left; message "Program ran successfully: 10 commands, 2 shapes drawn."]

**AI response (full):**
````
Test B passed too. The app drew the quarter-circle (radius 99, taken from the array with `peek`) and wrote **£99.99** in the top-left. The message says "10 commands, 2 shapes drawn". Both match Duncan's screenshot.

Now I'll write the log entries for part 3 and these tests (Entries 36–39).

[Attached: log_entries_36_39.md]

The rest of this reply gave me the commit steps for part 3: close the app, run `dotnet test` again and check total 76, add log_entries_36_39.md and check there are 40 headings, check with `git add --dry-run . | wc -l` that 19 files will be committed, then commit "Feature 2 part 3: arrays (array, poke, peek) with unit tests and the 2Variables example programs" and push.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. Both app tests show that arrays, peek, poke, reals and text joined with + work in the real app, not only in the unit tests. The circle is black because our default pen colour is black; in Dr Mullier's 3unrestrictedArrays.png it is red, so his default pen colour seems to be different.

**Commit:** Feature 2 part 3: arrays (array, poke, peek) with unit tests and the 2Variables example programs

---

### Entry 40 – 2026-12-22 13:01 – Branch: `feature2-boose-variables` (no code)

**Prompt:**
```
HERE
```
[Screenshot: dotnet test "total: 76, failed: 0, succeeded: 76"; grep count 40; git add --dry-run . | wc -l gives 19]

**AI response (summary – the chat app shortened this part of the conversation, so the exact wording was not kept):**
The AI confirmed that the numbers were right (76 tests, 40 log headings, 19 files) and gave me the commit commands one at a time: `git add .`, then `git commit -m "Feature 2 part 3: arrays (array, poke, peek) with unit tests and the 2Variables example programs"`, then `git push`, and asked for a screenshot of the push.

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked all three numbers before telling me to commit.

---

### Entry 41 – 2026-12-22 13:03 – Branch: `feature2-boose-variables` (no code)

**Prompt:**
```
HERE
```
[Screenshot: git commit and git push output, "f56a0c7..a2ca311  feature2-boose-variables -> feature2-boose-variables"]

**AI response (summary – the chat app shortened this part of the conversation, so the exact wording was not kept):**
The AI fetched my repo (read-only) and checked commit a2ca311: all 18 files identical to its copies and 40 log headings. It then gave me the pull request steps: open github.com/KaushalBabuYadav/ASEportfolio2026/compare/main...feature2-boose-variables, click "Create pull request", use the title "Feature 2 BOOSE Variables" and a short description of the three parts, click "Create pull request" and send a screenshot.

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked the push on GitHub itself instead of relying on my terminal output.

---

### Entry 42 – 2026-12-22 13:05 – Branch: `feature2-boose-variables` (no code)

**Prompt:**
```
HERE
```
[Screenshot: pull request #6 "Feature 2 BOOSE Variables" open, with the green "Merge pull request" button]

**AI response (summary – the chat app shortened this part of the conversation, so the exact wording was not kept):**
The AI told me to click "Merge pull request", then put "Feature 2 BOOSE Variables" in the top "Commit message" box and "Merge pull request #6 from KaushalBabuYadav/feature2-boose-variables" in the "Extended description" box (the same pattern as PR #5), and send a screenshot before confirming.

**Critique (drafted with AI help, checked and edited by me):** No issues. Asking for a screenshot before confirming meant the merge message could be checked first, because it cannot be changed afterwards.

---

### Entry 43 – 2026-12-22 13:06 – Branch: `feature2-boose-variables` (no code)

**Prompt:**
```
HERE
```
[Screenshot: the merge form with "Feature 2 BOOSE Variables" in the commit message box and "Merge pull request #6 from KaushalBabuYadav/feature2-boose-variables" in the extended description]

**AI response (summary – the chat app shortened this part of the conversation, so the exact wording was not kept):**
The AI said both boxes were correct, then: "Click Confirm merge. The page should turn purple and say Merged. Send me a screenshot, and I'll check main on GitHub. Don't click 'Delete branch'."

**Critique (drafted with AI help, checked and edited by me):** No issues. Keeping the branch keeps the history of each feature visible for marking.

---

### Entry 44 – 2026-12-22 13:07 – Branch: `main` (no code)

**Prompt:**
```
HERE
```
[Screenshot: pull request #6 "Feature 2 BOOSE Variables" showing the purple "Merged" label]

**AI response (full):**
````
**Feature 2 is merged.** I checked `main` on GitHub (read-only):
- **Merge commit:** `5d6ebc0`. Its message is "Feature 2 BOOSE Variables", with "Merge pull request #6 from KaushalBabuYadav/feature2-boose-variables" underneath, so the boxes were the right way round.
- **Contents:** `main` now matches the feature branch exactly.

**Where you are now:**

| Part | Status |
|---|---|
| Step 0: setup | ✅ |
| Feature 1: drawing commands | ✅ PR #5 |
| **Feature 2: variables, expressions, arrays** | ✅ **PR #6**, 76 tests |
| Feature 3: `if`/`else`, `while`, `for` | next |
| Feature 4: methods | |
| Feature 5: extra feature (agree it with Duncan) | |
| Docs website, README, demo, hand-in | |

The expression engine already handles comparisons like `x < 10` and `x = 1`, so Feature 3 has a head start.

The log entries for today's commit and pull request steps (Entries 40–44) will go into the first Feature 3 commit.

Do you want to continue with **Feature 3** now, or take a break? Say **"start feature 3"** when you're ready. Everything is saved in the handover note in your ASE project.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked on GitHub that main is merge commit 5d6ebc0 with the right message and that main is identical to the branch, and it saved its notes in the handover note before replying.

---

### Entry 45 – 2026-12-22 13:09 – Branch: `main` (no code)

**Prompt:**
```
I NEED BREAK NOW
```


**AI response (full):**
````
Good time for a break. Everything is saved:
- **GitHub:** Feature 2 is merged into `main` (commit `5d6ebc0`). Both feature branches are kept.
- **Your Mac:** nothing is waiting to be committed, so you can close VS Code.
- **ASE project:** the handover note records exactly where we stopped.

You've finished 2 of the 5 features in two days. There are 76 tests, and all of Duncan's Drawing and Variables examples work. You still have two weeks until the deadline on 5 January.

When you're back, say **"start feature 3"**. I'll check GitHub first, then we'll begin `if`, `while` and `for`.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The reply was short and confirmed that nothing was left uncommitted.

---

### Entry 46 – 2026-12-24 13:00 – Branch: `feature3-boose-ifs-and-loops`

**Prompt:**
```
LETS START AND TILL NOW HOW MANY COMMITS HAVE WE DONE?
```

**AI actions:** The AI fetched my repo (read-only): main was still 5d6ebc0, Assignment 2 has 10 commits on main (8 normal commits and 2 pull request merges), the whole repo has 37, and no branch has commits that are not in main. It read Dr Mullier's six 3IfsAndLoops programs and his four screenshots, and his documentation pages for Boolean, ConditionalCommand, CompoundCommand, If, Else, End, While, For and StoredProgram (Push/Pop). It wrote all of Feature 3 (if, else, end, while, for, boolean) and checked that every example program draws what the screenshots show (122 tests), then split the work into three commits; this one is the if/else part. One build warning (an XML comment pointing to a method that does not exist on that class) and one badly formed XML comment ("&&" in a test comment) were fixed. It also found that `ParseProgram(string program)` has a parameter with the same name as the `program` field, so the new code uses `this.program`. It built the zip, unzipped it onto a copy of main and ran the tests there (100 passed), and compiled the app code against its Avalonia stand-in.

**AI response (full):**
````
**Commits so far** (I checked GitHub just now, read-only):
- **Assignment 2 has 10 commits on `main`:**
  - **8** you made from your Mac: Step 0, 4 for Feature 1 and 3 for Feature 2.
  - **2** merge commits from pull requests #5 and #6.
- **Whole repo, including Assignment 1: 37 commits.**
- Every branch is merged into `main`, so nothing is left over.

**Feature 3 plan:** 3 commits, then pull request #7.
1. **if / else / end if** ← now
2. **while**
3. **for**

I've read all 6 of Duncan's IfsAndLoops programs and his 4 screenshots.

## Part 1: `if` / `else` / `end if` (`f3_part1.zip`, 19 files)

**What it adds:**
- **`if control < 10` … `else` … `end if`.** The `else` is optional, and ifs can go inside other ifs, as in Duncan's `1unrestrictedIfs`.
- **True/false variables:** `boolean big = radius > 50`, plus the words `true` and `false`.
- **The class tree follows Duncan's docs:**
  - `Boolean`
  - → `ConditionalCommand`
  - → `CompoundCommand`
  - → `If`, `Else`, `End`
- **Block matching uses a stack, as in Duncan's `Push`/`Pop`.** When the program is compiled, each `end` finds its own `if`. When it runs, `if` jumps by changing the program counter.

**Syntax errors (nothing runs):**
- an `if` with no `end if`
- an `end if` with no `if`
- two `else`s in one `if`
- `end while` used to close an `if`
- an `if` with no condition

**Runtime error:** a condition that isn't true or false, e.g. `if x + 1`.

**Safety stop:** a program is stopped after 100,000 steps, so a loop that never ends (possible from part 2) can't freeze the app.

**Examples:** Duncan's 2 if programs, unchanged, are in `ExamplePrograms/3IfsAndLoops`.

**Tests:** 24 new, **100 in total**. Here: 0 warnings, and all 100 pass.

## On your Mac

**1. Make the new branch.** Run these one at a time:
```
cd ~/Desktop/ASEportfolio2026
```
```
git checkout main
```
```
git pull
```
```
git checkout -b feature3-boose-ifs-and-loops
```

**2. Download `f3_part1.zip`, then run these one at a time:**
```
unzip -o ~/Downloads/f3_part1.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings** and **total: 100, failed: 0, succeeded: 100**. 📸 Take a screenshot.

**3. Test the app:**
```
dotnet run --project BOOSEApp
```
Then:
1. Click **Load...** and open these folders: **ExamplePrograms** → **3IfsAndLoops**.
2. Click **`1unrestrictedIfs.boose`**, then click **Open**.
3. Click **Run**.

You should see a **green quarter-circle inside a green square** in the top-left corner, the same as Duncan's first screenshot. 📸 Take a screenshot.

**Don't commit yet.** I'll send the log entries and the commit commands after your screenshots.

(One note: the assignment brief says the final submission is **11 Jan 2027, 12pm**. We'll still aim for your target of 5 Jan.)

[Attached: f3_part1.zip containing the files below]

--- BOOSE/Commands/Boolean.cs ---
```csharp
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// boolean name or boolean name = expression – declares a true/false variable,
    /// e.g. boolean big = radius > 50. Without an expression the variable starts as false.
    /// It is also the base class of <see cref="ConditionalCommand"/> (if, while and for),
    /// which keep the true/false result of their condition in <see cref="BoolValue"/>.
    /// </summary>
    public class Boolean : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Boolean()
        {
            Value = false;
        }

        /// <summary>The current value as a C# bool.</summary>
        public bool BoolValue
        {
            get => Value is bool b && b;
            set => Value = value;
        }

        /// <summary>
        /// Keeps everything after "boolean" as one parameter (the name and the optional expression).
        /// </summary>
        /// <param name="ParameterList">The text after "boolean".</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? System.Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks the declaration and adds the variable to the program (see <see cref="Evaluation.DeclareVariable"/>).
        /// </summary>
        /// <param name="parameter">The declaration as one item.</param>
        public override void CheckParameters(string[] parameter)
        {
            DeclareVariable(parameter.Length == 0 ? string.Empty : parameter[0]);
        }

        /// <summary>
        /// Gives the variable its starting value: the expression's value, or false.
        /// </summary>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the expression is not true or false.</exception>
        public override void Execute()
        {
            SetValue(Expression.Length == 0 ? BooseValue.FromBool(false) : Program.Evaluate(Expression));
        }

        /// <summary>
        /// Stores a true/false value. Numbers and text are not allowed.
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the value is not true or false.</exception>
        public override void SetValue(BooseValue value)
        {
            BoolValue = value.AsBool();
        }
    }
}
```

--- BOOSE/Commands/ConditionalCommand.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for the commands that start or belong to a block of lines: if, else,
    /// while, for and end. It extends <see cref="Boolean"/> because the result of the
    /// block's condition is a true/false value (kept in <see cref="Boolean.BoolValue"/>).
    /// <para>
    /// At compile time each command records its <see cref="Position"/> in the program, and
    /// blocks are matched with a stack in the <see cref="StoredProgram"/>: if, while and for
    /// are pushed, and "end" pops the block it closes and tells it where the end is
    /// (<see cref="EndPosition"/>). At run time the commands change the program counter
    /// (PC) to jump past a block or back to its start.
    /// </para>
    /// </summary>
    public abstract class ConditionalCommand : Boolean
    {
        /// <summary>Index of this command in the program (0 for the first command).</summary>
        public int Position { get; protected set; }

        /// <summary>
        /// Index of the command that closes this block (its "end", or the "else" of an if).
        /// Set at compile time when that command is reached.
        /// </summary>
        public int EndPosition { get; set; } = -1;

        /// <summary>The result of the condition the last time it was tested.</summary>
        public bool Condition
        {
            get => BoolValue;
            protected set => BoolValue = value;
        }

        /// <summary>
        /// The word that must follow "end" to close this block: "if", "while" or "for".
        /// </summary>
        public abstract string BlockType { get; }

        /// <summary>
        /// The line number of the command that opened this block, used in error messages
        /// (for an else it is the line of its if).
        /// </summary>
        public virtual int OpeningLine => LineNumber;

        /// <summary>
        /// Keeps everything after the command word as one parameter, because a condition
        /// such as "height > 50" or a for line such as "count = 1 to 10" has no commas.
        /// </summary>
        /// <param name="ParameterList">The text after the command word.</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? System.Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Adds the command to the program, links it into the block structure and then
        /// checks its parameters. The command is linked before its parameters are checked,
        /// so a mistake in a condition does not also cause a confusing "end" error later.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the parameters are wrong.</exception>
        /// <exception cref="StoredProgramException">Thrown if the block structure is wrong.</exception>
        public override void Compile()
        {
            ProcessParameters(parameterList);
            Position = Program.Add(this);
            LinkBlock();
            CheckParameters(parameters);
        }

        /// <summary>
        /// Links this command into the block structure at compile time. By default the
        /// command starts a new block, so it is pushed onto the program's block stack.
        /// </summary>
        protected virtual void LinkBlock()
        {
            Program.Push(this);
        }

        /// <summary>
        /// Called at compile time by the command that closes this block (an end, or an else
        /// for an if). Records where the block finishes so the block can jump there when it runs.
        /// </summary>
        /// <param name="closer">The command that closes this block.</param>
        public virtual void Close(ConditionalCommand closer)
        {
            EndPosition = closer.Position;
        }

        /// <summary>
        /// Called at run time when the "end" of this block is reached. By default nothing
        /// happens and the program carries on after the end (used by if).
        /// </summary>
        public virtual void EndReached()
        {
        }

        /// <summary>
        /// Checks at compile time that a condition is present and correctly written,
        /// and that every variable it uses has been declared.
        /// </summary>
        /// <param name="condition">The condition, e.g. "height > 50".</param>
        /// <exception cref="CommandException">Thrown if there is no condition.</exception>
        /// <exception cref="ExpressionException">Thrown if the condition is badly written.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that has not been declared.</exception>
        protected void CheckCondition(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition))
            {
                throw new CommandException($"{Name} needs a condition, e.g. {Name} height > 50");
            }

            Program.ValidateExpression(condition);
            Expression = condition.Trim();
        }

        /// <summary>
        /// Works out the condition at run time and stores the result in <see cref="Condition"/>.
        /// </summary>
        /// <returns>True if the condition is true.</returns>
        /// <exception cref="ExpressionException">Thrown if the condition does not give true or false.</exception>
        protected bool TestCondition()
        {
            BooseValue result = Program.Evaluate(Expression);
            if (result.Kind != ValueKind.Bool)
            {
                throw new ExpressionException($"The condition \"{Expression}\" gives {result}, not true or false");
            }

            Condition = result.AsBool();
            return Condition;
        }

        /// <summary>
        /// Moves the program counter so the next command run is the one after this
        /// block's end (or after the else of an if).
        /// </summary>
        protected void JumpPastEnd()
        {
            Program.PC = EndPosition + 1;
        }
    }
}
```

--- BOOSE/Commands/CompoundCommand.cs ---
```csharp
namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for the block commands that are written as a command word and a condition
    /// (if, while), and for the commands that close a block (else, end). It adds
    /// <see cref="CorrespondingCommand"/>, the other half of the block: for an else it is
    /// its if, and for an end it is the if, else, while or for that the end closes.
    /// </summary>
    public abstract class CompoundCommand : ConditionalCommand
    {
        /// <summary>
        /// The command at the other end of the block (set at compile time), or null.
        /// </summary>
        public ConditionalCommand? CorrespondingCommand { get; protected set; }

        /// <summary>
        /// Checks the condition (see <see cref="ConditionalCommand.CheckCondition"/>).
        /// </summary>
        /// <param name="parameter">The condition as one item.</param>
        public override void CheckParameters(string[] parameter)
        {
            CheckCondition(parameter.Length == 0 ? string.Empty : parameter[0]);
        }
    }
}
```

--- BOOSE/Commands/If.cs ---
```csharp
namespace BOOSE.Commands
{
    /// <summary>
    /// if condition – runs the lines up to the matching "else" or "end if" only when the
    /// condition is true. If there is an else, the lines between else and end if run
    /// only when the condition is false. Ifs can be nested inside ifs and loops.
    /// </summary>
    public sealed class If : CompoundCommand
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public If()
        {
        }

        /// <summary>An if is closed by "end if".</summary>
        public override string BlockType => "if";

        /// <summary>The else of this if, or null if it has none.</summary>
        public Else? ElseCommand { get; private set; }

        /// <summary>
        /// Called at compile time by an else: the if's true part now ends at the else.
        /// </summary>
        /// <param name="elseCommand">The else of this if.</param>
        public void AddElse(Else elseCommand)
        {
            ElseCommand = elseCommand;
            Close(elseCommand);
        }

        /// <summary>
        /// Tests the condition. If it is false, jumps past the else (or past the end if).
        /// </summary>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the condition does not give true or false.</exception>
        public override void Execute()
        {
            if (!TestCondition())
            {
                JumpPastEnd();
            }
        }
    }
}
```

--- BOOSE/Commands/Else.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// else – the start of the lines of an if that run when its condition is false.
    /// At compile time the else takes the place of its if on the block stack, so the
    /// "end if" closes the else. When the true part of the if has run and the program
    /// reaches the else, it jumps past the end if.
    /// </summary>
    public sealed class Else : CompoundCommand
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Else()
        {
        }

        /// <summary>An else is closed by "end if".</summary>
        public override string BlockType => "if";

        /// <summary>
        /// Finds the if this else belongs to (it must be the innermost open block and must
        /// not already have an else), takes it off the block stack and puts this else on.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if there is no if for this else.</exception>
        protected override void LinkBlock()
        {
            ConditionalCommand? open = Program.PeekBlock();
            if (open == null)
            {
                throw new StoredProgramException("else has no matching if");
            }

            if (open is Else)
            {
                throw new StoredProgramException($"The if on line {open.OpeningLine} already has an else on line {open.LineNumber}");
            }

            if (open is not If ifCommand)
            {
                throw new StoredProgramException($"else must be inside an if, but the {open.BlockType} on line {open.OpeningLine} has not been ended");
            }

            Program.Pop();
            ifCommand.AddElse(this);
            CorrespondingCommand = ifCommand;
            Program.Push(this);
        }

        /// <summary>The line of the if this else belongs to.</summary>
        public override int OpeningLine => CorrespondingCommand?.LineNumber ?? LineNumber;

        /// <summary>
        /// Checks that else has nothing after it.
        /// </summary>
        /// <param name="parameter">The parameters (there should be none).</param>
        /// <exception cref="CommandException">Thrown if there is anything after else.</exception>
        public override void CheckParameters(string[] parameter)
        {
            if (parameter.Length != 0)
            {
                throw new CommandException($"else does not take parameters, but found \"{parameter[0]}\"");
            }
        }

        /// <summary>
        /// Reached only after the true part of the if has run, so jumps past the end if.
        /// </summary>
        public override void Execute()
        {
            JumpPastEnd();
        }
    }
}
```

--- BOOSE/Commands/End.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// end if, end while or end for – closes the innermost open block. At compile time it
    /// checks that the word after "end" matches that block and tells the block where it ends.
    /// At run time it lets the block decide what happens next (see
    /// <see cref="ConditionalCommand.EndReached"/>): an if carries on, a while goes back to
    /// test its condition again and a for counts on to its next value.
    /// </summary>
    public sealed class End : CompoundCommand
    {
        /// <summary>The words that can follow "end".</summary>
        private static readonly string[] BlockWords = { "if", "while", "for" };

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public End()
        {
        }

        /// <summary>The word after "end", e.g. "if". Empty until compiled.</summary>
        public override string BlockType => parameterList.ToLowerInvariant();

        /// <summary>
        /// Checks the word after "end", finds the block it closes (the innermost open block),
        /// takes that block off the block stack and tells it where it ends.
        /// </summary>
        /// <exception cref="CommandException">Thrown if "end" is not followed by if, while or for.</exception>
        /// <exception cref="StoredProgramException">Thrown if there is no matching block.</exception>
        protected override void LinkBlock()
        {
            string word = BlockType;
            if (System.Array.IndexOf(BlockWords, word) < 0)
            {
                throw new CommandException("end must be followed by if, while or for, e.g. end if");
            }

            ConditionalCommand? open = Program.PeekBlock();
            if (open == null)
            {
                throw new StoredProgramException($"\"end {word}\" has no matching {word}");
            }

            if (open.BlockType != word)
            {
                throw new StoredProgramException($"\"end {word}\" does not match the {open.BlockType} on line {open.OpeningLine}");
            }

            Program.Pop();
            open.Close(this);
            CorrespondingCommand = open;
        }

        /// <summary>
        /// Nothing more to check: the word after end was checked when the block was linked.
        /// </summary>
        /// <param name="parameter">The word after end.</param>
        public override void CheckParameters(string[] parameter)
        {
        }

        /// <summary>
        /// Tells the block this end closes that its end has been reached.
        /// </summary>
        public override void Execute()
        {
            CorrespondingCommand?.EndReached();
        }
    }
}
```

--- BOOSE/Commands/Evaluation.cs ---
```csharp
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for commands that hold or change a variable (int, real, array and
    /// "name = expression"). The variable's current value is kept in <see cref="Value"/>.
    /// </summary>
    public abstract class Evaluation : Command, IEvaluation
    {
        /// <summary>Name of the variable, e.g. "total".</summary>
        public string VarName { get; set; } = string.Empty;

        /// <summary>Current value of the variable (an int or a double).</summary>
        public object Value { get; set; } = 0;

        /// <summary>The expression after the "=", e.g. "total + 1".</summary>
        public string Expression { get; set; } = string.Empty;

        /// <summary>
        /// Returns the variable's value so it can be used in an expression.
        /// </summary>
        /// <returns>The value.</returns>
        /// <exception cref="VarException">Thrown if this kind of variable cannot be used in an expression.</exception>
        public virtual BooseValue GetValue()
        {
            return BooseValue.FromObject(Value);
        }

        /// <summary>
        /// Stores a new value in the variable. Derived classes convert it to their own type.
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="VarException">Thrown if the value cannot be stored in this variable.</exception>
        public virtual void SetValue(BooseValue value)
        {
            throw new VarException($"\"{VarName}\" cannot be given a value");
        }

        /// <summary>
        /// Splits the text after "int" or "real" into a name and an optional expression
        /// ("radius = 50" gives "radius" and "50"; "width" gives "width" and ""), checks them,
        /// and adds this variable to the program at compile time so that later lines can use it.
        /// The expression is checked first, so "int x = x + 1" is an error when x is new.
        /// </summary>
        /// <param name="declaration">The text after the command word.</param>
        /// <exception cref="CommandException">Thrown if the name is missing or "=" has nothing after it.</exception>
        /// <exception cref="VarException">Thrown if the name is not allowed or is already declared.</exception>
        protected void DeclareVariable(string declaration)
        {
            string text = (declaration ?? string.Empty).Trim();
            int equals = text.IndexOf('=');
            string name = (equals < 0 ? text : text.Substring(0, equals)).Trim();
            string expression = equals < 0 ? string.Empty : text.Substring(equals + 1).Trim();

            if (name.Length == 0)
            {
                throw new CommandException($"{Name} needs a variable name, e.g. {Name} total = 0");
            }

            CheckVariableName(name);
            if (equals >= 0 && expression.Length == 0)
            {
                throw new CommandException($"There is nothing after \"=\" in the declaration of \"{name}\"");
            }

            if (Program.VariableExists(name))
            {
                throw new VarException($"Variable \"{name}\" has already been declared");
            }

            if (expression.Length > 0)
            {
                Program.ValidateExpression(expression);
            }

            VarName = name;
            Expression = expression;
            Program.AddVariable(this);
        }

        /// <summary>
        /// Checks that a variable name is allowed: it starts with a letter or _, then has
        /// only letters, digits or _, and it is not the word true or false.
        /// </summary>
        /// <param name="name">The name to check.</param>
        /// <exception cref="VarException">Thrown if the name is not allowed.</exception>
        protected static void CheckVariableName(string name)
        {
            bool valid = name.Length > 0
                && (char.IsLetter(name[0]) || name[0] == '_')
                && name.All(c => char.IsLetterOrDigit(c) || c == '_');
            if (!valid)
            {
                throw new VarException($"\"{name}\" is not a valid variable name");
            }

            if (name.Equals("true", StringComparison.OrdinalIgnoreCase) || name.Equals("false", StringComparison.OrdinalIgnoreCase))
            {
                throw new VarException($"\"{name}\" cannot be a variable name because it means true or false");
            }
        }
    }
}
```

--- BOOSE/Expressions/ExpressionNodes.cs ---
```csharp
using System.Globalization;
using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>
    /// A part of a parsed expression (the Interpreter design pattern: each kind of part
    /// knows how to work out its own value). For example, 2 * radius becomes a
    /// <see cref="BinaryNode"/> with a <see cref="NumberNode"/> on the left and a
    /// <see cref="VariableNode"/> on the right.
    /// </summary>
    public abstract class ExpressionNode
    {
        /// <summary>
        /// Works out the value of this part of the expression.
        /// </summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The value.</returns>
        public abstract BooseValue Evaluate(Func<string, BooseValue> lookup);

        /// <summary>
        /// Adds the names of all variables used in this part to the list.
        /// </summary>
        /// <param name="names">The list to add to.</param>
        public abstract void CollectVariables(List<string> names);
    }

    /// <summary>A number written in the expression, e.g. 50 or 15.5.</summary>
    public sealed class NumberNode : ExpressionNode
    {
        private readonly BooseValue value;

        /// <summary>
        /// Creates the node. Numbers with a decimal point are reals, others are ints.
        /// </summary>
        /// <param name="text">The number as written.</param>
        /// <exception cref="ExpressionException">Thrown if a whole number is too big for an int.</exception>
        public NumberNode(string text)
        {
            if (text.Contains('.'))
            {
                value = BooseValue.FromReal(double.Parse(text, CultureInfo.InvariantCulture));
            }
            else if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int i))
            {
                value = BooseValue.FromInt(i);
            }
            else
            {
                throw new ExpressionException($"{text} is too big for an int");
            }
        }

        /// <summary>Returns the number.</summary>
        /// <param name="lookup">Not used.</param>
        /// <returns>The number.</returns>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup) => value;

        /// <summary>A number uses no variables.</summary>
        /// <param name="names">Not changed.</param>
        public override void CollectVariables(List<string> names)
        {
        }
    }

    /// <summary>Text written in double quotes, e.g. "£".</summary>
    public sealed class TextNode : ExpressionNode
    {
        private readonly BooseValue value;

        /// <summary>Creates the node.</summary>
        /// <param name="text">The text without its quotes.</param>
        public TextNode(string text)
        {
            value = BooseValue.FromText(text);
        }

        /// <summary>Returns the text.</summary>
        /// <param name="lookup">Not used.</param>
        /// <returns>The text.</returns>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup) => value;

        /// <summary>Text uses no variables.</summary>
        /// <param name="names">Not changed.</param>
        public override void CollectVariables(List<string> names)
        {
        }
    }

    /// <summary>The words true and false.</summary>
    public sealed class BoolNode : ExpressionNode
    {
        private readonly BooseValue value;

        /// <summary>Creates the node.</summary>
        /// <param name="value">True or false.</param>
        public BoolNode(bool value)
        {
            this.value = BooseValue.FromBool(value);
        }

        /// <summary>Returns true or false.</summary>
        /// <param name="lookup">Not used.</param>
        /// <returns>The value.</returns>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup) => value;

        /// <summary>true and false use no variables.</summary>
        /// <param name="names">Not changed.</param>
        public override void CollectVariables(List<string> names)
        {
        }
    }

    /// <summary>A variable name, e.g. radius.</summary>
    public sealed class VariableNode : ExpressionNode
    {
        /// <summary>Creates the node.</summary>
        /// <param name="name">The variable name.</param>
        public VariableNode(string name)
        {
            Name = name;
        }

        /// <summary>The variable name.</summary>
        public string Name { get; }

        /// <summary>Gets the variable's current value.</summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The value.</returns>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup) => lookup(Name);

        /// <summary>Adds this variable's name.</summary>
        /// <param name="names">The list to add to.</param>
        public override void CollectVariables(List<string> names) => names.Add(Name);
    }

    /// <summary>An operator with one value after it: -x or !x.</summary>
    public sealed class UnaryNode : ExpressionNode
    {
        private readonly string op;
        private readonly ExpressionNode operand;

        /// <summary>Creates the node.</summary>
        /// <param name="op">The operator: -, + or !.</param>
        /// <param name="operand">The value it applies to.</param>
        public UnaryNode(string op, ExpressionNode operand)
        {
            this.op = op;
            this.operand = operand;
        }

        /// <summary>Works out -x, +x or !x.</summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is the wrong kind.</exception>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup)
        {
            BooseValue v = operand.Evaluate(lookup);
            switch (op)
            {
                case "!":
                    return BooseValue.FromBool(!v.AsBool());
                case "+":
                    v.AsReal();
                    return v;
                default:
                    return v.Kind == ValueKind.Int
                        ? BooseValue.FromInt(checked(-v.AsInt()))
                        : BooseValue.FromReal(-v.AsReal());
            }
        }

        /// <summary>Adds the variables used by the operand.</summary>
        /// <param name="names">The list to add to.</param>
        public override void CollectVariables(List<string> names) => operand.CollectVariables(names);
    }

    /// <summary>
    /// An operator between two values, e.g. 2 * radius, "£" + y, x &lt; 10, a &amp;&amp; b.
    /// </summary>
    public sealed class BinaryNode : ExpressionNode
    {
        private readonly string op;
        private readonly ExpressionNode left;
        private readonly ExpressionNode right;

        /// <summary>Creates the node.</summary>
        /// <param name="op">The operator.</param>
        /// <param name="left">The value on the left.</param>
        /// <param name="right">The value on the right.</param>
        public BinaryNode(string op, ExpressionNode left, ExpressionNode right)
        {
            this.op = op;
            this.left = left;
            this.right = right;
        }

        /// <summary>
        /// Works out the result. Rules: + with text joins text ("£" + 99.99 is "£99.99");
        /// int with int gives an int (7 / 2 is 3); anything with a real gives a real;
        /// comparisons give true/false; dividing by zero is an error.
        /// </summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown for division by zero, an int that becomes too big, or values of the wrong kind.</exception>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup)
        {
            if (op == "&&")
            {
                return BooseValue.FromBool(left.Evaluate(lookup).AsBool() && right.Evaluate(lookup).AsBool());
            }

            if (op == "||")
            {
                return BooseValue.FromBool(left.Evaluate(lookup).AsBool() || right.Evaluate(lookup).AsBool());
            }

            BooseValue a = left.Evaluate(lookup);
            BooseValue b = right.Evaluate(lookup);

            if (op == "+" && (a.Kind == ValueKind.Text || b.Kind == ValueKind.Text))
            {
                return BooseValue.FromText(a.ToString() + b.ToString());
            }

            switch (op)
            {
                case "=":
                case "==":
                    return BooseValue.FromBool(AreEqual(a, b));
                case "!=":
                case "<>":
                    return BooseValue.FromBool(!AreEqual(a, b));
                case "<":
                    return BooseValue.FromBool(a.AsReal() < b.AsReal());
                case ">":
                    return BooseValue.FromBool(a.AsReal() > b.AsReal());
                case "<=":
                    return BooseValue.FromBool(a.AsReal() <= b.AsReal());
                case ">=":
                    return BooseValue.FromBool(a.AsReal() >= b.AsReal());
            }

            if (a.Kind == ValueKind.Int && b.Kind == ValueKind.Int)
            {
                return BooseValue.FromInt(IntArithmetic(a.AsInt(), b.AsInt()));
            }

            return BooseValue.FromReal(RealArithmetic(a.AsReal(), b.AsReal()));
        }

        /// <summary>Adds the variables used on both sides.</summary>
        /// <param name="names">The list to add to.</param>
        public override void CollectVariables(List<string> names)
        {
            left.CollectVariables(names);
            right.CollectVariables(names);
        }

        private int IntArithmetic(int a, int b)
        {
            try
            {
                switch (op)
                {
                    case "+": return checked(a + b);
                    case "-": return checked(a - b);
                    case "*": return checked(a * b);
                    case "/":
                        if (b == 0)
                        {
                            throw new ExpressionException("Division by zero");
                        }

                        return a / b;
                    case "%":
                        if (b == 0)
                        {
                            throw new ExpressionException("Division by zero");
                        }

                        return a % b;
                    default:
                        throw new ExpressionException($"Unknown operator {op}");
                }
            }
            catch (OverflowException)
            {
                throw new ExpressionException($"The result of {a} {op} {b} is too big for an int");
            }
        }

        private double RealArithmetic(double a, double b)
        {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "*": return a * b;
                case "/":
                    if (b == 0)
                    {
                        throw new ExpressionException("Division by zero");
                    }

                    return a / b;
                case "%":
                    if (b == 0)
                    {
                        throw new ExpressionException("Division by zero");
                    }

                    return a % b;
                default:
                    throw new ExpressionException($"Unknown operator {op}");
            }
        }

        private static bool AreEqual(BooseValue a, BooseValue b)
        {
            if (a.IsNumber && b.IsNumber)
            {
                return a.AsReal() == b.AsReal();
            }

            return a.Kind == b.Kind && a.ToString() == b.ToString();
        }
    }
}
```

--- BOOSE/Expressions/ExpressionParser.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>
    /// Turns expression text into a tree of <see cref="ExpressionNode"/> objects, using
    /// recursive descent. Operator precedence, from lowest to highest:
    /// || ; &amp;&amp; ; comparisons (= == != &lt;&gt; &lt; &gt; &lt;= &gt;=) ; + - ; * / % ;
    /// unary - + ! ; numbers, "text", names and ( brackets ).
    /// </summary>
    public sealed class ExpressionParser
    {
        private readonly List<Token> tokens;
        private int position;

        private ExpressionParser(List<Token> tokens)
        {
            this.tokens = tokens;
        }

        /// <summary>
        /// Parses a whole expression.
        /// </summary>
        /// <param name="expression">The expression, e.g. "2 * pi * radius".</param>
        /// <returns>The root of the expression tree.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is empty or badly formed.</exception>
        public static ExpressionNode Parse(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                throw new ExpressionException("The expression is empty");
            }

            var parser = new ExpressionParser(Tokenizer.Tokenize(expression));
            ExpressionNode root = parser.ParseOr();
            if (parser.Current.Type != TokenType.End)
            {
                throw new ExpressionException($"Unexpected \"{parser.Current.Text}\" in \"{expression.Trim()}\"");
            }

            return root;
        }

        private Token Current => tokens[position];

        private bool IsOperator(params string[] ops)
        {
            return Current.Type == TokenType.Operator && ops.Contains(Current.Text);
        }

        private ExpressionNode ParseOr()
        {
            ExpressionNode node = ParseAnd();
            while (IsOperator("||"))
            {
                position++;
                node = new BinaryNode("||", node, ParseAnd());
            }

            return node;
        }

        private ExpressionNode ParseAnd()
        {
            ExpressionNode node = ParseComparison();
            while (IsOperator("&&"))
            {
                position++;
                node = new BinaryNode("&&", node, ParseComparison());
            }

            return node;
        }

        private ExpressionNode ParseComparison()
        {
            ExpressionNode node = ParseAdditive();
            while (IsOperator("=", "==", "!=", "<>", "<", ">", "<=", ">="))
            {
                string op = Current.Text;
                position++;
                node = new BinaryNode(op, node, ParseAdditive());
            }

            return node;
        }

        private ExpressionNode ParseAdditive()
        {
            ExpressionNode node = ParseMultiplicative();
            while (IsOperator("+", "-"))
            {
                string op = Current.Text;
                position++;
                node = new BinaryNode(op, node, ParseMultiplicative());
            }

            return node;
        }

        private ExpressionNode ParseMultiplicative()
        {
            ExpressionNode node = ParseUnary();
            while (IsOperator("*", "/", "%"))
            {
                string op = Current.Text;
                position++;
                node = new BinaryNode(op, node, ParseUnary());
            }

            return node;
        }

        private ExpressionNode ParseUnary()
        {
            if (IsOperator("-", "+", "!"))
            {
                string op = Current.Text;
                position++;
                return new UnaryNode(op, ParseUnary());
            }

            return ParsePrimary();
        }

        private ExpressionNode ParsePrimary()
        {
            Token token = Current;
            switch (token.Type)
            {
                case TokenType.Number:
                    position++;
                    return new NumberNode(token.Text);
                case TokenType.Text:
                    position++;
                    return new TextNode(token.Text);
                case TokenType.Name:
                    position++;
                    if (token.Text.Equals("true", StringComparison.OrdinalIgnoreCase))
                    {
                        return new BoolNode(true);
                    }

                    if (token.Text.Equals("false", StringComparison.OrdinalIgnoreCase))
                    {
                        return new BoolNode(false);
                    }

                    return new VariableNode(token.Text);
                case TokenType.LeftBracket:
                    position++;
                    ExpressionNode inside = ParseOr();
                    if (Current.Type != TokenType.RightBracket)
                    {
                        throw new ExpressionException("Missing \")\"");
                    }

                    position++;
                    return inside;
                case TokenType.End:
                    throw new ExpressionException("The expression ends too early");
                default:
                    throw new ExpressionException($"Unexpected \"{token.Text}\"");
            }
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/StoredProgram.cs ---
```csharp
using System.Collections;
using System.Globalization;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// A compiled BOOSE program: the list of <see cref="Command"/> objects made by the
    /// <see cref="Parser"/>, a program counter (PC) pointing at the next command, the
    /// program's variables, and the canvas it draws on. <see cref="Run"/> executes the commands.
    /// </summary>
    public class StoredProgram : IStoredProgram, IEnumerable<Command>
    {
        private readonly List<Command> commands = new List<Command>();
        private readonly Dictionary<string, Evaluation> variables = new Dictionary<string, Evaluation>();
        private readonly Dictionary<string, ExpressionNode> parsedExpressions = new Dictionary<string, ExpressionNode>();
        private readonly Stack<ConditionalCommand> blocks = new Stack<ConditionalCommand>();

        /// <summary>
        /// Creates an empty program that draws on the given canvas.
        /// </summary>
        /// <param name="canvas">The canvas the program's drawing commands use.</param>
        /// <exception cref="ArgumentNullException">Thrown if canvas is null.</exception>
        public StoredProgram(ICanvas canvas)
        {
            Canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>The canvas the program draws on.</summary>
        public ICanvas Canvas { get; }

        /// <summary>Program counter: the index of the next command to execute.</summary>
        public virtual int PC { get; set; }

        /// <summary>
        /// The most commands <see cref="Run"/> will carry out before it stops the program,
        /// so a loop that never ends cannot freeze the app. 100,000 by default.
        /// </summary>
        public int MaxSteps { get; set; } = 100_000;

        /// <summary>Number of commands in the program.</summary>
        public int Count => commands.Count;

        /// <summary>
        /// Gets the command at the given index.
        /// </summary>
        /// <param name="index">Index from 0.</param>
        /// <returns>The command.</returns>
        public Command this[int index] => commands[index];

        /// <summary>
        /// Adds a command to the end of the program.
        /// </summary>
        /// <param name="C">The command to add.</param>
        /// <returns>The index at which it was added.</returns>
        public virtual int Add(Command C)
        {
            commands.Add(C);
            return commands.Count - 1;
        }

        /// <summary>
        /// Adds (or replaces) a variable.
        /// </summary>
        /// <param name="Variable">The variable to add.</param>
        public virtual void AddVariable(Evaluation Variable)
        {
            variables[Variable.VarName] = Variable;
        }

        /// <summary>
        /// Returns true if a variable with this name has been declared.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool VariableExists(string varName)
        {
            return variables.ContainsKey(varName.Trim());
        }

        /// <summary>
        /// Returns the variable (the Int, Real or array command that declared it) with this name.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>The variable.</returns>
        /// <exception cref="VarException">Thrown if the variable does not exist.</exception>
        public virtual Evaluation GetVariable(string varName)
        {
            if (!variables.TryGetValue(varName.Trim(), out Evaluation? variable))
            {
                throw new VarException($"Variable \"{varName.Trim()}\" does not exist");
            }

            return variable;
        }

        /// <summary>
        /// Returns the value of a variable as a string, e.g. "50" or "155.0".
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>Its value as text.</returns>
        /// <exception cref="StoredProgramException">Thrown if the variable does not exist, as IStoredProgram requires.</exception>
        public virtual string GetVarValue(string varName)
        {
            if (!VariableExists(varName))
            {
                throw new StoredProgramException($"Variable \"{varName.Trim()}\" does not exist");
            }

            return GetVariable(varName).GetValue().ToString();
        }

        /// <summary>
        /// Returns true if the text is something to work out (not just a literal number).
        /// </summary>
        /// <param name="expression">The text to test.</param>
        /// <returns>True if it is an expression.</returns>
        public virtual bool IsExpression(string expression)
        {
            return !double.TryParse(expression.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        }

        /// <summary>
        /// Works out an expression and returns the result as text, e.g. "2 * radius" gives "100".
        /// </summary>
        /// <param name="Exp">The expression.</param>
        /// <returns>The result as text.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual string EvaluateExpression(string Exp)
        {
            return Evaluate(Exp).ToString();
        }

        /// <summary>
        /// Works out an expression and returns the typed result (int, real, text or true/false).
        /// Each expression is parsed once and the tree is kept, so loops do not parse it again.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual BooseValue Evaluate(string expression)
        {
            return GetParsed(expression).Evaluate(name => GetVariable(name).GetValue());
        }

        /// <summary>
        /// Checks an expression at compile time: it must be correctly written and every
        /// variable it uses must already have been declared. Nothing is worked out.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <exception cref="ExpressionException">Thrown if the expression is badly written.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that has not been declared.</exception>
        public virtual void ValidateExpression(string expression)
        {
            var names = new List<string>();
            GetParsed(expression).CollectVariables(names);
            foreach (string name in names)
            {
                if (!VariableExists(name))
                {
                    throw new VarException($"Variable \"{name}\" has not been declared");
                }
            }
        }

        private ExpressionNode GetParsed(string expression)
        {
            string key = (expression ?? string.Empty).Trim();
            if (!parsedExpressions.TryGetValue(key, out ExpressionNode? node))
            {
                node = ExpressionParser.Parse(key);
                parsedExpressions[key] = node;
            }

            return node;
        }

        /// <summary>
        /// Pushes a block command (if, else, while or for) onto the block stack at compile
        /// time, so the "end" that closes it can find it.
        /// </summary>
        /// <param name="Com">The block command.</param>
        public virtual void Push(ConditionalCommand Com)
        {
            blocks.Push(Com);
        }

        /// <summary>
        /// Takes the innermost open block off the block stack.
        /// </summary>
        /// <returns>The block command.</returns>
        /// <exception cref="StoredProgramException">Thrown if there is no open block, i.e. an end without an if, while or for.</exception>
        public virtual ConditionalCommand Pop()
        {
            if (blocks.Count == 0)
            {
                throw new StoredProgramException("There is no if, while or for to end");
            }

            return blocks.Pop();
        }

        /// <summary>
        /// Returns the innermost open block without taking it off the stack.
        /// </summary>
        /// <returns>The block command, or null if no block is open.</returns>
        public virtual ConditionalCommand? PeekBlock()
        {
            return blocks.Count == 0 ? null : blocks.Peek();
        }

        /// <summary>
        /// The blocks that have been opened but not ended, the first one opened first.
        /// The parser reports each one as a syntax error after the last line.
        /// </summary>
        public IReadOnlyList<ConditionalCommand> OpenBlocks => blocks.Reverse().ToList();

        /// <summary>
        /// Sets the program counter back to the first command.
        /// </summary>
        public virtual void ResetProgram()
        {
            PC = 0;
        }

        /// <summary>
        /// Returns true if there are commands left to execute.
        /// </summary>
        /// <returns>True if the program counter has not reached the end.</returns>
        public virtual bool Commandsleft()
        {
            return PC < commands.Count;
        }

        /// <summary>
        /// Runs the program from the first command to the end. Commands such as if and while
        /// can change the program counter to jump. If a command fails, the program stops and
        /// a <see cref="StoredProgramException"/> reports the line number and the problem
        /// (a run-time error). The program is also stopped after <see cref="MaxSteps"/>
        /// commands, because it probably has a loop that never ends.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown when a command fails at run time or the program runs too long.</exception>
        public virtual void Run()
        {
            ResetProgram();
            int steps = 0;
            while (Commandsleft())
            {
                Command command = commands[PC];
                steps++;
                if (steps > MaxSteps)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): the program was stopped after {MaxSteps} steps, it may have a loop that never ends");
                }

                PC++;
                try
                {
                    command.Execute();
                }
                catch (BOOSEException e)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): {e.Message}");
                }
            }
        }

        /// <summary>
        /// Removes all commands, variables and open blocks and resets the program counter.
        /// </summary>
        public virtual void Clear()
        {
            commands.Clear();
            variables.Clear();
            parsedExpressions.Clear();
            blocks.Clear();
            PC = 0;
        }

        /// <summary>
        /// Returns an enumerator over the commands in order.
        /// </summary>
        /// <returns>The enumerator.</returns>
        public IEnumerator<Command> GetEnumerator()
        {
            return commands.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/Parser.cs ---
```csharp
using System.Text.RegularExpressions;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Turns BOOSE program text into a <see cref="StoredProgram"/>. Each line is split into
    /// a command word and a parameter list, the <see cref="ICommandFactory"/> makes the
    /// command object, and the command's Compile() checks its parameters and adds it to
    /// the program. Syntax errors from every line are collected, so the user sees them all at once.
    /// </summary>
    public class Parser : IParser
    {
        /// <summary>
        /// Matches an assignment line such as "width = 2*radius": a name, then "=" (but not "==").
        /// </summary>
        private static readonly Regex AssignmentPattern = new Regex(@"^[A-Za-z_]\w*\s*=(?!=)", RegexOptions.Compiled);

        private readonly ICommandFactory factory;
        private readonly StoredProgram program;
        private readonly List<string> errors = new List<string>();

        /// <summary>
        /// Creates a parser that uses the given factory and adds commands to the given program.
        /// </summary>
        /// <param name="Factory">The factory that makes command objects.</param>
        /// <param name="Program">The program to add the commands to.</param>
        /// <exception cref="ArgumentNullException">Thrown if either argument is null.</exception>
        public Parser(ICommandFactory Factory, StoredProgram Program)
        {
            factory = Factory ?? throw new ArgumentNullException(nameof(Factory));
            program = Program ?? throw new ArgumentNullException(nameof(Program));
        }

        /// <summary>The line being parsed (1 for the first line).</summary>
        public int CurrentLine { get; private set; }

        /// <summary>Syntax errors found by the last call to <see cref="ParseProgram"/>.</summary>
        public IReadOnlyList<string> Errors => errors;

        /// <summary>
        /// Parses one line, e.g. "moveto 100,150": makes the command, sets it up and compiles it
        /// (which adds it to the program). A line such as "width = 2*radius" is an assignment:
        /// the factory is asked for the command "=" and given the whole line.
        /// </summary>
        /// <param name="Line">One line of a BOOSE program.</param>
        /// <returns>The new command.</returns>
        /// <exception cref="ParserException">Thrown if the line is empty.</exception>
        /// <exception cref="FactoryException">Thrown if the command word is not a BOOSE command.</exception>
        /// <exception cref="CommandException">Thrown if the parameters are wrong.</exception>
        public virtual ICommand ParseCommand(string Line)
        {
            string line = CleanLine(Line);
            if (line.Length == 0)
            {
                throw new ParserException("Empty line: there is no command to parse");
            }

            string commandWord;
            string parameterList;
            if (AssignmentPattern.IsMatch(line))
            {
                commandWord = "=";
                parameterList = line;
            }
            else
            {
                int split = line.IndexOfAny(new[] { ' ', '\t' });
                commandWord = split < 0 ? line : line.Substring(0, split);
                parameterList = split < 0 ? string.Empty : line.Substring(split + 1).Trim();
            }

            ICommand command = factory.MakeCommand(commandWord);
            if (command is Command c)
            {
                c.LineNumber = CurrentLine;
            }

            command.Set(program, parameterList);
            command.Compile();
            return command;
        }

        /// <summary>
        /// Parses a whole program, one line at a time. Blank lines and comment lines
        /// (starting with *) are skipped.
        /// </summary>
        /// <param name="program">The program text, with lines separated by new lines.</param>
        /// <exception cref="ParserException">Thrown after the last line if any line had a syntax error
        /// or an if, while or for has no end; the message lists every error with its line number, one per line.</exception>
        public virtual void ParseProgram(string program)
        {
            errors.Clear();
            string[] lines = (program ?? string.Empty).Replace("\r\n", "\n").Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                CurrentLine = i + 1;
                string line = CleanLine(lines[i]);
                if (line.Length == 0 || line.StartsWith('*'))
                {
                    continue;
                }

                try
                {
                    ParseCommand(line);
                }
                catch (BOOSEException e)
                {
                    errors.Add($"Line {CurrentLine}: {e.Message}");
                }
            }

            foreach (ConditionalCommand block in this.program.OpenBlocks)
            {
                errors.Add($"Line {block.OpeningLine}: This {block.BlockType} has no \"end {block.BlockType}\"");
            }

            if (errors.Count > 0)
            {
                throw new ParserException(string.Join("\n", errors));
            }
        }

        /// <summary>
        /// Removes spaces, tabs and the invisible byte-order mark that some files start with.
        /// </summary>
        /// <param name="line">The raw line.</param>
        /// <returns>The cleaned line.</returns>
        private static string CleanLine(string line)
        {
            return (line ?? string.Empty).Replace("\uFEFF", string.Empty).Trim();
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/CommandFactory.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Makes BOOSE command objects from their names (the Factory design pattern). The
    /// parser only asks for "a command called X" and does not need to know the command classes.
    /// To add commands, extend this class, override <see cref="CreateCommand"/> for the new
    /// names and call base.CreateCommand() for the rest.
    /// </summary>
    public class CommandFactory : ICommandFactory
    {
        /// <summary>
        /// Makes a command from its name. Case and surrounding spaces are ignored.
        /// </summary>
        /// <param name="commandType">The command word, e.g. "moveto".</param>
        /// <returns>A new, blank command object.</returns>
        /// <exception cref="FactoryException">Thrown if there is no such command.</exception>
        public virtual ICommand MakeCommand(string commandType)
        {
            string name = (commandType ?? string.Empty).Trim().ToLowerInvariant();
            Command command = CreateCommand(name)
                ?? throw new FactoryException($"No such command \"{(commandType ?? string.Empty).Trim()}\"");
            command.Name = name;
            return command;
        }

        /// <summary>
        /// Creates the command object for a lower-case command name.
        /// </summary>
        /// <param name="name">The command name in lower case.</param>
        /// <returns>The new command, or null if there is no such command.</returns>
        protected virtual Command? CreateCommand(string name)
        {
            switch (name)
            {
                case "moveto":
                    return new MoveTo();
                case "drawto":
                    return new DrawTo();
                case "circle":
                    return new Circle();
                case "rect":
                    return new Rect();
                case "pen":
                case "pencolour":
                    return new PenColour();
                case "write":
                    return new Write();
                case "int":
                    return new Int();
                case "real":
                    return new Real();
                case "=":
                    return new Assignment();
                case "array":
                    return new Commands.Array();
                case "poke":
                    return new Poke();
                case "peek":
                    return new Peek();
                case "boolean":
                    return new Commands.Boolean();
                case "if":
                    return new If();
                case "else":
                    return new Else();
                case "end":
                    return new End();
                default:
                    return null;
            }
        }
    }
}
```

--- BOOSE.Tests/BooleanTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the boolean command and the words true and false.
    /// </summary>
    [TestClass]
    public sealed class BooleanTests
    {
        /// <summary>
        /// Runs a program and returns the text of the last thing written.
        /// </summary>
        /// <param name="program">The program.</param>
        /// <returns>The text of the last TextShape.</returns>
        private static string LastWritten(string program)
        {
            Canvas canvas = TestHelper.Run(program);
            return ((TextShape)canvas.Shapes[canvas.Shapes.Count - 1]).Text;
        }

        /// <summary>
        /// A boolean can be given the result of a comparison.
        /// </summary>
        [TestMethod]
        public void Boolean_GivenComparison_HoldsResult()
        {
            Assert.AreEqual("true", LastWritten("int radius = 60\nboolean big = radius > 50\nwrite big"));
            Assert.AreEqual("false", LastWritten("int radius = 40\nboolean big = radius > 50\nwrite big"));
        }

        /// <summary>
        /// A boolean without a value starts as false, and true and false can be assigned.
        /// </summary>
        [TestMethod]
        public void Boolean_WithoutValue_IsFalse_AndCanBeAssigned()
        {
            Assert.AreEqual("false", LastWritten("boolean done\nwrite done"));
            Assert.AreEqual("true", LastWritten("boolean done\ndone = true\nwrite done"));
            Assert.AreEqual("false", LastWritten("boolean done = TRUE\ndone = false\nwrite done"));
        }

        /// <summary>
        /// A boolean cannot hold a number: this is found when the program runs.
        /// </summary>
        [TestMethod]
        public void Boolean_GivenNumber_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("boolean done = 5"));

            Assert.Contains("Runtime error on line 1", e.Message);
            Assert.Contains("not true or false", e.Message);
        }

        /// <summary>
        /// true and false cannot be used as variable names.
        /// </summary>
        [TestMethod]
        public void TrueAndFalse_CannotBeVariableNames()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int true = 1"));

            Assert.Contains("means true or false", e.Message);
        }

        /// <summary>
        /// A boolean variable can be used as the condition of an if.
        /// </summary>
        [TestMethod]
        public void Boolean_CanBeUsedAsCondition()
        {
            Canvas canvas = TestHelper.Run("boolean big = 10 > 5\nif big\ncircle 10\nend if\nif !big\ncircle 20\nend if");

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(10, ((CircleShape)canvas.Shapes[0]).Radius);
        }
    }
}
```

--- BOOSE.Tests/IfTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for if, else and end if, including the syntax errors for badly matched blocks.
    /// </summary>
    [TestClass]
    public sealed class IfTests
    {
        /// <summary>
        /// Lists the radius of every circle drawn, e.g. "10,30".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <returns>The radii, separated by commas.</returns>
        private static string Radii(Canvas canvas)
        {
            return string.Join(",", canvas.Shapes.OfType<CircleShape>().Select(c => c.Radius));
        }

        /// <summary>
        /// When the condition is true, the lines inside the if run.
        /// </summary>
        [TestMethod]
        public void If_TrueCondition_RunsLinesInside()
        {
            Canvas canvas = TestHelper.Run("int x = 5\nif x < 10\ncircle 10\nend if\ncircle 30");

            Assert.AreEqual("10,30", Radii(canvas));
        }

        /// <summary>
        /// When the condition is false, the lines inside the if are skipped.
        /// </summary>
        [TestMethod]
        public void If_FalseCondition_SkipsLinesInside()
        {
            Canvas canvas = TestHelper.Run("int x = 50\nif x < 10\ncircle 10\nend if\ncircle 30");

            Assert.AreEqual("30", Radii(canvas));
        }

        /// <summary>
        /// With an else, only the true part runs when the condition is true.
        /// </summary>
        [TestMethod]
        public void IfElse_TrueCondition_RunsOnlyTruePart()
        {
            Canvas canvas = TestHelper.Run("int x = 5\nif x == 5\ncircle 10\nelse\ncircle 20\nend if\ncircle 30");

            Assert.AreEqual("10,30", Radii(canvas));
        }

        /// <summary>
        /// With an else, only the else part runs when the condition is false.
        /// </summary>
        [TestMethod]
        public void IfElse_FalseCondition_RunsOnlyElsePart()
        {
            Canvas canvas = TestHelper.Run("int x = 6\nif x == 5\ncircle 10\nelse\ncircle 20\nend if\ncircle 30");

            Assert.AreEqual("20,30", Radii(canvas));
        }

        /// <summary>
        /// Conditions can use &amp;&amp; and ||, and the if can be inside another if.
        /// </summary>
        [TestMethod]
        public void NestedIfs_WithAndOr_RunTheRightLines()
        {
            Canvas canvas = TestHelper.Run(
                "int a = 3\nint b = 7\n" +
                "if a > 1 && b > 1\n" +
                "  if a > 5 || b > 5\ncircle 10\nelse\ncircle 20\nend if\n" +
                "  circle 30\n" +
                "end if");

            Assert.AreEqual("10,30", Radii(canvas));
        }

        /// <summary>
        /// At compile time the if, else and end are linked: the if jumps to its else and the else to the end.
        /// </summary>
        [TestMethod]
        public void IfElse_Compile_LinksTheBlock()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram("if 1 < 2\ncircle 10\nelse\ncircle 20\nend if");

            var ifCommand = (If)program[0];
            var elseCommand = (Else)program[2];
            var end = (End)program[4];
            Assert.AreEqual(2, ifCommand.EndPosition);
            Assert.AreSame(elseCommand, ifCommand.ElseCommand);
            Assert.AreEqual(4, elseCommand.EndPosition);
            Assert.AreSame(elseCommand, end.CorrespondingCommand);
            Assert.IsEmpty(program.OpenBlocks);
        }

        /// <summary>
        /// A condition that does not give true or false is a run-time error.
        /// </summary>
        [TestMethod]
        public void If_ConditionNotTrueOrFalse_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("int x = 5\nif x + 1\ncircle 10\nend if"));

            Assert.Contains("Runtime error on line 2", e.Message);
            Assert.Contains("not true or false", e.Message);
        }

        /// <summary>
        /// An if without a condition is a syntax error.
        /// </summary>
        [TestMethod]
        public void If_WithoutCondition_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if\ncircle 10\nend if"));

            Assert.Contains("Line 1: if needs a condition", e.Message);
        }

        /// <summary>
        /// A mistake in the condition gives one error only, not an extra error at the end if.
        /// </summary>
        [TestMethod]
        public void If_UndeclaredVariable_GivesOneError()
        {
            var program = new StoredProgram(new Canvas());
            var parser = new Parser(new CommandFactory(), program);

            Assert.ThrowsExactly<ParserException>(() => parser.ParseProgram("if size > 1\ncircle 10\nend if"));

            Assert.HasCount(1, parser.Errors);
            Assert.Contains("Line 1", parser.Errors[0]);
            Assert.Contains("\"size\"", parser.Errors[0]);
        }

        /// <summary>
        /// An if with no end if is a syntax error reported at the if's line.
        /// </summary>
        [TestMethod]
        public void If_WithoutEndIf_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 5\nif 1 < 2\ncircle 10"));

            Assert.Contains("Line 2: This if has no \"end if\"", e.Message);
        }

        /// <summary>
        /// An end if with no if, and an else with no if, are syntax errors.
        /// </summary>
        [TestMethod]
        public void EndIfOrElse_WithoutIf_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 10\nend if"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("else\ncircle 10"));

            Assert.Contains("Line 2: \"end if\" has no matching if", e1.Message);
            Assert.Contains("Line 1: else has no matching if", e2.Message);
        }

        /// <summary>
        /// An if can only have one else.
        /// </summary>
        [TestMethod]
        public void If_WithTwoElses_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nelse\ncircle 20\nelse\ncircle 30\nend if"));

            Assert.Contains("Line 5: The if on line 1 already has an else on line 3", e.Message);
        }

        /// <summary>
        /// "end while" cannot close an if, and "end" needs if, while or for after it.
        /// </summary>
        [TestMethod]
        public void End_WrongWord_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nend while\nend if"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nend\nend if"));

            Assert.Contains("Line 3: \"end while\" does not match the if on line 1", e1.Message);
            Assert.Contains("Line 3: end must be followed by if, while or for", e2.Message);
        }

        /// <summary>
        /// else does not take parameters.
        /// </summary>
        [TestMethod]
        public void Else_WithParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nelse 5\ncircle 20\nend if"));

            Assert.Contains("Line 3: else does not take parameters", e.Message);
        }
    }
}
```

--- BOOSE.Tests/IfsAndLoopsExampleTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSE.Tests
{
    /// <summary>
    /// Runs Dr Mullier's 3IfsAndLoops if example programs (copied exactly) and checks what they draw.
    /// </summary>
    [TestClass]
    public sealed class IfsAndLoopsExampleTests
    {
        /// <summary>The example program 3IfsAndLoops/1restrictedIfs.boose.</summary>
        private const string RestrictedIfs =
            "*example of an if statement which won't violate restrictions\r\n" +
            "*change the value of width to see the circle change size\r\n" +
            "int control = 50\r\n" +
            "if control < 10\r\n" +
            "\tpen 255,0,0\r\n" +
            "\tcircle 20\r\n" +
            "else\r\n" +
            "\tpen 0,255,0\r\n" +
            "\tcircle 100\r\n" +
            "end if";

        /// <summary>The example program 3IfsAndLoops/1unrestrictedIfs.boose.</summary>
        private const string UnrestrictedIfs =
            "*example of an if statement which will violate restrictions, you will need to replace the If class.\r\n" +
            "*change the value of control to see the circle change size\r\n" +
            "int control = 50\r\n" +
            "if control < 10\r\n" +
            "\tif control < 5\r\n" +
            "\t\tpen 255,0,0\r\n" +
            "\telse\r\n" +
            "\t\tpen 0,0,255\r\n" +
            "\tend if\r\n" +
            "\tcircle 20\r\n" +
            "\trect 20,20\r\n" +
            "else\r\n" +
            "\tpen 0,255,0\r\n" +
            "\tcircle 100\r\n" +
            "\trect 100,100\r\n" +
            "end if";

        private static readonly Colour Red = new Colour(255, 0, 0);
        private static readonly Colour Green = new Colour(0, 255, 0);
        private static readonly Colour Blue = new Colour(0, 0, 255);

        /// <summary>
        /// 1restrictedIfs: control is 50, so the else part draws a green circle of radius 100.
        /// </summary>
        [TestMethod]
        public void RestrictedIfs_RunsElsePart()
        {
            Canvas canvas = TestHelper.Run(RestrictedIfs);

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 100, false, Green), canvas.Shapes[0]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 50 draws a green circle and square of size 100,
        /// matching Dr Mullier's first screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control50_DrawsGreenCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 100, false, Green), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 100, 100, false, Green), canvas.Shapes[1]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 5 runs the else of the nested if: a blue circle and
        /// square of size 20, matching Dr Mullier's second screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control5_DrawsBlueCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs.Replace("int control = 50", "int control = 5"));

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 20, false, Blue), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 20, 20, false, Blue), canvas.Shapes[1]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 3 runs the true part of the nested if: red.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control3_DrawsRedCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs.Replace("int control = 50", "int control = 3"));

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 20, false, Red), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 20, 20, false, Red), canvas.Shapes[1]);
        }
    }
}
```

--- BOOSE.Tests/CommandFactoryTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="CommandFactory"/>.
    /// </summary>
    [TestClass]
    public sealed class CommandFactoryTests
    {
        /// <summary>
        /// Asking for a command that is not part of BOOSE throws a FactoryException that names it.
        /// </summary>
        [TestMethod]
        public void MakeCommand_UnknownCommand_ThrowsFactoryException()
        {
            var factory = new CommandFactory();

            FactoryException e = Assert.ThrowsExactly<FactoryException>(() => factory.MakeCommand("xmoveto"));

            Assert.Contains("xmoveto", e.Message);
        }

        /// <summary>
        /// The factory makes the Feature 3 commands (boolean, if, else, end) and sets their names.
        /// </summary>
        [TestMethod]
        public void MakeCommand_IfsAndLoops_MakesTheRightCommands()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<Commands.Boolean>(factory.MakeCommand("boolean"));
            Assert.IsInstanceOfType<If>(factory.MakeCommand("IF"));
            Assert.IsInstanceOfType<Else>(factory.MakeCommand("else"));
            Assert.IsInstanceOfType<End>(factory.MakeCommand("end"));
            Assert.AreEqual("else", ((Command)factory.MakeCommand(" Else ")).Name);
        }
    }
}
```

--- ExamplePrograms/README.md ---
```markdown
# BOOSE example programs

These are Dr Duncan Mullier's example BOOSE programs, copied unchanged from
https://github.com/dmullier/BOOSE-Docs (folder `BOOSEexamplePrograms`), so they can be opened with the
**Load...** button in BOOSEApp. More folders are added with each feature.

| Folder | Feature |
|---|---|
| `1BasicDrawing` | Feature 1 – basic drawing commands |
| `2Variables` | Feature 2 – int, real and array variables |
| `3IfsAndLoops` | Feature 3 – if/else, while and for loops |
```

--- ExamplePrograms/3IfsAndLoops/1restrictedIfs.boose ---
```text
*example of an if statement which won't violate restrictions
*change the value of width to see the circle change size
int control = 50
if control < 10
	pen 255,0,0
	circle 20
else
	pen 0,255,0
	circle 100
end if
```

--- ExamplePrograms/3IfsAndLoops/1unrestrictedIfs.boose ---
```text
*example of an if statement which will violate restrictions, you will need to replace the If class.
*change the value of control to see the circle change size
int control = 50
if control < 10
	if control < 5
		pen 255,0,0
	else
		pen 0,0,255
	end if
	circle 20
	rect 20,20
else
	pen 0,255,0
	circle 100
	rect 100,100
end if
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- The class tree follows Dr Mullier's documentation: `Boolean : Evaluation` → `ConditionalCommand` → `CompoundCommand` → `If`, `Else`, `End`. `Boolean` is also a real variable type (`boolean big = radius > 50`), and `ConditionalCommand` keeps the result of its condition in `BoolValue`.
- `ConditionalCommand.Compile()` adds the command to the program, remembers its `Position` (its index in the program), then calls `LinkBlock()` and only then checks the parameters. Linking first means that a mistake in a condition gives one error, not a second confusing error at the `end if`.
- Blocks are matched with a stack in `StoredProgram` (`Push`, `Pop`, `PeekBlock`). `If` pushes itself. `Else` checks that the innermost open block is an `If` without an else, pops it, tells the if where its true part ends (`AddElse`) and pushes itself. `End` checks that the word after it (if/while/for) matches the innermost block, pops it and calls `Close()`, which stores the end's position in `EndPosition`. After the last line, the parser reports every block that is still open ("This if has no "end if"").
- At run time, `If.Execute()` tests the condition and, if it is false, sets the program counter to `EndPosition + 1`, which is just after the else (or just after the end if). `Else.Execute()` is only reached when the true part has run, so it jumps past the end if. `End.Execute()` calls `EndReached()` on its block, which does nothing for an if; while and for will override it in parts 2 and 3.
- `TestCondition()` throws an ExpressionException if the condition does not give true or false, which becomes a run-time error with the line number. `true` and `false` are now words in expressions (`BoolNode`) and cannot be used as variable names.
- `StoredProgram.Run()` counts the commands it runs and stops after `MaxSteps` (100,000), so a loop that never ends gives an error instead of freezing the app.

**Critique (drafted with AI help, checked and edited by me):**
- `ConditionalCommand` extends `Boolean` (and so `Evaluation`) because that is Dr Mullier's design, but an if is not a variable: it inherits `VarName` and `DeclareVariable()` that it never uses. This is inheritance for reuse, not a true "is a" relationship.
- The words that may follow `end` are a fixed list inside `End`, so adding `end method` in Feature 4 means changing `End`. A cleaner design would let each block type register its own word.
- Whether a condition gives true/false is only checked at run time, so `if x + 1` is not found until the program runs.
- Errors for blocks with no end are added after all the other errors, so the error list is not always in line order.
- The 100,000-step limit is a guess. A very long but correct program could hit it; it can be changed with the `MaxSteps` property, but not from the app.
- `boolean` is not in Dr Mullier's BOOSE guide; it is an extra the AI added because his class tree has a Boolean class.

**Commit:** Feature 3 part 1 (see Entry 48).

---

### Entry 47 – 2026-12-24 13:19 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE1
```
[Screenshots: terminal – git checkout -b feature3-boose-ifs-and-loops, unzip of 19 files, dotnet build succeeded, dotnet test "total: 100, failed: 0, succeeded: 100", dotnet run; the BOOSE app still showing its start-up program (green circle and red rectangle)]

**AI response (full):**
````
Your build and tests are fine: **100 out of 100 passed**, with no warnings. You're on the new branch `feature3-boose-ifs-and-loops`, and VS Code shows 19 changed files, which is the 19 files in the zip.

The app opened, but it's still showing the program it starts with (the green circle and red rectangle). The if program hasn't been loaded yet.

**In the BOOSE window:**
1. Click **Load...**. A file window opens. If you can't see it, press **Cmd + Tab** to find it.
2. Click **Desktop** on the left. Then double-click these folders, one at a time: **ASEportfolio2026** → **02Assignment2_BOOSE_ProgrammingLanguage** → **ExamplePrograms** → **3IfsAndLoops**
3. Click **`1unrestrictedIfs.boose`** once, then click **Open**.
4. The program box should now start with `*example of an if statement which will violate...`. Click **Run**.

You should see a **green quarter-circle inside a green square** in the top-left corner. 📸 Take a screenshot.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI noticed that the app showed the start-up program, not the if example, so the Load step had not been done yet.

---

### Entry 48 – 2026-12-24 13:20 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE
```
[Screenshot: 1unrestrictedIfs.boose loaded and run – a green quarter-circle inside a green 100 x 100 square in the top-left corner; message "Program ran successfully: 14 commands, 2 shapes drawn."]

**AI response (full):**
````
The app test passed: it matches Duncan's first screenshot (control = 50, so the outer else draws the green circle and square). "14 commands" is right: the program has 14 lines that are not comments.

[Attached: log_entries_40_48.md]

The rest of this reply gave me the commit steps for part 1: close the app, add log_entries_40_48.md to the log and check there are 49 headings, check with `git add --dry-run . | wc -l` that 20 files will be committed, then commit "Feature 3 part 1: if, else and end if with boolean variables, block matching, unit tests and the if example programs" and push.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The drawing matches Dr Mullier's 1unrestrictedIfs1.png exactly, including the nested if being skipped.

**Commit:** Feature 3 part 1: if, else and end if with boolean variables, block matching, unit tests and the if example programs

---

### Entry 49 – 2026-12-24 13:23 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE!
```
[Screenshot: terminal tab titled "dotnet" – the app was still running, and the cd, cat, grep and git add --dry-run lines I had typed were shown but had not run]

**AI response (full):**
````
Nothing has run yet. The app is still running in that terminal (the tab title says **dotnet**), so the lines you typed are just waiting.

**1. Stop the app.** Click inside the terminal, then press **Control + C** (Control, not Cmd). You should get a normal prompt ending in `%`, and the BOOSE window should close.

**2. Check the log before adding anything:**
```
cd ~/Desktop/ASEportfolio2026
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
- If it says **40**, the log entries haven't been added yet. Run this, then run the `grep` line again. It should now say **49**:
```
cat ~/Downloads/log_entries_40_48.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
- If it already says **49**, the entries are already in the log. Don't run `cat` again, or they'll be added twice.

**3. Check the file count:**
```
git add --dry-run . | wc -l
```
It should say **20**.

📸 Send me a screenshot showing **49** and **20** before you commit.
````

**Critique (drafted with AI help, checked and edited by me):** The AI saw from the tab title that the app was still running. Its advice to check the count before running `cat` was right, but its claim that "nothing has run yet" turned out to be wrong: the waiting lines ran as soon as the app closed (see Entry 50). It should have warned me earlier to close the app before typing more commands.

---

### Entry 50 – 2026-12-24 13:24 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE!
```
[Screenshot: the waiting lines ran when the app closed (grep 49, dry run 20); then I checked again (49) and ran the cat line again]

**AI response (full):**
````
The log entries have been added twice. The waiting lines ran when the app closed, which added them once and gave you 49 and 20, both correct. Then the last `cat` command added them a second time, so the log now has **58** headings.

The fix is quick. First reset the log to the last committed version (40 headings), then add the entries once. Run these **one at a time**:

```
git restore 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should say **40**. Then:
```
cat ~/Downloads/log_entries_40_48.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should now say **49**. Then:
```
git add --dry-run . | wc -l
```
That should say **20**.

📸 Send me a screenshot showing **40**, **49** and **20**. Don't commit yet.
````

**Critique (drafted with AI help, checked and edited by me):** The AI spotted that the second `cat` had added the nine entries again, and fixed it safely: `git restore` puts the log back to the last committed version (40 headings), so the entries could be added exactly once. This mistake came from my running the same command twice, but the AI's instructions in Entry 49 made it easy to do.

---

### Entry 51 – 2026-12-24 13:25 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE!
```
[Screenshot: git restore, grep 40, cat once, grep 49, git add --dry-run 20]

**AI response (full):**
````
Everything checks out: the log went back to **40**, then to **49** after adding the entries once, and **20** files are ready. Now commit and push. Run these **one at a time**, and wait for each one to finish before typing the next:

```
git add .
```
```
git commit -m "Feature 3 part 1: if, else and end if with boolean variables, block matching, unit tests and the if example programs"
```
```
git push -u origin feature3-boose-ifs-and-loops
```

📸 Send me a screenshot of the terminal. I'll check the commit on GitHub and then send part 2 (`while`).
````

**Critique (drafted with AI help, checked and edited by me):** No issues. All three numbers were checked before committing.

---

### Entry 52 – 2026-12-24 13:26 – Branch: `feature3-boose-ifs-and-loops`

**Prompt:**
```
HERE!
```
[Screenshot: git commit "[feature3-boose-ifs-and-loops bd95e7d] Feature 3 part 1…" (20 files changed, 3354 insertions, 9 deletions); git push -u origin "* [new branch] feature3-boose-ifs-and-loops -> feature3-boose-ifs-and-loops"]

**AI actions:** The AI fetched my repo (read-only) and checked commit bd95e7d: its parent is main (5d6ebc0), all 19 files are identical to its copies, the log has 49 headings, and the log is byte-for-byte the old log plus log_entries_40_48.md (so the double `cat` was fully undone). It took the while code it had already written and tested, made the part 2 zip (7 files), unzipped it on top of my pushed branch and ran all the tests there (108 passed, no warnings).

**AI response (full):**
````
**Part 1 is on GitHub.** I checked it read-only:
- Commit `bd95e7d` is on `feature3-boose-ifs-and-loops`, and it comes straight after `main` (`5d6ebc0`).
- All 19 files are identical to mine.
- The log has **49** headings, each entry once. It matches the old log plus `log_entries_40_48.md` byte for byte, so the double `cat` was fully undone.

## Part 2: `while` (`f3_part2.zip`, 7 files)

**What it adds:**
- **`while height > 50` … `end while`.** The condition is tested before every pass, so if it's false at the start the loop doesn't run at all.
- **How it works:** `While` reuses the part 1 classes. It is a `CompoundCommand`, and when its condition is false it jumps past `end while`. At `end while`, `End` calls `EndReached()`, which sends the program counter back to the `while` to test the condition again. `End` itself didn't need to change.
- **Loops inside loops work**, and so do ifs inside loops, as in Duncan's `2unrestrictedWhiles`.
- **Safety stop:** a loop that never ends (e.g. `while x < 1` with `x` never changing) is stopped after 100,000 steps with a runtime error, so the app doesn't freeze.
- **Examples:** Duncan's 2 while programs are in `ExamplePrograms/3IfsAndLoops`, unchanged.
- **Tests:** 8 new (6 in `WhileTests`, plus Duncan's 2 while examples checked against his screenshot), **108 in total**.

I unzipped it on top of your pushed branch and ran the tests: no warnings, and all 108 pass.

## On your Mac

**1. Download `f3_part2.zip`, then run these one at a time:**
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f3_part2.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings** and **total: 108, failed: 0, succeeded: 108**. 📸 Take a screenshot.

**2. Test the app:**
```
dotnet run --project BOOSEApp
```
1. Click **Load...**, then go to **ExamplePrograms** → **3IfsAndLoops**.
2. Click **`2unrestrictedWhiles.boose`** once, then click **Open**.
3. Click **Run**.

You should see **4 pink circles, 3 blue circles and 4 green squares**, the same as Duncan's while screenshot. 📸 Take a screenshot.

**3. Close the BOOSE window** (the red button at the top left) **before typing anything else in the terminal.** Last time, the commands you typed while the app was open were held back and then all ran at once when it closed.

Don't commit yet. I'll send the log entries and the commit commands after your screenshots.

[Attached: f3_part2.zip containing the files below]

--- BOOSE/Commands/While.cs ---
```csharp
namespace BOOSE.Commands
{
    /// <summary>
    /// while condition – runs the lines up to the matching "end while" again and again
    /// while the condition is true. The condition is tested before each pass, so if it is
    /// false at the start the lines do not run at all.
    /// </summary>
    public sealed class While : CompoundCommand
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public While()
        {
        }

        /// <summary>A while is closed by "end while".</summary>
        public override string BlockType => "while";

        /// <summary>
        /// Tests the condition. If it is false, jumps past the end while.
        /// </summary>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the condition does not give true or false.</exception>
        public override void Execute()
        {
            if (!TestCondition())
            {
                JumpPastEnd();
            }
        }

        /// <summary>
        /// At the end while, goes back to the while so its condition is tested again.
        /// </summary>
        public override void EndReached()
        {
            Program.PC = Position;
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/CommandFactory.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Makes BOOSE command objects from their names (the Factory design pattern). The
    /// parser only asks for "a command called X" and does not need to know the command classes.
    /// To add commands, extend this class, override <see cref="CreateCommand"/> for the new
    /// names and call base.CreateCommand() for the rest.
    /// </summary>
    public class CommandFactory : ICommandFactory
    {
        /// <summary>
        /// Makes a command from its name. Case and surrounding spaces are ignored.
        /// </summary>
        /// <param name="commandType">The command word, e.g. "moveto".</param>
        /// <returns>A new, blank command object.</returns>
        /// <exception cref="FactoryException">Thrown if there is no such command.</exception>
        public virtual ICommand MakeCommand(string commandType)
        {
            string name = (commandType ?? string.Empty).Trim().ToLowerInvariant();
            Command command = CreateCommand(name)
                ?? throw new FactoryException($"No such command \"{(commandType ?? string.Empty).Trim()}\"");
            command.Name = name;
            return command;
        }

        /// <summary>
        /// Creates the command object for a lower-case command name.
        /// </summary>
        /// <param name="name">The command name in lower case.</param>
        /// <returns>The new command, or null if there is no such command.</returns>
        protected virtual Command? CreateCommand(string name)
        {
            switch (name)
            {
                case "moveto":
                    return new MoveTo();
                case "drawto":
                    return new DrawTo();
                case "circle":
                    return new Circle();
                case "rect":
                    return new Rect();
                case "pen":
                case "pencolour":
                    return new PenColour();
                case "write":
                    return new Write();
                case "int":
                    return new Int();
                case "real":
                    return new Real();
                case "=":
                    return new Assignment();
                case "array":
                    return new Commands.Array();
                case "poke":
                    return new Poke();
                case "peek":
                    return new Peek();
                case "boolean":
                    return new Commands.Boolean();
                case "if":
                    return new If();
                case "else":
                    return new Else();
                case "end":
                    return new End();
                case "while":
                    return new While();
                default:
                    return null;
            }
        }
    }
}
```

--- BOOSE.Tests/WhileTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for while and end while, and for the step limit that stops loops that never end.
    /// </summary>
    [TestClass]
    public sealed class WhileTests
    {
        /// <summary>
        /// Lists the radius of every circle drawn, e.g. "10,30".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <returns>The radii, separated by commas.</returns>
        private static string Radii(Canvas canvas)
        {
            return string.Join(",", canvas.Shapes.OfType<CircleShape>().Select(c => c.Radius));
        }

        /// <summary>
        /// The lines inside the while run until the condition is false.
        /// </summary>
        [TestMethod]
        public void While_RunsUntilConditionIsFalse()
        {
            Canvas canvas = TestHelper.Run("int r = 10\nwhile r <= 40\ncircle r\nr = r + 10\nend while\ncircle 99");

            Assert.AreEqual("10,20,30,40,99", Radii(canvas));
        }

        /// <summary>
        /// When the condition is false at the start, the lines inside never run.
        /// </summary>
        [TestMethod]
        public void While_FalseAtStart_RunsZeroTimes()
        {
            Canvas canvas = TestHelper.Run("int r = 50\nwhile r < 10\ncircle r\nr = r + 1\nend while\ncircle 99");

            Assert.AreEqual("99", Radii(canvas));
        }

        /// <summary>
        /// A while can be inside another while (3 x 2 = 6 circles).
        /// </summary>
        [TestMethod]
        public void NestedWhiles_RunInnerLoopEachTime()
        {
            Canvas canvas = TestHelper.Run(
                "int i = 1\nint j = 0\n" +
                "while i <= 3\n" +
                "  j = 1\n" +
                "  while j <= 2\ncircle i * 10 + j\nj = j + 1\nend while\n" +
                "  i = i + 1\n" +
                "end while");

            Assert.AreEqual("11,12,21,22,31,32", Radii(canvas));
        }

        /// <summary>
        /// A loop that never ends is stopped with a run-time error instead of freezing the app.
        /// </summary>
        [TestMethod]
        public void While_NeverEnding_IsStoppedByStepLimit()
        {
            var program = new StoredProgram(new Canvas()) { MaxSteps = 1000 };
            new Parser(new CommandFactory(), program).ParseProgram("int x = 0\nwhile x < 1\nx = 0\nend while");

            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => program.Run());

            Assert.Contains("stopped after 1000 steps", e.Message);
            Assert.Contains("loop that never ends", e.Message);
        }

        /// <summary>
        /// A while with no end while, and an end while with no while, are syntax errors.
        /// </summary>
        [TestMethod]
        public void While_BadlyMatched_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int x = 1\nwhile x < 5\nx = x + 1"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 10\nend while"));

            Assert.Contains("Line 2: This while has no \"end while\"", e1.Message);
            Assert.Contains("Line 2: \"end while\" has no matching while", e2.Message);
        }

        /// <summary>
        /// An if inside a while must be ended before the end while.
        /// </summary>
        [TestMethod]
        public void EndWhile_InsideOpenIf_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int x = 1\nwhile x < 5\nif x > 2\nx = x + 1\nend while\nend if"));

            Assert.Contains("Line 5: \"end while\" does not match the if on line 3", e.Message);
        }
    }
}
```

--- BOOSE.Tests/IfsAndLoopsExampleTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSE.Tests
{
    /// <summary>
    /// Runs Dr Mullier's 3IfsAndLoops example programs (copied exactly) and checks what they draw.
    /// </summary>
    [TestClass]
    public sealed class IfsAndLoopsExampleTests
    {
        /// <summary>The example program 3IfsAndLoops/1restrictedIfs.boose.</summary>
        private const string RestrictedIfs =
            "*example of an if statement which won't violate restrictions\r\n" +
            "*change the value of width to see the circle change size\r\n" +
            "int control = 50\r\n" +
            "if control < 10\r\n" +
            "\tpen 255,0,0\r\n" +
            "\tcircle 20\r\n" +
            "else\r\n" +
            "\tpen 0,255,0\r\n" +
            "\tcircle 100\r\n" +
            "end if";

        /// <summary>The example program 3IfsAndLoops/1unrestrictedIfs.boose.</summary>
        private const string UnrestrictedIfs =
            "*example of an if statement which will violate restrictions, you will need to replace the If class.\r\n" +
            "*change the value of control to see the circle change size\r\n" +
            "int control = 50\r\n" +
            "if control < 10\r\n" +
            "\tif control < 5\r\n" +
            "\t\tpen 255,0,0\r\n" +
            "\telse\r\n" +
            "\t\tpen 0,0,255\r\n" +
            "\tend if\r\n" +
            "\tcircle 20\r\n" +
            "\trect 20,20\r\n" +
            "else\r\n" +
            "\tpen 0,255,0\r\n" +
            "\tcircle 100\r\n" +
            "\trect 100,100\r\n" +
            "end if";

        /// <summary>The example program 3IfsAndLoops/2restriclesWhiles.boose.</summary>
        private const string RestrictedWhiles =
            "*example of an if statement which won't violate restrictions\r\n" +
            "moveto 100,100\r\n" +
            "int width = 9\r\n" +
            "int height = 100\r\n" +
            "pen 255,128,0\r\n" +
            "while height > 50\r\n" +
            "\tcircle height\r\n" +
            "\theight = height - 15\r\n" +
            "end while\r\n" +
            "pen 0,255,0\r\n" +
            "moveto 25,25\r\n" +
            "rect 100,100";

        /// <summary>The example program 3IfsAndLoops/2unrestrictedWhiles.boose.</summary>
        private const string UnrestrictedWhiles =
            "*example of a while statement which will violate restrictions, you will need to replace the While class.\r\n" +
            "moveto 100,100\r\n" +
            "int width = 9\r\n" +
            "int height = 150\r\n" +
            "pen 255,128,128\r\n" +
            "while height > 50\r\n" +
            "\tcircle height\r\n" +
            "\theight = height - 15\r\n" +
            "\tif height < 100\r\n" +
            "\t\tpen 0,128,255\r\n" +
            "\tend if\r\n" +
            "end while\r\n" +
            "pen 0,255,0\r\n" +
            "moveto 50,50\r\n" +
            "height = 50\r\n" +
            "while height > 10\r\n" +
            "\trect height, height\r\n" +
            "\theight = height - 10\r\n" +
            "end while\r\n";

        private static readonly Colour Red = new Colour(255, 0, 0);
        private static readonly Colour Green = new Colour(0, 255, 0);
        private static readonly Colour Blue = new Colour(0, 0, 255);

        /// <summary>
        /// Lists the radius of every circle drawn with the given colour, e.g. "10,30,50".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <param name="colour">The colour to look for.</param>
        /// <returns>The radii, separated by commas.</returns>
        private static string Radii(Canvas canvas, Colour colour)
        {
            return string.Join(",", canvas.Shapes.OfType<CircleShape>().Where(c => c.Colour == colour).Select(c => c.Radius));
        }

        /// <summary>
        /// 1restrictedIfs: control is 50, so the else part draws a green circle of radius 100.
        /// </summary>
        [TestMethod]
        public void RestrictedIfs_RunsElsePart()
        {
            Canvas canvas = TestHelper.Run(RestrictedIfs);

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 100, false, Green), canvas.Shapes[0]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 50 draws a green circle and square of size 100,
        /// matching Dr Mullier's first screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control50_DrawsGreenCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 100, false, Green), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 100, 100, false, Green), canvas.Shapes[1]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 5 runs the else of the nested if: a blue circle and
        /// square of size 20, matching Dr Mullier's second screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control5_DrawsBlueCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs.Replace("int control = 50", "int control = 5"));

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 20, false, Blue), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 20, 20, false, Blue), canvas.Shapes[1]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 3 runs the true part of the nested if: red.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control3_DrawsRedCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs.Replace("int control = 50", "int control = 3"));

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 20, false, Red), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 20, 20, false, Red), canvas.Shapes[1]);
        }

        /// <summary>
        /// 2restriclesWhiles draws orange circles of radius 100, 85, 70 and 55, then a green square.
        /// </summary>
        [TestMethod]
        public void RestrictedWhiles_DrawsFourCirclesAndASquare()
        {
            Canvas canvas = TestHelper.Run(RestrictedWhiles);

            Assert.HasCount(5, canvas.Shapes);
            Assert.AreEqual("100,85,70,55", Radii(canvas, new Colour(255, 128, 0)));
            Assert.AreEqual(new CircleShape(100, 100, 100, false, new Colour(255, 128, 0)), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(25, 25, 100, 100, false, Green), canvas.Shapes[4]);
        }

        /// <summary>
        /// 2unrestrictedWhiles: four pink circles, then (after height drops below 100) three blue
        /// circles, then four green squares, matching Dr Mullier's screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedWhiles_MatchesScreenshot()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedWhiles);

            Assert.HasCount(11, canvas.Shapes);
            Assert.AreEqual("150,135,120,105", Radii(canvas, new Colour(255, 128, 128)));
            Assert.AreEqual("90,75,60", Radii(canvas, new Colour(0, 128, 255)));
            Assert.AreEqual(
                "50,40,30,20",
                string.Join(",", canvas.Shapes.OfType<RectShape>().Where(r => r.X == 50 && r.Y == 50 && r.Colour == Green).Select(r => r.Width)));
        }
    }
}
```

--- BOOSE.Tests/CommandFactoryTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="CommandFactory"/>.
    /// </summary>
    [TestClass]
    public sealed class CommandFactoryTests
    {
        /// <summary>
        /// Asking for a command that is not part of BOOSE throws a FactoryException that names it.
        /// </summary>
        [TestMethod]
        public void MakeCommand_UnknownCommand_ThrowsFactoryException()
        {
            var factory = new CommandFactory();

            FactoryException e = Assert.ThrowsExactly<FactoryException>(() => factory.MakeCommand("xmoveto"));

            Assert.Contains("xmoveto", e.Message);
        }

        /// <summary>
        /// The factory makes the Feature 3 commands (boolean, if, else, end, while) and sets their names.
        /// </summary>
        [TestMethod]
        public void MakeCommand_IfsAndLoops_MakesTheRightCommands()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<Commands.Boolean>(factory.MakeCommand("boolean"));
            Assert.IsInstanceOfType<If>(factory.MakeCommand("IF"));
            Assert.IsInstanceOfType<Else>(factory.MakeCommand("else"));
            Assert.IsInstanceOfType<End>(factory.MakeCommand("end"));
            Assert.IsInstanceOfType<While>(factory.MakeCommand("while"));
            Assert.AreEqual("while", ((Command)factory.MakeCommand(" While ")).Name);
        }
    }
}
```

--- ExamplePrograms/3IfsAndLoops/2restriclesWhiles.boose ---
```text
*example of an if statement which won't violate restrictions
moveto 100,100
int width = 9
int height = 100
pen 255,128,0
while height > 50
	circle height
	height = height - 15
end while
pen 0,255,0
moveto 25,25
rect 100,100
```

--- ExamplePrograms/3IfsAndLoops/2unrestrictedWhiles.boose ---
```text
*example of a while statement which will violate restrictions, you will need to replace the While class.
moveto 100,100
int width = 9
int height = 150
pen 255,128,128
while height > 50
	circle height
	height = height - 15
	if height < 100
		pen 0,128,255
	end if
end while
pen 0,255,0
moveto 50,50
height = 50
while height > 10
	rect height, height
	height = height - 10
end while
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `While` is a `CompoundCommand`, so it gets the condition checking and block linking from part 1 for free: at compile time it is pushed onto the block stack, and the `end while` that pops it stores its position in `EndPosition`.
- `While.Execute()` tests the condition; if it is false it jumps to the command after `end while`. When the body has run and the program reaches `end while`, `End.Execute()` calls `While.EndReached()`, which sets the program counter back to the while itself, so the condition is tested again. `End` did not change at all, which shows the `EndReached()` hook from part 1 working as planned.
- `While_NeverEnding_IsStoppedByStepLimit` sets `MaxSteps` to 1000 on its own program, so the test is fast but still proves that a loop that never ends gives a run-time error.
- `EndWhile_InsideOpenIf_IsSyntaxError` checks that blocks must be closed in order: an `end while` while an if is still open is reported at the right line.
- `UnrestrictedWhiles_MatchesScreenshot` checks Dr Mullier's example: 4 pink circles (150, 135, 120, 105), 3 blue circles (90, 75, 60) after the if inside the loop changes the pen, and 4 green squares (50, 40, 30, 20).

**Critique (drafted with AI help, checked and edited by me):**
- Each pass through a while runs two extra commands (the while and the end), so the 100,000-step limit counts them too; a loop with a short body hits the limit after about 33,000 passes, not 100,000.
- The example test finds the squares by their position (50,50) and colour, so it would still pass if extra shapes were drawn elsewhere; the total count (11) makes up for this.
- The while code was written at the same time as part 1 and only split off afterwards, so this commit shows a finished step rather than the real order the code was written in.

**Commit:** Feature 3 part 2 (see Entry 54).

---

### Entry 53 – 2026-12-24 13:29 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE
```
[Screenshot: unzip of f3_part2.zip (7 files), dotnet build succeeded, dotnet test "total: 108, failed: 0, succeeded: 108"; VS Code shows 7 changes]

**AI response (full):**
````
The build has no warnings and **all 108 tests pass**. VS Code shows **7** changed files, which matches the 7 files in the zip.

Now test the app:
```
dotnet run --project BOOSEApp
```
1. Click **Load...**. Go to **Desktop** → **ASEportfolio2026** → **02Assignment2_BOOSE_ProgrammingLanguage** → **ExamplePrograms** → **3IfsAndLoops**.
2. Click **`2unrestrictedWhiles.boose`** once, then click **Open**.
3. Click **Run**.

You should see **4 pink circles, 3 blue circles and 4 green squares** in the top-left. 📸 Take a screenshot.

When you've taken the screenshot, **close the BOOSE window** with the red button at the top left. Do this before you type anything else in the terminal.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 54 – 2026-12-24 13:31 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE
```
[Screenshot: 2unrestrictedWhiles.boose loaded and run – 4 pink circles, 3 blue circles and 4 green squares; message "Program ran successfully: 18 commands, 11 shapes drawn."]

**AI response (full):**
````
The app test passed: 4 pink circles, 3 blue circles and 4 green squares, the same as Duncan's while screenshot. "18 commands, 11 shapes" is right: 18 lines that are not comments, and 7 circles + 4 squares.

[Attached: log_entries_49_54.md]

The rest of this reply gave me the commit steps for part 2: close the app, add log_entries_49_54.md to the log and check there are 55 headings, check with `git add --dry-run . | wc -l` that 8 files will be committed, then commit "Feature 3 part 2: while and end while with unit tests and the while example programs" and push.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The drawing matches Dr Mullier's 2unrestrictedWhiles.png, including the pen changing colour inside the loop.

**Commit:** Feature 3 part 2: while and end while with unit tests and the while example programs

---

### Entry 55 – 2026-12-24 13:32 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE
```
[Screenshot: the cd and grep lines I had typed while the app was open ran when it closed; grep shows 49]

**AI response (full):**
````
The count is **49**, so nothing has been added twice this time. You're also in the right folder (`ASEportfolio2026 %`). The lines you typed earlier ran when the app closed, but they were only `cd` and `grep`, which change nothing.

Now run these **one at a time**. Run the `cat` line **only once**:
```
cat ~/Downloads/log_entries_49_54.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
It should say **55**.
```
git add --dry-run . | wc -l
```
It should say **8**.

📸 Send me a screenshot showing **55** and **8**, and don't commit yet.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked that only harmless commands (cd and grep) had run, and reminded me to run `cat` only once.

---

### Entry 56 – 2026-12-24 13:33 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE
```
[Screenshot: cat log_entries_49_54.md, grep 55, git add --dry-run 8]

**AI response (full):**
````
Both numbers are right: the log has **55** entries and **8** files are ready. Run these **one at a time**:
```
git add .
```
```
git commit -m "Feature 3 part 2: while and end while with unit tests and the while example programs"
```
```
git push
```

📸 Send me a screenshot of the terminal. I'll check the commit on GitHub, then send part 3 (`for`).
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 57 – 2026-12-24 13:35 – Branch: `feature3-boose-ifs-and-loops`

**Prompt:**
```
HERE
```
[Screenshot: git commit "[feature3-boose-ifs-and-loops 1ff48fc] Feature 3 part 2…" (8 files changed, 1002 insertions, 3 deletions); git push "bd95e7d..1ff48fc"]

**AI actions:** The AI fetched my repo (read-only) and checked commit 1ff48fc: its parent is bd95e7d, all 23 Feature 3 files so far are identical to its copies, and the log has 55 headings and is byte-for-byte the previous log plus log_entries_49_54.md. It made the part 3 zip (7 files) from the for code it had already written and tested, checked that Dr Mullier's two for programs were copied byte for byte, unzipped the zip on top of my pushed branch and ran all the tests there (122 passed, no warnings).

**AI response (full):**
````
**Part 2 is on GitHub.** I checked it read-only:
- Commit `1ff48fc` comes straight after part 1 (`bd95e7d`).
- All the Feature 3 files so far (23) are identical to mine.
- The log has **55** headings, and it matches exactly, with each entry once.

## Part 3: `for` (`f3_part3.zip`, 7 files)

**What it adds:**
- **`for count = 1 to 10 step 2` … `end for`.** The first and last values are both included, so this gives 1, 3, 5, 7, 9.
- **`step` is optional** (1 if you leave it out) and **can be negative** to count down, e.g. `for count = 20 to 1 step -2`.
- **The loop variable:** if it hasn't been declared, `for` declares it as an `int`. A second `for` can use the same name again, as Duncan's `3unrestrictedFors` does. It must be an `int`: a `real` loop variable is a syntax error.
- **Expressions everywhere:** the start, end and step can use variables, e.g. `for r = low * 2 to low * 4 step size`.
- **How it works:** at `end for`, `End` calls `For.EndReached()` (the same hook `while` uses). It adds the step and jumps back into the loop if the value is still in range. `End` still didn't need to change.

**Errors:**
- **Syntax errors:** `for i = 1 until 3` (wrong form), a `for` with no `end for`, or `end if` used to close a `for`.
- **Runtime error:** a step of 0, because that loop would never end.

**Examples:** Duncan's 2 for programs are in `ExamplePrograms/3IfsAndLoops`, unchanged.

**Tests:** 14 new (12 in `ForTests`, plus Duncan's 2 for examples checked against his screenshot: 10 red, 10 green and 21 blue circles), **122 in total**.

I unzipped it on top of your pushed branch: no warnings, and all 122 pass.

## On your Mac

**1. Download `f3_part3.zip`, then run these one at a time:**
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f3_part3.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings** and **total: 122, failed: 0, succeeded: 122**. 📸 Take a screenshot.

**2. Test the app:**
```
dotnet run --project BOOSEApp
```
1. Click **Load...** and go to **ExamplePrograms** → **3IfsAndLoops**.
2. Click **`3unrestrictedFors.boose`** once, then click **Open**.
3. Click **Run**.

You should see **lots of red, green and blue rings** filling the canvas, the same as Duncan's for screenshot. The message should say **41 shapes drawn**. 📸 Take a screenshot.

**3. Close the BOOSE window** (the red button) **before typing anything else.**

Don't commit yet. I'll send the log entries and the commit commands after your screenshots.

[Attached: f3_part3.zip containing the files below]

--- BOOSE/Commands/For.cs ---
```csharp
using System.Text.RegularExpressions;
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// for count = from to to step step – runs the lines up to the matching "end for" once for
    /// each value of the loop variable, from the first value to the last value (both included).
    /// The step is optional (1 if left out) and can be negative to count down, e.g.
    /// for count = 20 to 1 step -2. The loop variable is an int; if it has not been declared,
    /// the for declares it.
    /// </summary>
    public sealed class For : ConditionalCommand
    {
        /// <summary>
        /// Matches "name = from to to" with an optional "step step". Each part can be an expression.
        /// </summary>
        private static readonly Regex ForPattern = new Regex(
            @"^(?<name>[A-Za-z_]\w*)\s*=\s*(?<from>.+?)\s+to\s+(?<to>.+?)(?:\s+step\s+(?<step>.+))?$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public For()
        {
        }

        /// <summary>A for is closed by "end for".</summary>
        public override string BlockType => "for";

        /// <summary>The loop variable (an <see cref="Int"/>), set at compile time.</summary>
        public Int? LoopControlV { get; private set; }

        /// <summary>The expression for the first value, e.g. "1".</summary>
        public string FromExpression { get; private set; } = string.Empty;

        /// <summary>The expression for the last value, e.g. "20".</summary>
        public string ToExpression { get; private set; } = string.Empty;

        /// <summary>The expression for the step, e.g. "-2" ("1" if no step was given).</summary>
        public string StepExpression { get; private set; } = "1";

        /// <summary>The first value, worked out when the loop starts.</summary>
        public int From { get; private set; }

        /// <summary>The last value, worked out when the loop starts.</summary>
        public int To { get; private set; }

        /// <summary>The step, worked out when the loop starts.</summary>
        public int Step { get; private set; } = 1;

        /// <summary>
        /// Splits "count = 1 to 10 step 2" into its parts, checks each expression, and finds
        /// the loop variable or declares it as a new int.
        /// </summary>
        /// <param name="parameter">The text after "for" as one item.</param>
        /// <exception cref="CommandException">Thrown if the line is not in the form "for name = from to to [step step]".</exception>
        /// <exception cref="VarException">Thrown if the loop variable exists but is not an int, or an expression uses an undeclared variable.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            Match match = ForPattern.Match(text);
            if (!match.Success)
            {
                throw new CommandException("for must be written like: for count = 1 to 10 step 2");
            }

            string name = match.Groups["name"].Value;
            CheckVariableName(name);
            FromExpression = match.Groups["from"].Value.Trim();
            ToExpression = match.Groups["to"].Value.Trim();
            StepExpression = match.Groups["step"].Success ? match.Groups["step"].Value.Trim() : "1";

            Program.ValidateExpression(FromExpression);
            Program.ValidateExpression(ToExpression);
            Program.ValidateExpression(StepExpression);

            if (Program.VariableExists(name))
            {
                LoopControlV = Program.GetVariable(name) as Int
                    ?? throw new VarException($"The loop variable \"{name}\" must be an int");
            }
            else
            {
                var loopVariable = new Int { VarName = name, LineNumber = LineNumber };
                loopVariable.Set(Program, name);
                Program.AddVariable(loopVariable);
                LoopControlV = loopVariable;
            }

            VarName = name;
            Expression = text.Trim();
        }

        /// <summary>
        /// Starts the loop: works out the first value, last value and step (they can use
        /// variables), sets the loop variable to the first value, and jumps past the end for
        /// if the loop should not run at all.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the step is 0, because the loop would never end.</exception>
        public override void Execute()
        {
            From = EvaluateInteger(FromExpression);
            To = EvaluateInteger(ToExpression);
            Step = EvaluateInteger(StepExpression);
            if (Step == 0)
            {
                throw new CommandException("The step of a for loop cannot be 0");
            }

            LoopControlV!.SetValue(BooseValue.FromInt(From));
            if (!InRange(From))
            {
                JumpPastEnd();
            }
        }

        /// <summary>
        /// At the end for, adds the step to the loop variable. If the new value is still in
        /// range, goes back to the first line inside the loop; otherwise the loop finishes.
        /// </summary>
        public override void EndReached()
        {
            long next = (long)LoopControlV!.GetValue().AsInt() + Step;
            if (next < int.MinValue || next > int.MaxValue)
            {
                Condition = false;
                return;
            }

            LoopControlV.SetValue(BooseValue.FromInt((int)next));
            if (InRange((int)next))
            {
                Program.PC = Position + 1;
            }
        }

        /// <summary>
        /// Returns true if a value has not gone past the last value yet (counting up for a
        /// positive step, down for a negative step), and stores it in <see cref="ConditionalCommand.Condition"/>.
        /// </summary>
        /// <param name="value">The loop variable's value.</param>
        /// <returns>True if the loop should run for this value.</returns>
        private bool InRange(int value)
        {
            Condition = Step > 0 ? value <= To : value >= To;
            return Condition;
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/CommandFactory.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Makes BOOSE command objects from their names (the Factory design pattern). The
    /// parser only asks for "a command called X" and does not need to know the command classes.
    /// To add commands, extend this class, override <see cref="CreateCommand"/> for the new
    /// names and call base.CreateCommand() for the rest.
    /// </summary>
    public class CommandFactory : ICommandFactory
    {
        /// <summary>
        /// Makes a command from its name. Case and surrounding spaces are ignored.
        /// </summary>
        /// <param name="commandType">The command word, e.g. "moveto".</param>
        /// <returns>A new, blank command object.</returns>
        /// <exception cref="FactoryException">Thrown if there is no such command.</exception>
        public virtual ICommand MakeCommand(string commandType)
        {
            string name = (commandType ?? string.Empty).Trim().ToLowerInvariant();
            Command command = CreateCommand(name)
                ?? throw new FactoryException($"No such command \"{(commandType ?? string.Empty).Trim()}\"");
            command.Name = name;
            return command;
        }

        /// <summary>
        /// Creates the command object for a lower-case command name.
        /// </summary>
        /// <param name="name">The command name in lower case.</param>
        /// <returns>The new command, or null if there is no such command.</returns>
        protected virtual Command? CreateCommand(string name)
        {
            switch (name)
            {
                case "moveto":
                    return new MoveTo();
                case "drawto":
                    return new DrawTo();
                case "circle":
                    return new Circle();
                case "rect":
                    return new Rect();
                case "pen":
                case "pencolour":
                    return new PenColour();
                case "write":
                    return new Write();
                case "int":
                    return new Int();
                case "real":
                    return new Real();
                case "=":
                    return new Assignment();
                case "array":
                    return new Commands.Array();
                case "poke":
                    return new Poke();
                case "peek":
                    return new Peek();
                case "boolean":
                    return new Commands.Boolean();
                case "if":
                    return new If();
                case "else":
                    return new Else();
                case "end":
                    return new End();
                case "while":
                    return new While();
                case "for":
                    return new For();
                default:
                    return null;
            }
        }
    }
}
```

--- BOOSE.Tests/ForTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for for and end for.
    /// </summary>
    [TestClass]
    public sealed class ForTests
    {
        /// <summary>
        /// Lists the radius of every circle drawn, e.g. "10,30".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <returns>The radii, separated by commas.</returns>
        private static string Radii(Canvas canvas)
        {
            return string.Join(",", canvas.Shapes.OfType<CircleShape>().Select(c => c.Radius));
        }

        /// <summary>
        /// A for counts from the first value to the last value (both included) in steps.
        /// </summary>
        [TestMethod]
        public void For_CountsUpInSteps()
        {
            Assert.AreEqual("1,4,7,10", Radii(TestHelper.Run("for i = 1 to 10 step 3\ncircle i\nend for")));
        }

        /// <summary>
        /// Without a step, a for counts up in ones.
        /// </summary>
        [TestMethod]
        public void For_WithoutStep_CountsInOnes()
        {
            Assert.AreEqual("1,2,3,4", Radii(TestHelper.Run("for i = 1 to 4\ncircle i\nend for")));
        }

        /// <summary>
        /// A negative step counts down.
        /// </summary>
        [TestMethod]
        public void For_NegativeStep_CountsDown()
        {
            Assert.AreEqual("9,6,3", Radii(TestHelper.Run("for i = 9 to 1 step -3\ncircle i\nend for")));
        }

        /// <summary>
        /// When the first value is already past the last value, the loop runs zero times.
        /// </summary>
        [TestMethod]
        public void For_StartPastEnd_RunsZeroTimes()
        {
            Assert.AreEqual("99", Radii(TestHelper.Run("for i = 5 to 1\ncircle i\nend for\ncircle 99")));
        }

        /// <summary>
        /// The first value, last value and step can be expressions using variables.
        /// </summary>
        [TestMethod]
        public void For_BoundsCanBeExpressions()
        {
            Assert.AreEqual("10,15,20", Radii(TestHelper.Run("int low = 5\nint size = 5\nfor r = low * 2 to low * 4 step size\ncircle r\nend for")));
        }

        /// <summary>
        /// The for declares its loop variable as an int, and a second for can use it again.
        /// </summary>
        [TestMethod]
        public void For_DeclaresLoopVariable_AndItCanBeReused()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram("for n = 1 to 2\ncircle n\nend for\nfor n = 3 to 4\ncircle n\nend for");
            program.Run();

            Assert.IsInstanceOfType<Int>(program.GetVariable("n"));
            Assert.AreEqual("1,2,3,4", Radii((Canvas)program.Canvas));
        }

        /// <summary>
        /// An int that was already declared can be the loop variable.
        /// </summary>
        [TestMethod]
        public void For_ExistingIntVariable_IsUsed()
        {
            Assert.AreEqual("2,4", Radii(TestHelper.Run("int k = 100\nfor k = 2 to 4 step 2\ncircle k\nend for")));
        }

        /// <summary>
        /// Loops can be nested, and an if can be inside a for.
        /// </summary>
        [TestMethod]
        public void NestedFors_WithIf_RunTheRightLines()
        {
            Canvas canvas = TestHelper.Run(
                "for i = 1 to 3\n" +
                "  for j = 1 to 2\n" +
                "    if i != 2\ncircle i * 10 + j\nend if\n" +
                "  end for\n" +
                "end for");

            Assert.AreEqual("11,12,31,32", Radii(canvas));
        }

        /// <summary>
        /// A real variable cannot be the loop variable.
        /// </summary>
        [TestMethod]
        public void For_RealLoopVariable_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("real x\nfor x = 1 to 3\ncircle 5\nend for"));

            Assert.Contains("Line 2: The loop variable \"x\" must be an int", e.Message);
        }

        /// <summary>
        /// A for line written the wrong way is a syntax error.
        /// </summary>
        [TestMethod]
        public void For_WrongForm_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("for i = 1 until 3\ncircle 5\nend for"));

            Assert.Contains("Line 1: for must be written like: for count = 1 to 10 step 2", e.Message);
        }

        /// <summary>
        /// A step of 0 would never finish, so it is a run-time error.
        /// </summary>
        [TestMethod]
        public void For_StepZero_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("int s = 0\nfor i = 1 to 3 step s\ncircle 5\nend for"));

            Assert.Contains("Runtime error on line 2", e.Message);
            Assert.Contains("cannot be 0", e.Message);
        }

        /// <summary>
        /// A for with no end for is a syntax error, and end if cannot close a for.
        /// </summary>
        [TestMethod]
        public void For_BadlyMatched_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("for i = 1 to 3\ncircle i"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("for i = 1 to 3\ncircle i\nend if\nend for"));

            Assert.Contains("Line 1: This for has no \"end for\"", e1.Message);
            Assert.Contains("Line 3: \"end if\" does not match the for on line 1", e2.Message);
        }
    }
}
```

--- BOOSE.Tests/IfsAndLoopsExampleTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSE.Tests
{
    /// <summary>
    /// Runs Dr Mullier's 3IfsAndLoops example programs (copied exactly) and checks what they draw.
    /// </summary>
    [TestClass]
    public sealed class IfsAndLoopsExampleTests
    {
        /// <summary>The example program 3IfsAndLoops/1restrictedIfs.boose.</summary>
        private const string RestrictedIfs =
            "*example of an if statement which won't violate restrictions\r\n" +
            "*change the value of width to see the circle change size\r\n" +
            "int control = 50\r\n" +
            "if control < 10\r\n" +
            "\tpen 255,0,0\r\n" +
            "\tcircle 20\r\n" +
            "else\r\n" +
            "\tpen 0,255,0\r\n" +
            "\tcircle 100\r\n" +
            "end if";

        /// <summary>The example program 3IfsAndLoops/1unrestrictedIfs.boose.</summary>
        private const string UnrestrictedIfs =
            "*example of an if statement which will violate restrictions, you will need to replace the If class.\r\n" +
            "*change the value of control to see the circle change size\r\n" +
            "int control = 50\r\n" +
            "if control < 10\r\n" +
            "\tif control < 5\r\n" +
            "\t\tpen 255,0,0\r\n" +
            "\telse\r\n" +
            "\t\tpen 0,0,255\r\n" +
            "\tend if\r\n" +
            "\tcircle 20\r\n" +
            "\trect 20,20\r\n" +
            "else\r\n" +
            "\tpen 0,255,0\r\n" +
            "\tcircle 100\r\n" +
            "\trect 100,100\r\n" +
            "end if";

        /// <summary>The example program 3IfsAndLoops/2restriclesWhiles.boose.</summary>
        private const string RestrictedWhiles =
            "*example of an if statement which won't violate restrictions\r\n" +
            "moveto 100,100\r\n" +
            "int width = 9\r\n" +
            "int height = 100\r\n" +
            "pen 255,128,0\r\n" +
            "while height > 50\r\n" +
            "\tcircle height\r\n" +
            "\theight = height - 15\r\n" +
            "end while\r\n" +
            "pen 0,255,0\r\n" +
            "moveto 25,25\r\n" +
            "rect 100,100";

        /// <summary>The example program 3IfsAndLoops/2unrestrictedWhiles.boose.</summary>
        private const string UnrestrictedWhiles =
            "*example of a while statement which will violate restrictions, you will need to replace the While class.\r\n" +
            "moveto 100,100\r\n" +
            "int width = 9\r\n" +
            "int height = 150\r\n" +
            "pen 255,128,128\r\n" +
            "while height > 50\r\n" +
            "\tcircle height\r\n" +
            "\theight = height - 15\r\n" +
            "\tif height < 100\r\n" +
            "\t\tpen 0,128,255\r\n" +
            "\tend if\r\n" +
            "end while\r\n" +
            "pen 0,255,0\r\n" +
            "moveto 50,50\r\n" +
            "height = 50\r\n" +
            "while height > 10\r\n" +
            "\trect height, height\r\n" +
            "\theight = height - 10\r\n" +
            "end while\r\n";

        /// <summary>The example program 3IfsAndLoops/3restrictedFors.boose.</summary>
        private const string RestrictedFors =
            "*example of an for statement which won't violate restrictions\r\n" +
            "pen 255,0,0\r\n" +
            "moveto 100,100\r\n" +
            "for count = 1 to 10 step 2\r\n" +
            "\tcircle count * 10\r\n" +
            "end for";

        /// <summary>The example program 3IfsAndLoops/3unrestrictedFors.boose.</summary>
        private const string UnrestrictedFors =
            "*example of a for statement which will violate restrictions, you will need to replace the For class.\r\n" +
            "pen 255,0,0\r\n" +
            "moveto 200,200\r\n" +
            "for count = 1 to 20 step 2\r\n" +
            "\tcircle count * 10\r\n" +
            "end for\r\n" +
            "pen 0,255,0\r\n" +
            "moveto 150,150\r\n" +
            "for count = 20 to 1 step -2\r\n" +
            "\tcircle count * 10\r\n" +
            "end for\r\n" +
            "pen 0,0,255\r\n" +
            "for count2 = 30 to 10 step -1\r\n" +
            "\tcircle count2 * 20\r\n" +
            "end for";

        private static readonly Colour Red = new Colour(255, 0, 0);
        private static readonly Colour Green = new Colour(0, 255, 0);
        private static readonly Colour Blue = new Colour(0, 0, 255);

        /// <summary>
        /// Lists the radius of every circle drawn with the given colour, e.g. "10,30,50".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <param name="colour">The colour to look for.</param>
        /// <returns>The radii, separated by commas.</returns>
        private static string Radii(Canvas canvas, Colour colour)
        {
            return string.Join(",", canvas.Shapes.OfType<CircleShape>().Where(c => c.Colour == colour).Select(c => c.Radius));
        }

        /// <summary>
        /// 1restrictedIfs: control is 50, so the else part draws a green circle of radius 100.
        /// </summary>
        [TestMethod]
        public void RestrictedIfs_RunsElsePart()
        {
            Canvas canvas = TestHelper.Run(RestrictedIfs);

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 100, false, Green), canvas.Shapes[0]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 50 draws a green circle and square of size 100,
        /// matching Dr Mullier's first screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control50_DrawsGreenCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 100, false, Green), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 100, 100, false, Green), canvas.Shapes[1]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 5 runs the else of the nested if: a blue circle and
        /// square of size 20, matching Dr Mullier's second screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control5_DrawsBlueCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs.Replace("int control = 50", "int control = 5"));

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 20, false, Blue), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 20, 20, false, Blue), canvas.Shapes[1]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 3 runs the true part of the nested if: red.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control3_DrawsRedCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs.Replace("int control = 50", "int control = 3"));

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 20, false, Red), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 20, 20, false, Red), canvas.Shapes[1]);
        }

        /// <summary>
        /// 2restriclesWhiles draws orange circles of radius 100, 85, 70 and 55, then a green square.
        /// </summary>
        [TestMethod]
        public void RestrictedWhiles_DrawsFourCirclesAndASquare()
        {
            Canvas canvas = TestHelper.Run(RestrictedWhiles);

            Assert.HasCount(5, canvas.Shapes);
            Assert.AreEqual("100,85,70,55", Radii(canvas, new Colour(255, 128, 0)));
            Assert.AreEqual(new CircleShape(100, 100, 100, false, new Colour(255, 128, 0)), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(25, 25, 100, 100, false, Green), canvas.Shapes[4]);
        }

        /// <summary>
        /// 2unrestrictedWhiles: four pink circles, then (after height drops below 100) three blue
        /// circles, then four green squares, matching Dr Mullier's screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedWhiles_MatchesScreenshot()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedWhiles);

            Assert.HasCount(11, canvas.Shapes);
            Assert.AreEqual("150,135,120,105", Radii(canvas, new Colour(255, 128, 128)));
            Assert.AreEqual("90,75,60", Radii(canvas, new Colour(0, 128, 255)));
            Assert.AreEqual(
                "50,40,30,20",
                string.Join(",", canvas.Shapes.OfType<RectShape>().Where(r => r.X == 50 && r.Y == 50 && r.Colour == Green).Select(r => r.Width)));
        }

        /// <summary>
        /// 3restrictedFors draws red circles of radius 10, 30, 50, 70 and 90 (count = 1, 3, 5, 7, 9).
        /// </summary>
        [TestMethod]
        public void RestrictedFors_DrawsFiveCircles()
        {
            Canvas canvas = TestHelper.Run(RestrictedFors);

            Assert.HasCount(5, canvas.Shapes);
            Assert.AreEqual("10,30,50,70,90", Radii(canvas, Red));
            Assert.AreEqual(new CircleShape(100, 100, 10, false, Red), canvas.Shapes[0]);
        }

        /// <summary>
        /// 3unrestrictedFors counts up, counts down with the same variable, and counts down with a
        /// second variable: 10 red, 10 green and 21 blue circles, matching Dr Mullier's screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedFors_MatchesScreenshot()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedFors);

            Assert.HasCount(41, canvas.Shapes);
            Assert.AreEqual("10,30,50,70,90,110,130,150,170,190", Radii(canvas, Red));
            Assert.AreEqual("200,180,160,140,120,100,80,60,40,20", Radii(canvas, Green));
            Assert.AreEqual(string.Join(",", Enumerable.Range(10, 21).Reverse().Select(c => c * 20)), Radii(canvas, Blue));
            Assert.AreEqual(new CircleShape(200, 200, 10, false, Red), canvas.Shapes[0]);
            Assert.AreEqual(new CircleShape(150, 150, 600, false, Blue), canvas.Shapes[20]);
        }
    }
}
```

--- BOOSE.Tests/CommandFactoryTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="CommandFactory"/>.
    /// </summary>
    [TestClass]
    public sealed class CommandFactoryTests
    {
        /// <summary>
        /// Asking for a command that is not part of BOOSE throws a FactoryException that names it.
        /// </summary>
        [TestMethod]
        public void MakeCommand_UnknownCommand_ThrowsFactoryException()
        {
            var factory = new CommandFactory();

            FactoryException e = Assert.ThrowsExactly<FactoryException>(() => factory.MakeCommand("xmoveto"));

            Assert.Contains("xmoveto", e.Message);
        }

        /// <summary>
        /// The factory makes the Feature 3 commands (boolean, if, else, end, while, for) and sets their names.
        /// </summary>
        [TestMethod]
        public void MakeCommand_IfsAndLoops_MakesTheRightCommands()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<Commands.Boolean>(factory.MakeCommand("boolean"));
            Assert.IsInstanceOfType<If>(factory.MakeCommand("IF"));
            Assert.IsInstanceOfType<Else>(factory.MakeCommand("else"));
            Assert.IsInstanceOfType<End>(factory.MakeCommand("end"));
            Assert.IsInstanceOfType<While>(factory.MakeCommand("while"));
            Assert.IsInstanceOfType<For>(factory.MakeCommand("for"));
            Assert.AreEqual("while", ((Command)factory.MakeCommand(" While ")).Name);
        }
    }
}
```

--- ExamplePrograms/3IfsAndLoops/3restrictedFors.boose ---
```text
*example of an for statement which won't violate restrictions
pen 255,0,0
moveto 100,100
for count = 1 to 10 step 2
	circle count * 10
end for
```

--- ExamplePrograms/3IfsAndLoops/3unrestrictedFors.boose ---
```text
*example of a for statement which will violate restrictions, you will need to replace the For class.
pen 255,0,0
moveto 200,200
for count = 1 to 20 step 2
	circle count * 10
end for
pen 0,255,0
moveto 150,150
for count = 20 to 1 step -2
	circle count * 10
end for
pen 0,0,255
for count2 = 30 to 10 step -1
	circle count2 * 20
end for
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `For` extends `ConditionalCommand` directly (not `CompoundCommand`), as in Dr Mullier's class tree, because its line is not a single condition. A regular expression splits "count = 1 to 10 step 2" into the variable name, the first value, the last value and an optional step; each part is checked as an expression at compile time.
- If the loop variable already exists it must be an `Int`; otherwise `For` creates a new `Int` and adds it to the program's variables at compile time, so the lines inside the loop can use it and a second `for` with the same name reuses it.
- `For.Execute()` runs once each time the loop is entered: it works out From, To and Step (so they can use variables), rejects a step of 0, sets the loop variable to From and jumps past `end for` if From is already out of range. `EndReached()` (called by `end for`) adds the step and, if the new value is still in range (`<= To` counting up, `>= To` counting down), sets the program counter to the first line inside the loop. The new value is worked out as a `long`, so going past the largest int ends the loop instead of crashing.
- `UnrestrictedFors_MatchesScreenshot` checks all 41 circles of Dr Mullier's example: 10 red (10 to 190), 10 green (200 down to 20) using the same variable again, and 21 blue (600 down to 200) with a second variable.

**Critique (drafted with AI help, checked and edited by me):**
- After the loop, the loop variable holds the first value past the end (11 for `for i = 1 to 10`), as in C. Dr Mullier's documentation does not say what it should be, and this is not tested.
- Changing the loop variable inside the loop changes the counting, because `EndReached()` reads the variable's current value. This is like C, but it could surprise someone used to other languages.
- The regular expression needs spaces around `to` and `step`, so `for i=1to 10` is a syntax error, and a variable called `to` would confuse it.
- From, To and Step are worked out only when the loop starts, so changing a variable used in To inside the loop does not change when the loop ends.

**Commit:** Feature 3 part 3 (see Entry 58).

---

### Entry 58 – 2026-12-24 13:37 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE
```
[Screenshot: 3unrestrictedFors.boose loaded and run – red, green and blue rings filling the canvas; message "Program ran successfully: 14 commands, 41 shapes drawn."]

**AI response (full):**
````
The app test passed: red, green and blue rings exactly like Duncan's for screenshot, and "41 shapes drawn" (10 red + 10 green + 21 blue). I did not see a `dotnet test` screenshot for part 3, so I asked for it to be run again before committing.

[Attached: log_entries_55_58.md]

The rest of this reply gave me the steps for part 3: close the app, run `dotnet test` (122), add log_entries_55_58.md to the log after checking it had 55 headings and then check it has 59, check with `git add --dry-run . | wc -l` that 8 files will be committed, then commit "Feature 3 part 3: for and end for with unit tests and the for example programs" and push.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI noticed that the test screenshot was missing and asked for it instead of assuming the tests passed.

**Commit:** Feature 3 part 3: for and end for with unit tests and the for example programs

---

### Entry 59 – 2026-12-24 13:39 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE
```
[Screenshot: dotnet test "total: 122, failed: 0, succeeded: 122" (run twice); grep 55; cat log_entries_55_58.md; grep 59; git add --dry-run 8]

**AI response (full):**
````
All four numbers are right: **122** tests passed (twice), and the log count went from **55** to **59**, with **8** files ready. Run these **one at a time**:
```
git add .
```
```
git commit -m "Feature 3 part 3: for and end for with unit tests and the for example programs"
```
```
git push
```

📸 Send me a screenshot of the terminal. I'll check the commit on GitHub, and then we'll open pull request #7 for Feature 3.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. All four numbers were checked before committing.

---

### Entry 60 – 2026-12-24 13:40 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE
```
[Screenshot: git commit "[feature3-boose-ifs-and-loops 5f86a7e] Feature 3 part 3…" (8 files changed, 1279 insertions, 1 deletion); git push "1ff48fc..5f86a7e"]

**AI response (full):**
````
Part 3 is on GitHub, and I've checked it without changing anything:
- **Commit:** `5f86a7e` comes straight after part 2.
- **Files:** all 27 Feature 3 files are identical to my copies.
- **Log:** it has **59** headings, with each entry appearing once.
- **The branch:** it has 3 commits that aren't on `main` yet: part 1, part 2 and part 3. Together they change 28 files.

**Feature 3 is finished: `if`/`else`, `while` and `for`, with 122 tests. All 6 of Duncan's IfsAndLoops programs run and match his screenshots.**

## Pull request #7

**1.** Open this link in your browser:
```
https://github.com/KaushalBabuYadav/ASEportfolio2026/compare/main...feature3-boose-ifs-and-loops
```

**2.** Click the green **Create pull request** button.

**3.** In **Title**, type:
```
Feature 3 BOOSE Ifs and Loops
```

**4.** In the **description** box, paste:
```
Feature 3 of the BOOSE interpreter: if/else, while and for.

- Part 1: if, else and end if (nested ifs allowed), boolean variables and the words true/false, block matching with a stack at compile time, and a 100,000-step limit so loops that never end are stopped.
- Part 2: while and end while.
- Part 3: for and end for, with an optional (and negative) step; the loop variable is declared automatically.

Dr Mullier's six 3IfsAndLoops example programs are in ExamplePrograms/3IfsAndLoops and all run, matching his screenshots. 122 unit tests pass.
```

**5.** Click **Create pull request**. 📸 Send me a screenshot of the page. **Don't merge it yet.**
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked all 27 Feature 3 files and the log on GitHub before giving the pull request steps.

---

### Entry 61 – 2026-12-24 13:41 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE
```
[Screenshot: I pasted the compare link into the terminal: "zsh: no such file or directory: https://github.com/…"]

**AI response (full):**
````
You pasted the link into the terminal, so it tried to run it as a command and showed "no such file or directory". That didn't change anything.

The easiest fix is to let the terminal open the link in your browser for you. Run this:
```
open "https://github.com/KaushalBabuYadav/ASEportfolio2026/compare/main...feature3-boose-ifs-and-loops"
```

The GitHub page will open in your browser. Then:

1. Click the green **Create pull request** button.
2. In **Title**, type:
```
Feature 3 BOOSE Ifs and Loops
```
3. In the **description** box, paste:
```
Feature 3 of the BOOSE interpreter: if/else, while and for.

- Part 1: if, else and end if (nested ifs allowed), boolean variables and the words true/false, block matching with a stack at compile time, and a 100,000-step limit so loops that never end are stopped.
- Part 2: while and end while.
- Part 3: for and end for, with an optional (and negative) step; the loop variable is declared automatically.

Dr Mullier's six 3IfsAndLoops example programs are in ExamplePrograms/3IfsAndLoops and all run, matching his screenshots. 122 unit tests pass.
```
4. Click **Create pull request**.

📸 Send me a screenshot of the page. **Don't merge it yet.**
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI explained the mistake was harmless and gave the `open` command, which opens a link from the terminal on a Mac, so I did not have to copy it again.

---

### Entry 62 – 2026-12-24 13:43 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE
```
[Screenshot: pull request #7 "Feature 3 BOOSE Ifs and Loops" open – 3 commits, 28 files changed, "No conflicts with base branch"]

**AI response (full):**
````
Pull request **#7** is open and everything on it is correct:
- **Title:** "Feature 3 BOOSE Ifs and Loops"
- **Commits:** 3 (`bd95e7d`, `1ff48fc`, `5f86a7e`)
- **Files changed:** 28
- **Conflicts:** none

**Now merge it:**
1. Scroll down to the green **Merge pull request** button and click it.
2. Two boxes appear. In the **top box ("Commit message")**, make sure it says exactly:
```
Feature 3 BOOSE Ifs and Loops
```
3. In the **"Extended description"** box, make sure it says exactly:
```
Merge pull request #7 from KaushalBabuYadav/feature3-boose-ifs-and-loops
```

📸 Send me a screenshot of the two boxes **before** you click Confirm merge.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 63 – 2026-12-24 13:44 – Branch: `feature3-boose-ifs-and-loops` (no code)

**Prompt:**
```
HERE
```
[Screenshot: the merge form with "Feature 3 BOOSE Ifs and Loops" and "Merge pull request #7 from KaushalBabuYadav/feature3-boose-ifs-and-loops"]

**AI response (full):**
````
Both boxes are correct:
- **Commit message:** "Feature 3 BOOSE Ifs and Loops"
- **Extended description:** "Merge pull request #7 from KaushalBabuYadav/feature3-boose-ifs-and-loops"

Click the green **Confirm merge** button. The page should turn purple and say **Merged**. 📸 Send me a screenshot and I'll check `main` on GitHub.

**Don't click "Delete branch".**
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 64 – 2026-12-24 13:45 – Branch: `main` (no code)

**Prompt:**
```
HERE
```
[Screenshot: pull request #7 showing the purple "Merged" label and "merged commit e2e232a into main"]

**AI response (full):**
````
**Feature 3 is merged.** I checked `main` on GitHub without changing anything:
- **Merge commit:** `e2e232a`, with the message "Feature 3 BOOSE Ifs and Loops" and "Merge pull request #7 from KaushalBabuYadav/feature3-boose-ifs-and-loops" underneath.
- **Contents:** `main` now matches the feature branch exactly.

| Part | Status |
|---|---|
| Step 0: setup | ✅ |
| Feature 1: drawing commands | ✅ PR #5 |
| Feature 2: variables, expressions, arrays | ✅ PR #6 |
| **Feature 3: `if`/`else`, `while`, `for`** | ✅ **PR #7**, 122 tests |
| Feature 4: methods | next |
| Feature 5: extra feature (agree it with Duncan) | |
| Docs website, README, demo, hand-in | |

Assignment 2 now has **14 commits on `main`**: 11 of yours and 3 from merging pull requests.

The log entries for the last few steps (Entries 59–64) will go into the first Feature 4 commit, the same way as before. Everything is saved in the handover note in your ASE project.

Say **"start feature 4"** when you're ready, or take a break first.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked on GitHub that main is e2e232a with the right message and is identical to the branch.

---

### Entry 65 – 2026-12-24 13:46 – Branch: `main` (no code)

**Prompt:**
```
I NEED BREAK NOW
```


**AI response (full):**
````
Enjoy your break. Nothing is left unfinished:
- **GitHub:** Feature 3 is merged into `main` (commit `e2e232a`), and the branch is kept.
- **Your Mac:** nothing is waiting to be committed, so you can close VS Code.
- **ASE project:** the handover note records exactly where we stopped.

That's 3 of the 5 features done. There are 122 tests, and all of Duncan's Drawing, Variables and IfsAndLoops programs work and match his screenshots. Merry Christmas Eve! 🎄

When you're back, say **"start feature 4"**. I'll check GitHub first, then we'll start on methods.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 66 – 2026-12-26 13:28 – Branch: `main` (no code)

**Prompt:**
```
how much commits have we done till now? cause i have to do much commits like 50 or 60!
```
[No screenshot]

**AI response (full):**
````
You've made **14 commits for Assignment 2 so far**, and **41 in the whole repo** (Assignment 1 included). I checked GitHub just now:
- **Your own commits: 11.** Step 0, 4 for Feature 1, 3 for Feature 2 and 3 for Feature 3.
- **Merge commits: 3.** These came from pull requests #5, #6 and #7.

**I can't find a 50–60 figure in the brief.** I searched the assignment PDF in your project. For version control it asks for:
- at least **5 documented commits**, with the first ones by the early deadline
- commits that are **"frequent and clear"**, made all through the project and not all at the end
- a **separate branch for each feature**, a **commit for each sub-facility**, and a **pull request** when each feature is finished

You already do all of that, and your branch-per-feature, part-by-part history matches what it describes.

**Where you'll probably end up:**

| Still to do | Likely commits |
|---|---|
| Feature 4: methods (3–4 parts + merge) | 4–5 |
| Feature 5: the extra feature (3–4 parts + merge) | 4–5 |
| Docs website (XML comments + DocFX + GitHub Pages) | 2–3 |
| Final README + last log entries | 2–3 |

That would make roughly **27–30 commits for Assignment 2** and about **55–60 for the whole repo**. If Duncan meant the whole repo, you'll get there naturally.

**My advice:** please don't make extra commits just to raise the number, such as empty commits or splitting one change into tiny ones. The brief says your commit history is checked against the timestamps in your AI log, and padding is easy to spot. What I can do is split each remaining feature into more real steps, one commit for each thing the program couldn't do before. Methods, for example, can be 4 parts: declaring methods, calling them, parameters, and return values.

If Duncan gave a specific number in a lecture or an announcement, send me that part and I'll plan around it.

Say **"start feature 4"** when you're ready.
````

**Critique (drafted with AI help, checked and edited by me):** The AI counted the commits on GitHub instead of guessing (14 for Assignment 2, 41 in the whole repo) and checked the brief, which asks for "frequent and clear" commits and a commit per sub-facility but gives no number like 50 or 60. It advised against padding the history with empty or tiny commits, because the brief says commit history is checked against the log timestamps. I am not sure where the 50–60 figure came from, so I will check with Dr Mullier.

---

### Entry 67 – 2026-12-26 13:31 – Branch: `main` (no code)

**Prompt:**
```
so how many commits are we doing in assignment 4?
```
[No screenshot]

**AI response (full):**
````
You mean **Feature 4** (methods). The plan is **4 commits and then pull request #8, so 5 commits in total.**

Duncan's methods example looks like this:
```
method int testMethod int one, int two
  testMethod = one * two
end method
call testMethod 10 15
write testMethod
```
It's made of four separate abilities, so each one gets its own commit:

| Part | What it adds | The program can now… |
|---|---|---|
| **1** | `method` … `end method` | contain a method. When the program runs, it skips over the method's lines instead of running them straight away. |
| **2** | `call name` | jump into the method, run its lines, and come back to the line after the `call` |
| **3** | Parameters (`int one, int two`) | pass values in with `call testMethod 10 15`, and the method uses them as its own variables |
| **4** | Return value + Duncan's example | let the method set a value under its own name (`testMethod = one * two`) that the rest of the program can use (`write testMethod`, `circle testMethod`) |
| **PR #8** | Merge into `main` | |

Each part is a real step that the program couldn't do before, and each one comes with its own tests and an app check, the same as in Feature 3.

**After Feature 4:** Assignment 2 will have **19 commits** and the whole repo will have **46**.

Say **"start feature 4"** when you're ready.
````

**Critique (drafted with AI help, checked and edited by me):** The AI read my "assignment 4" as Feature 4, which was not what I meant (see Entry 68). Its plan to split methods into four real steps (declare, call, parameters, return value) is sensible, and each one is something the program could not do before.

---

### Entry 68 – 2026-12-26 13:31 – Branch: `main` (no code)

**Prompt:**
```
assignement 2!!!
```
[No screenshot]

**AI response (full):**
````
Sorry, here's the full count for **Assignment 2**:

| Section | Commits | Status |
|---|---|---|
| Step 0: setup | 1 | ✅ done |
| Feature 1: drawing commands (4 parts + merge #5) | 5 | ✅ done |
| Feature 2: variables (3 parts + merge #6) | 4 | ✅ done |
| Feature 3: ifs and loops (3 parts + merge #7) | 4 | ✅ done |
| **Done so far** | **14** | |
| Feature 4: methods (4 parts + merge #8) | 5 | next |
| Feature 5: extra feature (about 4 parts + merge #9) | about 5 | |
| Docs website: XML comments + DocFX + GitHub Pages | 2–3 | |
| Final README + last log entries | 2–3 | |
| **Total for Assignment 2** | **about 28–30** | |

So Assignment 2 will end with roughly **28–30 commits**, and the whole repo, including Assignment 1, with about **55–60**.

Say **"start feature 4"** when you're ready.
````

**Critique (drafted with AI help, checked and edited by me):** No issues once the question was clear. The totals are estimates: Feature 5 and the documentation work have not been planned in detail yet.

---

### Entry 69 – 2026-12-26 14:08 – Branch: `feature4-boose-methods`

**Prompt:**
```
start
```

**AI actions:** The AI fetched my repo (read-only): main was still e2e232a. It read Dr Mullier's 4Methods example programs, the methods section of his BOOSE guide, and his documentation pages for the Method and Call classes and for StoredProgram.AddMethod. It planned Feature 4 in four parts and wrote part 1: a `Method` command, a table of methods in `StoredProgram`, and local variable scope (variables declared inside a method are stored as "methodName.name"). The first build gave one warning (CS0108: the new `Parameters` property hid `Command.Parameters`), so it was renamed `ParameterVariables`. The message "end must be followed by…" now includes "method", so one existing test in IfTests was updated. It built the zip, unzipped it on top of main and ran all the tests there (132 passed, no warnings), and compiled the app code against its Avalonia stand-in.

**AI response (full):**
````
`main` is still at `e2e232a` (Feature 3), so we can start Feature 4.

I've read Duncan's 4Methods example, his BOOSE guide section on methods, and his documentation for the `Method` and `Call` classes, `AddMethod` and `LocalVariables`.

## Part 1: `method` … `end method` (`f4_part1.zip`, 9 files)

**What it adds:**
- **Declaring a method:** `method int testMethod int one, int two` … `end method`. The type is `int` or `real`, and the parameters are optional.
- **When the program runs into a method, it skips the method's lines.** They will only run when the method is called (that's part 2).
- **Local variables:** the parameters, and any variable declared inside the method, belong to that method. They're stored as `testMethod.one` and so on, as Duncan's docs suggest. That means a method can have a parameter called `size` even if there's also a global `size`, and a variable declared inside a method can't be used outside it.
- **Same design as Duncan's:** `Method` extends `CompoundCommand`, `StoredProgram` has `AddMethod` / `GetMethod`, and `end method` reuses the `End` command from Feature 3.
- **Errors (nothing runs):**
  - a method line written the wrong way, or a type that isn't `int` or `real`
  - two methods with the same name, or a parameter used twice
  - a method with no `end method`, or `end method` with no method
  - a method inside an `if`, a loop or another method

**One older test changed:** the "end must be followed by…" message now also lists `method`, so one line of `IfTests` was updated to match.

**Tests:** 10 new (9 in `MethodTests`, plus 1 line in the factory test), **132 in total**. I unzipped it on top of `main`: no warnings, and all 132 pass.

There's no app check for this part. A method that can't be called yet doesn't draw anything new, so the tests cover it.

The log file `log_entries_59_69.md` covers the PR #7 steps, your break, your questions about commits, and this part.

## On your Mac

**1. Make the new branch.** Run these one at a time:
```
cd ~/Desktop/ASEportfolio2026
```
```
git checkout main
```
```
git pull
```
```
git checkout -b feature4-boose-methods
```

**2. Download `f4_part1.zip` and `log_entries_59_69.md`, then run these one at a time:**
```
unzip -o ~/Downloads/f4_part1.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings** and **total: 132, failed: 0, succeeded: 132**. **If you don't, stop here** and send me a screenshot.

**3. Add the log.** Check the count first:
```
cd ~/Desktop/ASEportfolio2026
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should say **59**. Then run this line **only once**:
```
cat ~/Downloads/log_entries_59_69.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should now say **70**.
```
git add --dry-run . | wc -l
```
That should say **10**: the 9 files from the zip plus the log.

**4. If you got 132, 59, 70 and 10, commit and push.** Run these one at a time:
```
git add .
```
```
git commit -m "Feature 4 part 1: method and end method declarations with parameters, local variables and unit tests"
```
```
git push -u origin feature4-boose-methods
```

📸 Send me one screenshot showing everything from `dotnet test` to the push.

[Attached: f4_part1.zip containing the files below]

--- BOOSE/Commands/Method.cs ---
```csharp
using System.Text.RegularExpressions;
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// method type name type param, type param … end method – declares a method, e.g.
    /// method int testMethod int one, int two. The type (int or real) is the type of the value
    /// the method gives back, and the parameters are optional.
    /// <para>
    /// At compile time the method is added to the program's table of methods, and every variable
    /// declared between "method" and "end method" (including the parameters) is local to the
    /// method. When the program runs and reaches the method, its lines are skipped: they only
    /// run when the method is called.
    /// </para>
    /// </summary>
    public class Method : CompoundCommand
    {
        /// <summary>
        /// Matches "type name" followed by an optional parameter list.
        /// </summary>
        private static readonly Regex HeaderPattern = new Regex(
            @"^(?<type>[A-Za-z]+)\s+(?<name>[A-Za-z_]\w*)(?:\s+(?<params>.+))?$",
            RegexOptions.Compiled);

        private readonly List<Evaluation> parameterVariables = new List<Evaluation>();
        private readonly List<Evaluation> localVariables = new List<Evaluation>();

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Method()
        {
        }

        /// <summary>A method is closed by "end method".</summary>
        public override string BlockType => "method";

        /// <summary>The method's name, e.g. "testMethod".</summary>
        public string MethodName { get; private set; } = string.Empty;

        /// <summary>The type of the value the method gives back: "int" or "real".</summary>
        public string Type { get; private set; } = string.Empty;

        /// <summary>The parameters in order (each an <see cref="Int"/> or <see cref="Real"/>).</summary>
        public IReadOnlyList<Evaluation> ParameterVariables => parameterVariables;

        /// <summary>
        /// The names of the method's local variables (its parameters and every variable declared
        /// inside it).
        /// </summary>
        public string[] LocalVariables => localVariables.Select(v => v.VarName).ToArray();

        /// <summary>
        /// Records a variable declared inside this method. Called by the program when a
        /// variable is added while this method is being compiled.
        /// </summary>
        /// <param name="variable">The local variable.</param>
        public void AddLocalVariable(Evaluation variable)
        {
            localVariables.Add(variable);
        }

        /// <summary>
        /// Checks that the method is not inside another block, puts it on the block stack,
        /// reads the line ("int testMethod int one, int two"), adds the method to the program
        /// and declares its parameters as local variables.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if the method is inside an if, loop or another method, or the name is already used.</exception>
        /// <exception cref="CommandException">Thrown if the line is not in the right form.</exception>
        /// <exception cref="VarException">Thrown if a parameter name is not allowed or is used twice.</exception>
        protected override void LinkBlock()
        {
            ConditionalCommand? open = Program.PeekBlock();
            if (open != null)
            {
                throw new StoredProgramException($"A method cannot be declared inside the {open.BlockType} on line {open.OpeningLine}");
            }

            Program.Push(this);

            Match match = HeaderPattern.Match(parameterList);
            if (!match.Success)
            {
                throw new CommandException("method must be written like: method int name int a, int b");
            }

            Type = ReadType(match.Groups["type"].Value);
            MethodName = match.Groups["name"].Value;
            CheckVariableName(MethodName);
            Program.AddMethod(this);

            Program.BeginMethodScope(this);
            if (match.Groups["params"].Success)
            {
                DeclareParameters(match.Groups["params"].Value);
            }
        }

        /// <summary>
        /// Nothing more to check: the whole line was checked in <see cref="LinkBlock"/>.
        /// </summary>
        /// <param name="parameter">Not used.</param>
        public override void CheckParameters(string[] parameter)
        {
        }

        /// <summary>
        /// At compile time, "end method" closes the method: after it, new variables are global again.
        /// </summary>
        /// <param name="closer">The "end method" command.</param>
        public override void Close(ConditionalCommand closer)
        {
            base.Close(closer);
            Program.EndMethodScope();
        }

        /// <summary>
        /// Reached when the program runs into the method's declaration: skips the method's
        /// lines, because they only run when the method is called.
        /// </summary>
        public override void Execute()
        {
            JumpPastEnd();
        }

        /// <summary>
        /// Checks that a type is int or real.
        /// </summary>
        /// <param name="type">The type as written.</param>
        /// <returns>The type in lower case.</returns>
        /// <exception cref="CommandException">Thrown if the type is not int or real.</exception>
        private static string ReadType(string type)
        {
            string lower = type.ToLowerInvariant();
            if (lower != "int" && lower != "real")
            {
                throw new CommandException($"The type must be int or real, not \"{type}\"");
            }

            return lower;
        }

        /// <summary>
        /// Declares each parameter ("int one, int two") as a local variable of this method.
        /// </summary>
        /// <param name="text">The parameter list.</param>
        /// <exception cref="CommandException">Thrown if a parameter is not written as "type name".</exception>
        /// <exception cref="VarException">Thrown if a name is not allowed or is used twice.</exception>
        private void DeclareParameters(string text)
        {
            foreach (string item in text.Split(','))
            {
                string[] parts = item.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2)
                {
                    throw new CommandException($"Each parameter must be written as a type and a name, e.g. int one, not \"{item.Trim()}\"");
                }

                string type = ReadType(parts[0]);
                string name = parts[1];
                CheckVariableName(name);
                if (Program.VariableDeclaredInScope(name))
                {
                    throw new VarException($"The parameter \"{name}\" is used twice");
                }

                Evaluation parameter = type == "int" ? new Int() : new Real();
                parameter.VarName = name;
                parameter.LineNumber = LineNumber;
                parameter.Set(Program, name);
                Program.AddVariable(parameter);
                parameterVariables.Add(parameter);
            }
        }
    }
}
```

--- BOOSE/Commands/End.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// end if, end while, end for or end method – closes the innermost open block. At compile time it
    /// checks that the word after "end" matches that block and tells the block where it ends.
    /// At run time it lets the block decide what happens next (see
    /// <see cref="ConditionalCommand.EndReached"/>): an if carries on, a while goes back to
    /// test its condition again and a for counts on to its next value.
    /// </summary>
    public sealed class End : CompoundCommand
    {
        /// <summary>The words that can follow "end".</summary>
        private static readonly string[] BlockWords = { "if", "while", "for", "method" };

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public End()
        {
        }

        /// <summary>The word after "end", e.g. "if". Empty until compiled.</summary>
        public override string BlockType => parameterList.ToLowerInvariant();

        /// <summary>
        /// Checks the word after "end", finds the block it closes (the innermost open block),
        /// takes that block off the block stack and tells it where it ends.
        /// </summary>
        /// <exception cref="CommandException">Thrown if "end" is not followed by if, while, for or method.</exception>
        /// <exception cref="StoredProgramException">Thrown if there is no matching block.</exception>
        protected override void LinkBlock()
        {
            string word = BlockType;
            if (System.Array.IndexOf(BlockWords, word) < 0)
            {
                throw new CommandException("end must be followed by if, while, for or method, e.g. end if");
            }

            ConditionalCommand? open = Program.PeekBlock();
            if (open == null)
            {
                throw new StoredProgramException($"\"end {word}\" has no matching {word}");
            }

            if (open.BlockType != word)
            {
                throw new StoredProgramException($"\"end {word}\" does not match the {open.BlockType} on line {open.OpeningLine}");
            }

            Program.Pop();
            open.Close(this);
            CorrespondingCommand = open;
        }

        /// <summary>
        /// Nothing more to check: the word after end was checked when the block was linked.
        /// </summary>
        /// <param name="parameter">The word after end.</param>
        public override void CheckParameters(string[] parameter)
        {
        }

        /// <summary>
        /// Tells the block this end closes that its end has been reached.
        /// </summary>
        public override void Execute()
        {
            CorrespondingCommand?.EndReached();
        }
    }
}
```

--- BOOSE/Commands/Evaluation.cs ---
```csharp
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for commands that hold or change a variable (int, real, array and
    /// "name = expression"). The variable's current value is kept in <see cref="Value"/>.
    /// </summary>
    public abstract class Evaluation : Command, IEvaluation
    {
        /// <summary>Name of the variable, e.g. "total".</summary>
        public string VarName { get; set; } = string.Empty;

        /// <summary>Current value of the variable (an int or a double).</summary>
        public object Value { get; set; } = 0;

        /// <summary>The expression after the "=", e.g. "total + 1".</summary>
        public string Expression { get; set; } = string.Empty;

        /// <summary>
        /// Returns the variable's value so it can be used in an expression.
        /// </summary>
        /// <returns>The value.</returns>
        /// <exception cref="VarException">Thrown if this kind of variable cannot be used in an expression.</exception>
        public virtual BooseValue GetValue()
        {
            return BooseValue.FromObject(Value);
        }

        /// <summary>
        /// Stores a new value in the variable. Derived classes convert it to their own type.
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="VarException">Thrown if the value cannot be stored in this variable.</exception>
        public virtual void SetValue(BooseValue value)
        {
            throw new VarException($"\"{VarName}\" cannot be given a value");
        }

        /// <summary>
        /// Splits the text after "int" or "real" into a name and an optional expression
        /// ("radius = 50" gives "radius" and "50"; "width" gives "width" and ""), checks them,
        /// and adds this variable to the program at compile time so that later lines can use it.
        /// The expression is checked first, so "int x = x + 1" is an error when x is new.
        /// </summary>
        /// <param name="declaration">The text after the command word.</param>
        /// <exception cref="CommandException">Thrown if the name is missing or "=" has nothing after it.</exception>
        /// <exception cref="VarException">Thrown if the name is not allowed or is already declared.</exception>
        protected void DeclareVariable(string declaration)
        {
            string text = (declaration ?? string.Empty).Trim();
            int equals = text.IndexOf('=');
            string name = (equals < 0 ? text : text.Substring(0, equals)).Trim();
            string expression = equals < 0 ? string.Empty : text.Substring(equals + 1).Trim();

            if (name.Length == 0)
            {
                throw new CommandException($"{Name} needs a variable name, e.g. {Name} total = 0");
            }

            CheckVariableName(name);
            if (equals >= 0 && expression.Length == 0)
            {
                throw new CommandException($"There is nothing after \"=\" in the declaration of \"{name}\"");
            }

            if (Program.VariableDeclaredInScope(name))
            {
                throw new VarException($"Variable \"{name}\" has already been declared");
            }

            if (expression.Length > 0)
            {
                Program.ValidateExpression(expression);
            }

            VarName = name;
            Expression = expression;
            Program.AddVariable(this);
        }

        /// <summary>
        /// Checks that a variable name is allowed: it starts with a letter or _, then has
        /// only letters, digits or _, and it is not the word true or false.
        /// </summary>
        /// <param name="name">The name to check.</param>
        /// <exception cref="VarException">Thrown if the name is not allowed.</exception>
        protected static void CheckVariableName(string name)
        {
            bool valid = name.Length > 0
                && (char.IsLetter(name[0]) || name[0] == '_')
                && name.All(c => char.IsLetterOrDigit(c) || c == '_');
            if (!valid)
            {
                throw new VarException($"\"{name}\" is not a valid variable name");
            }

            if (name.Equals("true", StringComparison.OrdinalIgnoreCase) || name.Equals("false", StringComparison.OrdinalIgnoreCase))
            {
                throw new VarException($"\"{name}\" cannot be a variable name because it means true or false");
            }
        }
    }
}
```

--- BOOSE/Commands/Array.cs ---
```csharp
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// array int name size or array real name size – declares an array with a fixed number
    /// of slots, numbered from 0, e.g. array int nums 10 has slots 0 to 9. Every slot starts at 0.
    /// Slots are read with peek and written with poke (<see cref="Peek"/> and <see cref="Poke"/>
    /// extend this class, as in Dr Mullier's class design).
    /// </summary>
    public class Array : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Array()
        {
        }

        /// <summary>True for an array of reals, false for an array of ints.</summary>
        public bool IsReal { get; private set; }

        /// <summary>The size as written in the program, e.g. "10".</summary>
        public string SizeExpression { get; private set; } = string.Empty;

        /// <summary>
        /// Keeps everything after the command word as one parameter.
        /// </summary>
        /// <param name="ParameterList">The text after the command word.</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? System.Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks "int|real name size" and adds the array to the program at compile time.
        /// </summary>
        /// <param name="parameter">The text after "array" as one item.</param>
        /// <exception cref="CommandException">Thrown if a part is missing or the type is not int or real.</exception>
        /// <exception cref="VarException">Thrown if the name is not allowed or already declared.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string[] parts = (parameter.Length == 0 ? string.Empty : parameter[0])
                .Split((char[]?)null, 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3)
            {
                throw new CommandException($"{Name} needs a type, a name and a size, e.g. {Name} int nums 10");
            }

            string type = parts[0].ToLowerInvariant();
            if (type != "int" && type != "real")
            {
                throw new CommandException($"The array type must be int or real, not \"{parts[0]}\"");
            }

            CheckVariableName(parts[1]);
            if (Program.VariableDeclaredInScope(parts[1]))
            {
                throw new VarException($"Variable \"{parts[1]}\" has already been declared");
            }

            Program.ValidateExpression(parts[2]);

            IsReal = type == "real";
            VarName = parts[1];
            SizeExpression = parts[2];
            Program.AddVariable(this);
        }

        /// <summary>
        /// Creates the array with every slot set to 0.
        /// </summary>
        /// <exception cref="VarException">Thrown if the size is less than 1.</exception>
        public override void Execute()
        {
            int size = EvaluateInteger(SizeExpression);
            if (size < 1)
            {
                throw new VarException($"The size of array \"{VarName}\" must be at least 1, not {size}");
            }

            Value = IsReal ? new double[size] : (object)new int[size];
        }

        /// <summary>
        /// An array cannot be used directly in an expression; peek must be used to read a slot.
        /// </summary>
        /// <returns>Never returns.</returns>
        /// <exception cref="VarException">Always thrown.</exception>
        public override BooseValue GetValue()
        {
            throw new VarException($"\"{VarName}\" is an array: use peek to read one of its slots");
        }

        /// <summary>
        /// Reads one slot.
        /// </summary>
        /// <param name="index">The slot number, from 0.</param>
        /// <returns>The value in the slot.</returns>
        /// <exception cref="VarException">Thrown if the index is outside the array or the array has not been created.</exception>
        public BooseValue GetElement(int index)
        {
            CheckIndex(index);
            return Value is double[] reals ? BooseValue.FromReal(reals[index]) : BooseValue.FromInt(((int[])Value)[index]);
        }

        /// <summary>
        /// Writes one slot. A real stored in an int array is cut down to its whole part.
        /// </summary>
        /// <param name="index">The slot number, from 0.</param>
        /// <param name="value">The value to store.</param>
        /// <exception cref="VarException">Thrown if the index is outside the array or the array has not been created.</exception>
        /// <exception cref="ExpressionException">Thrown if the value is not a number.</exception>
        public void SetElement(int index, BooseValue value)
        {
            CheckIndex(index);
            if (Value is double[] reals)
            {
                reals[index] = value.AsReal();
            }
            else
            {
                ((int[])Value)[index] = value.AsInt();
            }
        }

        /// <summary>
        /// Finds the array with the given name, for peek and poke.
        /// </summary>
        /// <param name="arrayName">The array's name.</param>
        /// <returns>The array.</returns>
        /// <exception cref="VarException">Thrown if there is no variable with that name or it is not an array.</exception>
        protected Array FindArray(string arrayName)
        {
            if (Program.GetVariable(arrayName) is not Array array)
            {
                throw new VarException($"\"{arrayName}\" is not an array");
            }

            return array;
        }

        /// <summary>
        /// Splits "nums 5" into the array name and the index expression, and checks both at compile time.
        /// </summary>
        /// <param name="text">The text, e.g. "nums i + 1".</param>
        /// <returns>The array name and the index expression.</returns>
        /// <exception cref="CommandException">Thrown if the index is missing.</exception>
        /// <exception cref="VarException">Thrown if the array has not been declared or is not an array.</exception>
        protected (string ArrayName, string Index) CheckArrayAndIndex(string text)
        {
            string[] parts = text.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                throw new CommandException($"{Name} needs an array name and an index, e.g. nums 5");
            }

            if (!Program.VariableExists(parts[0]))
            {
                throw new VarException($"Array \"{parts[0]}\" has not been declared");
            }

            FindArray(parts[0]);
            Program.ValidateExpression(parts[1]);
            return (parts[0], parts[1]);
        }

        private void CheckIndex(int index)
        {
            int length = Value switch
            {
                int[] ints => ints.Length,
                double[] reals => reals.Length,
                _ => throw new VarException($"Array \"{VarName}\" has not been created yet")
            };

            if (index < 0 || index >= length)
            {
                throw new VarException($"Index {index} is outside array \"{VarName}\" (0 to {length - 1})");
            }
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/StoredProgram.cs ---
```csharp
using System.Collections;
using System.Globalization;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// A compiled BOOSE program: the list of <see cref="Command"/> objects made by the
    /// <see cref="Parser"/>, a program counter (PC) pointing at the next command, the
    /// program's variables, and the canvas it draws on. <see cref="Run"/> executes the commands.
    /// </summary>
    public class StoredProgram : IStoredProgram, IEnumerable<Command>
    {
        private readonly List<Command> commands = new List<Command>();
        private readonly Dictionary<string, Evaluation> variables = new Dictionary<string, Evaluation>();
        private readonly Dictionary<string, ExpressionNode> parsedExpressions = new Dictionary<string, ExpressionNode>();
        private readonly Stack<ConditionalCommand> blocks = new Stack<ConditionalCommand>();
        private readonly Dictionary<string, Method> methods = new Dictionary<string, Method>();
        private Method? compilingMethod;

        /// <summary>
        /// Creates an empty program that draws on the given canvas.
        /// </summary>
        /// <param name="canvas">The canvas the program's drawing commands use.</param>
        /// <exception cref="ArgumentNullException">Thrown if canvas is null.</exception>
        public StoredProgram(ICanvas canvas)
        {
            Canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>The canvas the program draws on.</summary>
        public ICanvas Canvas { get; }

        /// <summary>Program counter: the index of the next command to execute.</summary>
        public virtual int PC { get; set; }

        /// <summary>
        /// The most commands <see cref="Run"/> will carry out before it stops the program,
        /// so a loop that never ends cannot freeze the app. 100,000 by default.
        /// </summary>
        public int MaxSteps { get; set; } = 100_000;

        /// <summary>Number of commands in the program.</summary>
        public int Count => commands.Count;

        /// <summary>
        /// Gets the command at the given index.
        /// </summary>
        /// <param name="index">Index from 0.</param>
        /// <returns>The command.</returns>
        public Command this[int index] => commands[index];

        /// <summary>
        /// Adds a command to the end of the program.
        /// </summary>
        /// <param name="C">The command to add.</param>
        /// <returns>The index at which it was added.</returns>
        public virtual int Add(Command C)
        {
            commands.Add(C);
            return commands.Count - 1;
        }

        /// <summary>
        /// The method whose lines are being compiled or run, or null outside any method.
        /// Variables declared while it is set are local to that method.
        /// </summary>
        public virtual Method? CurrentMethod => compilingMethod;

        /// <summary>
        /// Adds (or replaces) a variable. Inside a method the variable is local: it is stored
        /// under "methodName.variableName", so it does not clash with a global variable or with
        /// a variable of another method, and the method records it in its local variables.
        /// </summary>
        /// <param name="Variable">The variable to add.</param>
        public virtual void AddVariable(Evaluation Variable)
        {
            Method? method = CurrentMethod;
            if (method == null)
            {
                variables[Variable.VarName] = Variable;
                return;
            }

            variables[LocalKey(method, Variable.VarName)] = Variable;
            method.AddLocalVariable(Variable);
        }

        /// <summary>
        /// Returns true if a variable with this name can be used here: a local variable of the
        /// current method, or a global variable.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool VariableExists(string varName)
        {
            return FindVariable(varName.Trim()) != null;
        }

        /// <summary>
        /// Returns true if a variable with this name has been declared in the current scope
        /// only (inside the current method, or globally outside methods). Used to stop the
        /// same name being declared twice, while still letting a method have a local variable
        /// with the same name as a global one.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it is already declared in this scope.</returns>
        public virtual bool VariableDeclaredInScope(string varName)
        {
            Method? method = CurrentMethod;
            string name = varName.Trim();
            return variables.ContainsKey(method == null ? name : LocalKey(method, name));
        }

        /// <summary>
        /// Returns the variable (the Int, Real or array command that declared it) with this name.
        /// A local variable of the current method is found before a global one.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>The variable.</returns>
        /// <exception cref="VarException">Thrown if the variable does not exist.</exception>
        public virtual Evaluation GetVariable(string varName)
        {
            return FindVariable(varName.Trim()) ?? throw new VarException($"Variable \"{varName.Trim()}\" does not exist");
        }

        private Evaluation? FindVariable(string name)
        {
            Method? method = CurrentMethod;
            if (method != null && variables.TryGetValue(LocalKey(method, name), out Evaluation? local))
            {
                return local;
            }

            return variables.TryGetValue(name, out Evaluation? global) ? global : null;
        }

        private static string LocalKey(Method method, string name) => method.MethodName + "." + name;

        /// <summary>
        /// Adds a method to the program's table of methods so a call can find it.
        /// </summary>
        /// <param name="M">The method.</param>
        /// <exception cref="StoredProgramException">Thrown if a method with this name already exists.</exception>
        public virtual void AddMethod(Method M)
        {
            if (methods.ContainsKey(M.MethodName))
            {
                throw new StoredProgramException($"A method called \"{M.MethodName}\" has already been declared");
            }

            methods[M.MethodName] = M;
        }

        /// <summary>
        /// Returns true if a method with this name has been declared.
        /// </summary>
        /// <param name="methodName">The method's name.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool MethodExists(string methodName)
        {
            return methods.ContainsKey(methodName.Trim());
        }

        /// <summary>
        /// Returns the method with this name.
        /// </summary>
        /// <param name="methodName">The method's name.</param>
        /// <returns>The method.</returns>
        /// <exception cref="StoredProgramException">Thrown if there is no such method.</exception>
        public virtual Method GetMethod(string methodName)
        {
            return methods.TryGetValue(methodName.Trim(), out Method? method)
                ? method
                : throw new StoredProgramException($"There is no method called \"{methodName.Trim()}\"");
        }

        /// <summary>
        /// Called at compile time when a method starts: until <see cref="EndMethodScope"/> is
        /// called, new variables are local to this method.
        /// </summary>
        /// <param name="method">The method being compiled.</param>
        public virtual void BeginMethodScope(Method method)
        {
            compilingMethod = method;
        }

        /// <summary>
        /// Called at compile time by "end method": variables are global again.
        /// </summary>
        public virtual void EndMethodScope()
        {
            compilingMethod = null;
        }

        /// <summary>
        /// Returns the value of a variable as a string, e.g. "50" or "155.0".
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>Its value as text.</returns>
        /// <exception cref="StoredProgramException">Thrown if the variable does not exist, as IStoredProgram requires.</exception>
        public virtual string GetVarValue(string varName)
        {
            if (!VariableExists(varName))
            {
                throw new StoredProgramException($"Variable \"{varName.Trim()}\" does not exist");
            }

            return GetVariable(varName).GetValue().ToString();
        }

        /// <summary>
        /// Returns true if the text is something to work out (not just a literal number).
        /// </summary>
        /// <param name="expression">The text to test.</param>
        /// <returns>True if it is an expression.</returns>
        public virtual bool IsExpression(string expression)
        {
            return !double.TryParse(expression.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        }

        /// <summary>
        /// Works out an expression and returns the result as text, e.g. "2 * radius" gives "100".
        /// </summary>
        /// <param name="Exp">The expression.</param>
        /// <returns>The result as text.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual string EvaluateExpression(string Exp)
        {
            return Evaluate(Exp).ToString();
        }

        /// <summary>
        /// Works out an expression and returns the typed result (int, real, text or true/false).
        /// Each expression is parsed once and the tree is kept, so loops do not parse it again.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual BooseValue Evaluate(string expression)
        {
            return GetParsed(expression).Evaluate(name => GetVariable(name).GetValue());
        }

        /// <summary>
        /// Checks an expression at compile time: it must be correctly written and every
        /// variable it uses must already have been declared. Nothing is worked out.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <exception cref="ExpressionException">Thrown if the expression is badly written.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that has not been declared.</exception>
        public virtual void ValidateExpression(string expression)
        {
            var names = new List<string>();
            GetParsed(expression).CollectVariables(names);
            foreach (string name in names)
            {
                if (!VariableExists(name))
                {
                    throw new VarException($"Variable \"{name}\" has not been declared");
                }
            }
        }

        private ExpressionNode GetParsed(string expression)
        {
            string key = (expression ?? string.Empty).Trim();
            if (!parsedExpressions.TryGetValue(key, out ExpressionNode? node))
            {
                node = ExpressionParser.Parse(key);
                parsedExpressions[key] = node;
            }

            return node;
        }

        /// <summary>
        /// Pushes a block command (if, else, while or for) onto the block stack at compile
        /// time, so the "end" that closes it can find it.
        /// </summary>
        /// <param name="Com">The block command.</param>
        public virtual void Push(ConditionalCommand Com)
        {
            blocks.Push(Com);
        }

        /// <summary>
        /// Takes the innermost open block off the block stack.
        /// </summary>
        /// <returns>The block command.</returns>
        /// <exception cref="StoredProgramException">Thrown if there is no open block, i.e. an end without an if, while or for.</exception>
        public virtual ConditionalCommand Pop()
        {
            if (blocks.Count == 0)
            {
                throw new StoredProgramException("There is no if, while or for to end");
            }

            return blocks.Pop();
        }

        /// <summary>
        /// Returns the innermost open block without taking it off the stack.
        /// </summary>
        /// <returns>The block command, or null if no block is open.</returns>
        public virtual ConditionalCommand? PeekBlock()
        {
            return blocks.Count == 0 ? null : blocks.Peek();
        }

        /// <summary>
        /// The blocks that have been opened but not ended, the first one opened first.
        /// The parser reports each one as a syntax error after the last line.
        /// </summary>
        public IReadOnlyList<ConditionalCommand> OpenBlocks => blocks.Reverse().ToList();

        /// <summary>
        /// Sets the program counter back to the first command.
        /// </summary>
        public virtual void ResetProgram()
        {
            PC = 0;
        }

        /// <summary>
        /// Returns true if there are commands left to execute.
        /// </summary>
        /// <returns>True if the program counter has not reached the end.</returns>
        public virtual bool Commandsleft()
        {
            return PC < commands.Count;
        }

        /// <summary>
        /// Runs the program from the first command to the end. Commands such as if and while
        /// can change the program counter to jump. If a command fails, the program stops and
        /// a <see cref="StoredProgramException"/> reports the line number and the problem
        /// (a run-time error). The program is also stopped after <see cref="MaxSteps"/>
        /// commands, because it probably has a loop that never ends.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown when a command fails at run time or the program runs too long.</exception>
        public virtual void Run()
        {
            ResetProgram();
            int steps = 0;
            while (Commandsleft())
            {
                Command command = commands[PC];
                steps++;
                if (steps > MaxSteps)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): the program was stopped after {MaxSteps} steps, it may have a loop that never ends");
                }

                PC++;
                try
                {
                    command.Execute();
                }
                catch (BOOSEException e)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): {e.Message}");
                }
            }
        }

        /// <summary>
        /// Removes all commands, variables, methods and open blocks and resets the program counter.
        /// </summary>
        public virtual void Clear()
        {
            commands.Clear();
            variables.Clear();
            parsedExpressions.Clear();
            blocks.Clear();
            methods.Clear();
            compilingMethod = null;
            PC = 0;
        }

        /// <summary>
        /// Returns an enumerator over the commands in order.
        /// </summary>
        /// <returns>The enumerator.</returns>
        public IEnumerator<Command> GetEnumerator()
        {
            return commands.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/CommandFactory.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Makes BOOSE command objects from their names (the Factory design pattern). The
    /// parser only asks for "a command called X" and does not need to know the command classes.
    /// To add commands, extend this class, override <see cref="CreateCommand"/> for the new
    /// names and call base.CreateCommand() for the rest.
    /// </summary>
    public class CommandFactory : ICommandFactory
    {
        /// <summary>
        /// Makes a command from its name. Case and surrounding spaces are ignored.
        /// </summary>
        /// <param name="commandType">The command word, e.g. "moveto".</param>
        /// <returns>A new, blank command object.</returns>
        /// <exception cref="FactoryException">Thrown if there is no such command.</exception>
        public virtual ICommand MakeCommand(string commandType)
        {
            string name = (commandType ?? string.Empty).Trim().ToLowerInvariant();
            Command command = CreateCommand(name)
                ?? throw new FactoryException($"No such command \"{(commandType ?? string.Empty).Trim()}\"");
            command.Name = name;
            return command;
        }

        /// <summary>
        /// Creates the command object for a lower-case command name.
        /// </summary>
        /// <param name="name">The command name in lower case.</param>
        /// <returns>The new command, or null if there is no such command.</returns>
        protected virtual Command? CreateCommand(string name)
        {
            switch (name)
            {
                case "moveto":
                    return new MoveTo();
                case "drawto":
                    return new DrawTo();
                case "circle":
                    return new Circle();
                case "rect":
                    return new Rect();
                case "pen":
                case "pencolour":
                    return new PenColour();
                case "write":
                    return new Write();
                case "int":
                    return new Int();
                case "real":
                    return new Real();
                case "=":
                    return new Assignment();
                case "array":
                    return new Commands.Array();
                case "poke":
                    return new Poke();
                case "peek":
                    return new Peek();
                case "boolean":
                    return new Commands.Boolean();
                case "if":
                    return new If();
                case "else":
                    return new Else();
                case "end":
                    return new End();
                case "while":
                    return new While();
                case "for":
                    return new For();
                case "method":
                    return new Method();
                default:
                    return null;
            }
        }
    }
}
```

--- BOOSE.Tests/MethodTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for method … end method: declaring methods, their parameters and local variables.
    /// </summary>
    [TestClass]
    public sealed class MethodTests
    {
        /// <summary>
        /// Lists the radius of every circle drawn, e.g. "10,30".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <returns>The radii, separated by commas.</returns>
        private static string Radii(Canvas canvas)
        {
            return string.Join(",", canvas.Shapes.OfType<CircleShape>().Select(c => c.Radius));
        }

        /// <summary>
        /// Compiles a program (without running it) and returns it.
        /// </summary>
        /// <param name="text">The program text.</param>
        /// <returns>The compiled program.</returns>
        private static StoredProgram Compile(string text)
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram(text);
            return program;
        }

        /// <summary>
        /// When the program runs into a method, the method's lines are skipped.
        /// </summary>
        [TestMethod]
        public void Method_LinesAreSkippedWhenReached()
        {
            Canvas canvas = TestHelper.Run("circle 10\nmethod int drawBig\ncircle 99\nend method\ncircle 20");

            Assert.AreEqual("10,20", Radii(canvas));
        }

        /// <summary>
        /// The method's line is read into its type, name and parameters, and the method is added to the program.
        /// </summary>
        [TestMethod]
        public void Method_Header_IsRead()
        {
            StoredProgram program = Compile("method int testMethod int one, real two\nend method");

            Method method = program.GetMethod("testMethod");
            Assert.AreEqual("int", method.Type);
            Assert.AreEqual("testMethod", method.MethodName);
            Assert.HasCount(2, method.ParameterVariables);
            Assert.IsInstanceOfType<Int>(method.ParameterVariables[0]);
            Assert.IsInstanceOfType<Real>(method.ParameterVariables[1]);
            Assert.AreEqual("one,two", string.Join(",", method.LocalVariables));
            Assert.AreEqual(1, method.EndPosition);
        }

        /// <summary>
        /// A method without parameters is allowed, and its local variables are recorded.
        /// </summary>
        [TestMethod]
        public void Method_WithoutParameters_RecordsLocalVariables()
        {
            StoredProgram program = Compile("method real area\nreal r = 2.5\nint n\nend method");

            Method method = program.GetMethod("area");
            Assert.IsEmpty(method.ParameterVariables);
            Assert.AreEqual("r,n", string.Join(",", method.LocalVariables));
        }

        /// <summary>
        /// A parameter or local variable can have the same name as a global variable without an error,
        /// and outside the method the name still means the global variable.
        /// </summary>
        [TestMethod]
        public void Method_LocalNames_DoNotClashWithGlobals()
        {
            Canvas canvas = TestHelper.Run("int size = 5\nmethod int m int size\nint extra = size\nend method\ncircle size");

            Assert.AreEqual("5", Radii(canvas));
        }

        /// <summary>
        /// A variable declared inside a method cannot be used after "end method".
        /// </summary>
        [TestMethod]
        public void Method_LocalVariable_NotVisibleOutside()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m\nint inside = 1\nend method\ncircle inside"));

            Assert.Contains("Line 4", e.Message);
            Assert.Contains("\"inside\"", e.Message);
        }

        /// <summary>
        /// Inside a method, global variables declared before it can be used.
        /// </summary>
        [TestMethod]
        public void Method_CanUseGlobalVariables()
        {
            StoredProgram program = Compile("int total = 3\nmethod int m\ntotal = total + 1\nend method");

            Assert.IsTrue(program.MethodExists("m"));
        }

        /// <summary>
        /// Two methods with the same name, or a parameter used twice, are syntax errors.
        /// </summary>
        [TestMethod]
        public void Method_DuplicateNames_AreSyntaxErrors()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m\nend method\nmethod int m\nend method"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m int a, int a\nend method"));

            Assert.Contains("Line 3: A method called \"m\" has already been declared", e1.Message);
            Assert.Contains("Line 1: The parameter \"a\" is used twice", e2.Message);
        }

        /// <summary>
        /// A method line written the wrong way is a syntax error.
        /// </summary>
        [TestMethod]
        public void Method_BadHeader_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method testMethod\nend method"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method text m\nend method"));
            ParserException e3 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m int\nend method"));

            Assert.Contains("Line 1: method must be written like: method int name int a, int b", e1.Message);
            Assert.Contains("Line 1: The type must be int or real, not \"text\"", e2.Message);
            Assert.Contains("Line 1: Each parameter must be written as a type and a name", e3.Message);
        }

        /// <summary>
        /// A method with no end method, and an end method with no method, are syntax errors.
        /// </summary>
        [TestMethod]
        public void Method_BadlyMatched_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m\ncircle 10"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 10\nend method"));

            Assert.Contains("Line 1: This method has no \"end method\"", e1.Message);
            Assert.Contains("Line 2: \"end method\" has no matching method", e2.Message);
        }

        /// <summary>
        /// A method cannot be declared inside an if, a loop or another method.
        /// </summary>
        [TestMethod]
        public void Method_InsideAnotherBlock_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\nmethod int m\nend method\nend if"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int a\nmethod int b\nend method\nend method"));

            Assert.Contains("Line 2: A method cannot be declared inside the if on line 1", e1.Message);
            Assert.Contains("Line 2: A method cannot be declared inside the method on line 1", e2.Message);
        }
    }
}
```

--- BOOSE.Tests/IfTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for if, else and end if, including the syntax errors for badly matched blocks.
    /// </summary>
    [TestClass]
    public sealed class IfTests
    {
        /// <summary>
        /// Lists the radius of every circle drawn, e.g. "10,30".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <returns>The radii, separated by commas.</returns>
        private static string Radii(Canvas canvas)
        {
            return string.Join(",", canvas.Shapes.OfType<CircleShape>().Select(c => c.Radius));
        }

        /// <summary>
        /// When the condition is true, the lines inside the if run.
        /// </summary>
        [TestMethod]
        public void If_TrueCondition_RunsLinesInside()
        {
            Canvas canvas = TestHelper.Run("int x = 5\nif x < 10\ncircle 10\nend if\ncircle 30");

            Assert.AreEqual("10,30", Radii(canvas));
        }

        /// <summary>
        /// When the condition is false, the lines inside the if are skipped.
        /// </summary>
        [TestMethod]
        public void If_FalseCondition_SkipsLinesInside()
        {
            Canvas canvas = TestHelper.Run("int x = 50\nif x < 10\ncircle 10\nend if\ncircle 30");

            Assert.AreEqual("30", Radii(canvas));
        }

        /// <summary>
        /// With an else, only the true part runs when the condition is true.
        /// </summary>
        [TestMethod]
        public void IfElse_TrueCondition_RunsOnlyTruePart()
        {
            Canvas canvas = TestHelper.Run("int x = 5\nif x == 5\ncircle 10\nelse\ncircle 20\nend if\ncircle 30");

            Assert.AreEqual("10,30", Radii(canvas));
        }

        /// <summary>
        /// With an else, only the else part runs when the condition is false.
        /// </summary>
        [TestMethod]
        public void IfElse_FalseCondition_RunsOnlyElsePart()
        {
            Canvas canvas = TestHelper.Run("int x = 6\nif x == 5\ncircle 10\nelse\ncircle 20\nend if\ncircle 30");

            Assert.AreEqual("20,30", Radii(canvas));
        }

        /// <summary>
        /// Conditions can use &amp;&amp; and ||, and the if can be inside another if.
        /// </summary>
        [TestMethod]
        public void NestedIfs_WithAndOr_RunTheRightLines()
        {
            Canvas canvas = TestHelper.Run(
                "int a = 3\nint b = 7\n" +
                "if a > 1 && b > 1\n" +
                "  if a > 5 || b > 5\ncircle 10\nelse\ncircle 20\nend if\n" +
                "  circle 30\n" +
                "end if");

            Assert.AreEqual("10,30", Radii(canvas));
        }

        /// <summary>
        /// At compile time the if, else and end are linked: the if jumps to its else and the else to the end.
        /// </summary>
        [TestMethod]
        public void IfElse_Compile_LinksTheBlock()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram("if 1 < 2\ncircle 10\nelse\ncircle 20\nend if");

            var ifCommand = (If)program[0];
            var elseCommand = (Else)program[2];
            var end = (End)program[4];
            Assert.AreEqual(2, ifCommand.EndPosition);
            Assert.AreSame(elseCommand, ifCommand.ElseCommand);
            Assert.AreEqual(4, elseCommand.EndPosition);
            Assert.AreSame(elseCommand, end.CorrespondingCommand);
            Assert.IsEmpty(program.OpenBlocks);
        }

        /// <summary>
        /// A condition that does not give true or false is a run-time error.
        /// </summary>
        [TestMethod]
        public void If_ConditionNotTrueOrFalse_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("int x = 5\nif x + 1\ncircle 10\nend if"));

            Assert.Contains("Runtime error on line 2", e.Message);
            Assert.Contains("not true or false", e.Message);
        }

        /// <summary>
        /// An if without a condition is a syntax error.
        /// </summary>
        [TestMethod]
        public void If_WithoutCondition_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if\ncircle 10\nend if"));

            Assert.Contains("Line 1: if needs a condition", e.Message);
        }

        /// <summary>
        /// A mistake in the condition gives one error only, not an extra error at the end if.
        /// </summary>
        [TestMethod]
        public void If_UndeclaredVariable_GivesOneError()
        {
            var program = new StoredProgram(new Canvas());
            var parser = new Parser(new CommandFactory(), program);

            Assert.ThrowsExactly<ParserException>(() => parser.ParseProgram("if size > 1\ncircle 10\nend if"));

            Assert.HasCount(1, parser.Errors);
            Assert.Contains("Line 1", parser.Errors[0]);
            Assert.Contains("\"size\"", parser.Errors[0]);
        }

        /// <summary>
        /// An if with no end if is a syntax error reported at the if's line.
        /// </summary>
        [TestMethod]
        public void If_WithoutEndIf_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 5\nif 1 < 2\ncircle 10"));

            Assert.Contains("Line 2: This if has no \"end if\"", e.Message);
        }

        /// <summary>
        /// An end if with no if, and an else with no if, are syntax errors.
        /// </summary>
        [TestMethod]
        public void EndIfOrElse_WithoutIf_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 10\nend if"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("else\ncircle 10"));

            Assert.Contains("Line 2: \"end if\" has no matching if", e1.Message);
            Assert.Contains("Line 1: else has no matching if", e2.Message);
        }

        /// <summary>
        /// An if can only have one else.
        /// </summary>
        [TestMethod]
        public void If_WithTwoElses_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nelse\ncircle 20\nelse\ncircle 30\nend if"));

            Assert.Contains("Line 5: The if on line 1 already has an else on line 3", e.Message);
        }

        /// <summary>
        /// "end while" cannot close an if, and "end" needs if, while or for after it.
        /// </summary>
        [TestMethod]
        public void End_WrongWord_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nend while\nend if"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nend\nend if"));

            Assert.Contains("Line 3: \"end while\" does not match the if on line 1", e1.Message);
            Assert.Contains("Line 3: end must be followed by if, while, for or method", e2.Message);
        }

        /// <summary>
        /// else does not take parameters.
        /// </summary>
        [TestMethod]
        public void Else_WithParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nelse 5\ncircle 20\nend if"));

            Assert.Contains("Line 3: else does not take parameters", e.Message);
        }
    }
}
```

--- BOOSE.Tests/CommandFactoryTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="CommandFactory"/>.
    /// </summary>
    [TestClass]
    public sealed class CommandFactoryTests
    {
        /// <summary>
        /// Asking for a command that is not part of BOOSE throws a FactoryException that names it.
        /// </summary>
        [TestMethod]
        public void MakeCommand_UnknownCommand_ThrowsFactoryException()
        {
            var factory = new CommandFactory();

            FactoryException e = Assert.ThrowsExactly<FactoryException>(() => factory.MakeCommand("xmoveto"));

            Assert.Contains("xmoveto", e.Message);
        }

        /// <summary>
        /// The factory makes the Feature 3 commands (boolean, if, else, end, while, for) and Feature 4 (method) and sets their names.
        /// </summary>
        [TestMethod]
        public void MakeCommand_IfsAndLoops_MakesTheRightCommands()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<Commands.Boolean>(factory.MakeCommand("boolean"));
            Assert.IsInstanceOfType<If>(factory.MakeCommand("IF"));
            Assert.IsInstanceOfType<Else>(factory.MakeCommand("else"));
            Assert.IsInstanceOfType<End>(factory.MakeCommand("end"));
            Assert.IsInstanceOfType<While>(factory.MakeCommand("while"));
            Assert.IsInstanceOfType<For>(factory.MakeCommand("for"));
            Assert.IsInstanceOfType<Method>(factory.MakeCommand("method"));
            Assert.AreEqual("while", ((Command)factory.MakeCommand(" While ")).Name);
        }
    }
}
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `Method` extends `CompoundCommand`, as in Dr Mullier's class tree, and its `BlockType` is "method", so the `End` command from Feature 3 can close it; only the word list in `End` needed "method" added.
- `Method.LinkBlock()` first checks that no block is open (methods must be at the top level), pushes itself onto the block stack, reads the line with a regular expression ("type name parameters"), checks the type is int or real, adds the method to the program's table with `AddMethod()` (which rejects duplicate names) and calls `BeginMethodScope()`. Each parameter ("int one") becomes a new `Int` or `Real` variable added while the scope is open, so it is local.
- In `StoredProgram`, `AddVariable()` stores a variable under "methodName.name" while a method is being compiled and tells the method about it (`AddLocalVariable()`), and `FindVariable()` looks for the local name first and then the global one. `VariableDeclaredInScope()` only looks in the current scope; `Evaluation.DeclareVariable()` and `Array` now use it for their "already declared" check, so a local variable may have the same name as a global one.
- `Method.Close()` (called by "end method") ends the scope, so later variables are global again. `Method.Execute()` jumps past "end method", so the method's lines are skipped when the program reaches them.

**Critique (drafted with AI help, checked and edited by me):**
- The scope only works at compile time for now: `CurrentMethod` is the method being compiled. Part 2 has to make it follow the method being run, otherwise local variables will not be found when the method's lines execute.
- Storing locals as "methodName.name" in the same dictionary as globals is simple, but it means every lookup inside a method may need two dictionary searches, and a recursive call would share one copy of each local variable (part 3 must save and restore them).
- Methods have to be declared before they are used, and cannot be inside an if or a loop. Dr Mullier's example works this way, but the guide does not say whether a call before the declaration should be allowed.
- The AI changed the text of an existing error message, which meant editing an old test. That is a small change, but it shows that tests which check exact message text break easily.

**Commit:** Feature 4 part 1: method and end method declarations with parameters, local variables and unit tests

---

### Entry 70 – 2026-12-26 14:18 – Branch: `feature4-boose-methods` (no code)

**Prompt:**
```
HERE
```
[Screenshot: git checkout -b feature4-boose-methods, unzip of f4_part1.zip (9 files), dotnet build succeeded, dotnet test "total: 132, failed: 0, succeeded: 132", grep 59, then a grep with a typo (".m") giving "No such file or directory"; the cat line had not been run]

**AI response (full):**
````
Everything so far is fine: **132 tests passed** with no warnings, and the log count is **59**.

You missed out the `cat` line, though. Your last command also had a typo (`.m` instead of `.md`), which is why it said "No such file". Nothing was changed, so carry on from here.

Run these **one at a time**. Run the `cat` line **only once**:
```
cat ~/Downloads/log_entries_59_69.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
This should say **70**.
```
git add --dry-run . | wc -l
```
This should say **10**.

If you got **70** and **10**, commit and push. Run these one at a time:
```
git add .
```
```
git commit -m "Feature 4 part 1: method and end method declarations with parameters, local variables and unit tests"
```
```
git push -u origin feature4-boose-methods
```

📸 Send me a screenshot of the terminal.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI noticed that I had skipped the cat line and that the "No such file" message came from my typo, not from a real problem.

---

### Entry 71 – 2026-12-26 14:19 – Branch: `feature4-boose-methods`

**Prompt:**
```
HERE
```
[Screenshot: cat log_entries_59_69.md, grep 70, git add --dry-run 10, git commit "[feature4-boose-methods d351102] Feature 4 part 1…" (10 files changed, 2412 insertions, 16 deletions), git push -u origin "* [new branch] feature4-boose-methods -> feature4-boose-methods"]

**AI actions:** The AI fetched my repo (read-only) and checked commit d351102: its parent is main (e2e232a), all 9 files are identical to its copies, and the log has 70 headings and is byte-for-byte the previous log plus log_entries_59_69.md. It changed the plan so that passing values is part of calling (part 2), with the return value in part 3 and recursion in part 4. It wrote `Call` and `CallFrame` and a run-time call stack in `StoredProgram`. The first test run did not compile because its stand-in for MSTest had no `Assert.IsNull` (real MSTest has it), so it added that to the stand-in. Then one test failed: `call ring i * 10` was split at every space into three values. It replaced the simple split with `SplitArguments`, which only splits where one value ends and the next begins, and added a test for it. All 146 tests then passed with no warnings, including after unzipping the zip on top of my pushed branch, and the app code still compiled.

**AI response (full):**
````
**Part 1 is on GitHub.** I checked it read-only:
- Commit `d351102` comes straight after `main`.
- All 9 files are identical to mine.
- The log has **70** headings, and it matches exactly.

**A small change to the plan:** passing values belongs with calling, so part 2 does both. Feature 4 is still 4 parts:
1. ✅ `method` … `end method`
2. **`call`, with values for the parameters** ← this one
3. Return value (`testMethod = one * two`, then `write testMethod`) + Duncan's example
4. Recursion (a method calling itself) + a safety limit on calls

## Part 2: `call` (`f4_part2.zip`, 7 files)

**What it adds:**
- **`call testMethod 10 15`** runs the method's lines, and at `end method` the program carries on with the line after the call.
- **Values for the parameters:** they can be expressions using the caller's variables, e.g. `call ring i * 10`. They can be separated by spaces, as in Duncan's example, or by commas. With spaces, it only splits where one value clearly ends and the next begins, so `10 15` gives two values but `i * 10` gives one.
- **`int` and `real` parameters** convert the values: an `int` cuts off decimals (7.9 → 7), a `real` keeps them (2.5).
- **Methods work properly:** a method can call another method, can be called inside a loop, can use and change global variables, and its own variables don't affect globals with the same name.
- **How it works:** a call pushes a *call frame* (the method and the place to return to) onto a stack in `StoredProgram`. While it's on the stack, names are looked up in that method's variables first. `end method` pops the frame and jumps back.

**Errors (nothing runs):**
- calling a method that doesn't exist, or that is declared *after* the call
- the wrong number of values
- `call` with no name

A runtime error inside a method reports the line inside the method.

**Tests:** 14 new (13 in `CallTests`, plus 1 line in the factory test), **146 in total**. I unzipped it on top of your pushed branch: no warnings, and all 146 pass.

**The log file** `log_entries_70_71.md` covers your last screenshot and this part.

## On your Mac

**1. Download both files, then run these one at a time:**
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f4_part2.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings** and **total: 146, failed: 0, succeeded: 146**. **If you don't, stop here** and send me a screenshot.

**2. Add the log.** Check the count first:
```
cd ~/Desktop/ASEportfolio2026
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should say **70**. Then run this line **only once**:
```
cat ~/Downloads/log_entries_70_71.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should now say **72**.
```
git add --dry-run . | wc -l
```
That should say **8**: the 7 files from the zip plus the log.

**3. If you got 146, 70, 72 and 8, commit and push:**
```
git add .
```
```
git commit -m "Feature 4 part 2: call a method with values for its parameters and return to the caller, with unit tests"
```
```
git push
```

📸 Send me one screenshot showing everything from `dotnet test` to the push.

[Attached: f4_part2.zip containing the files below]

--- BOOSE/Commands/Call.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// call name value value … – runs a method that was declared earlier, e.g. call testMethod 10 15.
    /// The values (which can be expressions) are separated by spaces, or by commas, and there
    /// must be one for each of the method's parameters (see <see cref="SplitArguments"/>). When the method reaches "end method",
    /// the program carries on with the line after the call.
    /// </summary>
    public sealed class Call : CompoundCommand
    {
        private string[] argumentExpressions = System.Array.Empty<string>();

        /// <summary>
        /// Blank constructor for the <see cref="CommandFactory"/>.
        /// </summary>
        public Call()
        {
        }

        /// <summary>A call is not a block, so this is never used by "end".</summary>
        public override string BlockType => "call";

        /// <summary>The method this call runs, found at compile time.</summary>
        public Method? Target { get; private set; }

        /// <summary>The expressions for the values passed to the method's parameters.</summary>
        public IReadOnlyList<string> ArgumentExpressions => argumentExpressions;

        /// <summary>
        /// A call does not start or end a block, so it is not put on the block stack.
        /// </summary>
        protected override void LinkBlock()
        {
        }

        /// <summary>
        /// Finds the method (it must already have been declared), splits the values and checks
        /// there is one value for each parameter and that each value is a correct expression.
        /// </summary>
        /// <param name="parameter">The text after "call" as one item.</param>
        /// <exception cref="CommandException">Thrown if there is no method name or the number of values is wrong.</exception>
        /// <exception cref="StoredProgramException">Thrown if there is no method with that name.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            if (text.Length == 0)
            {
                throw new CommandException("call needs a method name, e.g. call testMethod 10 15");
            }

            int space = text.IndexOfAny(new[] { ' ', '\t' });
            string name = space < 0 ? text : text.Substring(0, space);
            string rest = space < 0 ? string.Empty : text.Substring(space + 1).Trim();

            if (!Program.MethodExists(name))
            {
                throw new StoredProgramException($"There is no method called \"{name}\" (a method must be declared before it is called)");
            }

            Target = Program.GetMethod(name);
            argumentExpressions = SplitArguments(rest);

            int needed = Target.ParameterVariables.Count;
            if (argumentExpressions.Length != needed)
            {
                string values = needed == 1 ? "1 value" : $"{needed} values";
                string given = argumentExpressions.Length == 1 ? "1 was given" : $"{argumentExpressions.Length} were given";
                throw new CommandException($"\"{name}\" needs {values} but {given}");
            }

            foreach (string argument in argumentExpressions)
            {
                Program.ValidateExpression(argument);
            }
        }

        /// <summary>
        /// Works out the values (using the caller's variables), remembers where to come back to,
        /// gives each parameter its value and jumps to the first line inside the method.
        /// </summary>
        public override void Execute()
        {
            BooseValue[] values = argumentExpressions.Select(a => Program.Evaluate(a)).ToArray();
            Program.PushCall(new CallFrame(Target!, Program.PC));
            for (int i = 0; i < values.Length; i++)
            {
                Target!.ParameterVariables[i].SetValue(values[i]);
            }

            Program.PC = Target!.Position + 1;
        }

        /// <summary>
        /// Splits the values. If there are commas, the values are split at the commas.
        /// Otherwise they are split at spaces, but only where one value clearly ends and the
        /// next begins (a name, number, text or ")" followed by a name, number, text or "("), so
        /// "call m 10 15" gives two values but "call m i * 10" gives one. Commas and spaces
        /// inside brackets or text do not split.
        /// </summary>
        /// <param name="text">The text after the method name.</param>
        /// <returns>The value expressions (empty if there are none).</returns>
        public static string[] SplitArguments(string text)
        {
            var values = new List<string>();
            var current = new System.Text.StringBuilder();
            bool useCommas = HasTopLevelComma(text);
            int depth = 0;
            bool inText = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '"')
                {
                    inText = !inText;
                }
                else if (!inText && c == '(')
                {
                    depth++;
                }
                else if (!inText && c == ')')
                {
                    depth--;
                }

                bool split = false;
                if (!inText && depth == 0)
                {
                    if (useCommas)
                    {
                        split = c == ',';
                    }
                    else if (char.IsWhiteSpace(c))
                    {
                        int next = i;
                        while (next < text.Length && char.IsWhiteSpace(text[next]))
                        {
                            next++;
                        }

                        string sofar = current.ToString().TrimEnd();
                        split = sofar.Length > 0 && next < text.Length && EndsValue(sofar[sofar.Length - 1]) && StartsValue(text[next]);
                    }
                }

                if (split)
                {
                    values.Add(current.ToString().Trim());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            if (current.ToString().Trim().Length > 0 || values.Count > 0)
            {
                values.Add(current.ToString().Trim());
            }

            return values.ToArray();
        }

        private static bool HasTopLevelComma(string text)
        {
            int depth = 0;
            bool inText = false;
            foreach (char c in text)
            {
                if (c == '"')
                {
                    inText = !inText;
                }
                else if (!inText && c == '(')
                {
                    depth++;
                }
                else if (!inText && c == ')')
                {
                    depth--;
                }
                else if (!inText && depth == 0 && c == ',')
                {
                    return true;
                }
            }

            return false;
        }

        private static bool EndsValue(char c) => char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == ')' || c == '"';

        private static bool StartsValue(char c) => char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == '(' || c == '"';
    }
}
```

--- BOOSE/Commands/Method.cs ---
```csharp
using System.Text.RegularExpressions;
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// method type name type param, type param … end method – declares a method, e.g.
    /// method int testMethod int one, int two. The type (int or real) is the type of the value
    /// the method gives back, and the parameters are optional.
    /// <para>
    /// At compile time the method is added to the program's table of methods, and every variable
    /// declared between "method" and "end method" (including the parameters) is local to the
    /// method. When the program runs and reaches the method, its lines are skipped: they only
    /// run when the method is called with <see cref="Call"/>, and at "end method" the program
    /// goes back to the line after the call.
    /// </para>
    /// </summary>
    public class Method : CompoundCommand
    {
        /// <summary>
        /// Matches "type name" followed by an optional parameter list.
        /// </summary>
        private static readonly Regex HeaderPattern = new Regex(
            @"^(?<type>[A-Za-z]+)\s+(?<name>[A-Za-z_]\w*)(?:\s+(?<params>.+))?$",
            RegexOptions.Compiled);

        private readonly List<Evaluation> parameterVariables = new List<Evaluation>();
        private readonly List<Evaluation> localVariables = new List<Evaluation>();

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Method()
        {
        }

        /// <summary>A method is closed by "end method".</summary>
        public override string BlockType => "method";

        /// <summary>The method's name, e.g. "testMethod".</summary>
        public string MethodName { get; private set; } = string.Empty;

        /// <summary>The type of the value the method gives back: "int" or "real".</summary>
        public string Type { get; private set; } = string.Empty;

        /// <summary>The parameters in order (each an <see cref="Int"/> or <see cref="Real"/>).</summary>
        public IReadOnlyList<Evaluation> ParameterVariables => parameterVariables;

        /// <summary>
        /// The names of the method's local variables (its parameters and every variable declared
        /// inside it).
        /// </summary>
        public string[] LocalVariables => localVariables.Select(v => v.VarName).ToArray();

        /// <summary>
        /// Records a variable declared inside this method. Called by the program when a
        /// variable is added while this method is being compiled.
        /// </summary>
        /// <param name="variable">The local variable.</param>
        public void AddLocalVariable(Evaluation variable)
        {
            localVariables.Add(variable);
        }

        /// <summary>
        /// Checks that the method is not inside another block, puts it on the block stack,
        /// reads the line ("int testMethod int one, int two"), adds the method to the program
        /// and declares its parameters as local variables.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if the method is inside an if, loop or another method, or the name is already used.</exception>
        /// <exception cref="CommandException">Thrown if the line is not in the right form.</exception>
        /// <exception cref="VarException">Thrown if a parameter name is not allowed or is used twice.</exception>
        protected override void LinkBlock()
        {
            ConditionalCommand? open = Program.PeekBlock();
            if (open != null)
            {
                throw new StoredProgramException($"A method cannot be declared inside the {open.BlockType} on line {open.OpeningLine}");
            }

            Program.Push(this);

            Match match = HeaderPattern.Match(parameterList);
            if (!match.Success)
            {
                throw new CommandException("method must be written like: method int name int a, int b");
            }

            Type = ReadType(match.Groups["type"].Value);
            MethodName = match.Groups["name"].Value;
            CheckVariableName(MethodName);
            Program.AddMethod(this);

            Program.BeginMethodScope(this);
            if (match.Groups["params"].Success)
            {
                DeclareParameters(match.Groups["params"].Value);
            }
        }

        /// <summary>
        /// Nothing more to check: the whole line was checked in <see cref="LinkBlock"/>.
        /// </summary>
        /// <param name="parameter">Not used.</param>
        public override void CheckParameters(string[] parameter)
        {
        }

        /// <summary>
        /// At compile time, "end method" closes the method: after it, new variables are global again.
        /// </summary>
        /// <param name="closer">The "end method" command.</param>
        public override void Close(ConditionalCommand closer)
        {
            base.Close(closer);
            Program.EndMethodScope();
        }

        /// <summary>
        /// Reached when the program runs into the method's declaration: skips the method's
        /// lines, because they only run when the method is called.
        /// </summary>
        public override void Execute()
        {
            JumpPastEnd();
        }

        /// <summary>
        /// Reached at run time when the method's "end method" is reached: removes the call's
        /// frame and goes back to the line after the call.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if no method call is running.</exception>
        public override void EndReached()
        {
            CallFrame frame = Program.PopCall();
            Program.PC = frame.ReturnPC;
        }

        /// <summary>
        /// Checks that a type is int or real.
        /// </summary>
        /// <param name="type">The type as written.</param>
        /// <returns>The type in lower case.</returns>
        /// <exception cref="CommandException">Thrown if the type is not int or real.</exception>
        private static string ReadType(string type)
        {
            string lower = type.ToLowerInvariant();
            if (lower != "int" && lower != "real")
            {
                throw new CommandException($"The type must be int or real, not \"{type}\"");
            }

            return lower;
        }

        /// <summary>
        /// Declares each parameter ("int one, int two") as a local variable of this method.
        /// </summary>
        /// <param name="text">The parameter list.</param>
        /// <exception cref="CommandException">Thrown if a parameter is not written as "type name".</exception>
        /// <exception cref="VarException">Thrown if a name is not allowed or is used twice.</exception>
        private void DeclareParameters(string text)
        {
            foreach (string item in text.Split(','))
            {
                string[] parts = item.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2)
                {
                    throw new CommandException($"Each parameter must be written as a type and a name, e.g. int one, not \"{item.Trim()}\"");
                }

                string type = ReadType(parts[0]);
                string name = parts[1];
                CheckVariableName(name);
                if (Program.VariableDeclaredInScope(name))
                {
                    throw new VarException($"The parameter \"{name}\" is used twice");
                }

                Evaluation parameter = type == "int" ? new Int() : new Real();
                parameter.VarName = name;
                parameter.LineNumber = LineNumber;
                parameter.Set(Program, name);
                Program.AddVariable(parameter);
                parameterVariables.Add(parameter);
            }
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/CallFrame.cs ---
```csharp
using BOOSE.Commands;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// One method call that has not returned yet: the method that is running and the
    /// program counter to go back to when it reaches "end method".
    /// </summary>
    /// <param name="Method">The method that was called.</param>
    /// <param name="ReturnPC">The index of the command to run after the method finishes (the line after the call).</param>
    public sealed record CallFrame(Method Method, int ReturnPC);
}
```

--- BOOSE/BOOSEarchitecture/StoredProgram.cs ---
```csharp
using System.Collections;
using System.Globalization;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// A compiled BOOSE program: the list of <see cref="Command"/> objects made by the
    /// <see cref="Parser"/>, a program counter (PC) pointing at the next command, the
    /// program's variables, and the canvas it draws on. <see cref="Run"/> executes the commands.
    /// </summary>
    public class StoredProgram : IStoredProgram, IEnumerable<Command>
    {
        private readonly List<Command> commands = new List<Command>();
        private readonly Dictionary<string, Evaluation> variables = new Dictionary<string, Evaluation>();
        private readonly Dictionary<string, ExpressionNode> parsedExpressions = new Dictionary<string, ExpressionNode>();
        private readonly Stack<ConditionalCommand> blocks = new Stack<ConditionalCommand>();
        private readonly Dictionary<string, Method> methods = new Dictionary<string, Method>();
        private Method? compilingMethod;
        private readonly Stack<CallFrame> callFrames = new Stack<CallFrame>();

        /// <summary>
        /// Creates an empty program that draws on the given canvas.
        /// </summary>
        /// <param name="canvas">The canvas the program's drawing commands use.</param>
        /// <exception cref="ArgumentNullException">Thrown if canvas is null.</exception>
        public StoredProgram(ICanvas canvas)
        {
            Canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>The canvas the program draws on.</summary>
        public ICanvas Canvas { get; }

        /// <summary>Program counter: the index of the next command to execute.</summary>
        public virtual int PC { get; set; }

        /// <summary>
        /// The most commands <see cref="Run"/> will carry out before it stops the program,
        /// so a loop that never ends cannot freeze the app. 100,000 by default.
        /// </summary>
        public int MaxSteps { get; set; } = 100_000;

        /// <summary>Number of commands in the program.</summary>
        public int Count => commands.Count;

        /// <summary>
        /// Gets the command at the given index.
        /// </summary>
        /// <param name="index">Index from 0.</param>
        /// <returns>The command.</returns>
        public Command this[int index] => commands[index];

        /// <summary>
        /// Adds a command to the end of the program.
        /// </summary>
        /// <param name="C">The command to add.</param>
        /// <returns>The index at which it was added.</returns>
        public virtual int Add(Command C)
        {
            commands.Add(C);
            return commands.Count - 1;
        }

        /// <summary>
        /// The method whose lines are being compiled or run, or null outside any method.
        /// Variables declared while it is set are local to that method.
        /// </summary>
        public virtual Method? CurrentMethod => callFrames.Count > 0 ? callFrames.Peek().Method : compilingMethod;

        /// <summary>
        /// The number of method calls that have not returned yet (0 outside any method).
        /// </summary>
        public int CallDepth => callFrames.Count;

        /// <summary>
        /// Called at run time by a <see cref="Call"/>: remembers which method is running and
        /// where to go back to. While the frame is on the stack, variable names are looked up
        /// in that method's local variables first.
        /// </summary>
        /// <param name="frame">The method being called and the program counter to return to.</param>
        public virtual void PushCall(CallFrame frame)
        {
            callFrames.Push(frame);
        }

        /// <summary>
        /// Called at run time when a method reaches "end method": removes its frame.
        /// </summary>
        /// <returns>The frame, which holds the program counter to return to.</returns>
        /// <exception cref="StoredProgramException">Thrown if no method is running.</exception>
        public virtual CallFrame PopCall()
        {
            if (callFrames.Count == 0)
            {
                throw new StoredProgramException("end method was reached but no method was called");
            }

            return callFrames.Pop();
        }

        /// <summary>
        /// Adds (or replaces) a variable. Inside a method the variable is local: it is stored
        /// under "methodName.variableName", so it does not clash with a global variable or with
        /// a variable of another method, and the method records it in its local variables.
        /// </summary>
        /// <param name="Variable">The variable to add.</param>
        public virtual void AddVariable(Evaluation Variable)
        {
            Method? method = CurrentMethod;
            if (method == null)
            {
                variables[Variable.VarName] = Variable;
                return;
            }

            variables[LocalKey(method, Variable.VarName)] = Variable;
            method.AddLocalVariable(Variable);
        }

        /// <summary>
        /// Returns true if a variable with this name can be used here: a local variable of the
        /// current method, or a global variable.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool VariableExists(string varName)
        {
            return FindVariable(varName.Trim()) != null;
        }

        /// <summary>
        /// Returns true if a variable with this name has been declared in the current scope
        /// only (inside the current method, or globally outside methods). Used to stop the
        /// same name being declared twice, while still letting a method have a local variable
        /// with the same name as a global one.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it is already declared in this scope.</returns>
        public virtual bool VariableDeclaredInScope(string varName)
        {
            Method? method = CurrentMethod;
            string name = varName.Trim();
            return variables.ContainsKey(method == null ? name : LocalKey(method, name));
        }

        /// <summary>
        /// Returns the variable (the Int, Real or array command that declared it) with this name.
        /// A local variable of the current method is found before a global one.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>The variable.</returns>
        /// <exception cref="VarException">Thrown if the variable does not exist.</exception>
        public virtual Evaluation GetVariable(string varName)
        {
            return FindVariable(varName.Trim()) ?? throw new VarException($"Variable \"{varName.Trim()}\" does not exist");
        }

        private Evaluation? FindVariable(string name)
        {
            Method? method = CurrentMethod;
            if (method != null && variables.TryGetValue(LocalKey(method, name), out Evaluation? local))
            {
                return local;
            }

            return variables.TryGetValue(name, out Evaluation? global) ? global : null;
        }

        private static string LocalKey(Method method, string name) => method.MethodName + "." + name;

        /// <summary>
        /// Adds a method to the program's table of methods so a call can find it.
        /// </summary>
        /// <param name="M">The method.</param>
        /// <exception cref="StoredProgramException">Thrown if a method with this name already exists.</exception>
        public virtual void AddMethod(Method M)
        {
            if (methods.ContainsKey(M.MethodName))
            {
                throw new StoredProgramException($"A method called \"{M.MethodName}\" has already been declared");
            }

            methods[M.MethodName] = M;
        }

        /// <summary>
        /// Returns true if a method with this name has been declared.
        /// </summary>
        /// <param name="methodName">The method's name.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool MethodExists(string methodName)
        {
            return methods.ContainsKey(methodName.Trim());
        }

        /// <summary>
        /// Returns the method with this name.
        /// </summary>
        /// <param name="methodName">The method's name.</param>
        /// <returns>The method.</returns>
        /// <exception cref="StoredProgramException">Thrown if there is no such method.</exception>
        public virtual Method GetMethod(string methodName)
        {
            return methods.TryGetValue(methodName.Trim(), out Method? method)
                ? method
                : throw new StoredProgramException($"There is no method called \"{methodName.Trim()}\"");
        }

        /// <summary>
        /// Called at compile time when a method starts: until <see cref="EndMethodScope"/> is
        /// called, new variables are local to this method.
        /// </summary>
        /// <param name="method">The method being compiled.</param>
        public virtual void BeginMethodScope(Method method)
        {
            compilingMethod = method;
        }

        /// <summary>
        /// Called at compile time by "end method": variables are global again.
        /// </summary>
        public virtual void EndMethodScope()
        {
            compilingMethod = null;
        }

        /// <summary>
        /// Returns the value of a variable as a string, e.g. "50" or "155.0".
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>Its value as text.</returns>
        /// <exception cref="StoredProgramException">Thrown if the variable does not exist, as IStoredProgram requires.</exception>
        public virtual string GetVarValue(string varName)
        {
            if (!VariableExists(varName))
            {
                throw new StoredProgramException($"Variable \"{varName.Trim()}\" does not exist");
            }

            return GetVariable(varName).GetValue().ToString();
        }

        /// <summary>
        /// Returns true if the text is something to work out (not just a literal number).
        /// </summary>
        /// <param name="expression">The text to test.</param>
        /// <returns>True if it is an expression.</returns>
        public virtual bool IsExpression(string expression)
        {
            return !double.TryParse(expression.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        }

        /// <summary>
        /// Works out an expression and returns the result as text, e.g. "2 * radius" gives "100".
        /// </summary>
        /// <param name="Exp">The expression.</param>
        /// <returns>The result as text.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual string EvaluateExpression(string Exp)
        {
            return Evaluate(Exp).ToString();
        }

        /// <summary>
        /// Works out an expression and returns the typed result (int, real, text or true/false).
        /// Each expression is parsed once and the tree is kept, so loops do not parse it again.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual BooseValue Evaluate(string expression)
        {
            return GetParsed(expression).Evaluate(name => GetVariable(name).GetValue());
        }

        /// <summary>
        /// Checks an expression at compile time: it must be correctly written and every
        /// variable it uses must already have been declared. Nothing is worked out.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <exception cref="ExpressionException">Thrown if the expression is badly written.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that has not been declared.</exception>
        public virtual void ValidateExpression(string expression)
        {
            var names = new List<string>();
            GetParsed(expression).CollectVariables(names);
            foreach (string name in names)
            {
                if (!VariableExists(name))
                {
                    throw new VarException($"Variable \"{name}\" has not been declared");
                }
            }
        }

        private ExpressionNode GetParsed(string expression)
        {
            string key = (expression ?? string.Empty).Trim();
            if (!parsedExpressions.TryGetValue(key, out ExpressionNode? node))
            {
                node = ExpressionParser.Parse(key);
                parsedExpressions[key] = node;
            }

            return node;
        }

        /// <summary>
        /// Pushes a block command (if, else, while or for) onto the block stack at compile
        /// time, so the "end" that closes it can find it.
        /// </summary>
        /// <param name="Com">The block command.</param>
        public virtual void Push(ConditionalCommand Com)
        {
            blocks.Push(Com);
        }

        /// <summary>
        /// Takes the innermost open block off the block stack.
        /// </summary>
        /// <returns>The block command.</returns>
        /// <exception cref="StoredProgramException">Thrown if there is no open block, i.e. an end without an if, while or for.</exception>
        public virtual ConditionalCommand Pop()
        {
            if (blocks.Count == 0)
            {
                throw new StoredProgramException("There is no if, while or for to end");
            }

            return blocks.Pop();
        }

        /// <summary>
        /// Returns the innermost open block without taking it off the stack.
        /// </summary>
        /// <returns>The block command, or null if no block is open.</returns>
        public virtual ConditionalCommand? PeekBlock()
        {
            return blocks.Count == 0 ? null : blocks.Peek();
        }

        /// <summary>
        /// The blocks that have been opened but not ended, the first one opened first.
        /// The parser reports each one as a syntax error after the last line.
        /// </summary>
        public IReadOnlyList<ConditionalCommand> OpenBlocks => blocks.Reverse().ToList();

        /// <summary>
        /// Sets the program counter back to the first command and forgets any method calls.
        /// </summary>
        public virtual void ResetProgram()
        {
            PC = 0;
            callFrames.Clear();
        }

        /// <summary>
        /// Returns true if there are commands left to execute.
        /// </summary>
        /// <returns>True if the program counter has not reached the end.</returns>
        public virtual bool Commandsleft()
        {
            return PC < commands.Count;
        }

        /// <summary>
        /// Runs the program from the first command to the end. Commands such as if and while
        /// can change the program counter to jump. If a command fails, the program stops and
        /// a <see cref="StoredProgramException"/> reports the line number and the problem
        /// (a run-time error). The program is also stopped after <see cref="MaxSteps"/>
        /// commands, because it probably has a loop that never ends.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown when a command fails at run time or the program runs too long.</exception>
        public virtual void Run()
        {
            ResetProgram();
            int steps = 0;
            while (Commandsleft())
            {
                Command command = commands[PC];
                steps++;
                if (steps > MaxSteps)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): the program was stopped after {MaxSteps} steps, it may have a loop that never ends");
                }

                PC++;
                try
                {
                    command.Execute();
                }
                catch (BOOSEException e)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): {e.Message}");
                }
            }
        }

        /// <summary>
        /// Removes all commands, variables, methods and open blocks and resets the program counter.
        /// </summary>
        public virtual void Clear()
        {
            commands.Clear();
            variables.Clear();
            parsedExpressions.Clear();
            blocks.Clear();
            methods.Clear();
            compilingMethod = null;
            callFrames.Clear();
            PC = 0;
        }

        /// <summary>
        /// Returns an enumerator over the commands in order.
        /// </summary>
        /// <returns>The enumerator.</returns>
        public IEnumerator<Command> GetEnumerator()
        {
            return commands.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/CommandFactory.cs ---
```csharp
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Makes BOOSE command objects from their names (the Factory design pattern). The
    /// parser only asks for "a command called X" and does not need to know the command classes.
    /// To add commands, extend this class, override <see cref="CreateCommand"/> for the new
    /// names and call base.CreateCommand() for the rest.
    /// </summary>
    public class CommandFactory : ICommandFactory
    {
        /// <summary>
        /// Makes a command from its name. Case and surrounding spaces are ignored.
        /// </summary>
        /// <param name="commandType">The command word, e.g. "moveto".</param>
        /// <returns>A new, blank command object.</returns>
        /// <exception cref="FactoryException">Thrown if there is no such command.</exception>
        public virtual ICommand MakeCommand(string commandType)
        {
            string name = (commandType ?? string.Empty).Trim().ToLowerInvariant();
            Command command = CreateCommand(name)
                ?? throw new FactoryException($"No such command \"{(commandType ?? string.Empty).Trim()}\"");
            command.Name = name;
            return command;
        }

        /// <summary>
        /// Creates the command object for a lower-case command name.
        /// </summary>
        /// <param name="name">The command name in lower case.</param>
        /// <returns>The new command, or null if there is no such command.</returns>
        protected virtual Command? CreateCommand(string name)
        {
            switch (name)
            {
                case "moveto":
                    return new MoveTo();
                case "drawto":
                    return new DrawTo();
                case "circle":
                    return new Circle();
                case "rect":
                    return new Rect();
                case "pen":
                case "pencolour":
                    return new PenColour();
                case "write":
                    return new Write();
                case "int":
                    return new Int();
                case "real":
                    return new Real();
                case "=":
                    return new Assignment();
                case "array":
                    return new Commands.Array();
                case "poke":
                    return new Poke();
                case "peek":
                    return new Peek();
                case "boolean":
                    return new Commands.Boolean();
                case "if":
                    return new If();
                case "else":
                    return new Else();
                case "end":
                    return new End();
                case "while":
                    return new While();
                case "for":
                    return new For();
                case "method":
                    return new Method();
                case "call":
                    return new Call();
                default:
                    return null;
            }
        }
    }
}
```

--- BOOSE.Tests/CallTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for call: running a method, passing values to its parameters and coming back.
    /// </summary>
    [TestClass]
    public sealed class CallTests
    {
        /// <summary>
        /// Lists the radius of every circle drawn, e.g. "10,30".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <returns>The radii, separated by commas.</returns>
        private static string Radii(Canvas canvas)
        {
            return string.Join(",", canvas.Shapes.OfType<CircleShape>().Select(c => c.Radius));
        }

        /// <summary>
        /// A call runs the method's lines and then carries on with the line after the call.
        /// </summary>
        [TestMethod]
        public void Call_RunsMethodLines_ThenComesBack()
        {
            Canvas canvas = TestHelper.Run("method int drawTwo\ncircle 10\ncircle 20\nend method\ncircle 1\ncall drawTwo\ncircle 2");

            Assert.AreEqual("1,10,20,2", Radii(canvas));
        }

        /// <summary>
        /// A method can be called more than once.
        /// </summary>
        [TestMethod]
        public void Call_Twice_RunsMethodTwice()
        {
            Canvas canvas = TestHelper.Run("method int ring\ncircle 5\nend method\ncall ring\ncall ring");

            Assert.AreEqual("5,5", Radii(canvas));
        }

        /// <summary>
        /// The values after the method name are given to its parameters.
        /// </summary>
        [TestMethod]
        public void Call_PassesValuesToParameters()
        {
            Canvas canvas = TestHelper.Run("method int ring int r\ncircle r\nend method\ncall ring 5\ncall ring 7");

            Assert.AreEqual("5,7", Radii(canvas));
        }

        /// <summary>
        /// The values can be expressions using the caller's variables, separated by spaces or by commas.
        /// </summary>
        [TestMethod]
        public void Call_ValuesCanBeExpressions_SeparatedBySpacesOrCommas()
        {
            Canvas canvas = TestHelper.Run(
                "int a = 3\nmethod int m int x, int y\ncircle x * 10 + y\nend method\n" +
                "call m a 4\ncall m 1, a + 2");

            Assert.AreEqual("34,15", Radii(canvas));
        }

        /// <summary>
        /// A real parameter keeps the decimal part; an int parameter cuts it off.
        /// </summary>
        [TestMethod]
        public void Call_RealAndIntParameters_ConvertValues()
        {
            Canvas canvas = TestHelper.Run("method int show real r, int n\nwrite r\nwrite n\nend method\ncall show 2.5, 7.9");

            Assert.AreEqual("2.5|7", string.Join("|", canvas.Shapes.OfType<TextShape>().Select(t => t.Text)));
        }

        /// <summary>
        /// A parameter with the same name as a global variable does not change the global variable.
        /// </summary>
        [TestMethod]
        public void Call_Parameter_DoesNotChangeGlobalWithSameName()
        {
            Canvas canvas = TestHelper.Run("int x = 9\nmethod int m int x\ncircle x\nend method\ncall m 4\ncircle x");

            Assert.AreEqual("4,9", Radii(canvas));
        }

        /// <summary>
        /// Variables declared inside the method work when it runs, and the method can change global variables.
        /// </summary>
        [TestMethod]
        public void Call_LocalAndGlobalVariables_Work()
        {
            Canvas canvas = TestHelper.Run(
                "int total = 1\nmethod int addOne\nint step = 1\ntotal = total + step\nend method\n" +
                "call addOne\ncall addOne\ncircle total");

            Assert.AreEqual("3", Radii(canvas));
        }

        /// <summary>
        /// A method can call another method, and each comes back to the right place.
        /// </summary>
        [TestMethod]
        public void Call_MethodCallingMethod_ComesBackToTheRightPlace()
        {
            Canvas canvas = TestHelper.Run(
                "method int inner\ncircle 2\nend method\n" +
                "method int outer\ncircle 1\ncall inner\ncircle 3\nend method\n" +
                "call outer\ncircle 4");

            Assert.AreEqual("1,2,3,4", Radii(canvas));
        }

        /// <summary>
        /// A method can be called inside a loop, with the loop variable as its value.
        /// </summary>
        [TestMethod]
        public void Call_InsideLoop_RunsEachTime()
        {
            Canvas canvas = TestHelper.Run("method int ring int r\ncircle r\nend method\nfor i = 1 to 3\ncall ring i * 10\nend for");

            Assert.AreEqual("10,20,30", Radii(canvas));
        }

        /// <summary>
        /// Values are split at spaces only where one value ends and the next begins, and commas
        /// or spaces inside brackets or text do not split.
        /// </summary>
        [TestMethod]
        public void SplitArguments_SplitsOnlyBetweenValues()
        {
            Assert.AreEqual("10|15", string.Join("|", Call.SplitArguments("10 15")));
            Assert.AreEqual("i * 10", string.Join("|", Call.SplitArguments("i * 10")));
            Assert.AreEqual("a + 1|(b - 2) * 3|\"x y\"", string.Join("|", Call.SplitArguments("a + 1 (b - 2) * 3 \"x y\"")));
            Assert.AreEqual("\"a, b\"|2 * (3 + 4)", string.Join("|", Call.SplitArguments("\"a, b\", 2 * (3 + 4)")));
            Assert.IsEmpty(Call.SplitArguments(""));
        }

        /// <summary>
        /// After the program finishes, no method call is left open.
        /// </summary>
        [TestMethod]
        public void Call_AfterRun_NoCallsLeftOpen()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram("method int ring\ncircle 5\nend method\ncall ring");
            program.Run();

            Assert.AreEqual(0, program.CallDepth);
            Assert.IsNull(program.CurrentMethod);
        }

        /// <summary>
        /// Calling a method that does not exist, or that is declared after the call, is a syntax error.
        /// </summary>
        [TestMethod]
        public void Call_UnknownMethod_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("call nope"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("call later\nmethod int later\nend method"));

            Assert.Contains("Line 1: There is no method called \"nope\"", e1.Message);
            Assert.Contains("Line 1: There is no method called \"later\"", e2.Message);
        }

        /// <summary>
        /// The wrong number of values, or no method name, is a syntax error.
        /// </summary>
        [TestMethod]
        public void Call_WrongNumberOfValues_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m int a, int b\nend method\ncall m 1"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m\nend method\ncall m 1"));
            ParserException e3 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("call"));

            Assert.Contains("Line 3: \"m\" needs 2 values but 1 was given", e1.Message);
            Assert.Contains("Line 3: \"m\" needs 0 values but 1 was given", e2.Message);
            Assert.Contains("Line 1: call needs a method name", e3.Message);
        }

        /// <summary>
        /// A run-time error inside a method reports the line inside the method.
        /// </summary>
        [TestMethod]
        public void Call_RuntimeErrorInsideMethod_ReportsMethodLine()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("method int m int r\ncircle r\nend method\ncall m 0"));

            Assert.Contains("Runtime error on line 2", e.Message);
        }
    }
}
```

--- BOOSE.Tests/CommandFactoryTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="CommandFactory"/>.
    /// </summary>
    [TestClass]
    public sealed class CommandFactoryTests
    {
        /// <summary>
        /// Asking for a command that is not part of BOOSE throws a FactoryException that names it.
        /// </summary>
        [TestMethod]
        public void MakeCommand_UnknownCommand_ThrowsFactoryException()
        {
            var factory = new CommandFactory();

            FactoryException e = Assert.ThrowsExactly<FactoryException>(() => factory.MakeCommand("xmoveto"));

            Assert.Contains("xmoveto", e.Message);
        }

        /// <summary>
        /// The factory makes the Feature 3 commands (boolean, if, else, end, while, for) and Feature 4 (method, call) and sets their names.
        /// </summary>
        [TestMethod]
        public void MakeCommand_IfsAndLoops_MakesTheRightCommands()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<Commands.Boolean>(factory.MakeCommand("boolean"));
            Assert.IsInstanceOfType<If>(factory.MakeCommand("IF"));
            Assert.IsInstanceOfType<Else>(factory.MakeCommand("else"));
            Assert.IsInstanceOfType<End>(factory.MakeCommand("end"));
            Assert.IsInstanceOfType<While>(factory.MakeCommand("while"));
            Assert.IsInstanceOfType<For>(factory.MakeCommand("for"));
            Assert.IsInstanceOfType<Method>(factory.MakeCommand("method"));
            Assert.IsInstanceOfType<Call>(factory.MakeCommand("call"));
            Assert.AreEqual("while", ((Command)factory.MakeCommand(" While ")).Name);
        }
    }
}
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `Call` extends `CompoundCommand` (Dr Mullier's class tree) but overrides `LinkBlock()` to do nothing, because a call does not open or close a block. `CheckParameters()` takes the first word as the method name, checks the method has already been declared (`MethodExists`), splits the rest into value expressions, checks there is one value per parameter and validates each expression.
- `SplitArguments()` splits at commas if there is a comma outside brackets and text; otherwise it splits at spaces only when the character before is the end of a value (a letter, digit, ".", ")" or a closing quote) and the character after is the start of one. So "10 15" becomes two values and "i * 10" stays one.
- `Call.Execute()` first works out all the values while the caller's variables are still in scope, then pushes a `CallFrame(method, PC)` (PC already points at the line after the call), gives each parameter variable its value with `SetValue()` (so an int parameter cuts off decimals) and jumps to the line after the method's header.
- `StoredProgram.CurrentMethod` now returns the method of the top call frame while a method is running, so `FindVariable()` finds the method's local variables first. `Method.EndReached()` (called by "end method") pops the frame and sets the program counter back to its `ReturnPC`. `ResetProgram()` and `Clear()` empty the call stack.

**Critique (drafted with AI help, checked and edited by me):**
- The AI's first version split the values at every space, which broke any value with spaces in it. Its own test found this, but the fix has a limit: with spaces, `call m x -1` is read as one value (`x - 1`), not two. Commas avoid this.
- The AI changed the agreed plan (parameters moved from part 3 into part 2). It explained why, but the plan I gave in Entry 67 is now out of date.
- Each method has only one copy of each parameter and local variable, so if a method calls itself the inner call overwrites the outer call's values. This is left for part 4, which means part 2 does not yet handle recursion correctly.
- There is no limit on how deep calls can go yet. The 100,000-step limit stops a method that calls itself forever, but the error message talks about loops rather than calls.

**Commit:** Feature 4 part 2: call a method with values for its parameters and return to the caller, with unit tests

---

### Entry 72 – 2026-12-26 14:28 – Branch: `feature4-boose-methods` (no code)

**Prompt:**
```
HERE
```
[Screenshot: unzip of f4_part2.zip (7 files), dotnet build succeeded, dotnet test "total: 146, failed: 0, succeeded: 146"]

**AI response (full):**
````
146 tests passed with no warnings. Next, add the log entries and commit. Run these **one at a time**:
```
cd ~/Desktop/ASEportfolio2026
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should say **70**. Then run this line **only once**:
```
cat ~/Downloads/log_entries_70_71.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should now say **72**.
```
git add --dry-run . | wc -l
```
That should say **8**.

If you got **72** and **8**, commit and push:
```
git add .
```
```
git commit -m "Feature 4 part 2: call a method with values for its parameters and return to the caller, with unit tests"
```
```
git push
```

📸 Send me a screenshot of the terminal.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 73 – 2026-12-26 14:29 – Branch: `feature4-boose-methods`

**Prompt:**
```
HERE
```
[Screenshot: grep 70, cat log_entries_70_71.md, grep 72, git add --dry-run 8, git commit "[feature4-boose-methods c60c321] Feature 4 part 2…" (8 files changed, 1815 insertions, 4 deletions), git push "d351102..c60c321"]

**AI actions:** The AI fetched my repo (read-only) and checked commit c60c321: its parent is d351102, all 12 Feature 4 files so far are identical to its copies, and the log has 72 headings and is byte-for-byte the previous log plus log_entries_70_71.md. It looked at Dr Mullier's 1unrestrictedMethods.png and noticed that his rectangle is drawn much bigger than 55 × 55. It wrote the result variable in `Method`, copied his two 4Methods programs byte for byte (including the byte order mark at the start of each file), wrote `MethodReturnTests` with the example programs copied exactly into the test, unzipped the zip on top of my pushed branch and ran all the tests there (153 passed, no warnings).

**AI response (full):**
````
**Part 2 is on GitHub.** I checked it read-only:
- Commit `c60c321` comes straight after part 1.
- All 12 Feature 4 files so far are identical to mine.
- The log has **72** headings, and it matches exactly.

## Part 3: the method's result + Duncan's example (`f4_part3.zip`, 5 files)

**What it adds:**
- **A method gives back a value through a variable with its own name**, as in Duncan's example:
  ```
  method int testMethod int one, int two
    testMethod = one * two
  end method
  call testMethod 10 15
  write testMethod
  ```
  Declaring the method also declares a **global** `int` (or `real`) variable called `testMethod`, starting at 0. Inside the method, `testMethod = …` sets it, and after the call the rest of the program can use it (`write testMethod`, `circle testMethod + 1`). Each call replaces the previous value.
- **The type matters:** an `int` method cuts off decimals (7 / 2.0 → 3), and a `real` method keeps them (3.5).
- **Error:** a method can't have the same name as a variable that already exists.
- **Duncan's 2 method programs**, unchanged, are in `ExamplePrograms/4Methods`, with a new README row.

**Tests:** 7 new in `MethodReturnTests` (5 for results, and Duncan's 2 examples), **153 in total**. I unzipped it on top of your pushed branch: no warnings, and all 153 pass.

**One thing to know about Duncan's screenshot:** his program ends with `rect global, global`, and `global` is 55, so the rectangle should be 55 × 55. In his screenshot it's much bigger: it goes to about (455, 455), as if his program used the pen position plus 255. The brief says "rect w,h: a rectangle of width and height with the pen's position being the top left", so ours draws a **55 × 55 square**. Everything else (150, and the circle of radius 150) matches. If Duncan asks in the demo, that's the reason.

**The log file** `log_entries_72_73.md` covers your last screenshot and this part.

## On your Mac

**1. Download both files, then run these one at a time:**
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f4_part3.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings** and **total: 153, failed: 0, succeeded: 153**. **If you don't, stop here** and send me a screenshot.

**2. Add the log.** Check the count first:
```
cd ~/Desktop/ASEportfolio2026
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should say **72**. Then run this line **only once**:
```
cat ~/Downloads/log_entries_72_73.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should now say **74**.
```
git add --dry-run . | wc -l
```
That should say **6**: the 5 files from the zip plus the log.

**3. If you got 153, 72, 74 and 6, commit and push:**
```
git add .
```
```
git commit -m "Feature 4 part 3: method results through the method name variable, with unit tests and the 4Methods example programs"
```
```
git push
```

**4. Then test the app:**
```
dotnet run --project 02Assignment2_BOOSE_ProgrammingLanguage/BOOSEApp
```
1. Click **Load...** and go to **02Assignment2_BOOSE_ProgrammingLanguage** → **ExamplePrograms** → **4Methods**.
2. Click **`1unrestrictedMethods.boose`** once, then click **Open**.
3. Click **Run**.

You should see **150** written at (200, 200), a **big circle** around that point, and a **small square** starting there. 📸 Send me a screenshot of the terminal and one of the app. **Then close the BOOSE window.**

[Attached: f4_part3.zip containing the files below]

--- BOOSE/Commands/Method.cs ---
```csharp
using System.Text.RegularExpressions;
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// method type name type param, type param … end method – declares a method, e.g.
    /// method int testMethod int one, int two. The type (int or real) is the type of the value
    /// the method gives back, and the parameters are optional. The value is given back in a
    /// global variable with the method's name (see <see cref="ReturnVariable"/>).
    /// <para>
    /// At compile time the method is added to the program's table of methods, and every variable
    /// declared between "method" and "end method" (including the parameters) is local to the
    /// method. When the program runs and reaches the method, its lines are skipped: they only
    /// run when the method is called with <see cref="Call"/>, and at "end method" the program
    /// goes back to the line after the call.
    /// </para>
    /// </summary>
    public class Method : CompoundCommand
    {
        /// <summary>
        /// Matches "type name" followed by an optional parameter list.
        /// </summary>
        private static readonly Regex HeaderPattern = new Regex(
            @"^(?<type>[A-Za-z]+)\s+(?<name>[A-Za-z_]\w*)(?:\s+(?<params>.+))?$",
            RegexOptions.Compiled);

        private readonly List<Evaluation> parameterVariables = new List<Evaluation>();
        private readonly List<Evaluation> localVariables = new List<Evaluation>();

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Method()
        {
        }

        /// <summary>A method is closed by "end method".</summary>
        public override string BlockType => "method";

        /// <summary>The method's name, e.g. "testMethod".</summary>
        public string MethodName { get; private set; } = string.Empty;

        /// <summary>The type of the value the method gives back: "int" or "real".</summary>
        public string Type { get; private set; } = string.Empty;

        /// <summary>
        /// The global variable with the same name as the method, which holds the value the
        /// method gives back (e.g. testMethod = one * two inside the method, then write testMethod
        /// after the call). It is an <see cref="Int"/> or a <see cref="Real"/> to match <see cref="Type"/>.
        /// </summary>
        public Evaluation? ReturnVariable { get; private set; }

        /// <summary>The parameters in order (each an <see cref="Int"/> or <see cref="Real"/>).</summary>
        public IReadOnlyList<Evaluation> ParameterVariables => parameterVariables;

        /// <summary>
        /// The names of the method's local variables (its parameters and every variable declared
        /// inside it).
        /// </summary>
        public string[] LocalVariables => localVariables.Select(v => v.VarName).ToArray();

        /// <summary>
        /// Records a variable declared inside this method. Called by the program when a
        /// variable is added while this method is being compiled.
        /// </summary>
        /// <param name="variable">The local variable.</param>
        public void AddLocalVariable(Evaluation variable)
        {
            localVariables.Add(variable);
        }

        /// <summary>
        /// Checks that the method is not inside another block, puts it on the block stack,
        /// reads the line ("int testMethod int one, int two"), adds the method to the program,
        /// declares the global variable for its result and declares its parameters as local variables.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if the method is inside an if, loop or another method, or the name is already used by a method.</exception>
        /// <exception cref="CommandException">Thrown if the line is not in the right form.</exception>
        /// <exception cref="VarException">Thrown if the method's name is already a variable, or a parameter name is not allowed or is used twice.</exception>
        protected override void LinkBlock()
        {
            ConditionalCommand? open = Program.PeekBlock();
            if (open != null)
            {
                throw new StoredProgramException($"A method cannot be declared inside the {open.BlockType} on line {open.OpeningLine}");
            }

            Program.Push(this);

            Match match = HeaderPattern.Match(parameterList);
            if (!match.Success)
            {
                throw new CommandException("method must be written like: method int name int a, int b");
            }

            Type = ReadType(match.Groups["type"].Value);
            MethodName = match.Groups["name"].Value;
            CheckVariableName(MethodName);
            Program.AddMethod(this);
            DeclareReturnVariable();

            Program.BeginMethodScope(this);
            if (match.Groups["params"].Success)
            {
                DeclareParameters(match.Groups["params"].Value);
            }
        }

        /// <summary>
        /// Nothing more to check: the whole line was checked in <see cref="LinkBlock"/>.
        /// </summary>
        /// <param name="parameter">Not used.</param>
        public override void CheckParameters(string[] parameter)
        {
        }

        /// <summary>
        /// At compile time, "end method" closes the method: after it, new variables are global again.
        /// </summary>
        /// <param name="closer">The "end method" command.</param>
        public override void Close(ConditionalCommand closer)
        {
            base.Close(closer);
            Program.EndMethodScope();
        }

        /// <summary>
        /// Reached when the program runs into the method's declaration: skips the method's
        /// lines, because they only run when the method is called.
        /// </summary>
        public override void Execute()
        {
            JumpPastEnd();
        }

        /// <summary>
        /// Reached at run time when the method's "end method" is reached: removes the call's
        /// frame and goes back to the line after the call.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if no method call is running.</exception>
        public override void EndReached()
        {
            CallFrame frame = Program.PopCall();
            Program.PC = frame.ReturnPC;
        }

        /// <summary>
        /// Checks that a type is int or real.
        /// </summary>
        /// <param name="type">The type as written.</param>
        /// <returns>The type in lower case.</returns>
        /// <exception cref="CommandException">Thrown if the type is not int or real.</exception>
        private static string ReadType(string type)
        {
            string lower = type.ToLowerInvariant();
            if (lower != "int" && lower != "real")
            {
                throw new CommandException($"The type must be int or real, not \"{type}\"");
            }

            return lower;
        }

        /// <summary>
        /// Declares the global variable that holds the method's result. It is declared before
        /// the method's scope starts, so it is global and can be used after the call.
        /// </summary>
        /// <exception cref="VarException">Thrown if a variable with the method's name already exists.</exception>
        private void DeclareReturnVariable()
        {
            if (Program.VariableDeclaredInScope(MethodName))
            {
                throw new VarException($"\"{MethodName}\" is already a variable, so it cannot also be a method name");
            }

            Evaluation result = Type == "int" ? new Int() : new Real();
            result.VarName = MethodName;
            result.LineNumber = LineNumber;
            result.Set(Program, MethodName);
            Program.AddVariable(result);
            ReturnVariable = result;
        }

        /// <summary>
        /// Declares each parameter ("int one, int two") as a local variable of this method.
        /// </summary>
        /// <param name="text">The parameter list.</param>
        /// <exception cref="CommandException">Thrown if a parameter is not written as "type name".</exception>
        /// <exception cref="VarException">Thrown if a name is not allowed or is used twice.</exception>
        private void DeclareParameters(string text)
        {
            foreach (string item in text.Split(','))
            {
                string[] parts = item.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2)
                {
                    throw new CommandException($"Each parameter must be written as a type and a name, e.g. int one, not \"{item.Trim()}\"");
                }

                string type = ReadType(parts[0]);
                string name = parts[1];
                CheckVariableName(name);
                if (Program.VariableDeclaredInScope(name))
                {
                    throw new VarException($"The parameter \"{name}\" is used twice");
                }

                Evaluation parameter = type == "int" ? new Int() : new Real();
                parameter.VarName = name;
                parameter.LineNumber = LineNumber;
                parameter.Set(Program, name);
                Program.AddVariable(parameter);
                parameterVariables.Add(parameter);
            }
        }
    }
}
```

--- BOOSE.Tests/MethodReturnTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the value a method gives back (the global variable with the method's name),
    /// and Dr Mullier's 4Methods example programs (copied exactly, including the byte order mark).
    /// </summary>
    [TestClass]
    public sealed class MethodReturnTests
    {
        /// <summary>The example program 4Methods/1restrictedMethods.boose (only a comment).</summary>
        private const string RestrictedMethods =
            "\uFEFF*restricted version does not have methods.";

        /// <summary>The example program 4Methods/1unrestrictedMethods.boose.</summary>
        private const string UnrestrictedMethods =
            "\uFEFFmethod int testMethod int one, int two\r\n" +
            "  testMethod = one * two\r\n" +
            "end method\r\n" +
            "int global = 55\r\n" +
            "call testMethod 10 15\r\n" +
            "moveto 200,200\r\n" +
            "write testMethod\r\n" +
            "circle testMethod\r\n" +
            "rect global, global";

        /// <summary>
        /// Returns the text of every TextShape drawn, separated by "|".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <returns>The texts.</returns>
        private static string Texts(Canvas canvas)
        {
            return string.Join("|", canvas.Shapes.OfType<TextShape>().Select(t => t.Text));
        }

        /// <summary>
        /// Declaring a method also declares a global variable with the method's name and type, starting at 0.
        /// </summary>
        [TestMethod]
        public void Method_DeclaresGlobalResultVariable()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram("method int count\nend method\nmethod real area\nend method");

            Assert.IsInstanceOfType<Int>(program.GetVariable("count"));
            Assert.IsInstanceOfType<Real>(program.GetVariable("area"));
            Assert.AreSame(program.GetVariable("count"), program.GetMethod("count").ReturnVariable);
            Assert.AreEqual("0", program.GetVarValue("count"));
        }

        /// <summary>
        /// The method sets its result by assigning to its own name, and the caller can use it in expressions.
        /// </summary>
        [TestMethod]
        public void Method_Result_CanBeUsedAfterTheCall()
        {
            Canvas canvas = TestHelper.Run("method int square int n\nsquare = n * n\nend method\ncall square 4\ncircle square + 1\nwrite square");

            Assert.AreEqual(17, ((CircleShape)canvas.Shapes[0]).Radius);
            Assert.AreEqual("16", Texts(canvas));
        }

        /// <summary>
        /// A real method keeps decimals in its result; an int method cuts them off.
        /// </summary>
        [TestMethod]
        public void Method_ResultType_ConvertsValue()
        {
            Canvas canvas = TestHelper.Run(
                "method real halfR int n\nhalfR = n / 2.0\nend method\n" +
                "method int halfI int n\nhalfI = n / 2.0\nend method\n" +
                "call halfR 7\ncall halfI 7\nwrite halfR\nwrite halfI");

            Assert.AreEqual("3.5|3", Texts(canvas));
        }

        /// <summary>
        /// Each call replaces the previous result.
        /// </summary>
        [TestMethod]
        public void Method_EachCall_ReplacesResult()
        {
            Canvas canvas = TestHelper.Run("method int double int n\ndouble = n * 2\nend method\ncall double 3\nwrite double\ncall double 10\nwrite double");

            Assert.AreEqual("6|20", Texts(canvas));
        }

        /// <summary>
        /// A method cannot have the same name as a variable that already exists.
        /// </summary>
        [TestMethod]
        public void Method_NameUsedByVariable_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int area = 1\nmethod int area\nend method"));

            Assert.Contains("Line 2: \"area\" is already a variable, so it cannot also be a method name", e.Message);
        }

        /// <summary>
        /// 1restrictedMethods is only a comment, so it runs and draws nothing.
        /// </summary>
        [TestMethod]
        public void RestrictedMethods_RunsAndDrawsNothing()
        {
            Canvas canvas = TestHelper.Run(RestrictedMethods);

            Assert.IsEmpty(canvas.Shapes);
        }

        /// <summary>
        /// 1unrestrictedMethods: testMethod 10 15 gives 150, so it writes "150" and draws a circle of
        /// radius 150 at (200,200), then a 55 by 55 square using the global variable.
        /// </summary>
        [TestMethod]
        public void UnrestrictedMethods_WritesAndDrawsTheResult()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedMethods);

            Assert.HasCount(3, canvas.Shapes);
            Assert.AreEqual("150", ((TextShape)canvas.Shapes[0]).Text);
            Assert.AreEqual(200, ((TextShape)canvas.Shapes[0]).X);
            Assert.AreEqual(new CircleShape(200, 200, 150, false, Colour.Black), canvas.Shapes[1]);
            Assert.AreEqual(new RectShape(200, 200, 55, 55, false, Colour.Black), canvas.Shapes[2]);
        }
    }
}
```

--- ExamplePrograms/README.md ---
```markdown
# BOOSE example programs

These are Dr Duncan Mullier's example BOOSE programs, copied unchanged from
https://github.com/dmullier/BOOSE-Docs (folder `BOOSEexamplePrograms`), so they can be opened with the
**Load...** button in BOOSEApp. More folders are added with each feature.

| Folder | Feature |
|---|---|
| `1BasicDrawing` | Feature 1 – basic drawing commands |
| `2Variables` | Feature 2 – int, real and array variables |
| `3IfsAndLoops` | Feature 3 – if/else, while and for loops |
| `4Methods` | Feature 4 – methods (method, call, parameters and return value) |
```

--- ExamplePrograms/4Methods/1restrictedMethods.boose ---
```text
*restricted version does not have methods.
```

--- ExamplePrograms/4Methods/1unrestrictedMethods.boose ---
```text
method int testMethod int one, int two
  testMethod = one * two
end method
int global = 55
call testMethod 10 15
moveto 200,200
write testMethod
circle testMethod
rect global, global
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `Method.DeclareReturnVariable()` makes an `Int` or `Real` (matching the method's type) with the method's name and adds it to the program. It is called in `LinkBlock()` before `BeginMethodScope()`, so the variable is global, not local: inside the method `testMethod = one * two` finds it (there is no local variable with that name), and after the call `write testMethod` finds it too.
- Because the result is an ordinary `Int` or `Real`, the existing `Assignment` and `SetValue()` code does the conversion: an int method cuts off decimals and a real method keeps them. No new command was needed for "return".
- If a variable with the method's name already exists in that scope, `VarException` is thrown, so the method and an existing variable cannot get mixed up.
- `UnrestrictedMethods_WritesAndDrawsTheResult` runs Dr Mullier's program exactly as written (with its byte order mark and Windows line endings) and checks the three shapes: the text "150" at (200,200), a circle of radius 150 and a 55 × 55 rectangle.

**Critique (drafted with AI help, checked and edited by me):**
- Using a global variable for the result follows Dr Mullier's example, but it means a method's result can be changed by any other code, and if a method calls itself the inner call's result overwrites the outer one. There is no real "return" that stops the method early.
- The AI kept the 55 × 55 rectangle from the written brief instead of copying Dr Mullier's screenshot, where the rectangle is much bigger. I think this is right, but the example and the brief disagree, and the test only checks the brief's version.
- The test checks the default pen colour as black; Dr Mullier's screenshot is red (as already noted in Entry 39), so the drawing does not look exactly the same as his.
- Declaring the result variable makes the method's name a global variable name, so a later `int testMethod` is a syntax error ("already been declared"). That is sensible, but the error message does not say that the name belongs to a method.

**Commit:** Feature 4 part 3: method results through the method name variable, with unit tests and the 4Methods example programs

---

### Entry 74 – 2026-12-26 14:35 – Branch: `feature4-boose-methods`

**Prompt:**
```
HERE
```
[Screenshot: 1unrestrictedMethods.boose loaded and run – "150" written at (200,200), a black circle of radius 150 around it and a small square starting there; message "Program ran successfully: 9 commands, 3 shapes drawn." The VS Code status bar showed the branch with no unsaved changes; I did not send the terminal screenshot]

**AI actions:** Because the terminal screenshot was missing, the AI fetched my repo (read-only) to check part 3 instead: commit 64acf1f (parent c60c321), all 16 Feature 4 files identical to its copies, and the log with 74 headings, byte-for-byte the previous log plus log_entries_72_73.md. It wrote part 4: `CallFrame` now holds the values of the method's local variables before the call, `Call.Execute()` saves them and checks a call limit, and `Method.EndReached()` restores them. It added my own extra example, extraRecursion.boose (clearly marked as not Dr Mullier's), and `RecursionTests`. It unzipped the zip on top of my pushed branch and ran all the tests there (161 passed, no warnings), and the app code still compiled.

**AI response (full):**
````
**The app test passed:** **150** written at (200, 200), the big circle of radius 150, and the 55 × 55 square, which is the brief's version of `rect global, global`. "9 commands, 3 shapes" is right too.

**Part 3 is on GitHub as well.** I checked it read-only:
- Commit `64acf1f` comes straight after part 2.
- All 16 Feature 4 files so far are identical to mine.
- The log has **74** headings, and it matches exactly.

## Part 4: methods that call themselves (`f4_part4.zip`, 7 files)

**The problem it fixes:** each method has one copy of each parameter and local variable. If a method calls itself, the inner call overwrote the outer call's values, so recursion gave wrong answers.

**What it adds:**
- **Each call saves the method's local variables** (its parameters and anything declared inside it) in its call frame before giving the parameters new values. At `end method` they're put back, so after an inner call returns the outer call has its own values again.
- **The result is not put back:** the global result variable (e.g. `fact`) passes the inner call's answer up to the outer call. That's how factorial works:
  ```
  method int fact int n
    if n <= 1
      fact = 1
    else
      call fact n - 1
      fact = n * fact
    end if
  end method
  call fact 5
  write fact
  ```
  This writes **120**.
- **Call limit:** at most **1000** calls inside calls. A method that calls itself forever is stopped with a clear runtime error ("… may be calling itself forever") instead of running until the step limit.
- **An extra example of my own**, `ExamplePrograms/4Methods/extraRecursion.boose`, clearly marked as *not* one of Duncan's. It draws 10 blue rings with a method that calls itself and writes **6! = 720** in red. It's useful for your demo video.

**Tests:** 8 new in `RecursionTests`, **161 in total**. I unzipped it on top of your pushed branch: no warnings, and all 161 pass.

**The log file** `log_entries_74.md` covers your last screenshot and this part.

## On your Mac

**1. Download both files, then run these one at a time:**
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f4_part4.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings** and **total: 161, failed: 0, succeeded: 161**. **If you don't, stop here** and send me a screenshot.

**2. Add the log.** Check the count first:
```
cd ~/Desktop/ASEportfolio2026
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should say **74**. Then run this line **only once**:
```
cat ~/Downloads/log_entries_74.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should now say **75**.
```
git add --dry-run . | wc -l
```
That should say **8**: the 7 files from the zip plus the log.

**3. If you got 161, 74, 75 and 8, commit and push:**
```
git add .
```
```
git commit -m "Feature 4 part 4: recursion (save and restore local variables on each call) and a call limit, with unit tests and an extra example"
```
```
git push
```

**4. Then test the app:**
```
dotnet run --project 02Assignment2_BOOSE_ProgrammingLanguage/BOOSEApp
```
Click **Load...** → **4Methods** → **`extraRecursion.boose`** → **Open** → **Run**. You should see **10 blue rings** in the middle and **6! = 720** in red at the top left.

📸 Send me a screenshot of the terminal and one of the app. **Then close the BOOSE window.**

[Attached: f4_part4.zip containing the files below]

--- BOOSE/BOOSEarchitecture/CallFrame.cs ---
```csharp
using BOOSE.Commands;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// One method call that has not returned yet: the method that is running, the program
    /// counter to go back to when it reaches "end method", and the values its local variables
    /// had before the call. Those values are put back when the call returns, so if a method
    /// calls itself, the outer call's parameters and local variables are not lost.
    /// </summary>
    /// <param name="Method">The method that was called.</param>
    /// <param name="ReturnPC">The index of the command to run after the method finishes (the line after the call).</param>
    /// <param name="SavedValues">Each local variable of the method and the value it had before the call.</param>
    public sealed record CallFrame(Method Method, int ReturnPC, IReadOnlyDictionary<Evaluation, object> SavedValues)
    {
        /// <summary>
        /// Creates a frame with no saved values.
        /// </summary>
        /// <param name="method">The method that was called.</param>
        /// <param name="returnPC">The index of the command to run after the method finishes.</param>
        public CallFrame(Method method, int returnPC)
            : this(method, returnPC, new Dictionary<Evaluation, object>())
        {
        }

        /// <summary>
        /// Puts every saved local variable back to the value it had before the call.
        /// </summary>
        public void RestoreValues()
        {
            foreach (KeyValuePair<Evaluation, object> saved in SavedValues)
            {
                saved.Key.Value = saved.Value;
            }
        }
    }
}
```

--- BOOSE/BOOSEarchitecture/StoredProgram.cs ---
```csharp
using System.Collections;
using System.Globalization;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// A compiled BOOSE program: the list of <see cref="Command"/> objects made by the
    /// <see cref="Parser"/>, a program counter (PC) pointing at the next command, the
    /// program's variables, and the canvas it draws on. <see cref="Run"/> executes the commands.
    /// </summary>
    public class StoredProgram : IStoredProgram, IEnumerable<Command>
    {
        private readonly List<Command> commands = new List<Command>();
        private readonly Dictionary<string, Evaluation> variables = new Dictionary<string, Evaluation>();
        private readonly Dictionary<string, ExpressionNode> parsedExpressions = new Dictionary<string, ExpressionNode>();
        private readonly Stack<ConditionalCommand> blocks = new Stack<ConditionalCommand>();
        private readonly Dictionary<string, Method> methods = new Dictionary<string, Method>();
        private Method? compilingMethod;
        private readonly Stack<CallFrame> callFrames = new Stack<CallFrame>();

        /// <summary>
        /// Creates an empty program that draws on the given canvas.
        /// </summary>
        /// <param name="canvas">The canvas the program's drawing commands use.</param>
        /// <exception cref="ArgumentNullException">Thrown if canvas is null.</exception>
        public StoredProgram(ICanvas canvas)
        {
            Canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>The canvas the program draws on.</summary>
        public ICanvas Canvas { get; }

        /// <summary>Program counter: the index of the next command to execute.</summary>
        public virtual int PC { get; set; }

        /// <summary>
        /// The most commands <see cref="Run"/> will carry out before it stops the program,
        /// so a loop that never ends cannot freeze the app. 100,000 by default.
        /// </summary>
        public int MaxSteps { get; set; } = 100_000;

        /// <summary>Number of commands in the program.</summary>
        public int Count => commands.Count;

        /// <summary>
        /// Gets the command at the given index.
        /// </summary>
        /// <param name="index">Index from 0.</param>
        /// <returns>The command.</returns>
        public Command this[int index] => commands[index];

        /// <summary>
        /// Adds a command to the end of the program.
        /// </summary>
        /// <param name="C">The command to add.</param>
        /// <returns>The index at which it was added.</returns>
        public virtual int Add(Command C)
        {
            commands.Add(C);
            return commands.Count - 1;
        }

        /// <summary>
        /// The method whose lines are being compiled or run, or null outside any method.
        /// Variables declared while it is set are local to that method.
        /// </summary>
        public virtual Method? CurrentMethod => callFrames.Count > 0 ? callFrames.Peek().Method : compilingMethod;

        /// <summary>
        /// The most method calls that can be running at once (calls inside calls). A method
        /// that calls itself forever is stopped with a run-time error when it reaches this. 1000 by default.
        /// </summary>
        public int MaxCallDepth { get; set; } = 1000;

        /// <summary>
        /// The number of method calls that have not returned yet (0 outside any method).
        /// </summary>
        public int CallDepth => callFrames.Count;

        /// <summary>
        /// Called at run time by a <see cref="Call"/>: remembers which method is running and
        /// where to go back to. While the frame is on the stack, variable names are looked up
        /// in that method's local variables first.
        /// </summary>
        /// <param name="frame">The method being called and the program counter to return to.</param>
        public virtual void PushCall(CallFrame frame)
        {
            callFrames.Push(frame);
        }

        /// <summary>
        /// Called at run time when a method reaches "end method": removes its frame.
        /// </summary>
        /// <returns>The frame, which holds the program counter to return to.</returns>
        /// <exception cref="StoredProgramException">Thrown if no method is running.</exception>
        public virtual CallFrame PopCall()
        {
            if (callFrames.Count == 0)
            {
                throw new StoredProgramException("end method was reached but no method was called");
            }

            return callFrames.Pop();
        }

        /// <summary>
        /// Adds (or replaces) a variable. Inside a method the variable is local: it is stored
        /// under "methodName.variableName", so it does not clash with a global variable or with
        /// a variable of another method, and the method records it in its local variables.
        /// </summary>
        /// <param name="Variable">The variable to add.</param>
        public virtual void AddVariable(Evaluation Variable)
        {
            Method? method = CurrentMethod;
            if (method == null)
            {
                variables[Variable.VarName] = Variable;
                return;
            }

            variables[LocalKey(method, Variable.VarName)] = Variable;
            method.AddLocalVariable(Variable);
        }

        /// <summary>
        /// Returns true if a variable with this name can be used here: a local variable of the
        /// current method, or a global variable.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool VariableExists(string varName)
        {
            return FindVariable(varName.Trim()) != null;
        }

        /// <summary>
        /// Returns true if a variable with this name has been declared in the current scope
        /// only (inside the current method, or globally outside methods). Used to stop the
        /// same name being declared twice, while still letting a method have a local variable
        /// with the same name as a global one.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it is already declared in this scope.</returns>
        public virtual bool VariableDeclaredInScope(string varName)
        {
            Method? method = CurrentMethod;
            string name = varName.Trim();
            return variables.ContainsKey(method == null ? name : LocalKey(method, name));
        }

        /// <summary>
        /// Returns the variable (the Int, Real or array command that declared it) with this name.
        /// A local variable of the current method is found before a global one.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>The variable.</returns>
        /// <exception cref="VarException">Thrown if the variable does not exist.</exception>
        public virtual Evaluation GetVariable(string varName)
        {
            return FindVariable(varName.Trim()) ?? throw new VarException($"Variable \"{varName.Trim()}\" does not exist");
        }

        private Evaluation? FindVariable(string name)
        {
            Method? method = CurrentMethod;
            if (method != null && variables.TryGetValue(LocalKey(method, name), out Evaluation? local))
            {
                return local;
            }

            return variables.TryGetValue(name, out Evaluation? global) ? global : null;
        }

        private static string LocalKey(Method method, string name) => method.MethodName + "." + name;

        /// <summary>
        /// Adds a method to the program's table of methods so a call can find it.
        /// </summary>
        /// <param name="M">The method.</param>
        /// <exception cref="StoredProgramException">Thrown if a method with this name already exists.</exception>
        public virtual void AddMethod(Method M)
        {
            if (methods.ContainsKey(M.MethodName))
            {
                throw new StoredProgramException($"A method called \"{M.MethodName}\" has already been declared");
            }

            methods[M.MethodName] = M;
        }

        /// <summary>
        /// Returns true if a method with this name has been declared.
        /// </summary>
        /// <param name="methodName">The method's name.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool MethodExists(string methodName)
        {
            return methods.ContainsKey(methodName.Trim());
        }

        /// <summary>
        /// Returns the method with this name.
        /// </summary>
        /// <param name="methodName">The method's name.</param>
        /// <returns>The method.</returns>
        /// <exception cref="StoredProgramException">Thrown if there is no such method.</exception>
        public virtual Method GetMethod(string methodName)
        {
            return methods.TryGetValue(methodName.Trim(), out Method? method)
                ? method
                : throw new StoredProgramException($"There is no method called \"{methodName.Trim()}\"");
        }

        /// <summary>
        /// Called at compile time when a method starts: until <see cref="EndMethodScope"/> is
        /// called, new variables are local to this method.
        /// </summary>
        /// <param name="method">The method being compiled.</param>
        public virtual void BeginMethodScope(Method method)
        {
            compilingMethod = method;
        }

        /// <summary>
        /// Called at compile time by "end method": variables are global again.
        /// </summary>
        public virtual void EndMethodScope()
        {
            compilingMethod = null;
        }

        /// <summary>
        /// Returns the value of a variable as a string, e.g. "50" or "155.0".
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>Its value as text.</returns>
        /// <exception cref="StoredProgramException">Thrown if the variable does not exist, as IStoredProgram requires.</exception>
        public virtual string GetVarValue(string varName)
        {
            if (!VariableExists(varName))
            {
                throw new StoredProgramException($"Variable \"{varName.Trim()}\" does not exist");
            }

            return GetVariable(varName).GetValue().ToString();
        }

        /// <summary>
        /// Returns true if the text is something to work out (not just a literal number).
        /// </summary>
        /// <param name="expression">The text to test.</param>
        /// <returns>True if it is an expression.</returns>
        public virtual bool IsExpression(string expression)
        {
            return !double.TryParse(expression.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        }

        /// <summary>
        /// Works out an expression and returns the result as text, e.g. "2 * radius" gives "100".
        /// </summary>
        /// <param name="Exp">The expression.</param>
        /// <returns>The result as text.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual string EvaluateExpression(string Exp)
        {
            return Evaluate(Exp).ToString();
        }

        /// <summary>
        /// Works out an expression and returns the typed result (int, real, text or true/false).
        /// Each expression is parsed once and the tree is kept, so loops do not parse it again.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual BooseValue Evaluate(string expression)
        {
            return GetParsed(expression).Evaluate(name => GetVariable(name).GetValue());
        }

        /// <summary>
        /// Checks an expression at compile time: it must be correctly written and every
        /// variable it uses must already have been declared. Nothing is worked out.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <exception cref="ExpressionException">Thrown if the expression is badly written.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that has not been declared.</exception>
        public virtual void ValidateExpression(string expression)
        {
            var names = new List<string>();
            GetParsed(expression).CollectVariables(names);
            foreach (string name in names)
            {
                if (!VariableExists(name))
                {
                    throw new VarException($"Variable \"{name}\" has not been declared");
                }
            }
        }

        private ExpressionNode GetParsed(string expression)
        {
            string key = (expression ?? string.Empty).Trim();
            if (!parsedExpressions.TryGetValue(key, out ExpressionNode? node))
            {
                node = ExpressionParser.Parse(key);
                parsedExpressions[key] = node;
            }

            return node;
        }

        /// <summary>
        /// Pushes a block command (if, else, while or for) onto the block stack at compile
        /// time, so the "end" that closes it can find it.
        /// </summary>
        /// <param name="Com">The block command.</param>
        public virtual void Push(ConditionalCommand Com)
        {
            blocks.Push(Com);
        }

        /// <summary>
        /// Takes the innermost open block off the block stack.
        /// </summary>
        /// <returns>The block command.</returns>
        /// <exception cref="StoredProgramException">Thrown if there is no open block, i.e. an end without an if, while or for.</exception>
        public virtual ConditionalCommand Pop()
        {
            if (blocks.Count == 0)
            {
                throw new StoredProgramException("There is no if, while or for to end");
            }

            return blocks.Pop();
        }

        /// <summary>
        /// Returns the innermost open block without taking it off the stack.
        /// </summary>
        /// <returns>The block command, or null if no block is open.</returns>
        public virtual ConditionalCommand? PeekBlock()
        {
            return blocks.Count == 0 ? null : blocks.Peek();
        }

        /// <summary>
        /// The blocks that have been opened but not ended, the first one opened first.
        /// The parser reports each one as a syntax error after the last line.
        /// </summary>
        public IReadOnlyList<ConditionalCommand> OpenBlocks => blocks.Reverse().ToList();

        /// <summary>
        /// Sets the program counter back to the first command and forgets any method calls.
        /// </summary>
        public virtual void ResetProgram()
        {
            PC = 0;
            callFrames.Clear();
        }

        /// <summary>
        /// Returns true if there are commands left to execute.
        /// </summary>
        /// <returns>True if the program counter has not reached the end.</returns>
        public virtual bool Commandsleft()
        {
            return PC < commands.Count;
        }

        /// <summary>
        /// Runs the program from the first command to the end. Commands such as if and while
        /// can change the program counter to jump. If a command fails, the program stops and
        /// a <see cref="StoredProgramException"/> reports the line number and the problem
        /// (a run-time error). The program is also stopped after <see cref="MaxSteps"/>
        /// commands, because it probably has a loop that never ends.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown when a command fails at run time or the program runs too long.</exception>
        public virtual void Run()
        {
            ResetProgram();
            int steps = 0;
            while (Commandsleft())
            {
                Command command = commands[PC];
                steps++;
                if (steps > MaxSteps)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): the program was stopped after {MaxSteps} steps, it may have a loop that never ends");
                }

                PC++;
                try
                {
                    command.Execute();
                }
                catch (BOOSEException e)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): {e.Message}");
                }
            }
        }

        /// <summary>
        /// Removes all commands, variables, methods and open blocks and resets the program counter.
        /// </summary>
        public virtual void Clear()
        {
            commands.Clear();
            variables.Clear();
            parsedExpressions.Clear();
            blocks.Clear();
            methods.Clear();
            compilingMethod = null;
            callFrames.Clear();
            PC = 0;
        }

        /// <summary>
        /// Returns an enumerator over the commands in order.
        /// </summary>
        /// <returns>The enumerator.</returns>
        public IEnumerator<Command> GetEnumerator()
        {
            return commands.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
```

--- BOOSE/Commands/Call.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// call name value value … – runs a method that was declared earlier, e.g. call testMethod 10 15.
    /// The values (which can be expressions) are separated by spaces, or by commas, and there
    /// must be one for each of the method's parameters (see <see cref="SplitArguments"/>). When the method reaches "end method",
    /// the program carries on with the line after the call.
    /// </summary>
    public sealed class Call : CompoundCommand
    {
        private string[] argumentExpressions = System.Array.Empty<string>();

        /// <summary>
        /// Blank constructor for the <see cref="CommandFactory"/>.
        /// </summary>
        public Call()
        {
        }

        /// <summary>A call is not a block, so this is never used by "end".</summary>
        public override string BlockType => "call";

        /// <summary>The method this call runs, found at compile time.</summary>
        public Method? Target { get; private set; }

        /// <summary>The expressions for the values passed to the method's parameters.</summary>
        public IReadOnlyList<string> ArgumentExpressions => argumentExpressions;

        /// <summary>
        /// A call does not start or end a block, so it is not put on the block stack.
        /// </summary>
        protected override void LinkBlock()
        {
        }

        /// <summary>
        /// Finds the method (it must already have been declared), splits the values and checks
        /// there is one value for each parameter and that each value is a correct expression.
        /// </summary>
        /// <param name="parameter">The text after "call" as one item.</param>
        /// <exception cref="CommandException">Thrown if there is no method name or the number of values is wrong.</exception>
        /// <exception cref="StoredProgramException">Thrown if there is no method with that name.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            if (text.Length == 0)
            {
                throw new CommandException("call needs a method name, e.g. call testMethod 10 15");
            }

            int space = text.IndexOfAny(new[] { ' ', '\t' });
            string name = space < 0 ? text : text.Substring(0, space);
            string rest = space < 0 ? string.Empty : text.Substring(space + 1).Trim();

            if (!Program.MethodExists(name))
            {
                throw new StoredProgramException($"There is no method called \"{name}\" (a method must be declared before it is called)");
            }

            Target = Program.GetMethod(name);
            argumentExpressions = SplitArguments(rest);

            int needed = Target.ParameterVariables.Count;
            if (argumentExpressions.Length != needed)
            {
                string values = needed == 1 ? "1 value" : $"{needed} values";
                string given = argumentExpressions.Length == 1 ? "1 was given" : $"{argumentExpressions.Length} were given";
                throw new CommandException($"\"{name}\" needs {values} but {given}");
            }

            foreach (string argument in argumentExpressions)
            {
                Program.ValidateExpression(argument);
            }
        }

        /// <summary>
        /// Works out the values (using the caller's variables), saves the current values of the
        /// method's local variables and remembers where to come back to, gives each parameter
        /// its value and jumps to the first line inside the method. Saving the values means a
        /// method can call itself (recursion) without losing the outer call's values.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if there are already <see cref="StoredProgram.MaxCallDepth"/> calls that have not returned.</exception>
        public override void Execute()
        {
            if (Program.CallDepth >= Program.MaxCallDepth)
            {
                throw new StoredProgramException($"There are more than {Program.MaxCallDepth} calls inside calls, so \"{Target!.MethodName}\" may be calling itself forever");
            }

            BooseValue[] values = argumentExpressions.Select(a => Program.Evaluate(a)).ToArray();
            var saved = Target!.LocalVariableObjects.ToDictionary(v => v, v => v.Value);
            Program.PushCall(new CallFrame(Target!, Program.PC, saved));
            for (int i = 0; i < values.Length; i++)
            {
                Target!.ParameterVariables[i].SetValue(values[i]);
            }

            Program.PC = Target!.Position + 1;
        }

        /// <summary>
        /// Splits the values. If there are commas, the values are split at the commas.
        /// Otherwise they are split at spaces, but only where one value clearly ends and the
        /// next begins (a name, number, text or ")" followed by a name, number, text or "("), so
        /// "call m 10 15" gives two values but "call m i * 10" gives one. Commas and spaces
        /// inside brackets or text do not split.
        /// </summary>
        /// <param name="text">The text after the method name.</param>
        /// <returns>The value expressions (empty if there are none).</returns>
        public static string[] SplitArguments(string text)
        {
            var values = new List<string>();
            var current = new System.Text.StringBuilder();
            bool useCommas = HasTopLevelComma(text);
            int depth = 0;
            bool inText = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '"')
                {
                    inText = !inText;
                }
                else if (!inText && c == '(')
                {
                    depth++;
                }
                else if (!inText && c == ')')
                {
                    depth--;
                }

                bool split = false;
                if (!inText && depth == 0)
                {
                    if (useCommas)
                    {
                        split = c == ',';
                    }
                    else if (char.IsWhiteSpace(c))
                    {
                        int next = i;
                        while (next < text.Length && char.IsWhiteSpace(text[next]))
                        {
                            next++;
                        }

                        string sofar = current.ToString().TrimEnd();
                        split = sofar.Length > 0 && next < text.Length && EndsValue(sofar[sofar.Length - 1]) && StartsValue(text[next]);
                    }
                }

                if (split)
                {
                    values.Add(current.ToString().Trim());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            if (current.ToString().Trim().Length > 0 || values.Count > 0)
            {
                values.Add(current.ToString().Trim());
            }

            return values.ToArray();
        }

        private static bool HasTopLevelComma(string text)
        {
            int depth = 0;
            bool inText = false;
            foreach (char c in text)
            {
                if (c == '"')
                {
                    inText = !inText;
                }
                else if (!inText && c == '(')
                {
                    depth++;
                }
                else if (!inText && c == ')')
                {
                    depth--;
                }
                else if (!inText && depth == 0 && c == ',')
                {
                    return true;
                }
            }

            return false;
        }

        private static bool EndsValue(char c) => char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == ')' || c == '"';

        private static bool StartsValue(char c) => char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == '(' || c == '"';
    }
}
```

--- BOOSE/Commands/Method.cs ---
```csharp
using System.Text.RegularExpressions;
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// method type name type param, type param … end method – declares a method, e.g.
    /// method int testMethod int one, int two. The type (int or real) is the type of the value
    /// the method gives back, and the parameters are optional. The value is given back in a
    /// global variable with the method's name (see <see cref="ReturnVariable"/>).
    /// <para>
    /// At compile time the method is added to the program's table of methods, and every variable
    /// declared between "method" and "end method" (including the parameters) is local to the
    /// method. When the program runs and reaches the method, its lines are skipped: they only
    /// run when the method is called with <see cref="Call"/>, and at "end method" the program
    /// goes back to the line after the call.
    /// </para>
    /// </summary>
    public class Method : CompoundCommand
    {
        /// <summary>
        /// Matches "type name" followed by an optional parameter list.
        /// </summary>
        private static readonly Regex HeaderPattern = new Regex(
            @"^(?<type>[A-Za-z]+)\s+(?<name>[A-Za-z_]\w*)(?:\s+(?<params>.+))?$",
            RegexOptions.Compiled);

        private readonly List<Evaluation> parameterVariables = new List<Evaluation>();
        private readonly List<Evaluation> localVariables = new List<Evaluation>();

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Method()
        {
        }

        /// <summary>A method is closed by "end method".</summary>
        public override string BlockType => "method";

        /// <summary>The method's name, e.g. "testMethod".</summary>
        public string MethodName { get; private set; } = string.Empty;

        /// <summary>The type of the value the method gives back: "int" or "real".</summary>
        public string Type { get; private set; } = string.Empty;

        /// <summary>
        /// The global variable with the same name as the method, which holds the value the
        /// method gives back (e.g. testMethod = one * two inside the method, then write testMethod
        /// after the call). It is an <see cref="Int"/> or a <see cref="Real"/> to match <see cref="Type"/>.
        /// </summary>
        public Evaluation? ReturnVariable { get; private set; }

        /// <summary>The parameters in order (each an <see cref="Int"/> or <see cref="Real"/>).</summary>
        public IReadOnlyList<Evaluation> ParameterVariables => parameterVariables;

        /// <summary>
        /// The names of the method's local variables (its parameters and every variable declared
        /// inside it).
        /// </summary>
        public string[] LocalVariables => localVariables.Select(v => v.VarName).ToArray();

        /// <summary>
        /// The method's local variable objects (its parameters and every variable declared inside it),
        /// so a call can save and restore their values.
        /// </summary>
        public IReadOnlyList<Evaluation> LocalVariableObjects => localVariables;

        /// <summary>
        /// Records a variable declared inside this method. Called by the program when a
        /// variable is added while this method is being compiled.
        /// </summary>
        /// <param name="variable">The local variable.</param>
        public void AddLocalVariable(Evaluation variable)
        {
            localVariables.Add(variable);
        }

        /// <summary>
        /// Checks that the method is not inside another block, puts it on the block stack,
        /// reads the line ("int testMethod int one, int two"), adds the method to the program,
        /// declares the global variable for its result and declares its parameters as local variables.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if the method is inside an if, loop or another method, or the name is already used by a method.</exception>
        /// <exception cref="CommandException">Thrown if the line is not in the right form.</exception>
        /// <exception cref="VarException">Thrown if the method's name is already a variable, or a parameter name is not allowed or is used twice.</exception>
        protected override void LinkBlock()
        {
            ConditionalCommand? open = Program.PeekBlock();
            if (open != null)
            {
                throw new StoredProgramException($"A method cannot be declared inside the {open.BlockType} on line {open.OpeningLine}");
            }

            Program.Push(this);

            Match match = HeaderPattern.Match(parameterList);
            if (!match.Success)
            {
                throw new CommandException("method must be written like: method int name int a, int b");
            }

            Type = ReadType(match.Groups["type"].Value);
            MethodName = match.Groups["name"].Value;
            CheckVariableName(MethodName);
            Program.AddMethod(this);
            DeclareReturnVariable();

            Program.BeginMethodScope(this);
            if (match.Groups["params"].Success)
            {
                DeclareParameters(match.Groups["params"].Value);
            }
        }

        /// <summary>
        /// Nothing more to check: the whole line was checked in <see cref="LinkBlock"/>.
        /// </summary>
        /// <param name="parameter">Not used.</param>
        public override void CheckParameters(string[] parameter)
        {
        }

        /// <summary>
        /// At compile time, "end method" closes the method: after it, new variables are global again.
        /// </summary>
        /// <param name="closer">The "end method" command.</param>
        public override void Close(ConditionalCommand closer)
        {
            base.Close(closer);
            Program.EndMethodScope();
        }

        /// <summary>
        /// Reached when the program runs into the method's declaration: skips the method's
        /// lines, because they only run when the method is called.
        /// </summary>
        public override void Execute()
        {
            JumpPastEnd();
        }

        /// <summary>
        /// Reached at run time when the method's "end method" is reached: removes the call's
        /// frame, puts the local variables back to the values they had before the call, and goes
        /// back to the line after the call.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if no method call is running.</exception>
        public override void EndReached()
        {
            CallFrame frame = Program.PopCall();
            frame.RestoreValues();
            Program.PC = frame.ReturnPC;
        }

        /// <summary>
        /// Checks that a type is int or real.
        /// </summary>
        /// <param name="type">The type as written.</param>
        /// <returns>The type in lower case.</returns>
        /// <exception cref="CommandException">Thrown if the type is not int or real.</exception>
        private static string ReadType(string type)
        {
            string lower = type.ToLowerInvariant();
            if (lower != "int" && lower != "real")
            {
                throw new CommandException($"The type must be int or real, not \"{type}\"");
            }

            return lower;
        }

        /// <summary>
        /// Declares the global variable that holds the method's result. It is declared before
        /// the method's scope starts, so it is global and can be used after the call.
        /// </summary>
        /// <exception cref="VarException">Thrown if a variable with the method's name already exists.</exception>
        private void DeclareReturnVariable()
        {
            if (Program.VariableDeclaredInScope(MethodName))
            {
                throw new VarException($"\"{MethodName}\" is already a variable, so it cannot also be a method name");
            }

            Evaluation result = Type == "int" ? new Int() : new Real();
            result.VarName = MethodName;
            result.LineNumber = LineNumber;
            result.Set(Program, MethodName);
            Program.AddVariable(result);
            ReturnVariable = result;
        }

        /// <summary>
        /// Declares each parameter ("int one, int two") as a local variable of this method.
        /// </summary>
        /// <param name="text">The parameter list.</param>
        /// <exception cref="CommandException">Thrown if a parameter is not written as "type name".</exception>
        /// <exception cref="VarException">Thrown if a name is not allowed or is used twice.</exception>
        private void DeclareParameters(string text)
        {
            foreach (string item in text.Split(','))
            {
                string[] parts = item.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2)
                {
                    throw new CommandException($"Each parameter must be written as a type and a name, e.g. int one, not \"{item.Trim()}\"");
                }

                string type = ReadType(parts[0]);
                string name = parts[1];
                CheckVariableName(name);
                if (Program.VariableDeclaredInScope(name))
                {
                    throw new VarException($"The parameter \"{name}\" is used twice");
                }

                Evaluation parameter = type == "int" ? new Int() : new Real();
                parameter.VarName = name;
                parameter.LineNumber = LineNumber;
                parameter.Set(Program, name);
                Program.AddVariable(parameter);
                parameterVariables.Add(parameter);
            }
        }
    }
}
```

--- BOOSE.Tests/RecursionTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for methods that call themselves (recursion) and for the limit on calls inside calls.
    /// </summary>
    [TestClass]
    public sealed class RecursionTests
    {
        /// <summary>The extra example program 4Methods/extraRecursion.boose (my own, not Dr Mullier's).</summary>
        private const string ExtraRecursion =
            "*Extra example (not one of Dr Mullier's): methods that call themselves.\n" +
            "*rings draws a circle, then calls itself with a smaller size until the size is 20.\n" +
            "method int rings int size\n" +
            "  circle size\n" +
            "  if size > 20\n" +
            "    call rings size - 20\n" +
            "  end if\n" +
            "end method\n" +
            "*fact works out a factorial: fact n = n * fact (n - 1).\n" +
            "method int fact int n\n" +
            "  if n <= 1\n" +
            "    fact = 1\n" +
            "  else\n" +
            "    call fact n - 1\n" +
            "    fact = n * fact\n" +
            "  end if\n" +
            "end method\n" +
            "pen 0,0,255\n" +
            "moveto 320,240\n" +
            "call rings 200\n" +
            "call fact 6\n" +
            "pen 255,0,0\n" +
            "moveto 10,10\n" +
            "write \"6! = \" + fact\n";

        /// <summary>
        /// Lists the radius of every circle drawn, e.g. "10,30".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <returns>The radii, separated by commas.</returns>
        private static string Radii(Canvas canvas)
        {
            return string.Join(",", canvas.Shapes.OfType<CircleShape>().Select(c => c.Radius));
        }

        /// <summary>
        /// A method that calls itself can work out a factorial: 5! = 120.
        /// </summary>
        [TestMethod]
        public void Recursion_Factorial_GivesTheRightResult()
        {
            Canvas canvas = TestHelper.Run(
                "method int fact int n\n" +
                "  if n <= 1\n    fact = 1\n  else\n    call fact n - 1\n    fact = n * fact\n  end if\n" +
                "end method\n" +
                "call fact 5\nwrite fact");

            Assert.AreEqual("120", ((TextShape)canvas.Shapes[0]).Text);
        }

        /// <summary>
        /// After an inner call returns, the outer call's parameter has its own value again, so the
        /// circles are drawn as 1, 2, 3 on the way back out.
        /// </summary>
        [TestMethod]
        public void Recursion_ParameterIsRestoredAfterInnerCall()
        {
            Canvas canvas = TestHelper.Run(
                "method int countdown int n\n" +
                "  if n > 0\n    call countdown n - 1\n    circle n\n  end if\n" +
                "end method\n" +
                "call countdown 3");

            Assert.AreEqual("1,2,3", Radii(canvas));
        }

        /// <summary>
        /// A variable declared inside the method is also restored after an inner call.
        /// </summary>
        [TestMethod]
        public void Recursion_LocalVariableIsRestoredAfterInnerCall()
        {
            Canvas canvas = TestHelper.Run(
                "method int rings int n\n" +
                "  int size = n * 10\n" +
                "  if n > 1\n    call rings n - 1\n  end if\n" +
                "  circle size\n" +
                "end method\n" +
                "call rings 3");

            Assert.AreEqual("10,20,30", Radii(canvas));
        }

        /// <summary>
        /// The method's result (a global variable) is not restored, so each level can use the result
        /// of the level below it.
        /// </summary>
        [TestMethod]
        public void Recursion_ResultIsPassedBackUp()
        {
            Canvas canvas = TestHelper.Run(
                "method int sumTo int n\n" +
                "  sumTo = 0\n" +
                "  if n > 0\n    call sumTo n - 1\n    sumTo = sumTo + n\n  end if\n" +
                "end method\n" +
                "call sumTo 10\nwrite sumTo");

            Assert.AreEqual("55", ((TextShape)canvas.Shapes[0]).Text);
        }

        /// <summary>
        /// The extra example draws 10 blue rings (200 down to 20) with a recursive method and writes "6! = 720".
        /// </summary>
        [TestMethod]
        public void ExtraRecursionExample_DrawsRingsAndWritesFactorial()
        {
            Canvas canvas = TestHelper.Run(ExtraRecursion);

            Assert.AreEqual("200,180,160,140,120,100,80,60,40,20", Radii(canvas));
            Assert.AreEqual(new CircleShape(320, 240, 200, false, new Colour(0, 0, 255)), canvas.Shapes[0]);
            Assert.AreEqual(new TextShape(10, 10, "6! = 720", new Colour(255, 0, 0)), canvas.Shapes[10]);
        }

        /// <summary>
        /// When the program finishes, every call has returned.
        /// </summary>
        [TestMethod]
        public void Recursion_AfterRun_NoCallsLeftOpen()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram(
                "method int down int n\nif n > 0\ncall down n - 1\nend if\nend method\ncall down 50");
            program.Run();

            Assert.AreEqual(0, program.CallDepth);
        }

        /// <summary>
        /// A method that calls itself forever is stopped with a run-time error at the call limit.
        /// </summary>
        [TestMethod]
        public void Recursion_Forever_IsStoppedAtCallLimit()
        {
            var program = new StoredProgram(new Canvas()) { MaxCallDepth = 50 };
            new Parser(new CommandFactory(), program).ParseProgram("method int forever\ncall forever\nend method\ncall forever");

            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => program.Run());

            Assert.Contains("Runtime error on line 2", e.Message);
            Assert.Contains("more than 50 calls inside calls", e.Message);
            Assert.Contains("\"forever\" may be calling itself forever", e.Message);
        }

        /// <summary>
        /// The default call limit is 1000, and deep (but finite) recursion below it works.
        /// </summary>
        [TestMethod]
        public void Recursion_DefaultLimit_AllowsDeepCalls()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram(
                "method int down int n\nif n > 0\ncall down n - 1\nend if\nend method\ncall down 900");
            program.Run();

            Assert.AreEqual(1000, program.MaxCallDepth);
            Assert.AreEqual(0, program.CallDepth);
        }
    }
}
```

--- ExamplePrograms/README.md ---
```markdown
# BOOSE example programs

These are Dr Duncan Mullier's example BOOSE programs, copied unchanged from
https://github.com/dmullier/BOOSE-Docs (folder `BOOSEexamplePrograms`), so they can be opened with the
**Load...** button in BOOSEApp. More folders are added with each feature.

Files whose names start with `extra` (for example `4Methods/extraRecursion.boose`) are my own extra
examples, not Dr Mullier's.

| Folder | Feature |
|---|---|
| `1BasicDrawing` | Feature 1 – basic drawing commands |
| `2Variables` | Feature 2 – int, real and array variables |
| `3IfsAndLoops` | Feature 3 – if/else, while and for loops |
| `4Methods` | Feature 4 – methods (method, call, parameters and return value) |
```

--- ExamplePrograms/4Methods/extraRecursion.boose ---
```text
*Extra example (not one of Dr Mullier's): methods that call themselves.
*rings draws a circle, then calls itself with a smaller size until the size is 20.
method int rings int size
  circle size
  if size > 20
    call rings size - 20
  end if
end method
*fact works out a factorial: fact n = n * fact (n - 1).
method int fact int n
  if n <= 1
    fact = 1
  else
    call fact n - 1
    fact = n * fact
  end if
end method
pen 0,0,255
moveto 320,240
call rings 200
call fact 6
pen 255,0,0
moveto 10,10
write "6! = " + fact
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `Method.LocalVariableObjects` gives the method's local variable objects (parameters and variables declared inside it). In `Call.Execute()`, after working out the values and before setting the parameters, `ToDictionary(v => v, v => v.Value)` copies each local variable's current value into the new `CallFrame`.
- `Method.EndReached()` pops the frame, calls `RestoreValues()` (which puts every saved value back) and then jumps back. So in `countdown`, after `call countdown n - 1` returns, `n` has the outer call's value again and the circles come out 1, 2, 3.
- The result variable is global, not local, so it is not saved or restored. That is what lets `fact = n * fact` use the inner call's result.
- `Call.Execute()` refuses to make a new call when `CallDepth` has reached `MaxCallDepth` (1000), and throws a `StoredProgramException` that `Run()` turns into "Runtime error on line N".
- `extraRecursion.boose` uses both ideas: `rings` calls itself with a smaller size to draw 10 rings, and `fact 6` gives 720, written with text joining ("6! = " + fact).

**Critique (drafted with AI help, checked and edited by me):**
- Only the method's variables are saved. A `for` loop inside a recursive method keeps its From, To and Step in the `For` command itself, so if the recursive call is inside the loop, the inner call can change the outer loop's limits. None of the tests cover this.
- Every call copies all of the method's local variables, even when the method does not call itself. This is simple and safe, but it does extra work for big methods.
- Two methods cannot call each other (mutual recursion), because a method must be declared before any call to it.
- The limit of 1000 is a choice, not from the brief. A correct program that needs deeper recursion can only change it in code (`MaxCallDepth`), not from the app.

**Commit:** Feature 4 part 4: recursion (save and restore local variables on each call) and a call limit, with unit tests and an extra example

---

### Entry 75 – 2026-12-27 13:44 – Branch: `feature4-boose-methods` (no code)

**Prompt:**
```
HERE
```
[Screenshot: extraRecursion.boose loaded and run – 10 blue rings and "6! = 720" in red; message "Program ran successfully: 21 commands, 11 shapes drawn."]

**AI response (full):**
````
The app test passed: **10 blue rings** and **6! = 720** in red. "21 commands, 11 shapes drawn" is right (10 rings + 1 text).

**Part 4 is on GitHub.** I checked it read-only:
- Commit `1469b6c` comes straight after part 3.
- All 18 Feature 4 files are identical to mine.
- The log has **75** headings, and it matches exactly.
- The branch is **4 commits** ahead of `main`, changing 19 files.

**Feature 4 is finished:** `method`, `call`, parameters, results and recursion. There are **161 tests**, and Duncan's method examples run.

## Pull request #8

**1.** Run this in the terminal to open the page:
```
open "https://github.com/KaushalBabuYadav/ASEportfolio2026/compare/main...feature4-boose-methods"
```

**2.** Click the green **Create pull request** button.

**3.** In **Title**, type:
```
Feature 4 BOOSE Methods
```

**4.** In the **description** box, paste:
```
Feature 4 of the BOOSE interpreter: methods.

- Part 1: method … end method declarations (int or real, with optional parameters); parameters and variables declared inside a method are local to it; the method's lines are skipped until it is called.
- Part 2: call name values – runs the method with values for its parameters (separated by spaces or commas) and comes back to the line after the call.
- Part 3: the method's result is a global variable with the method's name (testMethod = one * two, then write testMethod), as in Dr Mullier's example.
- Part 4: recursion – each call saves and restores the method's local variables – and a limit of 1000 calls inside calls.

Dr Mullier's 4Methods example programs are in ExamplePrograms/4Methods and run, plus my own extraRecursion.boose. 161 unit tests pass.
```

**5.** Click **Create pull request**. 📸 Send me a screenshot of the page. **Don't merge it yet.**
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked commit 1469b6c on GitHub before giving the pull request steps.

---

### Entry 76 – 2026-12-27 13:47 – Branch: `feature4-boose-methods` (no code)

**Prompt:**
```
HERE
```
[Screenshot: terminal showing commit 1469b6c and push, then the open "…compare/main...feature4-boose-methods" command pasted without its closing quote, leaving the terminal at a "dquote>" prompt]

**AI response (full):**
````
The terminal is stuck at a `dquote>` prompt. The closing `"` got lost when the command was pasted, so the terminal is waiting for it. Nothing has run, so it's harmless.

**1.** Click in the terminal and press **Control + C** (Control, not Cmd). You should get the normal `%` prompt back.

**2.** Skip the terminal this time and **click this link** instead. It opens in your browser:

https://github.com/KaushalBabuYadav/ASEportfolio2026/compare/main...feature4-boose-methods

**3.** On that page:
1. Click the green **Create pull request** button.
2. In **Title**, type:
```
Feature 4 BOOSE Methods
```
3. In the **description** box, paste:
```
Feature 4 of the BOOSE interpreter: methods.

- Part 1: method … end method declarations (int or real, with optional parameters); parameters and variables declared inside a method are local to it; the method's lines are skipped until it is called.
- Part 2: call name values – runs the method with values for its parameters (separated by spaces or commas) and comes back to the line after the call.
- Part 3: the method's result is a global variable with the method's name (testMethod = one * two, then write testMethod), as in Dr Mullier's example.
- Part 4: recursion – each call saves and restores the method's local variables – and a limit of 1000 calls inside calls.

Dr Mullier's 4Methods example programs are in ExamplePrograms/4Methods and run, plus my own extraRecursion.boose. 161 unit tests pass.
```
4. Click **Create pull request**.

📸 Send me a screenshot of the page. **Don't merge it yet.**
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI recognised the dquote> prompt as a missing quote and gave a clickable link instead of another command to paste.

---

### Entry 77 – 2026-12-27 13:48 – Branch: `feature4-boose-methods` (no code)

**Prompt:**
```
HERE
```
[Screenshot: pull request #8 "Feature 4 BOOSE Methods" open – 4 commits, 19 files changed]

**AI response (full):**
````
Pull request **#8** is open and everything on it is correct:
- **Title:** "Feature 4 BOOSE Methods"
- **Commits:** 4 (`d351102`, `c60c321`, `64acf1f`, `1469b6c`)
- **Files changed:** 19

**Now merge it:**
1. Scroll down to the green **Merge pull request** button and click it.
2. In the **top box ("Commit message")**, make sure it says exactly:
```
Feature 4 BOOSE Methods
```
3. In the **"Extended description"** box, make sure it says exactly:
```
Merge pull request #8 from KaushalBabuYadav/feature4-boose-methods
```

📸 Send me a screenshot of the two boxes **before** you click Confirm merge.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 78 – 2026-12-27 13:49 – Branch: `feature4-boose-methods` (no code)

**Prompt:**
```
HERE
```
[Screenshot: the merge form with "Feature 4 BOOSE Methods" and "Merge pull request #8 from KaushalBabuYadav/feature4-boose-methods"]

**AI response (full):**
````
Both boxes are correct:
- **Commit message:** "Feature 4 BOOSE Methods"
- **Extended description:** "Merge pull request #8 from KaushalBabuYadav/feature4-boose-methods"

Click the green **Confirm merge** button. The page should turn purple and say **Merged**. 📸 Send me a screenshot and I'll check `main` on GitHub.

**Don't click "Delete branch".**
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 79 – 2026-12-27 13:50 – Branch: `main` (no code)

**Prompt:**
```
HERE
```
[Screenshot: pull request #8 showing the purple "Merged" label]

**AI response (full):**
````
**Feature 4 is merged.** I checked `main` on GitHub without changing anything:
- **Merge commit:** `ccfc242`, with the message "Feature 4 BOOSE Methods" and "Merge pull request #8 from KaushalBabuYadav/feature4-boose-methods" underneath.
- **Contents:** `main` now matches the feature branch exactly.

| Part | Status |
|---|---|
| Step 0 + Features 1–4 | ✅ PRs #5–#8, 161 tests |
| **Feature 5: Additional (10 marks)** | next |
| Docs website, README, demo, hand-in | |

Assignment 2 now has **19 commits on `main`** (15 of yours and 4 merges), and the whole repo has **46**.

**A correction about the deadline:** I searched the brief again, and its Component 2 marking section says **"Hand in 5/1/2027 12pm"**. That matches your own date. The 11 January date I mentioned on 24 December comes from a different page of the brief. **So the deadline is 5 January.**

## Feature 5: what the brief asks for

> *"Additional (web version, text based version, etc), something major and not just 'more of the same'. Discuss this with your tutor."*

Extra drawing commands wouldn't count, because they're "more of the same". The two ideas the brief itself gives are:

1. **A web version (my recommendation).** A small web page where you type a BOOSE program and click Run, and the drawing appears in the browser. It would use the same BOOSE library, which shows the library is separate from the app; Duncan said that in his video too. It needs no extra downloads, and you'd run it with `dotnet run`, then open the page in your browser.
2. **A text-based version.** A terminal program that runs a `.boose` file, or lets you type commands one line at a time, then saves the drawing as an image file.

The brief says to agree this with Duncan. **Has he already agreed a Feature 5 with you?** If not, which one would you like? I suggest the web version, and you could email Duncan a one-line message to confirm it.
````

**Critique (drafted with AI help, checked and edited by me):** The AI checked the merge on GitHub and re-read the brief, which showed that its earlier remark about an 11 January deadline was wrong for Component 2; it corrected itself. For Feature 5 it quoted the brief instead of inventing requirements. I had not asked Dr Mullier about Feature 5 yet.

---

### Entry 80 – 2026-12-27 13:52 – Branch: `main` (no code)

**Prompt:**
```
CAN I TAKE REST NOW
```
[No screenshot]

**AI response (full):**
````
Yes, take a rest. Everything is saved:
- **GitHub:** Feature 4 is merged into `main` (commit `ccfc242`), and the branch is kept.
- **Your Mac:** nothing is waiting to be committed.
- **ASE project:** the handover note says exactly where we stopped.

That's **4 of the 5 features done**, with 161 tests passing, and all of Duncan's example programs run.

**One thing to do before next time:** decide on Feature 5. I recommend the web version. If you can, send Duncan a short email to agree it, because the brief asks you to discuss it with him. For example:

> Hi Duncan, for the Additional section of Component 2 I'm planning a web version of my BOOSE interpreter: a web page that runs BOOSE programs with my BOOSE library and shows the drawing in the browser. Is that OK? Thanks, Kaushal (77750990)

When you're back, say **"start feature 5"**. I'll check GitHub first. The log entries for today's pull request steps will go into the first Feature 5 commit.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 81 – 2027-01-01 23:27 – Branch: `feature5-boose-web`

**Prompt:**
```
lets start
```

**AI actions:** The AI fetched my repo (read-only): main was still ccfc242. It checked that its workspace still had .NET 10 with the ASP.NET Core shared framework, and built a tiny test web project to prove a web version can be compiled without downloading any NuGet packages. It made a plan for the 3½ days left. It wrote part 1 of the web version: an `IShapeVisitor` interface and an `Accept` method on every shape (Visitor pattern), `SvgRenderer`, and `ProgramRunner` with `RunResult` (Facade pattern), and changed the desktop app's Run button to use `ProgramRunner`. Its first test run failed twice because of mistakes in its own test: it used a `tri` command, which BOOSE does not have, and it wrote `write hello` without quotes, which BOOSE reads as a variable. It fixed the test, added the new MSTest 4 assertions it used (StartsWith, EndsWith, DoesNotContain, IsLessThan) to its stand-in for MSTest, unzipped the zip on top of main and ran all the tests there (172 passed, no warnings), and compiled the app code.

**AI response (full):**
````
`main` is still at `ccfc242` (Feature 4), so we can start. There are **3½ days left** (hand-in Tuesday 5 Jan, 12pm), so here's the plan:

| When | What |
|---|---|
| Now–Sat | **Feature 5: web version**, 3 parts + pull request #9 |
| Sat–Sun | Docs website (XML comments → DocFX → GitHub Pages) + README |
| Mon | Demo video, Google form, MyBeckett |

You didn't say whether Duncan replied, so I'm going ahead with the **web version**, because the brief itself suggests it. If Duncan asks for something else, tell me.

## Feature 5, part 1: the drawing as SVG + one shared way to run programs (`f5_part1.zip`, 7 files)

A web page can't use the desktop app's drawing code, so the library needs a way to turn a drawing into something a browser can show. **SVG** is a picture format written as text that every browser can display.

**What it adds (all in the BOOSE library, no new downloads):**
- **`SvgRenderer`:** turns a canvas into an SVG image, with the same sizes as the desktop app (640×480, grey background, 3-pixel pen, 16-pixel text). Text is escaped, so a `write` with `<` or `&` can't break the page.
- **A new design pattern, Visitor:** each shape has an `Accept` method and `SvgRenderer` is a visitor (`IShapeVisitor`). Adding another output later (e.g. a text version) means writing a new visitor without changing the shapes.
- **Another pattern, Facade: `ProgramRunner`** compiles and runs a program in one call and returns a `RunResult` (success, message, syntax errors, drawing). **The desktop app now uses it too**, so the desktop app and the web version handle programs in exactly the same way, with the same messages.

**Tests:** 11 new (6 in `SvgRendererTests`, 5 in `ProgramRunnerTests`), **172 in total**. I unzipped it on top of `main`: no warnings, and all 172 pass. I also compiled the app code.

**The log file** `log_entries_75_81.md` covers the PR #8 steps, your rest, and this part.

## On your Mac

**1. Make the new branch.** Run these one at a time:
```
cd ~/Desktop/ASEportfolio2026
```
```
git checkout main
```
```
git pull
```
```
git checkout -b feature5-boose-web
```

**2. Download both files, then run these one at a time:**
```
unzip -o ~/Downloads/f5_part1.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **no warnings** and **total: 172, failed: 0, succeeded: 172**. **If you don't, stop here** and send me a screenshot.

**3. Add the log.** Check the count first:
```
cd ~/Desktop/ASEportfolio2026
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should say **75**. Then run this line **only once**:
```
cat ~/Downloads/log_entries_75_81.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should now say **82**.
```
git add --dry-run . | wc -l
```
That should say **8**: the 7 files from the zip plus the log.

**4. If you got 172, 75, 82 and 8, commit and push:**
```
git add .
```
```
git commit -m "Feature 5 part 1: SVG renderer (Visitor pattern) and ProgramRunner facade shared by the desktop app, with unit tests"
```
```
git push -u origin feature5-boose-web
```

**5. Quick app check** (the desktop app now uses `ProgramRunner`):
```
dotnet run --project 02Assignment2_BOOSE_ProgrammingLanguage/BOOSEApp
```
Load **3IfsAndLoops → 3unrestrictedFors.boose** and click **Run**. It should look exactly like before (the rings, and "14 commands, 41 shapes drawn").

📸 Send me a screenshot of the terminal and one of the app. **Then close the BOOSE window.**

[Attached: f5_part1.zip containing the files below]

--- BOOSE/Drawing/Shapes.cs ---
```csharp
namespace BOOSE.Drawing
{
    /// <summary>
    /// Base type for everything drawn on a <see cref="BOOSEarchitecture.Canvas"/>.
    /// The canvas keeps a list of shapes; a front end (desktop, web or text) draws them
    /// in its own way, so the BOOSE library does not depend on any graphics library.
    /// </summary>
    /// <param name="Colour">Pen colour used for the shape.</param>
    public abstract record Shape(Colour Colour)
    {
        /// <summary>
        /// Visitor pattern: calls the visitor's Visit method for this kind of shape, so code that
        /// draws or exports shapes (see <see cref="IShapeVisitor"/>) does not need a type switch.
        /// </summary>
        /// <param name="visitor">The visitor, e.g. an <see cref="SvgRenderer"/>.</param>
        public abstract void Accept(IShapeVisitor visitor);
    }

    /// <summary>
    /// A straight line from (X1,Y1) to (X2,Y2), made by drawto.
    /// </summary>
    /// <param name="X1">Start x.</param>
    /// <param name="Y1">Start y.</param>
    /// <param name="X2">End x.</param>
    /// <param name="Y2">End y.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record LineShape(int X1, int Y1, int X2, int Y2, Colour Colour) : Shape(Colour)
    {
        /// <summary>Calls <see cref="IShapeVisitor.Visit(LineShape)"/> for this shape.</summary>
        /// <param name="visitor">The visitor.</param>
        public override void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }

    /// <summary>
    /// A circle centred on (CentreX,CentreY), made by circle.
    /// </summary>
    /// <param name="CentreX">Centre x (the pen position).</param>
    /// <param name="CentreY">Centre y (the pen position).</param>
    /// <param name="Radius">Radius in pixels.</param>
    /// <param name="Filled">True for a solid circle, false for an outline.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record CircleShape(int CentreX, int CentreY, int Radius, bool Filled, Colour Colour) : Shape(Colour)
    {
        /// <summary>Calls <see cref="IShapeVisitor.Visit(CircleShape)"/> for this shape.</summary>
        /// <param name="visitor">The visitor.</param>
        public override void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }

    /// <summary>
    /// A rectangle whose top-left corner is (X,Y), made by rect.
    /// </summary>
    /// <param name="X">Left (the pen x position).</param>
    /// <param name="Y">Top (the pen y position).</param>
    /// <param name="Width">Width in pixels.</param>
    /// <param name="Height">Height in pixels.</param>
    /// <param name="Filled">True for a solid rectangle, false for an outline.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record RectShape(int X, int Y, int Width, int Height, bool Filled, Colour Colour) : Shape(Colour)
    {
        /// <summary>Calls <see cref="IShapeVisitor.Visit(RectShape)"/> for this shape.</summary>
        /// <param name="visitor">The visitor.</param>
        public override void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }

    /// <summary>
    /// A triangle inside the bounding rectangle whose top-left corner is (X,Y):
    /// its points are top-middle, bottom-left and bottom-right.
    /// </summary>
    /// <param name="X">Left of the bounding rectangle.</param>
    /// <param name="Y">Top of the bounding rectangle.</param>
    /// <param name="Width">Width of the bounding rectangle.</param>
    /// <param name="Height">Height of the bounding rectangle.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record TriangleShape(int X, int Y, int Width, int Height, Colour Colour) : Shape(Colour)
    {
        /// <summary>Calls <see cref="IShapeVisitor.Visit(TriangleShape)"/> for this shape.</summary>
        /// <param name="visitor">The visitor.</param>
        public override void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }

    /// <summary>
    /// Text written at (X,Y), made by write.
    /// </summary>
    /// <param name="X">Left of the text (the pen x position).</param>
    /// <param name="Y">Top of the text (the pen y position).</param>
    /// <param name="Text">The text to show.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record TextShape(int X, int Y, string Text, Colour Colour) : Shape(Colour)
    {
        /// <summary>Calls <see cref="IShapeVisitor.Visit(TextShape)"/> for this shape.</summary>
        /// <param name="visitor">The visitor.</param>
        public override void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }
}
```

--- BOOSE/Drawing/IShapeVisitor.cs ---
```csharp
namespace BOOSE.Drawing
{
    /// <summary>
    /// Visitor pattern for the shapes on a canvas. Each front end that needs to turn shapes into
    /// something else (for example SVG for the web version) implements one Visit method per kind
    /// of shape, and calls <see cref="Shape.Accept"/> on each shape. Adding a new output format
    /// then means adding a new visitor, without changing the shape classes.
    /// </summary>
    public interface IShapeVisitor
    {
        /// <summary>Visits a line.</summary>
        /// <param name="line">The line.</param>
        void Visit(LineShape line);

        /// <summary>Visits a circle.</summary>
        /// <param name="circle">The circle.</param>
        void Visit(CircleShape circle);

        /// <summary>Visits a rectangle.</summary>
        /// <param name="rect">The rectangle.</param>
        void Visit(RectShape rect);

        /// <summary>Visits a triangle.</summary>
        /// <param name="triangle">The triangle.</param>
        void Visit(TriangleShape triangle);

        /// <summary>Visits some text.</summary>
        /// <param name="text">The text.</param>
        void Visit(TextShape text);
    }
}
```

--- BOOSE/Drawing/SvgRenderer.cs ---
```csharp
using System.Globalization;
using System.Net;
using System.Text;
using BOOSE.BOOSEarchitecture;

namespace BOOSE.Drawing
{
    /// <summary>
    /// Turns the shapes on a <see cref="Canvas"/> into an SVG image (text that a web browser can
    /// show). It is a visitor (<see cref="IShapeVisitor"/>): each Visit method writes one SVG element.
    /// The sizes match the desktop app: a 3 pixel pen, 16 pixel text, and a grey background.
    /// </summary>
    public sealed class SvgRenderer : IShapeVisitor
    {
        /// <summary>Pen thickness in pixels, the same as the desktop app.</summary>
        public const int PenThickness = 3;

        /// <summary>Text size in pixels, the same as the desktop app.</summary>
        public const int FontSize = 16;

        private readonly StringBuilder svg = new StringBuilder();

        /// <summary>
        /// Makes a complete SVG image of a canvas: its size, its background colour and every shape
        /// in the order they were drawn.
        /// </summary>
        /// <param name="canvas">The canvas after a program has run.</param>
        /// <returns>The SVG image as text.</returns>
        public static string Render(Canvas canvas)
        {
            var renderer = new SvgRenderer();
            renderer.svg.Append(CultureInfo.InvariantCulture,
                $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{canvas.Width}\" height=\"{canvas.Height}\" viewBox=\"0 0 {canvas.Width} {canvas.Height}\">");
            renderer.svg.Append(CultureInfo.InvariantCulture,
                $"<rect x=\"0\" y=\"0\" width=\"{canvas.Width}\" height=\"{canvas.Height}\" fill=\"{ToSvg(canvas.BackgroundColour)}\"/>");
            foreach (Shape shape in canvas.Shapes)
            {
                shape.Accept(renderer);
            }

            renderer.svg.Append("</svg>");
            return renderer.svg.ToString();
        }

        /// <summary>Writes an SVG line.</summary>
        /// <param name="line">The line.</param>
        public void Visit(LineShape line)
        {
            svg.Append(CultureInfo.InvariantCulture,
                $"<line x1=\"{line.X1}\" y1=\"{line.Y1}\" x2=\"{line.X2}\" y2=\"{line.Y2}\" {Stroke(line.Colour)}/>");
        }

        /// <summary>Writes an SVG circle (filled or outline).</summary>
        /// <param name="circle">The circle.</param>
        public void Visit(CircleShape circle)
        {
            svg.Append(CultureInfo.InvariantCulture,
                $"<circle cx=\"{circle.CentreX}\" cy=\"{circle.CentreY}\" r=\"{circle.Radius}\" {Fill(circle.Filled, circle.Colour)} {Stroke(circle.Colour)}/>");
        }

        /// <summary>Writes an SVG rectangle (filled or outline).</summary>
        /// <param name="rect">The rectangle.</param>
        public void Visit(RectShape rect)
        {
            svg.Append(CultureInfo.InvariantCulture,
                $"<rect x=\"{rect.X}\" y=\"{rect.Y}\" width=\"{rect.Width}\" height=\"{rect.Height}\" {Fill(rect.Filled, rect.Colour)} {Stroke(rect.Colour)}/>");
        }

        /// <summary>Writes an SVG triangle: top-middle, bottom-left and bottom-right of its box.</summary>
        /// <param name="triangle">The triangle.</param>
        public void Visit(TriangleShape triangle)
        {
            double topX = triangle.X + (triangle.Width / 2.0);
            int bottom = triangle.Y + triangle.Height;
            int right = triangle.X + triangle.Width;
            svg.Append(CultureInfo.InvariantCulture,
                $"<polygon points=\"{topX},{triangle.Y} {triangle.X},{bottom} {right},{bottom}\" fill=\"none\" {Stroke(triangle.Colour)}/>");
        }

        /// <summary>
        /// Writes SVG text with its top-left corner at the pen position (like the desktop app).
        /// Characters such as &lt; and &amp; are escaped so the text cannot break the SVG.
        /// </summary>
        /// <param name="text">The text.</param>
        public void Visit(TextShape text)
        {
            svg.Append(CultureInfo.InvariantCulture,
                $"<text x=\"{text.X}\" y=\"{text.Y}\" font-family=\"sans-serif\" font-size=\"{FontSize}\" dominant-baseline=\"hanging\" fill=\"{ToSvg(text.Colour)}\">{WebUtility.HtmlEncode(text.Text)}</text>");
        }

        /// <summary>
        /// Converts a colour to SVG form, e.g. rgb(255,0,0).
        /// </summary>
        /// <param name="colour">The colour.</param>
        /// <returns>The colour as SVG text.</returns>
        public static string ToSvg(Colour colour)
        {
            return string.Create(CultureInfo.InvariantCulture, $"rgb({colour.Red},{colour.Green},{colour.Blue})");
        }

        private static string Stroke(Colour colour) => $"stroke=\"{ToSvg(colour)}\" stroke-width=\"{PenThickness}\"";

        private static string Fill(bool filled, Colour colour) => filled ? $"fill=\"{ToSvg(colour)}\"" : "fill=\"none\"";
    }
}
```

--- BOOSE/BOOSEarchitecture/ProgramRunner.cs ---
```csharp
using BOOSE.Exceptions;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// What happened when a program was run by <see cref="ProgramRunner"/>.
    /// </summary>
    /// <param name="Succeeded">True if the program compiled and ran to the end.</param>
    /// <param name="Message">A one-line summary (or the run-time error) to show to the user.</param>
    /// <param name="SyntaxErrors">Every syntax error ("Line N: …"); empty if the program compiled.</param>
    /// <param name="Canvas">The canvas with whatever was drawn (up to a run-time error, if there was one).</param>
    /// <param name="CommandCount">The number of commands in the compiled program.</param>
    public sealed record RunResult(bool Succeeded, string Message, IReadOnlyList<string> SyntaxErrors, Canvas Canvas, int CommandCount)
    {
        /// <summary>True if the program had syntax errors, so it was not run at all.</summary>
        public bool HasSyntaxErrors => SyntaxErrors.Count > 0;
    }

    /// <summary>
    /// Facade pattern: compiles and runs a BOOSE program in one call, so every front end (the
    /// desktop app, the web version and the tests) handles programs in exactly the same way.
    /// It builds the <see cref="Canvas"/>, <see cref="StoredProgram"/>, <see cref="CommandFactory"/>
    /// and <see cref="Parser"/>, and turns their exceptions into a <see cref="RunResult"/>.
    /// </summary>
    public sealed class ProgramRunner
    {
        /// <summary>
        /// Compiles the program. If there are syntax errors, they are all returned and nothing runs.
        /// Otherwise the program runs; a run-time error stops it and is returned with whatever was
        /// drawn before it.
        /// </summary>
        /// <param name="programText">The BOOSE program.</param>
        /// <returns>The result, including the canvas.</returns>
        public RunResult Run(string programText)
        {
            var canvas = new Canvas();
            var program = new StoredProgram(canvas);
            var parser = new Parser(new CommandFactory(), program);

            try
            {
                parser.ParseProgram(programText ?? string.Empty);
            }
            catch (ParserException ex)
            {
                string message = $"Syntax errors ({parser.Errors.Count}) - the program was not run:\n{ex.Message}";
                return new RunResult(false, message, parser.Errors.ToList(), new Canvas(), program.Count);
            }

            try
            {
                program.Run();
                string message = $"Program ran successfully: {program.Count} commands, {canvas.Shapes.Count} shapes drawn.";
                return new RunResult(true, message, System.Array.Empty<string>(), canvas, program.Count);
            }
            catch (BOOSEException ex)
            {
                return new RunResult(false, ex.Message, System.Array.Empty<string>(), canvas, program.Count);
            }
            catch (Exception ex)
            {
                return new RunResult(false, $"Unexpected error: {ex.Message}", System.Array.Empty<string>(), canvas, program.Count);
            }
        }
    }
}
```

--- BOOSEApp/MainWindow.cs ---
```csharp
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using BOOSE;
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BooseCanvas = BOOSE.BOOSEarchitecture.Canvas;

namespace BOOSEApp
{
    /// <summary>
    /// The main window: a text box for the BOOSE program, the drawing area,
    /// Run / Load / Clear buttons and a box for messages and errors.
    /// </summary>
    public class MainWindow : Window
    {
        /// <summary>The program shown when the app starts (Dr Mullier's first BasicDrawing example).</summary>
        public const string StartProgram =
            "*demonstrate BOOSE working with no commands that violate restrictions\n" +
            "moveto 100,100\n" +
            "pen 0,255,0\n" +
            "circle 50\n" +
            "pen 255,0,0\n" +
            "moveto 150,50\n" +
            "rect 50,100\n";

        private readonly TextBox _programBox;
        private readonly CanvasView _canvasView;
        private readonly TextBox _messagesBox;

        /// <summary>
        /// Builds the window and its controls.
        /// </summary>
        public MainWindow()
        {
            Title = "BOOSE - Kaushal Babu Yadav";
            Width = 1200;
            Height = 760;

            _programBox = new TextBox
            {
                AcceptsReturn = true,
                AcceptsTab = true,
                TextWrapping = TextWrapping.NoWrap,
                FontFamily = new FontFamily("Menlo"),
                Text = StartProgram,
                Margin = new Thickness(0, 0, 10, 0)
            };

            _canvasView = new CanvasView();
            var canvasBorder = new Border
            {
                Child = _canvasView,
                BorderBrush = Brushes.DimGray,
                BorderThickness = new Thickness(1),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            };

            var runButton = new Button { Content = "Run", Width = 100, HorizontalContentAlignment = HorizontalAlignment.Center };
            runButton.Click += OnRunClicked;
            var loadButton = new Button { Content = "Load...", Width = 100, HorizontalContentAlignment = HorizontalAlignment.Center };
            loadButton.Click += OnLoadClicked;
            var clearButton = new Button { Content = "Clear", Width = 100, HorizontalContentAlignment = HorizontalAlignment.Center };
            clearButton.Click += OnClearClicked;

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                Margin = new Thickness(0, 8, 0, 0)
            };
            buttons.Children.Add(runButton);
            buttons.Children.Add(loadButton);
            buttons.Children.Add(clearButton);

            _messagesBox = new TextBox
            {
                IsReadOnly = true,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Height = 140,
                Margin = new Thickness(0, 8, 0, 0),
                Text = AboutBOOSE.About()
            };

            var grid = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("*,Auto"),
                RowDefinitions = new RowDefinitions("*,Auto,Auto"),
                Margin = new Thickness(10)
            };

            Grid.SetRow(_programBox, 0);
            Grid.SetColumn(_programBox, 0);
            Grid.SetRow(canvasBorder, 0);
            Grid.SetColumn(canvasBorder, 1);
            Grid.SetRow(buttons, 1);
            Grid.SetColumn(buttons, 0);
            Grid.SetRow(_messagesBox, 2);
            Grid.SetColumn(_messagesBox, 0);
            Grid.SetColumnSpan(_messagesBox, 2);

            grid.Children.Add(_programBox);
            grid.Children.Add(canvasBorder);
            grid.Children.Add(buttons);
            grid.Children.Add(_messagesBox);

            Content = grid;
        }

        /// <summary>
        /// Compiles and runs the program in the text box with a <see cref="ProgramRunner"/>
        /// (the same code the web version uses). Syntax errors are all listed and nothing runs;
        /// otherwise the program runs and any run-time error is shown, with whatever was drawn before it.
        /// </summary>
        /// <param name="sender">The Run button.</param>
        /// <param name="e">Event details (not used).</param>
        private void OnRunClicked(object? sender, RoutedEventArgs e)
        {
            RunResult result = new ProgramRunner().Run(_programBox.Text ?? string.Empty);
            _canvasView.BooseCanvas = result.Canvas;
            ShowMessage(result.Message, !result.Succeeded);
        }

        /// <summary>
        /// Lets the user pick a .boose file and puts its text in the program box.
        /// </summary>
        /// <param name="sender">The Load button.</param>
        /// <param name="e">Event details (not used).</param>
        private async void OnLoadClicked(object? sender, RoutedEventArgs e)
        {
            try
            {
                var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "Open a BOOSE program",
                    AllowMultiple = false,
                    FileTypeFilter = new[]
                    {
                        new FilePickerFileType("BOOSE programs") { Patterns = new[] { "*.boose", "*.txt" } }
                    }
                });

                if (files.Count == 0)
                {
                    return;
                }

                await using Stream stream = await files[0].OpenReadAsync();
                using var reader = new StreamReader(stream);
                _programBox.Text = await reader.ReadToEndAsync();
                ShowMessage($"Loaded {files[0].Name}. Click Run to run it.", false);
            }
            catch (Exception ex)
            {
                ShowMessage($"Could not load the file: {ex.Message}", true);
            }
        }

        /// <summary>
        /// Clears the drawing area and the messages (the program text is kept).
        /// </summary>
        /// <param name="sender">The Clear button.</param>
        /// <param name="e">Event details (not used).</param>
        private void OnClearClicked(object? sender, RoutedEventArgs e)
        {
            _canvasView.BooseCanvas = new BooseCanvas();
            ShowMessage(AboutBOOSE.About(), false);
        }

        /// <summary>
        /// Shows a message in the bottom box, in red for errors.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="isError">True for an error.</param>
        private void ShowMessage(string message, bool isError)
        {
            _messagesBox.Text = message;
            _messagesBox.Foreground = isError ? Brushes.DarkRed : Brushes.Black;
        }
    }
}
```

--- BOOSE.Tests/SvgRendererTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="SvgRenderer"/>, the visitor that turns a canvas into an SVG image for the web version.
    /// </summary>
    [TestClass]
    public sealed class SvgRendererTests
    {
        /// <summary>
        /// An empty canvas gives an SVG of the canvas size with a grey background and nothing else.
        /// </summary>
        [TestMethod]
        public void Render_EmptyCanvas_GivesSizeAndBackground()
        {
            string svg = SvgRenderer.Render(new Canvas());

            Assert.StartsWith("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"640\" height=\"480\" viewBox=\"0 0 640 480\">", svg);
            Assert.Contains("<rect x=\"0\" y=\"0\" width=\"640\" height=\"480\" fill=\"rgb(128,128,128)\"/>", svg);
            Assert.EndsWith("</svg>", svg);
        }

        /// <summary>
        /// Each kind of shape becomes the matching SVG element, in the order it was drawn, with its pen colour.
        /// (BOOSE has no triangle command, so the triangle is drawn on the canvas directly.)
        /// </summary>
        [TestMethod]
        public void Render_EachShape_GivesMatchingElement()
        {
            Canvas canvas = TestHelper.Run(
                "pen 255,0,0\nmoveto 10,20\ndrawto 30,40\n" +
                "circle 5\nrect 6,7\nwrite \"hello\"");
            canvas.Tri(8, 4);

            string svg = SvgRenderer.Render(canvas);

            Assert.Contains("<line x1=\"10\" y1=\"20\" x2=\"30\" y2=\"40\" stroke=\"rgb(255,0,0)\" stroke-width=\"3\"/>", svg);
            Assert.Contains("<circle cx=\"30\" cy=\"40\" r=\"5\" fill=\"none\" stroke=\"rgb(255,0,0)\" stroke-width=\"3\"/>", svg);
            Assert.Contains("<rect x=\"30\" y=\"40\" width=\"6\" height=\"7\" fill=\"none\" stroke=\"rgb(255,0,0)\" stroke-width=\"3\"/>", svg);
            Assert.Contains("<polygon points=\"34,40 30,44 38,44\" fill=\"none\" stroke=\"rgb(255,0,0)\" stroke-width=\"3\"/>", svg);
            Assert.Contains(">hello</text>", svg);
            Assert.IsLessThan(svg.IndexOf("<circle", StringComparison.Ordinal), svg.IndexOf("<line", StringComparison.Ordinal));
        }

        /// <summary>
        /// A filled circle or rectangle is filled with the pen colour.
        /// </summary>
        [TestMethod]
        public void Render_FilledShapes_AreFilled()
        {
            var canvas = new Canvas();
            canvas.SetColour(0, 0, 255);
            canvas.Circle(10, true);
            canvas.Rect(4, 4, true);

            string svg = SvgRenderer.Render(canvas);

            Assert.Contains("<circle cx=\"0\" cy=\"0\" r=\"10\" fill=\"rgb(0,0,255)\"", svg);
            Assert.Contains("<rect x=\"0\" y=\"0\" width=\"4\" height=\"4\" fill=\"rgb(0,0,255)\"", svg);
        }

        /// <summary>
        /// Text is escaped, so characters like &lt; and &amp; cannot break the SVG.
        /// </summary>
        [TestMethod]
        public void Render_Text_IsEscaped()
        {
            var canvas = new Canvas();
            canvas.WriteText("a < b & c");

            string svg = SvgRenderer.Render(canvas);

            Assert.Contains(">a &lt; b &amp; c</text>", svg);
            Assert.DoesNotContain("a < b", svg);
        }

        /// <summary>
        /// Colours are written as rgb(r,g,b).
        /// </summary>
        [TestMethod]
        public void ToSvg_WritesRgb()
        {
            Assert.AreEqual("rgb(1,22,255)", SvgRenderer.ToSvg(new Colour(1, 22, 255)));
        }

        /// <summary>
        /// Visitor pattern: each shape calls the visitor method for its own type.
        /// </summary>
        [TestMethod]
        public void Accept_CallsMatchingVisitMethod()
        {
            var visitor = new RecordingVisitor();
            Shape[] shapes =
            {
                new LineShape(0, 0, 1, 1, Colour.Black),
                new CircleShape(0, 0, 1, false, Colour.Black),
                new RectShape(0, 0, 1, 1, false, Colour.Black),
                new TriangleShape(0, 0, 1, 1, Colour.Black),
                new TextShape(0, 0, "t", Colour.Black),
            };

            foreach (Shape shape in shapes)
            {
                shape.Accept(visitor);
            }

            Assert.AreEqual("line,circle,rect,triangle,text", string.Join(",", visitor.Visited));
        }

        /// <summary>
        /// A visitor that records which Visit methods were called.
        /// </summary>
        private sealed class RecordingVisitor : IShapeVisitor
        {
            /// <summary>The names of the Visit methods called, in order.</summary>
            public List<string> Visited { get; } = new List<string>();

            /// <inheritdoc/>
            public void Visit(LineShape line) => Visited.Add("line");

            /// <inheritdoc/>
            public void Visit(CircleShape circle) => Visited.Add("circle");

            /// <inheritdoc/>
            public void Visit(RectShape rect) => Visited.Add("rect");

            /// <inheritdoc/>
            public void Visit(TriangleShape triangle) => Visited.Add("triangle");

            /// <inheritdoc/>
            public void Visit(TextShape text) => Visited.Add("text");
        }
    }
}
```

--- BOOSE.Tests/ProgramRunnerTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="ProgramRunner"/>, the facade used by the desktop app and the web version.
    /// </summary>
    [TestClass]
    public sealed class ProgramRunnerTests
    {
        /// <summary>
        /// A correct program runs, and the result has the drawing and a success message.
        /// </summary>
        [TestMethod]
        public void Run_CorrectProgram_Succeeds()
        {
            RunResult result = new ProgramRunner().Run("moveto 100,100\ncircle 50");

            Assert.IsTrue(result.Succeeded);
            Assert.IsFalse(result.HasSyntaxErrors);
            Assert.AreEqual(2, result.CommandCount);
            Assert.HasCount(1, result.Canvas.Shapes);
            Assert.AreEqual("Program ran successfully: 2 commands, 1 shapes drawn.", result.Message);
        }

        /// <summary>
        /// A program with syntax errors is not run; every error is returned and the canvas is empty.
        /// </summary>
        [TestMethod]
        public void Run_SyntaxErrors_AreAllReturned_AndNothingRuns()
        {
            RunResult result = new ProgramRunner().Run("circle 10\nmoveto 1\nbanana\ncircle 20");

            Assert.IsFalse(result.Succeeded);
            Assert.IsTrue(result.HasSyntaxErrors);
            Assert.HasCount(2, result.SyntaxErrors);
            Assert.StartsWith("Line 2", result.SyntaxErrors[0]);
            Assert.StartsWith("Line 3", result.SyntaxErrors[1]);
            Assert.StartsWith("Syntax errors (2) - the program was not run:", result.Message);
            Assert.IsEmpty(result.Canvas.Shapes);
        }

        /// <summary>
        /// A run-time error stops the program, and whatever was drawn before it is kept.
        /// </summary>
        [TestMethod]
        public void Run_RuntimeError_KeepsPartialDrawing()
        {
            RunResult result = new ProgramRunner().Run("circle 10\nint r = 0\ncircle r\ncircle 30");

            Assert.IsFalse(result.Succeeded);
            Assert.IsFalse(result.HasSyntaxErrors);
            Assert.StartsWith("Runtime error on line 3", result.Message);
            Assert.HasCount(1, result.Canvas.Shapes);
            Assert.AreEqual(10, ((CircleShape)result.Canvas.Shapes[0]).Radius);
        }

        /// <summary>
        /// An empty program (or null) runs and draws nothing.
        /// </summary>
        [TestMethod]
        public void Run_EmptyProgram_Succeeds()
        {
            RunResult empty = new ProgramRunner().Run(string.Empty);
            RunResult nothing = new ProgramRunner().Run(null!);

            Assert.IsTrue(empty.Succeeded);
            Assert.IsTrue(nothing.Succeeded);
            Assert.AreEqual(0, empty.CommandCount);
        }

        /// <summary>
        /// The result of a run can be turned straight into an SVG image for the web version.
        /// </summary>
        [TestMethod]
        public void Run_ThenRenderSvg_ContainsTheDrawing()
        {
            RunResult result = new ProgramRunner().Run("pen 0,255,0\nmoveto 50,60\ncircle 25");

            string svg = SvgRenderer.Render(result.Canvas);

            Assert.Contains("<circle cx=\"50\" cy=\"60\" r=\"25\" fill=\"none\" stroke=\"rgb(0,255,0)\"", svg);
        }
    }
}
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- Visitor pattern: `Shape` now has an abstract `Accept(IShapeVisitor)`, and each shape record overrides it to call the `Visit` overload for its own type. `SvgRenderer` implements `IShapeVisitor`, so turning a drawing into SVG needs no type switch, and another output format can be added as another visitor without touching the shapes.
- `SvgRenderer.Render(canvas)` writes the `<svg>` element with the canvas size, a background rectangle, then calls `Accept` on every shape in drawing order. Numbers are written with `CultureInfo.InvariantCulture` so a computer set to another language cannot write "2,5" instead of "2.5". Text goes through `WebUtility.HtmlEncode`, and `dominant-baseline="hanging"` puts the top of the text at the pen position, as in the desktop app.
- Facade pattern: `ProgramRunner.Run()` hides the Canvas, StoredProgram, CommandFactory and Parser behind one method and returns a `RunResult`. It catches `ParserException` (syntax errors, nothing runs), `BOOSEException` (run-time errors, partial drawing kept) and any other exception, using the same messages the desktop app showed before.
- `MainWindow.OnRunClicked()` is now three lines: run with `ProgramRunner`, show the canvas, show the message. So the desktop app and the web version cannot behave differently.

**Critique (drafted with AI help, checked and edited by me):**
- The AI wrote two wrong test programs (a `tri` command that does not exist, and `write hello` without quotes). The tests caught both, but it shows the AI sometimes forgets the rules of the language it built.
- The SVG text uses the browser's sans-serif font, so text width will not be exactly the same as in the desktop app.
- `ProgramRunner` catches every exception, which keeps the web server from crashing but could hide a real bug in the interpreter behind a short "Unexpected error" message.
- Adding `Accept` to the shapes changed a file from Feature 1. It is a small change, but the Visitor pattern means every new kind of shape now needs a new method in `IShapeVisitor` and in every visitor.
- Dr Mullier has not confirmed the web version yet; the AI went ahead because the brief names it as an example.

**Commit:** Feature 5 part 1: SVG renderer (Visitor pattern) and ProgramRunner facade shared by the desktop app, with unit tests

---

### Entry 82 – 2027-01-01 23:33 – Branch: `feature5-boose-web` (no code)

**Prompt:**
```
what are we doing in feature 5?
```
[No screenshot]

**AI response (full):**
````
**Feature 5 is a web version of your BOOSE program.**

At the moment, BOOSE only runs as a desktop app on your Mac. Feature 5 adds a **web page** that does the same job: you type a BOOSE program in the browser, click **Run**, and the drawing appears on the page. It uses the **same BOOSE library** as the desktop app, so every command, error message and example works in exactly the same way.

**Why this one?** The brief says Feature 5 must be *"something major and not just more of the same"*, and it gives **"web version"** as its first example. Duncan also mentioned a web interface in his video. It shows that your library is properly separate from the app, because two different apps (desktop and web) use it without changing it.

**The 3 parts (3 commits, then pull request #9):**

| Part | What it adds | What you'll see |
|---|---|---|
| **1** (the zip I just sent) | The library can turn a drawing into **SVG**, a picture format that browsers can show. Also a single `ProgramRunner` class that runs programs for both apps. Adds 2 new design patterns: **Visitor** and **Facade**. | The desktop app looks the same as before (it now uses `ProgramRunner`). |
| **2** | A new project, **BOOSEWeb**: a small web server and a web page with a program box, a **Run** button, the drawing and the messages. | Run `dotnet run`, open the page in your browser, type a program, and see it drawn. |
| **3** | A **drop-down list of all of Duncan's example programs**, a **Download drawing** button, and **Ctrl+Enter** to run. | Pick an example, click Run, and save the picture. |

**How you'll use it:** one command in the terminal starts it, then you open a link such as `http://localhost:5080` in your browser. Nothing goes on the internet; it runs only on your Mac. It needs **no extra downloads**.

In your demo video, you can show the same program running in both the desktop app and the web page.

When you're ready, carry on with the steps for part 1.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI explained the plan in simple terms before I ran anything, and linked it to the brief's own example ("web version").

---

### Entry 83 – 2027-01-01 23:34 – Branch: `feature5-boose-web` (no code)

**Prompt:**
```
okay
```
[No screenshot]

**AI response (full):**
````
Go ahead with the part 1 steps from my earlier message. The first one is:
```
cd ~/Desktop/ASEportfolio2026
```

Send me a screenshot when you've done steps 1–5, or straight away if any number doesn't match.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 84 – 2027-01-01 23:36 – Branch: `feature5-boose-web` (no code)

**Prompt:**
```
HERE
```
[Screenshot: git checkout -b feature5-boose-web, unzip of f5_part1.zip (7 files), dotnet build succeeded, dotnet test "total: 172, failed: 0, succeeded: 172"]

**AI response (full):**
````
You're on the new branch `feature5-boose-web`, the build has no warnings, and **all 172 tests pass**.

Next, add the log entries and commit. Run these **one at a time**:
```
cd ~/Desktop/ASEportfolio2026
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should say **75**. Then run this line **only once**:
```
cat ~/Downloads/log_entries_75_81.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should now say **82**.
```
git add --dry-run . | wc -l
```
That should say **8**.

If you got **82** and **8**, commit and push:
```
git add .
```
```
git commit -m "Feature 5 part 1: SVG renderer (Visitor pattern) and ProgramRunner facade shared by the desktop app, with unit tests"
```
```
git push -u origin feature5-boose-web
```

Then do the quick app check:
```
dotnet run --project 02Assignment2_BOOSE_ProgrammingLanguage/BOOSEApp
```
Load **3IfsAndLoops** → **3unrestrictedFors.boose** and click **Run**. You should see the rings, and the message should say "14 commands, 41 shapes drawn".

📸 Send me a screenshot of the terminal and one of the app. **Then close the BOOSE window** before you type anything else.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 85 – 2027-01-01 23:38 – Branch: `feature5-boose-web`

**Prompt:**
```
HERE
```
[Screenshot: the desktop app running 3unrestrictedFors.boose – red, green and blue rings; message "Program ran successfully: 14 commands, 41 shapes drawn." I did not send a terminal screenshot]

**AI actions:** Because the terminal screenshot was missing, the AI fetched my repo (read-only) to check part 1: commit adaa99b (parent ccfc242), all 7 files identical to its copies, and the log with 82 headings, byte-for-byte the previous log plus log_entries_75_81.md. It wrote the `BOOSEWeb` project (server, request/response records, settings and the web page) and added it to `BOOSE.sln` with `dotnet sln add`. It built it without any NuGet packages, started the server and tested it with curl: the page loads, a correct program returns its drawing, syntax errors are returned as a list, text such as "a<b" is escaped, a program of 100,001 characters gets a 400 error, and an empty request runs an empty program. It took screenshots with headless Chrome of the page and of the SVG for extraRecursion.boose (10 blue rings and "6! = 720", the same as the desktop app). It then checked that the zip builds on top of my pushed branch and that the 172 tests still pass.

**AI response (full):**
````
**The app check passed:** the rings look the same as before, and it says "14 commands, 41 shapes drawn", so the desktop app works through `ProgramRunner`.

**Part 1 is on GitHub.** I checked it read-only:
- Commit `adaa99b` comes straight after `main`.
- All 7 files are identical to mine.
- The log has **82** headings, and it matches exactly.

## Part 2: the web version itself (`f5_part2.zip`, 5 files)

**What it adds:**
- **A new project, `BOOSEWeb`,** added to `BOOSE.sln`. It's a small web server (ASP.NET Core, which is already part of .NET, so there's **nothing to download**) that uses the same BOOSE library.
- **A web page** laid out like the desktop app: the program box on the left, the drawing (640 × 480, grey) on the right, **Run** and **Clear** buttons, and the messages box underneath.
- **How it works:** the page sends the program to the server (`POST /api/run`). The server runs it with `ProgramRunner` and sends back the message, any syntax errors, and the drawing as SVG (made by `SvgRenderer` from part 1). The page then shows it. The messages are exactly the same as the desktop app's. Successful runs show in green and errors in red.
- **Safety:** it only runs on your own computer (`localhost`), and a program over 100,000 characters is refused, so one huge request can't overload it.

I ran the server here and tested it: the page loads, a correct program comes back with its drawing, syntax errors come back listed, and the `extraRecursion` drawing looks the same as in the desktop app.

There are **no new unit tests** in this part: the web project is a thin layer over `ProgramRunner` and `SvgRenderer`, which were tested in part 1. Still **172 tests**.

**The log file** `log_entries_82_85.md` covers your last four messages and this part.

## On your Mac

**1. Download both files, then run these one at a time:**
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f5_part2.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
You should see **4 projects succeed** (BOOSE, BOOSE.Tests, BOOSEApp and **BOOSEWeb**) and no warnings.
```
dotnet test
```
That should give **total: 172, failed: 0, succeeded: 172**. **If either doesn't, stop here** and send me a screenshot.

**2. Add the log.** Check the count first:
```
cd ~/Desktop/ASEportfolio2026
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should say **82**. Then run this line **only once**:
```
cat ~/Downloads/log_entries_82_85.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should now say **86**.
```
git add --dry-run . | wc -l
```
That should say **6**: the 5 files from the zip plus the log.

**3. If you got 4 projects, 172, 82, 86 and 6, commit and push:**
```
git add .
```
```
git commit -m "Feature 5 part 2: BOOSEWeb web version (ASP.NET Core server and web page) that runs BOOSE programs in the browser"
```
```
git push
```

**4. Try the web version:**
```
dotnet run --project 02Assignment2_BOOSE_ProgrammingLanguage/BOOSEWeb
```
When it says **"BOOSE web version running"**, click this link to open it in your browser:

http://localhost:5080

Click **Run**. You should see the green circle and the red rectangle, and a green message. Then try a mistake, e.g. change `circle 50` to `circle`, and click Run. You should see a red syntax error message.

📸 Send me a screenshot of the terminal and one of the web page. **Then stop the server:** click in the terminal and press **Control + C**.

[Attached: f5_part2.zip containing the files below]

--- BOOSE.sln ---
```text

Microsoft Visual Studio Solution File, Format Version 12.00
# Visual Studio Version 17
VisualStudioVersion = 17.0.31903.59
MinimumVisualStudioVersion = 10.0.40219.1
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "BOOSE", "BOOSE\BOOSE.csproj", "{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "BOOSE.Tests", "BOOSE.Tests\BOOSE.Tests.csproj", "{4947304D-C15A-47A5-833B-2429B7A5E865}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "BOOSEApp", "BOOSEApp\BOOSEApp.csproj", "{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "BOOSEWeb", "BOOSEWeb\BOOSEWeb.csproj", "{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}"
EndProject
Global
	GlobalSection(SolutionConfigurationPlatforms) = preSolution
		Debug|Any CPU = Debug|Any CPU
		Debug|x64 = Debug|x64
		Debug|x86 = Debug|x86
		Release|Any CPU = Release|Any CPU
		Release|x64 = Release|x64
		Release|x86 = Release|x86
	EndGlobalSection
	GlobalSection(ProjectConfigurationPlatforms) = postSolution
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Debug|Any CPU.Build.0 = Debug|Any CPU
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Debug|x64.ActiveCfg = Debug|Any CPU
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Debug|x64.Build.0 = Debug|Any CPU
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Debug|x86.ActiveCfg = Debug|Any CPU
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Debug|x86.Build.0 = Debug|Any CPU
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Release|Any CPU.ActiveCfg = Release|Any CPU
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Release|Any CPU.Build.0 = Release|Any CPU
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Release|x64.ActiveCfg = Release|Any CPU
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Release|x64.Build.0 = Release|Any CPU
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Release|x86.ActiveCfg = Release|Any CPU
		{818131F1-E51A-42FD-9BBC-2CFFDDFCF775}.Release|x86.Build.0 = Release|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Debug|Any CPU.Build.0 = Debug|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Debug|x64.ActiveCfg = Debug|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Debug|x64.Build.0 = Debug|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Debug|x86.ActiveCfg = Debug|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Debug|x86.Build.0 = Debug|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Release|Any CPU.ActiveCfg = Release|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Release|Any CPU.Build.0 = Release|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Release|x64.ActiveCfg = Release|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Release|x64.Build.0 = Release|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Release|x86.ActiveCfg = Release|Any CPU
		{4947304D-C15A-47A5-833B-2429B7A5E865}.Release|x86.Build.0 = Release|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Debug|Any CPU.Build.0 = Debug|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Debug|x64.ActiveCfg = Debug|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Debug|x64.Build.0 = Debug|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Debug|x86.ActiveCfg = Debug|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Debug|x86.Build.0 = Debug|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Release|Any CPU.ActiveCfg = Release|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Release|Any CPU.Build.0 = Release|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Release|x64.ActiveCfg = Release|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Release|x64.Build.0 = Release|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Release|x86.ActiveCfg = Release|Any CPU
		{F7E7BEE1-A0B2-4A59-9BE1-01806C452893}.Release|x86.Build.0 = Release|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Debug|Any CPU.Build.0 = Debug|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Debug|x64.ActiveCfg = Debug|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Debug|x64.Build.0 = Debug|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Debug|x86.ActiveCfg = Debug|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Debug|x86.Build.0 = Debug|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Release|Any CPU.ActiveCfg = Release|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Release|Any CPU.Build.0 = Release|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Release|x64.ActiveCfg = Release|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Release|x64.Build.0 = Release|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Release|x86.ActiveCfg = Release|Any CPU
		{43EA1D3F-3DB4-4B40-8ECA-2898A2BE3EA0}.Release|x86.Build.0 = Release|Any CPU
	EndGlobalSection
	GlobalSection(SolutionProperties) = preSolution
		HideSolutionNode = FALSE
	EndGlobalSection
EndGlobal
```

--- BOOSEWeb/BOOSEWeb.csproj ---
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\BOOSE\BOOSE.csproj" />
  </ItemGroup>

</Project>
```

--- BOOSEWeb/Program.cs ---
```csharp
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
```

--- BOOSEWeb/WebModels.cs ---
```csharp
using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSEWeb
{
    /// <summary>
    /// What the web page sends to <c>POST /api/run</c>: the BOOSE program to run.
    /// </summary>
    /// <param name="Program">The program text from the page's program box.</param>
    public sealed record RunRequest(string? Program);

    /// <summary>
    /// What <c>POST /api/run</c> sends back to the web page (as JSON).
    /// </summary>
    /// <param name="Succeeded">True if the program compiled and ran to the end.</param>
    /// <param name="Message">The same message the desktop app shows.</param>
    /// <param name="SyntaxErrors">Every syntax error, or an empty list.</param>
    /// <param name="Svg">The drawing as an SVG image, ready to put in the page.</param>
    /// <param name="CommandCount">The number of commands in the compiled program.</param>
    public sealed record RunResponse(bool Succeeded, string Message, IReadOnlyList<string> SyntaxErrors, string Svg, int CommandCount)
    {
        /// <summary>
        /// Turns the library's <see cref="RunResult"/> into a response, drawing the canvas as SVG.
        /// </summary>
        /// <param name="result">The result from <see cref="ProgramRunner"/>.</param>
        /// <returns>The response for the page.</returns>
        public static RunResponse From(RunResult result)
        {
            return new RunResponse(result.Succeeded, result.Message, result.SyntaxErrors, SvgRenderer.Render(result.Canvas), result.CommandCount);
        }
    }

    /// <summary>
    /// Settings for the web version.
    /// </summary>
    public static class WebSettings
    {
        /// <summary>The address the web version runs on (only on this computer).</summary>
        public const string Url = "http://localhost:5080";

        /// <summary>The longest program (in characters) the server will run, so a huge request cannot overload it.</summary>
        public const int MaxProgramLength = 100_000;
    }
}
```

--- BOOSEWeb/wwwroot/index.html ---
```html
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>BOOSE Web - Kaushal Babu Yadav</title>
  <style>
    :root {
      --border: #c8c8c8;
      --text: #1d1d1f;
      --muted: #6e6e73;
      --error: #c00000;
      --ok: #1a7f37;
      --button: #e4e4e4;
    }
    * { box-sizing: border-box; }
    body {
      margin: 0;
      font-family: -apple-system, "Segoe UI", Roboto, sans-serif;
      color: var(--text);
      background: #f5f5f7;
    }
    header {
      padding: 12px 20px;
      background: #fff;
      border-bottom: 1px solid var(--border);
      display: flex;
      align-items: baseline;
      gap: 12px;
    }
    header h1 { margin: 0; font-size: 18px; }
    header span { color: var(--muted); font-size: 13px; }
    main {
      display: grid;
      grid-template-columns: minmax(280px, 1fr) auto;
      gap: 16px;
      padding: 16px 20px;
    }
    #program {
      width: 100%;
      height: 480px;
      resize: vertical;
      padding: 10px;
      font: 15px/1.4 Menlo, Consolas, monospace;
      border: 1px solid var(--border);
      border-radius: 4px;
      background: #fff;
    }
    .buttons { display: flex; gap: 8px; margin-top: 8px; }
    button {
      min-width: 110px;
      padding: 7px 14px;
      font-size: 15px;
      border: 1px solid var(--border);
      border-radius: 4px;
      background: var(--button);
      cursor: pointer;
    }
    button:hover { background: #d8d8d8; }
    button:disabled { opacity: 0.6; cursor: default; }
    #drawing {
      width: 640px;
      height: 480px;
      border: 1px solid var(--border);
      background: #808080;
    }
    #drawing svg { display: block; }
    #messages {
      grid-column: 1 / -1;
      min-height: 110px;
      margin: 0;
      padding: 10px;
      white-space: pre-wrap;
      font: 15px/1.4 -apple-system, "Segoe UI", Roboto, sans-serif;
      border: 1px solid var(--border);
      border-radius: 4px;
      background: #fff;
    }
    #messages.error { color: var(--error); }
    #messages.ok { color: var(--ok); }
  </style>
</head>
<body>
  <header>
    <h1>BOOSE Web</h1>
    <span>The web version of my BOOSE interpreter &ndash; the same BOOSE library as the desktop app</span>
  </header>

  <main>
    <section>
      <label for="program" hidden>BOOSE program</label>
      <textarea id="program" spellcheck="false">*demonstrate BOOSE working with no commands that violate restrictions
moveto 100,100
pen 0,255,0
circle 50
pen 255,0,0
moveto 150,50
rect 50,100
</textarea>
      <div class="buttons">
        <button id="run" type="button">Run</button>
        <button id="clear" type="button">Clear</button>
      </div>
    </section>

    <section id="drawing" aria-label="Drawing"></section>

    <pre id="messages" aria-live="polite"></pre>
  </main>

  <script>
    const programBox = document.getElementById("program");
    const drawing = document.getElementById("drawing");
    const messages = document.getElementById("messages");
    const runButton = document.getElementById("run");

    function showMessage(text, kind) {
      messages.textContent = text;
      messages.className = kind;
    }

    // Sends the program to the server, which runs it with the BOOSE library
    // and sends back the message and the drawing as an SVG image.
    async function runProgram() {
      runButton.disabled = true;
      try {
        const response = await fetch("/api/run", {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ program: programBox.value })
        });
        if (!response.ok) {
          showMessage(await response.text(), "error");
          return;
        }
        const result = await response.json();
        drawing.innerHTML = result.svg;
        showMessage(result.message, result.succeeded ? "ok" : "error");
      } catch (error) {
        showMessage("Could not reach the BOOSE server: " + error.message, "error");
      } finally {
        runButton.disabled = false;
      }
    }

    function clearDrawing() {
      drawing.innerHTML = "";
      showMessage("", "");
    }

    runButton.addEventListener("click", runProgram);
    document.getElementById("clear").addEventListener("click", clearDrawing);

    fetch("/api/about")
      .then(response => response.text())
      .then(text => showMessage(text, ""))
      .catch(() => { });
  </script>
</body>
</html>
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `BOOSEWeb.csproj` uses `Microsoft.NET.Sdk.Web`, which brings in ASP.NET Core from the .NET installation, so no packages are downloaded. It references the BOOSE library project, just like the desktop app does.
- `Program.cs` is an ASP.NET Core "minimal API": it serves the files in `wwwroot` (so http://localhost:5080 shows `index.html`), and maps `POST /api/run`, which checks the program's length, runs it with one shared `ProgramRunner`, and returns `RunResponse.From(result)`, and `GET /api/about`, which returns the same About text as the desktop app.
- `RunResponse.From()` copies the result's success flag, message, syntax errors and command count, and turns the canvas into SVG with `SvgRenderer.Render()`. ASP.NET Core turns the record into JSON with camelCase names (`succeeded`, `message`, `svg`…).
- In `index.html`, `runProgram()` uses `fetch` to post the program as JSON, then puts `result.svg` into the drawing area and shows the message in green or red. The Run button is disabled while a request is running, and a network failure shows "Could not reach the BOOSE server".

**Critique (drafted with AI help, checked and edited by me):**
- The page puts the SVG into the page with `innerHTML`. This is only safe because the SVG comes from my own server and `SvgRenderer` escapes all text; if the server ever sent untrusted SVG, this would be a security risk.
- There are no automated tests for the web endpoints, because testing an ASP.NET Core server properly needs an extra NuGet package (Microsoft.AspNetCore.Mvc.Testing). The AI tested it by hand with curl and Chrome instead, which is weaker evidence.
- The address is fixed to http://localhost:5080. If another program already uses port 5080 on my Mac, the server will not start.
- A program that loops 100,000 steps still runs on the server, so several slow requests at once could make it slow; this is fine on my own computer but would need limits on a real public server.
- The start-up program in `index.html` is a copy of the one in the desktop app, so if one is changed the other has to be changed too.

**Commit:** Feature 5 part 2: BOOSEWeb web version (ASP.NET Core server and web page) that runs BOOSE programs in the browser

---

### Entry 86 – 2027-01-01 23:45 – Branch: `feature5-boose-web` (no code)

**Prompt:**
```
HERE
```
[Screenshot: unzip of f5_part2.zip (5 files), dotnet build with 4 projects succeeded (BOOSE, BOOSEApp, BOOSE.Tests, BOOSEWeb), dotnet test 172 passed, grep 82, cat log_entries_82_85.md, grep 86, git add --dry-run 6]

**AI response (full):**
````
All the numbers are right: **4 projects** built (including **BOOSEWeb**), **172 tests** passed, the log went **82 → 86**, and **6** files are ready. Now commit and push. Run these **one at a time**:
```
git add .
```
```
git commit -m "Feature 5 part 2: BOOSEWeb web version (ASP.NET Core server and web page) that runs BOOSE programs in the browser"
```
```
git push
```

Then start the web version:
```
dotnet run --project 02Assignment2_BOOSE_ProgrammingLanguage/BOOSEWeb
```
When it says **"BOOSE web version running"**, click this link:

http://localhost:5080

Click **Run**: you should see the green circle, the red rectangle and a green message. Then change `circle 50` to `circle` and click **Run**: you should see a red error.

📸 Send me a screenshot of the terminal and one of the web page. **Then stop the server:** click in the terminal and press **Control + C**.
````

**Critique (drafted with AI help, checked and edited by me):** No issues.

---

### Entry 87 – 2027-01-01 23:47 – Branch: `feature5-boose-web` (no code)

**Prompt:**
```
HERE
```
[Screenshot: git commit "[feature5-boose-web 2f0e337] Feature 5 part 2…" (6 files changed, 839 insertions), git push "adaa99b..2f0e337", then dotnet run for BOOSEWeb: "BOOSE web version running. Open http://localhost:5080…", "Now listening on: http://localhost:5080", content root …/BOOSEWeb]

**AI response (full):**
````
Part 2 is on GitHub. I checked it without changing anything:
- **Commit:** `2f0e337` comes straight after part 1.
- **Files:** all 12 Feature 5 files match my copies.
- **Log:** it has **86** headings.

The web server is running too: the terminal says **"Now listening on: http://localhost:5080"**.

**Leave the terminal as it is** and open the page in your browser by clicking this link:

http://localhost:5080

1. Click **Run**. You should see the green circle, the red rectangle and a green message.
2. Change `circle 50` to `circle` and click **Run** again. You should see a red error message.

📸 Send me a screenshot of the browser. **Then stop the server:** click in the terminal and press **Control + C**.
````

**Critique (drafted with AI help, checked and edited by me):** No issues. The AI checked commit 2f0e337 on GitHub (12 files identical, log 86) and told me to leave the server running while I opened the page.

---

### Entry 88 – 2027-01-01 23:48 – Branch: `feature5-boose-web`

**Prompt:**
```
HERE
```
[Screenshot: the BOOSE Web page at localhost:5080 in my browser – the start-up program on the left, a green circle and a red rectangle on the grey drawing area, and the green message "Program ran successfully: 6 commands, 2 shapes drawn." I did not try the syntax error test]

**AI actions:** The AI wrote part 3: an `ExampleCatalog` class in the library, two new endpoints in `BOOSEWeb/Program.cs`, and a drop-down list, a Download drawing button and a Ctrl/Cmd+Enter shortcut in `index.html`. It started the server and tested the new endpoints with curl: the list of examples comes back as JSON, a listed example's text comes back, and both `../BOOSE.sln` and `../../README.md` give 404. It took a headless Chrome screenshot of the new page. Its `ExampleCatalogTests` use `[TestInitialize]` and `[TestCleanup]`, which its stand-in for MSTest did not support, so it added them to the stand-in. All 176 tests then passed, including after unzipping the zip on top of my pushed branch, and the web project built.

**AI response (full):**
````
**The web version works:** the green circle and red rectangle in the browser, exactly like the desktop app, and the green message "Program ran successfully: 6 commands, 2 shapes drawn."

## Part 3: examples, download and a shortcut (`f5_part3.zip`, 4 files)

**What it adds to the web page:**
- **A drop-down list, "Load an example program…"**, with all of Duncan's example programs (and your `extraRecursion`). Pick one and it goes into the program box, then click Run.
- **A "Download drawing" button** that saves the drawing as `boose-drawing.svg`. It opens in any browser or image app, which is handy for your README or demo.
- **Ctrl+Enter** (or **Cmd+Enter**) in the program box runs the program.

**In the library:** a new `ExampleCatalog` class finds the `.boose` files in `ExamplePrograms` and reads them. **Only files in its list can be read**, so a trick request like `../../secret.txt` can't read other files on your Mac. I tested this with the running server: `../BOOSE.sln` gives "There is no example called…" (404).

**Tests:** 4 new in `ExampleCatalogTests` (listing, reading, refusing anything not in the list, and a missing folder), **176 in total**. I unzipped it on top of your pushed branch: no warnings, all 176 pass, and the web project builds.

**The log file** `log_entries_86_88.md` covers your last three messages and this part.

## On your Mac

**1.** If the web server is still running, **stop it:** click in the terminal and press **Control + C**.

**2. Download both files, then run these one at a time:**
```
cd ~/Desktop/ASEportfolio2026
```
```
unzip -o ~/Downloads/f5_part3.zip -d .
```
```
cd 02Assignment2_BOOSE_ProgrammingLanguage
```
```
dotnet build
```
```
dotnet test
```
You should see **4 projects succeed**, no warnings, and **total: 176, failed: 0, succeeded: 176**. **If you don't, stop here** and send me a screenshot.

**3. Add the log.** Check the count first:
```
cd ~/Desktop/ASEportfolio2026
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should say **86**. Then run this line **only once**:
```
cat ~/Downloads/log_entries_86_88.md >> 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
```
grep -c "^### Entry" 02Assignment2_BOOSE_ProgrammingLanguage/AI_programming_log.md
```
That should now say **89**.
```
git add --dry-run . | wc -l
```
That should say **5**: the 4 files from the zip plus the log.

**4. If you got 176, 86, 89 and 5, commit and push:**
```
git add .
```
```
git commit -m "Feature 5 part 3: example program list, download drawing and Ctrl+Enter in the web version, with unit tests"
```
```
git push
```

**5. Try it:**
```
dotnet run --project 02Assignment2_BOOSE_ProgrammingLanguage/BOOSEWeb
```
Click http://localhost:5080. Choose **4Methods/extraRecursion.boose** from the drop-down list, then press **Cmd+Enter**. You should see the 10 blue rings and **6! = 720**.

📸 Send me a screenshot of the terminal and one of the web page. **Then stop the server with Control + C.**

[Attached: f5_part3.zip containing the files below]

--- BOOSE/BOOSEarchitecture/ExampleCatalog.cs ---
```csharp
namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// One example program found by an <see cref="ExampleCatalog"/>.
    /// </summary>
    /// <param name="Folder">The folder it is in, e.g. "3IfsAndLoops".</param>
    /// <param name="Name">The file name, e.g. "3unrestrictedFors.boose".</param>
    public sealed record ExampleProgram(string Folder, string Name)
    {
        /// <summary>The path used to ask for the program, e.g. "3IfsAndLoops/3unrestrictedFors.boose".</summary>
        public string Path => Folder + "/" + Name;
    }

    /// <summary>
    /// Finds the example .boose programs in a folder (one sub-folder per feature, like
    /// ExamplePrograms) and reads them. Only files that are in the list can be read, so a
    /// request such as "../../secret.txt" cannot read any other file on the computer.
    /// </summary>
    public sealed class ExampleCatalog
    {
        private readonly string root;

        /// <summary>
        /// Creates a catalogue for a folder.
        /// </summary>
        /// <param name="rootFolder">The folder that holds the example sub-folders.</param>
        public ExampleCatalog(string rootFolder)
        {
            root = System.IO.Path.GetFullPath(rootFolder);
        }

        /// <summary>
        /// Lists every .boose file one level down (folder/file), sorted by folder and then by name.
        /// Returns an empty list if the folder does not exist.
        /// </summary>
        /// <returns>The example programs.</returns>
        public IReadOnlyList<ExampleProgram> List()
        {
            if (!Directory.Exists(root))
            {
                return System.Array.Empty<ExampleProgram>();
            }

            return Directory.GetDirectories(root)
                .SelectMany(folder => Directory.GetFiles(folder, "*.boose")
                    .Select(file => new ExampleProgram(System.IO.Path.GetFileName(folder), System.IO.Path.GetFileName(file))))
                .OrderBy(e => e.Folder, StringComparer.Ordinal)
                .ThenBy(e => e.Name, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>
        /// Reads an example program, if the path is one of the programs in <see cref="List"/>.
        /// </summary>
        /// <param name="path">The path, e.g. "3IfsAndLoops/3unrestrictedFors.boose".</param>
        /// <returns>The program text, or null if there is no such example.</returns>
        public string? Read(string? path)
        {
            ExampleProgram? example = List().FirstOrDefault(e => e.Path == path);
            return example == null ? null : File.ReadAllText(System.IO.Path.Combine(root, example.Folder, example.Name));
        }
    }
}
```

--- BOOSEWeb/Program.cs ---
```csharp
using BOOSE;
using BOOSE.BOOSEarchitecture;
using BOOSEWeb;

// The web version of BOOSE. It uses the same BOOSE library as the desktop app:
// the page sends the program to POST /api/run, ProgramRunner compiles and runs it,
// and the drawing comes back as an SVG image (see SvgRenderer) to show in the browser.
// The page can also load the example programs (GET /api/examples) and download the drawing.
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

// Dr Mullier's example programs (and mine), from the ExamplePrograms folder next to this project.
var examples = new ExampleCatalog(Path.Combine(app.Environment.ContentRootPath, "..", "ExamplePrograms"));

app.MapGet("/api/examples", () => Results.Ok(examples.List()));

app.MapGet("/api/examples/text", (string path) =>
{
    string? text = examples.Read(path);
    return text == null ? Results.NotFound($"There is no example called \"{path}\".") : Results.Text(text);
});

Console.WriteLine($"BOOSE web version running. Open {WebSettings.Url} in your browser. Press Ctrl+C to stop.");
app.Run();
```

--- BOOSEWeb/wwwroot/index.html ---
```html
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>BOOSE Web - Kaushal Babu Yadav</title>
  <style>
    :root {
      --border: #c8c8c8;
      --text: #1d1d1f;
      --muted: #6e6e73;
      --error: #c00000;
      --ok: #1a7f37;
      --button: #e4e4e4;
    }
    * { box-sizing: border-box; }
    body {
      margin: 0;
      font-family: -apple-system, "Segoe UI", Roboto, sans-serif;
      color: var(--text);
      background: #f5f5f7;
    }
    header {
      padding: 12px 20px;
      background: #fff;
      border-bottom: 1px solid var(--border);
      display: flex;
      align-items: baseline;
      gap: 12px;
    }
    header h1 { margin: 0; font-size: 18px; }
    header span { color: var(--muted); font-size: 13px; }
    main {
      display: grid;
      grid-template-columns: minmax(280px, 1fr) auto;
      gap: 16px;
      padding: 16px 20px;
    }
    #program {
      width: 100%;
      height: 480px;
      resize: vertical;
      padding: 10px;
      font: 15px/1.4 Menlo, Consolas, monospace;
      border: 1px solid var(--border);
      border-radius: 4px;
      background: #fff;
    }
    .buttons { display: flex; gap: 8px; margin-top: 8px; }
    button {
      min-width: 110px;
      padding: 7px 14px;
      font-size: 15px;
      border: 1px solid var(--border);
      border-radius: 4px;
      background: var(--button);
      cursor: pointer;
    }
    button:hover { background: #d8d8d8; }
    button:disabled { opacity: 0.6; cursor: default; }
    select {
      padding: 7px 8px;
      font-size: 15px;
      border: 1px solid var(--border);
      border-radius: 4px;
      background: #fff;
      max-width: 100%;
    }
    .hint { color: var(--muted); font-size: 13px; margin-top: 6px; }
    #drawing {
      width: 640px;
      height: 480px;
      border: 1px solid var(--border);
      background: #808080;
    }
    #drawing svg { display: block; }
    #messages {
      grid-column: 1 / -1;
      min-height: 110px;
      margin: 0;
      padding: 10px;
      white-space: pre-wrap;
      font: 15px/1.4 -apple-system, "Segoe UI", Roboto, sans-serif;
      border: 1px solid var(--border);
      border-radius: 4px;
      background: #fff;
    }
    #messages.error { color: var(--error); }
    #messages.ok { color: var(--ok); }
  </style>
</head>
<body>
  <header>
    <h1>BOOSE Web</h1>
    <span>The web version of my BOOSE interpreter &ndash; the same BOOSE library as the desktop app</span>
  </header>

  <main>
    <section>
      <label for="program" hidden>BOOSE program</label>
      <textarea id="program" spellcheck="false">*demonstrate BOOSE working with no commands that violate restrictions
moveto 100,100
pen 0,255,0
circle 50
pen 255,0,0
moveto 150,50
rect 50,100
</textarea>
      <div class="buttons">
        <button id="run" type="button">Run</button>
        <button id="clear" type="button">Clear</button>
        <button id="download" type="button" disabled>Download drawing</button>
      </div>
      <div class="buttons">
        <label for="examples" hidden>Example programs</label>
        <select id="examples">
          <option value="">Load an example program…</option>
        </select>
      </div>
      <p class="hint">Tip: press Ctrl+Enter (or Cmd+Enter on a Mac) in the program box to run it.</p>
    </section>

    <section id="drawing" aria-label="Drawing"></section>

    <pre id="messages" aria-live="polite"></pre>
  </main>

  <script>
    const programBox = document.getElementById("program");
    const drawing = document.getElementById("drawing");
    const messages = document.getElementById("messages");
    const runButton = document.getElementById("run");
    const downloadButton = document.getElementById("download");
    const examplesList = document.getElementById("examples");
    let lastSvg = "";

    function showMessage(text, kind) {
      messages.textContent = text;
      messages.className = kind;
    }

    // Sends the program to the server, which runs it with the BOOSE library
    // and sends back the message and the drawing as an SVG image.
    async function runProgram() {
      runButton.disabled = true;
      try {
        const response = await fetch("/api/run", {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ program: programBox.value })
        });
        if (!response.ok) {
          showMessage(await response.text(), "error");
          return;
        }
        const result = await response.json();
        drawing.innerHTML = result.svg;
        lastSvg = result.svg;
        downloadButton.disabled = false;
        showMessage(result.message, result.succeeded ? "ok" : "error");
      } catch (error) {
        showMessage("Could not reach the BOOSE server: " + error.message, "error");
      } finally {
        runButton.disabled = false;
      }
    }

    function clearDrawing() {
      drawing.innerHTML = "";
      lastSvg = "";
      downloadButton.disabled = true;
      showMessage("", "");
    }

    // Saves the last drawing as an SVG file (it can be opened in any browser or image editor).
    function downloadDrawing() {
      const blob = new Blob([lastSvg], { type: "image/svg+xml" });
      const link = document.createElement("a");
      link.href = URL.createObjectURL(blob);
      link.download = "boose-drawing.svg";
      link.click();
      URL.revokeObjectURL(link.href);
    }

    // Fills the drop-down list with the example programs from the server.
    async function loadExampleList() {
      try {
        const response = await fetch("/api/examples");
        const list = await response.json();
        for (const example of list) {
          const option = document.createElement("option");
          option.value = example.path;
          option.textContent = example.path;
          examplesList.appendChild(option);
        }
      } catch (error) {
        showMessage("Could not load the example programs: " + error.message, "error");
      }
    }

    // Puts the chosen example program in the program box.
    async function loadExample() {
      if (!examplesList.value) {
        return;
      }
      const response = await fetch("/api/examples/text?path=" + encodeURIComponent(examplesList.value));
      if (response.ok) {
        programBox.value = await response.text();
        showMessage("Loaded " + examplesList.value + ". Click Run to run it.", "");
      } else {
        showMessage(await response.text(), "error");
      }
    }

    runButton.addEventListener("click", runProgram);
    document.getElementById("clear").addEventListener("click", clearDrawing);
    downloadButton.addEventListener("click", downloadDrawing);
    examplesList.addEventListener("change", loadExample);
    programBox.addEventListener("keydown", event => {
      if (event.key === "Enter" && (event.ctrlKey || event.metaKey)) {
        event.preventDefault();
        runProgram();
      }
    });
    loadExampleList();

    fetch("/api/about")
      .then(response => response.text())
      .then(text => showMessage(text, ""))
      .catch(() => { });
  </script>
</body>
</html>
```

--- BOOSE.Tests/ExampleCatalogTests.cs ---
```csharp
using BOOSE.BOOSEarchitecture;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="ExampleCatalog"/>, which the web version uses to list and load example programs.
    /// Each test builds its own folder of example files in the temporary folder.
    /// </summary>
    [TestClass]
    public sealed class ExampleCatalogTests
    {
        private string root = string.Empty;

        /// <summary>
        /// Makes a new folder with two feature folders, two .boose files, a file that is not .boose,
        /// a .boose file at the top level (not in a feature folder) and a secret file next to the folder.
        /// </summary>
        [TestInitialize]
        public void MakeExampleFolder()
        {
            string parent = Path.Combine(Path.GetTempPath(), "boose-examples-" + Guid.NewGuid().ToString("N"));
            root = Path.Combine(parent, "ExamplePrograms");
            Directory.CreateDirectory(Path.Combine(root, "2Variables"));
            Directory.CreateDirectory(Path.Combine(root, "1BasicDrawing"));
            File.WriteAllText(Path.Combine(root, "2Variables", "ints.boose"), "int x = 1");
            File.WriteAllText(Path.Combine(root, "1BasicDrawing", "circle.boose"), "circle 50");
            File.WriteAllText(Path.Combine(root, "1BasicDrawing", "notes.txt"), "not a program");
            File.WriteAllText(Path.Combine(root, "top.boose"), "circle 1");
            File.WriteAllText(Path.Combine(parent, "secret.boose"), "secret");
        }

        /// <summary>
        /// Deletes the test folder.
        /// </summary>
        [TestCleanup]
        public void DeleteExampleFolder()
        {
            Directory.Delete(Path.GetDirectoryName(root)!, true);
        }

        /// <summary>
        /// Only .boose files inside feature folders are listed, sorted by folder and name.
        /// </summary>
        [TestMethod]
        public void List_FindsBooseFilesInFeatureFolders_Sorted()
        {
            IReadOnlyList<ExampleProgram> list = new ExampleCatalog(root).List();

            Assert.AreEqual("1BasicDrawing/circle.boose|2Variables/ints.boose", string.Join("|", list.Select(e => e.Path)));
            Assert.AreEqual("1BasicDrawing", list[0].Folder);
            Assert.AreEqual("circle.boose", list[0].Name);
        }

        /// <summary>
        /// A listed example can be read.
        /// </summary>
        [TestMethod]
        public void Read_ListedExample_ReturnsItsText()
        {
            Assert.AreEqual("circle 50", new ExampleCatalog(root).Read("1BasicDrawing/circle.boose"));
        }

        /// <summary>
        /// Anything that is not in the list gives null: unknown names, files that are not .boose,
        /// and paths that try to leave the folder.
        /// </summary>
        [TestMethod]
        public void Read_PathNotInList_ReturnsNull()
        {
            var catalog = new ExampleCatalog(root);

            Assert.IsNull(catalog.Read("1BasicDrawing/missing.boose"));
            Assert.IsNull(catalog.Read("1BasicDrawing/notes.txt"));
            Assert.IsNull(catalog.Read("top.boose"));
            Assert.IsNull(catalog.Read("../secret.boose"));
            Assert.IsNull(catalog.Read("1BasicDrawing/../../secret.boose"));
            Assert.IsNull(catalog.Read(null));
        }

        /// <summary>
        /// A folder that does not exist gives an empty list instead of an error.
        /// </summary>
        [TestMethod]
        public void List_MissingFolder_IsEmpty()
        {
            Assert.IsEmpty(new ExampleCatalog(Path.Combine(root, "nothing-here")).List());
        }
    }
}
```

````

**Explanation of the code (drafted with AI help, checked and edited by me):**
- `ExampleCatalog.List()` looks one level down in the examples folder (`ExamplePrograms/<feature folder>/*.boose`) and returns `ExampleProgram` records sorted by folder and name. A missing folder gives an empty list.
- `ExampleCatalog.Read(path)` only reads a file if `path` exactly matches the `Path` of one of the listed examples. It never joins the user's text onto a file path directly, so `..` tricks cannot escape the folder.
- `Program.cs` creates the catalogue for the `ExamplePrograms` folder next to the BOOSEWeb project (`ContentRootPath/../ExamplePrograms`) and adds `GET /api/examples` (the list as JSON) and `GET /api/examples/text?path=…` (the program text, or 404).
- In `index.html`, `loadExampleList()` fills the drop-down list when the page opens, `loadExample()` puts the chosen program in the box, `downloadDrawing()` saves the last SVG with a `Blob` and a temporary link, and a `keydown` handler runs the program on Ctrl+Enter or Cmd+Enter.

**Critique (drafted with AI help, checked and edited by me):**
- `Read()` lists the whole folder every time it is called. That is fine for 17 small files, but it would be slow for a big folder.
- The examples folder is found relative to the BOOSEWeb project folder, so it works with `dotnet run --project`, but if the web app were published somewhere else the drop-down list would be empty.
- Duncan's files start with a byte order mark; the web page puts it into the program box invisibly. The parser removes it, so it does no harm, but it is hidden text in the box.
- The Download drawing button saves an SVG file, not a PNG. SVG opens in browsers, but some programs (and the marking form) may expect a normal image.
- I did not do the syntax error test from Entry 87, so that check is still only covered by the AI's curl test and the unit tests.

**Commit:** Feature 5 part 3: example program list, download drawing and Ctrl+Enter in the web version, with unit tests

---
