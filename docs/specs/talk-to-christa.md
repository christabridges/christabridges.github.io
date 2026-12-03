# Spec: Talk to Christa in the TARDIS Console Room

## 1. Overview

When the visitor is in the TARDIS Console Room, they should be able to talk to Christa (the character already present in the room description) to learn more about her work history and skills, to ask what personal development project she is currently working on, and to download her CV.

This spec adds a small, stateless conversation feature to the existing command-driven game: a `talk` command (with a few natural aliases and topic arguments) that prints Christa's responses into the console output, plus a CV download triggered from the browser.

- **Primary goal:** let visitors learn about Christa's professional background and skills without leaving the TARDIS Console Room.
- **Secondary goal:** provide a one-command path to downloading Christa's CV (PDF).
- **Non-goal:** a full branching dialogue/NPC system or conversation state. Commands remain stateless and self-contained, consistent with the existing `goto`/`view` commands.

**Current codebase note:** `master` already includes the `move-ui-strings-to-resx` refactor. New user-facing strings for this feature should follow the existing localization pattern (`IStringLocalizer`/`.resx`) rather than adding new hardcoded prose.

## 2. Scope

### In scope
- New `talk`/`ask`/`chat` commands available only in `TARDISConsoleRoom`.
- Topic arguments: work history, skills, soft skills, volunteering, current project, and CV download.
- A small content holder for structured profile data (work history entries, volunteering entries, skills lists, CV metadata).
- Localized response prose/help text added to `MyCorner/Resources/TardisConsoleRoom.resx` (new feature-specific keys).
- CV asset under `wwwroot/cv/` and a browser download helper.
- Help text updates for the TARDIS Console Room.
- Graceful handling of unknown topics.
- E2E coverage in the existing `tests/e2e` Playwright (TypeScript) suite.

### Out of scope
- Conversation state / multi-turn dialogue (e.g. "Christa is now listening").
- New locations or routes.
- Editing CV/profile content through a UI or CMS.
- Localisation frameworks/culture work beyond adding new keys to the existing resx files; no new languages.
- Generating or authoring the actual CV PDF content (the binary asset is supplied separately).
- Introducing a second E2E framework or a new .NET test project solely for this feature.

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

Christa's responses are printed as console output items (HTML allowed, rendered as `MarkupString`, consistent with existing output). Response prose comes from `TardisConsoleRoom.resx` so it follows the existing localization pattern; any dynamic/structured data (e.g. work history entries) is trusted, compile-time content defined in code.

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

Topic matching is case-insensitive. Unknown topics are HTML-encoded before being echoed (see §9). All listed topics (`history`, `skills`, `softskills`, `volunteering`, `project`, `cv`) must be supported and listed consistently in `help`, the intro/menu, and acceptance criteria.

### 3.2 Discoverability

The TARDIS Console Room `help` output gains a line (stored in `TardisConsoleRoom.resx` under `TardisConsoleRoom.Help`):

```
- talk [topic]: Talk to Christa (topics: history, skills, softskills, volunteering, project, cv)
```

The room description may also gain a hint (also in `TardisConsoleRoom.resx`), e.g. "Christa peeks from behind the console. Try 'talk' to chat with her."

## 4. Content model

Structured profile data lives in a small static holder so it stays in one place and is easy to edit, mirroring how `Workshop` keeps its project dictionary. User-facing prose (greeting, section preambles, help text, error text, CV message) lives in `TardisConsoleRoom.resx`, consistent with the rest of the app after the `move-ui-strings-to-resx` refactor.

### 4.1 Proposed file: `MyCorner/Content/ChristaProfile.cs`

```csharp
namespace MyCorner.Content {
    public record WorkHistoryEntry(string Role, string Organisation, string Period, string Summary);
    public record VolunteeringEntry(string Role, string Organisation, string Period, string Summary);

    public static class ChristaProfile {
        public const string CvPath = "cv/christa-bridges-cv.pdf";
        public const string CvFileName = "Christa-Bridges-CV.pdf";

        public static IReadOnlyList<WorkHistoryEntry> WorkHistory { get; } = new[] {
            // TODO: replace placeholders with Christa's actual CV data.
            new WorkHistoryEntry("Software Developer", "TODO: Organisation", "TODO: Period",
                "TODO: Short summary of responsibilities and impact."),
        };

        public static IReadOnlyList<VolunteeringEntry> Volunteering { get; } = new[] {
            // TODO: replace placeholders with Christa's actual volunteering data.
            new VolunteeringEntry("Volunteer", "TODO: Organisation", "TODO: Period",
                "TODO: Short summary of the role and impact."),
        };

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

        public static IReadOnlyList<string> SoftSkills { get; } = new[] {
            "Communication",
            "Teamwork / collaboration",
            "Problem solving",
            "Mentoring",
            "Adaptability",
            "Time management",
        };
    }
}
```

Response prose is added to `MyCorner/Resources/TardisConsoleRoom.resx` under new keys, for example:

- `TardisConsoleRoom.TalkIntro` — greeting/topic menu.
- `TardisConsoleRoom.TalkWorkHistoryHeader` — work-history preamble.
- `TardisConsoleRoom.TalkSkillsHeader` — technical-skills preamble.
- `TardisConsoleRoom.TalkSoftSkillsHeader` — soft-skills preamble.
- `TardisConsoleRoom.TalkVolunteeringHeader` — volunteering preamble.
- `TardisConsoleRoom.TalkCurrentProject` — current-project response.
- `TardisConsoleRoom.TalkCvMessage` — CV message with the download anchor, using format placeholders for `CvPath`, `CvFileName`, and the display name.
- `TardisConsoleRoom.TalkUnknownTopic` — unknown-topic error, with `{0}` for the HTML-encoded topic.
- `TardisConsoleRoom.Help` — extended to include the `talk [topic]` line.
- `TardisConsoleRoom.Description` — optionally extended with the `talk` hint.

`WorkHistoryEntry`, `VolunteeringEntry`, skill lists, and CV constants stay in code. Formatting of structured entries into HTML can happen in `TARDISConsoleRoom` (or a small helper) using the localized preamble + `string.Join`.

Notes:
- Placeholders are explicitly marked `TODO` so they are easy to find and replace.
- Only trusted compile-time data is interpolated into `MarkupString` output; user input is never interpolated except the HTML-encoded unknown topic.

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

The command handler calls this via `IJSRuntime` and also prints an anchor as a fallback in case the browser blocks the programmatic download (popup/download restrictions) or JavaScript is unavailable. The anchor markup lives in the localized `TardisConsoleRoom.TalkCvMessage` value, with placeholders for `CvPath`, `CvFileName`, and the display name, and uses the `download` attribute so a manual click also downloads rather than navigating.

### 5.3 Why both
- Programmatic download gives the "download it for me" feel the feature asks for.
- The printed link guarantees the file is reachable even when the programmatic call is blocked, and is keyboard/screen-reader accessible.

E2E tests should stub `window.downloadFile` via `page.addInitScript` (as the existing suite stubs `openInNewTab`) and assert it is called with `ChristaProfile.CvPath` and `ChristaProfile.CvFileName`, without triggering a real download. Repeated `talk cv` commands are allowed to repeat both the JS call and the printed link; no downloaded-state is tracked.

## 6. Architecture changes

### 6.1 `MyCorner/Locations/TARDISConsoleRoom.cs`

Keep the current constructor signature and localization wiring:

```csharp
public TARDISConsoleRoom(IJSRuntime js, IStringLocalizerFactory stringLocalizerFactory)
    : base(js, stringLocalizerFactory) {
    this.Room = stringLocalizerFactory.Create(typeof(TardisConsoleRoom));
    Name = Room["TardisConsoleRoom.Name"].Value;
    Description = Room["TardisConsoleRoom.Description"].Value;
    this.InitialiseCommands();
}
```

Add `using System.Net;` and `using MyCorner.Content;`. Keep the existing `goto`/`go` registration unchanged. Register the talk commands and the `project` shortcut alongside it, returning localized strings via `Room[...]` (and formatting structured data from `ChristaProfile` where needed):

```csharp
var talkVerbs = new[] { "talk", "ask", "chat" };
RegisterCommands(talkVerbs, args => {
    var topic = args.Length == 0
        ? "intro"
        : args[0].ToLowerInvariant();

    return topic switch {
        "intro" or "christa" =>
            Task.FromResult(CommandResult.Succeeded(Room["TardisConsoleRoom.TalkIntro"].Value)),
        "history" or "work" or "experience" or "jobs" or "career" =>
            Task.FromResult(CommandResult.Succeeded(BuildWorkHistoryText())),
        "skills" or "tech" or "stack" or "technologies" =>
            Task.FromResult(CommandResult.Succeeded(BuildSkillsText())),
        "softskills" or "soft" or "interpersonal" =>
            Task.FromResult(CommandResult.Succeeded(BuildSoftSkillsText())),
        "volunteering" or "volunteer" or "community" =>
            Task.FromResult(CommandResult.Succeeded(BuildVolunteeringText())),
        "project" or "current" or "working" or "wip" or "now" =>
            Task.FromResult(CommandResult.Succeeded(Room["TardisConsoleRoom.TalkCurrentProject"].Value)),
        "cv" or "resume" or "download" => DownloadCvAsync(),
        _ => Task.FromResult(CommandResult.Failed(
            Room["TardisConsoleRoom.TalkUnknownTopic", WebUtility.HtmlEncode(topic)].Value))
    };
});

RegisterCommand("project", _ =>
    Task.FromResult(CommandResult.Succeeded(Room["TardisConsoleRoom.TalkCurrentProject"].Value)));

private async Task<CommandResult> DownloadCvAsync() {
    await js.InvokeVoidAsync("downloadFile", ChristaProfile.CvPath, ChristaProfile.CvFileName);
    return CommandResult.Succeeded(
        Room["TardisConsoleRoom.TalkCvMessage",
            ChristaProfile.CvPath,
            ChristaProfile.CvFileName,
            ChristaProfile.CvFileName].Value);
}

protected override string GetLocationSpecificHelp() {
    return Room["TardisConsoleRoom.Help"].Value;
}
```

`BuildWorkHistoryText`, `BuildSkillsText`, `BuildSoftSkillsText`, and `BuildVolunteeringText` combine the localized header with `ChristaProfile`'s structured data. All user-visible prose remains in resx.

### 6.2 `MyCorner/Content/ChristaProfile.cs`
New file as in §4.1 (structured data + CV constants only).

### 6.3 `MyCorner/Resources/TardisConsoleRoom.resx`
Add the new `TardisConsoleRoom.Talk*` keys listed in §4.1, extend `TardisConsoleRoom.Help`, and optionally extend `TardisConsoleRoom.Description`.

### 6.4 `MyCorner/wwwroot/scripts/openInNewTab.js`
Add `window.downloadFile` as in §5.2.

### 6.5 `MyCorner/wwwroot/cv/christa-bridges-cv.pdf`
New binary asset (supplied separately).

### 6.6 No changes required to
- `ConsoleComponent.razor` (parser already splits verb + args; output already renders `MarkupString`; constructor call already supplies the localizer factory).
- `Workshop.cs` (navigation unaffected).
- `Location.cs` base class (its catch block already returns `CommandResult.Failed`; see §12.4).
- Routing / `App.razor`.

## 7. Migration steps

1. Create `MyCorner/Content/ChristaProfile.cs` with the structured data model and placeholder content (§4.1).
2. Add the new `TardisConsoleRoom.Talk*` keys, extend `TardisConsoleRoom.Help`, and optionally extend `TardisConsoleRoom.Description` in `MyCorner/Resources/TardisConsoleRoom.resx` (§4.1, §6.3).
3. Add the `talk`/`ask`/`chat`/`project` commands to `TARDISConsoleRoom.cs` using `Room[...]` (§6.1).
4. Add `window.downloadFile` to `wwwroot/scripts/openInNewTab.js` (§5.2).
5. Add the CV PDF at `wwwroot/cv/christa-bridges-cv.pdf` (§5.1).
6. Add E2E coverage to `tests/e2e/specs/console.spec.ts` (§12.3, §12.4).
7. Build: `dotnet build MyCorner/MyCorner.csproj`.
8. Run E2E tests: `cd tests/e2e && npx playwright test`.
9. Publish: `dotnet publish MyCorner -c Release`.
10. Run Lighthouse CI: `npx @lhci/cli autorun`.
11. Replace all `TODO`/placeholder content in `ChristaProfile.cs` with Christa's real data and finalise the CV PDF.

## 8. Edge cases

- **No argument:** `talk` prints the greeting/menu, not an error.
- **Unknown topic:** echo is HTML-encoded; response lists valid topics.
- **Case differences:** normalised via `ToLowerInvariant()`.
- **Multi-word input:** parser splits on first space only (`Split(' ', 2)`), so `talk work history` yields topic `work` and ignores `history`. This matches existing behaviour (e.g. `view project name` joins args) — if multi-word topics are wanted later, join args with a space before matching. The spec deliberately keeps single-token topics for simplicity; all canonical topics (`history`, `skills`, `softskills`, `volunteering`, `project`, `cv`) are single tokens.
- **Programmatic download blocked:** printed anchor remains usable.
- **Missing CV file:** link returns 404; build still succeeds. Acceptance criteria require the file to be present.
- **Other locations:** commands are not registered, so `talk` falls through to the generic unknown-command message. This is intended.

## 9. Security / safety

- Only the unknown topic (user input) is echoed, and it is HTML-encoded via `WebUtility.HtmlEncode`.
- All other output comes from localized resx resources and trusted compile-time data in `ChristaProfile`, so no injection risk.
- CV link is a relative path to a same-origin static asset; no open redirect.
- `downloadFile` only uses the provided URL/filename; both are compile-time constants in this spec.

## 10. Accessibility

- The printed CV anchor has descriptive link text ("Download Christa-Bridges-CV.pdf") and `rel="noopener noreferrer"`.
- Programmatic download is an enhancement, not the only path; the anchor is keyboard-focusable and screen-reader announced.
- No new interactive widgets are introduced; existing console input behaviour is unchanged.

## 11. Localisation note

The `move-ui-strings-to-resx` refactor has already landed on `master`, so this feature must follow it from the start:

- Add all new prose/help/error/CV-message strings to `MyCorner/Resources/TardisConsoleRoom.resx` and read them through the existing `IStringLocalizer Room` field in `TARDISConsoleRoom`.
- Keep structured profile data (`WorkHistoryEntry`, `VolunteeringEntry`, skills lists) and `CvPath`/`CvFileName` constants in `ChristaProfile.cs`.
- Do not add a second copy of the strings in code or introduce a second localization mechanism.
- No new culture/language files are in scope; only add keys to the existing resource file.

## 12. Testing

The repository already has a TypeScript Playwright E2E suite in `tests/e2e` (see `docs/specs/test-coverage.md`). This feature extends that suite rather than adding a second E2E framework. The app targets `net10.0`; no `net8.0` test projects are introduced.

### 12.1 Test setup

**End-to-end tests (existing Playwright Test, TypeScript)**
- Path: `tests/e2e/`
- Framework/config: `@playwright/test`, `tests/e2e/playwright.config.ts`, Chromium only, `baseURL: http://localhost:5219`, dev server launched via `webServer`.
- Specs: add new tests to `tests/e2e/specs/console.spec.ts` (or a focused `talk.spec.ts` in the same directory).
- Follow existing patterns: `data-testid` selectors, `submit()` helper, `output()` helper, `openedUrls`/stubbed `window.*` globals via `page.addInitScript`, and console-error assertions.

**Unit tests**
- Optional follow-up only. If added later, use a .NET 10 test project with NUnit + a fake `IJSRuntime`, but that is not required for this feature and must not replace the E2E coverage above.

### 12.2 Unit test cases (optional follow-up)

If a .NET unit test project is introduced later, cover:

- `Talk_NoArgs_ReturnsIntroMenu` — `talk` prints the localized intro/menu.
- `Talk_TopicChrista_ReturnsIntroMenu` — `talk christa` prints the intro.
- `Talk_History_ReturnsWorkHistory` — `talk history` (and aliases `work`/`experience`/`jobs`/`career`) prints the work-history content.
- `Talk_Skills_ReturnsSkills` — `talk skills` (and aliases) prints the skills content.
- `Talk_SoftSkills_ReturnsSoftSkills` — `talk softskills` (and aliases) prints the soft-skills content.
- `Talk_Volunteering_ReturnsVolunteering` — `talk volunteering` (and aliases) prints the volunteering content.
- `Talk_Cv_ReturnsCvMessage` — `talk cv` (and aliases) prints the CV message.
- `Talk_Cv_TriggersDownload` — `talk cv` invokes `downloadFile` with `ChristaProfile.CvPath` and `ChristaProfile.CvFileName`.
- `Talk_Project_ReturnsCurrentProject` — `talk project` (and aliases) prints the current-project string.
- `Project_Shortcut_ReturnsCurrentProject` — the `project` command behaves like `talk project`.
- `Talk_UnknownTopic_ReturnsHelpfulError` — unknown topic yields the localized "I'm not sure about ..." message.
- `Talk_UnknownTopic_EncodesInput` — an unknown topic containing HTML is echoed HTML-encoded.
- `Talk_CaseInsensitive` — `TALK`, `Skills`, etc. are handled.
- `Help_IncludesTalkCommand` — `GetLocationSpecificHelp()` contains `talk [topic]`.
- `Talk_InWorkshop_ReturnsUnknownCommand` — `talk` in the Workshop is not registered and yields the generic unknown-command message.
- `ChristaProfile_WorkHistory_NotEmpty` / `ChristaProfile_Skills_NotEmpty` — guard against empty content shipping.

Assertions should compare against `IStringLocalizer`/resx values where practical, not duplicated hardcoded prose.

### 12.3 Playwright E2E test cases (minimum)

- `TalkCommand_PrintsIntro` — typing `talk` in the TARDIS Console Room shows Christa's greeting.
- `TalkHistory_PrintsWorkHistory` — `talk history` renders the work-history content.
- `TalkSkills_PrintsSkills` — `talk skills` renders the skills content.
- `TalkSoftSkills_PrintsSoftSkills` — `talk softskills` renders the soft-skills content.
- `TalkVolunteering_PrintsVolunteering` — `talk volunteering` renders the volunteering content.
- `TalkProject_PrintsCurrentProject` — `talk project` renders the current project content.
- `ProjectShortcut_PrintsCurrentProject` — `project` renders the current project content.
- `TalkCv_PrintsDownloadLink` — `talk cv` renders a downloadable CV link with `href` containing `cv/christa-bridges-cv.pdf` and `download="Christa-Bridges-CV.pdf"`.
- `TalkCv_TriggersDownloadHelper` — `talk cv` calls the stubbed `window.downloadFile` with the expected path and filename.
- `TalkUnknownTopic_PrintsHelpfulError` — an unknown topic shows the "I'm not sure about ..." message and valid topics.
- `TalkUnknownTopic_EncodesInput` — HTML-like unknown topic text is rendered encoded, not as markup.
- `TalkInWorkshop_NotAvailable` — `talk` in the Project Workshop shows the generic unknown-command message.
- `Help_ShowsTalkCommand` — `help` lists `talk [topic]` and all valid topics.

### 12.4 Testability notes

- `TARDISConsoleRoom` takes `IJSRuntime` and `IStringLocalizerFactory`; E2E tests exercise the real wiring via the app.
- `Location.ExecuteAction` already returns `CommandResult.Failed(Common["General.CommandError"].Value)` from its catch block (`MyCorner/Locations/Location.cs`), so no bug workaround or bundled fix is needed.
- Stub JS interop in `page.addInitScript`: `window.downloadFile = (url, fileName) => { window.__downloads.push({ url, fileName }); };`. Assert on `window.__downloads`, and include `window.downloadFile` in console-error checks.
- The existing suite stubs `window.openInNewTab`; keep those stubs intact so `rickroll` tests remain unaffected.
- Room-specific text assertions should match strings from `TardisConsoleRoom.resx`.

### 12.5 Commands

```bash
# End-to-end tests (existing Playwright suite)
cd tests/e2e && npx playwright test

# Build / publish
dotnet build MyCorner/MyCorner.csproj
dotnet publish MyCorner -c Release
```

## 13. Acceptance criteria

- [ ] `MyCorner/Content/ChristaProfile.cs` exists and contains the structured data model, skills/soft-skills lists, and CV metadata constants (`CvPath`, `CvFileName`).
- [ ] `MyCorner/Resources/TardisConsoleRoom.resx` contains the new `TardisConsoleRoom.Talk*` keys and an extended `TardisConsoleRoom.Help` value.
- [ ] `TARDISConsoleRoom` registers `talk`/`ask`/`chat` and handles `intro`, `history`, `skills`, `softskills`, `volunteering`, `project`, and `cv` topics using localized strings.
- [ ] The `project` shortcut command prints the same localized current-project response as `talk project`.
- [ ] `help` in the TARDIS Console Room lists `talk [topic]` and all valid topics (`history`, `skills`, `softskills`, `volunteering`, `project`, `cv`).
- [ ] In rooms other than the TARDIS Console Room (e.g. the Project Workshop), `talk`/`ask`/`chat` are not registered and produce the generic unknown-command message.
- [ ] Unknown topics produce a helpful, HTML-safe message listing valid topics.
- [ ] `wwwroot/scripts/openInNewTab.js` exposes `window.downloadFile`.
- [ ] `wwwroot/cv/christa-bridges-cv.pdf` exists (binary asset supplied).
- [ ] `talk cv` prints a download link and triggers `downloadFile` with `ChristaProfile.CvPath` and `ChristaProfile.CvFileName`.
- [ ] `tests/e2e` Playwright suite contains the E2E cases listed in §12.3.
- [ ] `cd tests/e2e && npx playwright test` passes.
- [ ] `dotnet build MyCorner/MyCorner.csproj` succeeds.
- [ ] `dotnet publish MyCorner -c Release` succeeds.
- [ ] Lighthouse CI accessibility >= 0.9 and best-practices >= 0.9 (performance >= 0.2 warn).
- [ ] Rendered output for existing commands (`goto`, `help`, `rickroll`) is unchanged apart from the intentional `help`/description additions.

## 14. Risks

- **Placeholder content:** ships with `TODO` entries until Christa's real data is added; must be replaced before publishing (§7 step 11).
- **CV binary size:** a large PDF may affect the Lighthouse performance score (threshold is a warn at 0.2); prefer an optimised PDF.
- **Stale content:** `TardisConsoleRoom.TalkCurrentProject` is compiled into the app, so updating it requires a rebuild and redeploy (consistent with other copy).
- **Download blocking:** some browsers/contexts block programmatic downloads; mitigated by the printed anchor.
- **Command surface growth:** adding `talk`/`ask`/`chat` plus topic aliases increases the verb set; if it becomes unwieldy, consolidate to `talk [topic]` only.
- **Resx drift:** if localization is expanded to new cultures later, these new keys must be translated too (§11).

## 15. Optional bundles

- Add a `cv` shortcut command at the top level (not just under `talk`) for discoverability.
- Add a `whoami`/`about` alias.
- Add an optional .NET 10 unit test project (NUnit + fake `IJSRuntime`) for handler-level assertions (§12.2).
- Persist a "has downloaded CV" flag for analytics — out of scope (no analytics wired up today).
