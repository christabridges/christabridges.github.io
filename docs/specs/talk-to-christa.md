# Spec: Talk to Christa in the TARDIS Console Room

## 1. Overview

When the visitor is in the TARDIS Console Room, they should be able to talk to Christa (the character already present in the room description) to learn more about her work history and skills, to ask what personal development project she is currently working on, and to download her CV.

This spec adds a small, stateless conversation feature to the existing command-driven game: a `talk` command (with a few natural aliases and topic arguments) that prints Christa's responses into the console output, plus a CV download triggered from the browser.

- **Primary goal:** let visitors learn about Christa's professional background and skills without leaving the TARDIS Console Room.
- **Secondary goal:** provide a one-command path to downloading Christa's CV (PDF).
- **Non-goal:** a full branching dialogue/NPC system or conversation state. Commands remain stateless and self-contained, consistent with the existing `goto`/`view` commands.

## 2. Scope

### In scope
- New `talk`/`ask`/`chat` commands available only in `TARDISConsoleRoom`.
- Topic arguments: work history, skills, current project, and CV download.
- A small content holder for Christa's profile data (work history, skills, CV metadata, response copy).
- CV asset under `wwwroot/cv/` and a browser download helper.
- Help text updates for the TARDIS Console Room.
- Graceful handling of unknown topics.

### Out of scope
- Conversation state / multi-turn dialogue (e.g. "Christa is now listening").
- New locations or routes.
- Editing CV/profile content through a UI or CMS.
- Localisation work (see note in §11 if the `move-ui-strings-to-resx` spec has been applied).
- Generating or authoring the actual CV PDF content (the binary asset is supplied separately).

## 3. User experience

All interaction happens through the existing console input. Examples:

```
> talk
> talk history
> talk skills
> talk cv
> ask work
> chat resume
```

Christa's responses are printed as console output items (HTML allowed, rendered as `MarkupString`, consistent with existing output).

### 3.1 Command inventory

| Command | Arguments | Result |
|---|---|---|
| `talk` / `ask` / `chat` | (none) or `christa` | Prints Christa's greeting and the list of available topics. |
| `talk` / `ask` / `chat` | `history`, `work`, `experience`, `jobs`, `career` | Prints Christa's work history. |
| `talk` / `ask` / `chat` | `skills`, `tech`, `stack`, `technologies` | Prints Christa's technical skills. |
| `talk` / `ask` / `chat` | `softskills`, `soft`, `interpersonal` | Prints Christa's soft skills. |
| `talk` / `ask` / `chat` | `volunteering`, `volunteer`, `community` | Prints Christa's volunteering experience. |
| `talk` / `ask` / `chat` | `project`, `current`, `working`, `wip`, `now` | Prints the project Christa is currently working on. |
| `talk` / `ask` / `chat` | `cv`, `resume`, `download` | Prints a CV message with a download link and triggers a browser download of the PDF. |
| `project` | (none) | Shortcut for `talk project`. |
| (any of the above) | anything else | Prints a friendly "I'm not sure about that" message listing the valid topics. |

Topic matching is case-insensitive. Unknown topics are HTML-encoded before being echoed (see §9).

### 3.2 Discoverability

The TARDIS Console Room `help` output gains a line:

```
- talk [topic]: Talk to Christa (topics: history, skills, cv)
```

The room description may also gain a hint, e.g. "Christa peeks from behind the console. Try 'talk' to chat with her."

## 4. Content model

Profile content lives in a small static holder so it stays in one place and is easy to edit, mirroring how `Workshop` keeps its project dictionary.

### 4.1 Proposed file: `MyCorner/Content/ChristaProfile.cs`

```csharp
using System.Linq;

namespace MyCorner.Content {
    public record WorkHistoryEntry(string Role, string Organisation, string Period, string Summary);
    public record VolunteeringEntry(string Role, string Organisation, string Period, string Summary);

    public static class ChristaProfile {
        public const string CvPath = "cv/christa-bridges-cv.pdf";
        public const string CvFileName = "Christa-Bridges-CV.pdf";

        public static string CurrentProjectText { get; } = """
            Christa: "Right now I'm building this very site - the text-based game style personal website you're playing with. Blazor WebAssembly, C#/.NET, and a lot of fun."
            """;

        public static string TalkIntro { get; } = """
            Christa looks up from the console and smiles.<br><br>
            "Happy to chat! Ask me about my <b>work history</b>, <b>skills</b>, <b>soft skills</b>, <b>volunteering</b>, what I'm building right now, or grab my <b>CV</b>.<br>
            Try 'talk history', 'talk skills', 'talk softskills', 'talk volunteering', 'talk project', or 'talk cv'."
            """;

        public static IReadOnlyList<WorkHistoryEntry> WorkHistory { get; } = new[] {
            // TODO: replace placeholders with Christa's actual CV data.
            new WorkHistoryEntry("Software Developer", "TODO: Organisation", "TODO: Period",
                "TODO: Short summary of responsibilities and impact."),
        };

        public static string WorkHistoryText { get; } = $"""
            Christa: "Here's a quick tour of my career so far."<br><br>
            {string.Join("<br><br>", WorkHistory.Select(e =>
                $"<b>{e.Role}</b> - {e.Organisation} ({e.Period})<br>{e.Summary}"))}
            """;

        public static IReadOnlyList<VolunteeringEntry> Volunteering { get; } = new[] {
            // TODO: replace placeholders with Christa's actual volunteering data.
            new VolunteeringEntry("Volunteer", "TODO: Organisation", "TODO: Period",
                "TODO: Short summary of the role and impact."),
        };

        public static string VolunteeringText { get; } = $"""
            Christa: "I also give back where I can - here's some of that."<br><br>
            {string.Join("<br><br>", Volunteering.Select(e =>
                $"<b>{e.Role}</b> - {e.Organisation} ({e.Period})<br>{e.Summary}"))}
            """;

        public static IReadOnlyList<string> Skills { get; } = new[] {
            "C# / .NET",
            "Blazor WebAssembly",
            "ASP.NET Core",
            "SQL / data access",
            "AngularJS",
            "React",
            "Cloud (Azure/AWS)",
            "HTML, CSS, JavaScript",
        };

        public static string SkillsText { get; } = $"""
            Christa: "My main stack is backend .NET, but I dabble elsewhere too."<br><br>
            {string.Join("<br>", Skills.Select(s => $"- {s}"))}
            """;

        public static IReadOnlyList<string> SoftSkills { get; } = new[] {
            "Communication",
            "Teamwork / collaboration",
            "Problem solving",
            "Mentoring",
            "Adaptability",
            "Time management",
        };

        public static string SoftSkillsText { get; } = $"""
            Christa: "Beyond the tech, these are the things that help me work well with others."<br><br>
            {string.Join("<br>", SoftSkills.Select(s => $"- {s}"))}
            """;

        public static string CvMessage { get; } = $"""
            Christa: "Here's my CV!"<br><br>
            <a href="{CvPath}" target="_blank" rel="noopener noreferrer" download="{CvFileName}">
                Download {CvFileName}
            </a><br>
            It should start downloading automatically.
            """;
    }
}
```

Notes:
- Placeholders are explicitly marked `TODO` so they are easy to find and replace.
- `WorkHistoryText`/`SkillsText` are computed once at class load; if content becomes dynamic, convert to methods.
- If the `move-ui-strings-to-resx` spec has been applied, these string constants should instead be stored in the appropriate `.resx` file (`TardisConsoleRoom.resx` or `Common.resx`) and read via `IStringLocalizer`. The data structure (`WorkHistoryEntry` list) can remain in code; only the prose moves.

## 5. CV download design

### 5.1 Asset location
Add the CV binary at:

```
MyCorner/wwwroot/cv/christa-bridges-cv.pdf
```

Served by GitHub Pages at `/cv/christa-bridges-cv.pdf` (relative `cv/christa-bridges-cv.pdf` from the site root, consistent with `<base href="/" />`).

### 5.2 Browser-side download helper
Extend the existing `MyCorner/wwwroot/scripts/openInNewTab.js` (already referenced by `index.html`) with a `downloadFile` function:

```javascript
window.downloadFile = function (url, fileName) {
    const link = document.createElement('a');
    link.href = url;
    if (fileName) {
        link.download = fileName;
    }
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};
```

The command handler calls this via `IJSRuntime` and also prints an anchor (§4.1 `CvMessage`) as a fallback in case the browser blocks the programmatic download (popup/download restrictions) or JavaScript is unavailable. The anchor uses the `download` attribute so a manual click also downloads rather than navigating.

### 5.3 Why both
- Programmatic download gives the "download it for me" feel the feature asks for.
- The printed link guarantees the file is reachable even when the programmatic call is blocked, and is keyboard/screen-reader accessible.

## 6. Architecture changes

### 6.1 `MyCorner/Locations/TARDISConsoleRoom.cs`

Add `using System.Net;` and `using MyCorner.Content;`. Keep the existing constructor and navigation logic. Register the talk commands alongside `goto`/`go`:

```csharp
using Microsoft.JSInterop;
using MyCorner.Commands;
using MyCorner.Content;
using System.Net;

namespace MyCorner.Locations {
    public class TARDISConsoleRoom : Location {
        public TARDISConsoleRoom(IJSRuntime js) : base(js) {
            Name = "TARDIS Console Room";
            Description = """
            You are in the TARDIS Console Room. The cluttered console is in front of you, with Christa playing around with a personal development project.<br><br>

            Available exits:<br>
            - workshop (west): Through a door marked "Projects"<br><br>

            Christa peeks from behind the console. Try 'talk' to chat with her.
            """;
            this.InitialiseCommands();
        }

        protected override void RegisterLocationCommands() {
            RegisterCommands(["goto", "go"], args => { /* existing */ });

            var talkVerbs = new[] { "talk", "ask", "chat" };
            RegisterCommands(talkVerbs, args => {
                var topic = args.Length == 0
                    ? "intro"
                    : args[0].ToLowerInvariant();

                return topic switch {
                    "intro" or "christa" =>
                        Task.FromResult(CommandResult.Succeeded(ChristaProfile.TalkIntro)),
                    "history" or "work" or "experience" or "jobs" or "career" =>
                        Task.FromResult(CommandResult.Succeeded(ChristaProfile.WorkHistoryText)),
                    "skills" or "tech" or "stack" or "technologies" =>
                        Task.FromResult(CommandResult.Succeeded(ChristaProfile.SkillsText)),
                    "softskills" or "soft" or "interpersonal" =>
                        Task.FromResult(CommandResult.Succeeded(ChristaProfile.SoftSkillsText)),
                    "volunteering" or "volunteer" or "community" =>
                        Task.FromResult(CommandResult.Succeeded(ChristaProfile.VolunteeringText)),
                    "project" or "current" or "working" or "wip" or "now" =>
                        Task.FromResult(CommandResult.Succeeded(ChristaProfile.CurrentProjectText)),
                    "cv" or "resume" or "download" => DownloadCvAsync(),
                    _ => Task.FromResult(CommandResult.Failed(
                        $"I'm not sure about \"{WebUtility.HtmlEncode(topic)}\". " +
                        "Try 'talk', 'talk history', 'talk skills', 'talk softskills', 'talk volunteering', 'talk project', or 'talk cv'."))
                };
            });

            RegisterCommand("project", _ => Task.FromResult(CommandResult.Succeeded(ChristaProfile.CurrentProjectText)));
        }

        private async Task<CommandResult> DownloadCvAsync() {
            await js.InvokeVoidAsync("downloadFile", ChristaProfile.CvPath, ChristaProfile.CvFileName);
            return CommandResult.Succeeded(ChristaProfile.CvMessage);
        }

        protected override string GetLocationSpecificHelp() {
            return """
                Location-specific commands:<br>
                - goto workshop: Visit the project workshop<br>
                - project: Ask what Christa is currently working on<br>
                - talk [topic]: Talk to Christa (topics: history, skills, softskills, volunteering, project, cv)<br>
                """;
        }
    }
}
```

Note: if the `move-ui-strings-to-resx` spec is applied, the hardcoded strings above move to `TardisConsoleRoom.resx` and the handler reads them via `Room[...]`; the structure of the commands is unchanged.

### 6.2 `MyCorner/Content/ChristaProfile.cs`
New file as in §4.1.

### 6.3 `MyCorner/wwwroot/scripts/openInNewTab.js`
Add `window.downloadFile` as in §5.2.

### 6.4 `MyCorner/wwwroot/cv/christa-bridges-cv.pdf`
New binary asset (supplied separately).

### 6.5 No changes required to
- `ConsoleComponent.razor` (parser already splits verb + args; output already renders `MarkupString`).
- `Workshop.cs` (navigation unaffected).
- `Location.cs` base class.
- Routing / `App.razor`.

## 7. Migration steps

1. Create `MyCorner/Content/ChristaProfile.cs` with the data model and placeholder content (§4.1).
2. Add the `talk`/`ask`/`chat`/`project` commands and help lines to `TARDISConsoleRoom.cs` (§6.1).
3. Add `window.downloadFile` to `wwwroot/scripts/openInNewTab.js` (§5.2).
4. Add the CV PDF at `wwwroot/cv/christa-bridges-cv.pdf` (§5.1).
5. Optionally update the room description hint (§3.2).
6. Build: `dotnet build MyCorner/MyCorner.csproj`.
7. Publish: `dotnet publish MyCorner -c Release`.
8. Run Lighthouse CI: `npx @lhci/cli autorun`.
9. Replace all `TODO`/placeholder content in `ChristaProfile.cs` with Christa's real data and finalise the CV PDF.

## 8. Edge cases

- **No argument:** `talk` prints the greeting/menu, not an error.
- **Unknown topic:** echo is HTML-encoded; response lists valid topics.
- **Case differences:** normalised via `ToLowerInvariant()`.
- **Multi-word input:** parser splits on first space only (`Split(' ', 2)`), so `talk work history` yields topic `work` and ignores `history`. This matches existing behaviour (e.g. `view project name` joins args) — if multi-word topics are wanted later, join args with a space before matching. The spec deliberately keeps single-token topics for simplicity; `history`/`skills`/`cv` are single tokens.
- **Programmatic download blocked:** printed anchor remains usable.
- **Missing CV file:** link returns 404; build still succeeds. Acceptance criteria require the file to be present.
- **Other locations:** commands are not registered, so `talk` falls through to the generic unknown-command message. This is intended.

## 9. Security / safety

- Only the unknown topic (user input) is echoed, and it is HTML-encoded via `WebUtility.HtmlEncode`.
- All other output is from compile-time constants in `ChristaProfile`, so no injection risk.
- CV link is a relative path to a same-origin static asset; no open redirect.
- `downloadFile` only uses the provided URL/filename; both are compile-time constants in this spec.

## 10. Accessibility

- The printed CV anchor has descriptive link text ("Download Christa-Bridges-CV.pdf") and `rel="noopener noreferrer"`.
- Programmatic download is an enhancement, not the only path; the anchor is keyboard-focusable and screen-reader announced.
- No new interactive widgets are introduced; existing console input behaviour is unchanged.

## 11. Localisation note

If the `move-ui-strings-to-resx` spec has been implemented, the prose in `ChristaProfile` (`TalkIntro`, `WorkHistoryText`, `SkillsText`, `CvMessage`) and the new help line should be stored in `.resx` (most naturally `TardisConsoleRoom.resx`) and read through `IStringLocalizer<TardisConsoleRoom>`, keeping the `WorkHistoryEntry` data and `CvPath`/`CvFileName` constants in code. The command wiring in §6.1 is unaffected by this choice.

## 12. Testing

The repository currently has no test project. This feature must introduce tests for the new functionality (and, where practical, establish the test project that later features can extend).

### 12.1 Proposed test projects

**Unit tests (NUnit)**
- Path: `MyCorner.Tests/MyCorner.Tests.csproj`
- Framework: NUnit (`Microsoft.NET.Test.Sdk`, `NUnit`, `NUnit3TestAdapter`)
- Target framework: `net8.0`
- Project reference: `../MyCorner/MyCorner.csproj`
- Mocking: NSubstitute (`NSubstitute`) to substitute `IJSRuntime` and capture `downloadFile` calls.

**End-to-end tests (Playwright)**
- Path: `MyCorner.E2E/MyCorner.E2E.csproj`
- Framework: Playwright for .NET (`Microsoft.Playwright`, `Microsoft.Playwright.NUnit`), driven by the NUnit test runner.
- Target framework: `net8.0`
- Runs against the dev server (`http://localhost:5219`) in a real browser, covering the console interaction end to end.

### 12.2 Unit test cases (NUnit) (minimum)

- `Talk_NoArgs_ReturnsIntroMenu` — `talk` prints `ChristaProfile.TalkIntro`.
- `Talk_TopicChrista_ReturnsIntroMenu` — `talk christa` prints the intro.
- `Talk_History_ReturnsWorkHistory` — `talk history` (and aliases `work`/`experience`/`jobs`/`career`) prints `WorkHistoryText`.
- `Talk_Skills_ReturnsSkills` — `talk skills` (and aliases) prints `SkillsText`.
- `Talk_SoftSkills_ReturnsSoftSkills` — `talk softskills` (and aliases) prints `SoftSkillsText`.
- `Talk_Volunteering_ReturnsVolunteering` — `talk volunteering` (and aliases) prints `VolunteeringText`.
- `Talk_Cv_ReturnsCvMessage` — `talk cv` (and aliases) prints `CvMessage`.
- `Talk_Cv_TriggersDownload` — `talk cv` invokes `downloadFile` with `ChristaProfile.CvPath` and `ChristaProfile.CvFileName`.
- `Talk_Project_ReturnsCurrentProject` — `talk project` (and aliases) prints `ChristaProfile.CurrentProjectText`.
- `Project_Shortcut_ReturnsCurrentProject` — the `project` command behaves like `talk project`.
- `Talk_UnknownTopic_ReturnsHelpfulError` — unknown topic yields the "I'm not sure about ..." message.
- `Talk_UnknownTopic_EncodesInput` — an unknown topic containing HTML is echoed HTML-encoded.
- `Talk_CaseInsensitive` — `TALK`, `Skills`, etc. are handled.
- `Help_IncludesTalkCommand` — `GetLocationSpecificHelp()` contains `talk [topic]`.
- `Talk_InWorkshop_ReturnsUnknownCommand` — `talk` in the Workshop is not registered and yields the generic unknown-command message.
- `ChristaProfile_WorkHistory_NotEmpty` / `ChristaProfile_Skills_NotEmpty` — guard against empty content shipping.

### 12.3 Playwright E2E test cases (minimum)

- `TalkCommand_PrintsIntro` — typing `talk` in the TARDIS Console Room shows Christa's greeting.
- `TalkHistory_PrintsWorkHistory` — `talk history` renders the work-history content.
- `TalkSkills_PrintsSkills` — `talk skills` renders the skills content.
- `TalkSoftSkills_PrintsSoftSkills` — `talk softskills` renders the soft-skills content.
- `TalkVolunteering_PrintsVolunteering` — `talk volunteering` renders the volunteering content.
- `TalkProject_PrintsCurrentProject` — `talk project` renders the current project content.
- `TalkCv_PrintsDownloadLink` — `talk cv` renders a downloadable CV link (and invokes `downloadFile`).
- `TalkUnknownTopic_PrintsHelpfulError` — an unknown topic shows the "I'm not sure about ..." message.
- `TalkInWorkshop_NotAvailable` — `talk` in the Project Workshop shows the generic unknown-command message.
- `Help_ShowsTalkCommand` — `help` lists `talk [topic]`.

### 12.4 Testability notes

- `TARDISConsoleRoom` takes `IJSRuntime`; tests can pass a fake that records invocations.
- `Location.ExecuteAction` currently swallows exceptions (creates a `CommandResult.Failed` but does not return it). Tests that exercise handlers directly (via the registered verbs) are unaffected; tests that go through `ExecuteAction` should account for the latent bug. Bundling the optional fix in §15 (return the `Failed` result from the catch block) is recommended before adding these tests.
- If the `move-ui-strings-to-resx` spec has been applied, string assertions should compare against the localizer/resx values rather than hardcoded literals.

### 12.5 Commands

```bash
# Unit tests (NUnit)
dotnet test MyCorner.Tests/MyCorner.Tests.csproj

# End-to-end tests (Playwright)
dotnet test MyCorner.E2E/MyCorner.E2E.csproj
```

## 13. Acceptance criteria

- [ ] `MyCorner/Content/ChristaProfile.cs` exists and contains the data model plus the four response strings.
- [ ] `TARDISConsoleRoom` registers `talk`/`ask`/`chat` and handles `intro`, `history`, `skills`, and `cv` topics.
- [ ] `help` in the TARDIS Console Room lists the `talk [topic]` command.
- [ ] In rooms other than the TARDIS Console Room (e.g. the Project Workshop), `talk`/`ask`/`chat` are not registered and produce the generic unknown-command message.
- [ ] Unknown topics produce a helpful, HTML-safe message listing valid topics.
- [ ] `wwwroot/scripts/openInNewTab.js` exposes `window.downloadFile`.
- [ ] `wwwroot/cv/christa-bridges-cv.pdf` exists (binary asset supplied).
- [ ] `talk cv` prints a download link and triggers `downloadFile`.
- [ ] `talk project` (and the `project` shortcut) prints `ChristaProfile.CurrentProjectText`.
- [ ] `talk softskills` and `talk volunteering` print `SoftSkillsText` and `VolunteeringText` respectively.
- [ ] `MyCorner.Tests/MyCorner.Tests.csproj` (NUnit) exists and contains the unit test cases listed in §12.2.
- [ ] `dotnet test MyCorner.Tests/MyCorner.Tests.csproj` passes.
- [ ] `MyCorner.E2E/MyCorner.E2E.csproj` (Playwright) exists and contains the E2E test cases listed in §12.3.
- [ ] `dotnet test MyCorner.E2E/MyCorner.E2E.csproj` passes.
- [ ] `dotnet build MyCorner/MyCorner.csproj` succeeds.
- [ ] `dotnet publish MyCorner -c Release` succeeds.
- [ ] Lighthouse CI accessibility >= 0.9 and best-practices >= 0.9 (performance >= 0.2 warn).
- [ ] Rendered output for existing commands (`goto`, `help`, `rickroll`) is unchanged.

## 14. Risks

- **Placeholder content:** ships with `TODO` entries until Christa's real data is added; must be replaced before publishing (§7 step 9).
- **CV binary size:** a large PDF may affect the Lighthouse performance score (threshold is a warn at 0.2); prefer an optimised PDF.
- **Stale content:** `CurrentProjectText` is compiled into the app, so updating it requires a rebuild and redeploy (consistent with other copy).
- **Download blocking:** some browsers/contexts block programmatic downloads; mitigated by the printed anchor.
- **Command surface growth:** adding `talk`/`ask`/`chat` plus topic aliases increases the verb set; if it becomes unwieldy, consolidate to `talk [topic]` only.
- **Resx drift:** if localisation lands later, these new strings must be migrated too (§11).

## 15. Optional bundles

- Add a `cv` shortcut command at the top level (not just under `talk`) for discoverability.
- Add a `whoami`/`about` alias.
- Persist a "has downloaded CV" flag for analytics — out of scope (no analytics wired up today).
