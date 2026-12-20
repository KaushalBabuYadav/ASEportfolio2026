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
