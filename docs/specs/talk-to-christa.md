# Spec: Talk to Christa in the TARDIS Console Room

## 1. Overview

When the visitor is in the TARDIS Console Room, they should be able to talk to Christa (the character already present in the room description) to learn more about her education history, work history, technical and soft skills, and awards she has received, to ask what personal development project she is currently working on, and to download her CV.

This spec adds a small, stateless conversation feature to the existing command-driven game: a `talk` command (with a few natural aliases and topic arguments) that prints Christa's responses into the console output, plus a CV download triggered from the browser.

- **Primary goal:** let visitors learn about Christa's education history, professional background, skills, and awards without leaving the TARDIS Console Room.
- **Secondary goal:** provide a one-command path to downloading Christa's CV (PDF).
- **Non-goal:** a full branching dialogue/NPC system or conversation state. Commands remain stateless and self-contained, consistent with the existing `goto`/`view` commands.

**Current codebase note:** `master` already includes the `move-ui-strings-to-resx` refactor. New user-facing strings for this feature should follow the existing localization pattern (`IStringLocalizer`/`.resx`) rather than adding new hardcoded prose.

## 2. Scope

### In scope
- New `talk`/`ask`/`chat` commands available only in `TARDISConsoleRoom`.
- Topic arguments: education history, work history, technical skills, soft skills, awards, volunteering, current project, CV download, and an `everything`/`all` overview that prints every topic in one response.
- Top-level `cv` shortcut and `whoami`/`about` aliases in `TARDISConsoleRoom`.
- A `ChristaProfile` accessor that reads structured profile content (education history, work history, technical skills, soft skills, awards, volunteering) from resx, plus CV metadata.
- Localized response prose/help text added to `MyCorner/Resources/TardisConsoleRoom.resx` (new feature-specific keys).
- CV asset under `wwwroot/cv/` and a browser download helper.
- Help text updates for the TARDIS Console Room.
- Graceful handling of unknown topics.
- Unit tests (NUnit) covering the command/topic matrix and edge cases.
- A small, focused E2E layer in the existing `tests/e2e` Playwright (TypeScript) suite.

### Out of scope
- Conversation state / multi-turn dialogue (e.g. "Christa is now listening").
- New locations or routes.
- Editing CV/profile content through a UI or CMS.
- Localisation frameworks/culture work beyond adding new keys to the existing resx files; no new languages.
- Generating or authoring the actual CV PDF content (the binary asset is supplied separately).
- Introducing a second E2E framework.
- Persisting a "has downloaded CV" flag or adding analytics/dashboard wiring (no analytics exists today).

## 3. User experience

All interaction happens through the existing console input. Examples:

```
> talk
> talk education
> talk history
> talk skills
> talk awards
> talk everything
> talk cv
> cv
> whoami
> ask work
> chat resume
```

Christa's responses are printed as console output items (HTML allowed, rendered as `MarkupString`, consistent with existing output). Response prose comes from `TardisConsoleRoom.resx` and profile content comes from `ChristaProfileResources.resx`, so both follow the existing localization pattern; structured entries are formatted from those localized values.

### 3.1 Command inventory

| Command | Arguments | Result |
|---|---|---|
| `talk` / `ask` / `chat` | (none) or `christa` | Prints Christa's greeting and the list of available topics. |
| `talk` / `ask` / `chat` | `education`, `edu`, `school`, `university`, `college`, `qualifications` | Prints Christa's education history. |
| `talk` / `ask` / `chat` | `history`, `work`, `experience`, `jobs`, `career` | Prints Christa's work history. |
| `talk` / `ask` / `chat` | `skills`, `tech`, `stack`, `technologies` | Prints Christa's technical skills. |
| `talk` / `ask` / `chat` | `softskills`, `soft`, `interpersonal` | Prints Christa's soft skills. |
| `talk` / `ask` / `chat` | `awards`, `achievements`, `honours`, `honors` | Prints awards and recognitions Christa has received. |
| `talk` / `ask` / `chat` | `volunteering`, `volunteer`, `community` | Prints Christa's volunteering experience. |
| `talk` / `ask` / `chat` | `project`, `current`, `working`, `wip`, `now` | Prints the project Christa is currently working on. |
| `talk` / `ask` / `chat` | `cv`, `resume`, `download` | Prints a CV message with a download link and triggers a browser download of the PDF. |
| `talk` / `ask` / `chat` | `everything`, `all` | Prints every topic (education history, work history, technical skills, soft skills, awards, volunteering, current project, and the CV link) in one response. |
| `project` | (none) | Shortcut for `talk project`. |
| `cv` | (none) | Shortcut for `talk cv`; prints the CV message and triggers the download. |
| `whoami` / `about` | (none) | Alias for `talk`; prints Christa's intro/about menu. |
| (any of the above) | anything else | Prints a friendly "I'm not sure about that" message listing the valid topics. |

Topic matching is case-insensitive. Unknown topics are HTML-encoded before being echoed (see §9). All listed topics (`education`, `history`, `skills`, `softskills`, `awards`, `volunteering`, `project`, `cv`, `everything`) must be supported and listed consistently in `help`, the intro/menu, and acceptance criteria. The `cv`, `whoami`, and `about` shortcuts are registered in `TARDISConsoleRoom` and are not available in other locations.

`everything`/`all` composes the same sections as the individual topics. It prints the CV link but does **not** trigger the browser download; only `talk cv` and the top-level `cv` shortcut download the PDF. This keeps the overview side-effect-free for visitors who just want to read.

### 3.2 Discoverability

The TARDIS Console Room `help` output gains new lines (stored in `TardisConsoleRoom.resx` under `TardisConsoleRoom.Help`):

```
- talk [topic]: Talk to Christa (topics: education, history, skills, softskills, awards, volunteering, project, cv, everything)
- cv: Download Christa's CV
- whoami / about: Learn who Christa is
```

The room description may also gain a hint (also in `TardisConsoleRoom.resx`), e.g. "Christa peeks from behind the console. Try 'talk' to chat with her."

## 4. Content model

All profile content — education history, work history, technical skills, soft skills, awards, and volunteering — lives in `MyCorner/Resources/ChristaProfileResources.resx`, so it follows the same localization pattern as the rest of the app. `ChristaProfile` is a small accessor that reads those keys through `IStringLocalizerFactory` and exposes typed records/lists. The talk prose (greeting, section preambles, help text, error text, CV message) lives in `TardisConsoleRoom.resx`.

### 4.1 Proposed file: `MyCorner/Content/ChristaProfile.cs`

```csharp
using Microsoft.Extensions.Localization;
using MyCorner.Resources;

namespace MyCorner.Content {
    public record EducationEntry(string Qualification, string Institution, string Period, string Summary);
    public record WorkHistoryEntry(string Role, string Organisation, string Period, string Summary);
    public record VolunteeringEntry(string Role, string Organisation, string Period, string Summary);
    public record AwardEntry(string Title, string Issuer, string Year, string Summary);

    public class ChristaProfile {
        public const string CvPath = "cv/christa-bridges-cv.pdf";
        public const string CvFileName = "Christa-Bridges-CV.pdf";

        public ChristaProfile(IStringLocalizerFactory stringLocalizerFactory) {
            var profile = stringLocalizerFactory.Create(typeof(ChristaProfileResources));

            Education = ReadEntries(profile, "ChristaProfile.Education.",
                (qualification, institution, period, summary) =>
                    new EducationEntry(qualification, institution, period, summary),
                "Qualification", "Institution", "Period", "Summary");

            WorkHistory = ReadEntries(profile, "ChristaProfile.WorkHistory.",
                (role, organisation, period, summary) =>
                    new WorkHistoryEntry(role, organisation, period, summary));

            Volunteering = ReadEntries(profile, "ChristaProfile.Volunteering.",
                (role, organisation, period, summary) =>
                    new VolunteeringEntry(role, organisation, period, summary));

            Awards = ReadEntries(profile, "ChristaProfile.Awards.",
                (title, issuer, year, summary) =>
                    new AwardEntry(title, issuer, year, summary),
                "Title", "Issuer", "Year", "Summary");

            Skills = ReadList(profile, "ChristaProfile.Skills.");
            SoftSkills = ReadList(profile, "ChristaProfile.SoftSkills.");
        }

        public IReadOnlyList<EducationEntry> Education { get; }
        public IReadOnlyList<WorkHistoryEntry> WorkHistory { get; }
        public IReadOnlyList<VolunteeringEntry> Volunteering { get; }
        public IReadOnlyList<AwardEntry> Awards { get; }
        public IReadOnlyList<string> Skills { get; }
        public IReadOnlyList<string> SoftSkills { get; }

        private static IReadOnlyList<string> ReadList(IStringLocalizer localizer, string prefix) {
            return localizer.GetAllStrings(includeParentCultures: true)
                .Where(s => s.Name.StartsWith(prefix, StringComparison.Ordinal))
                .Where(s => int.TryParse(s.Name[prefix.Length..], out _))
                .DistinctBy(s => s.Name, StringComparer.Ordinal)
                .OrderBy(s => s.Name, StringComparer.Ordinal)
                .Select(s => s.Value)
                .ToList();
        }

        private static IReadOnlyList<T> ReadEntries<T>(
            IStringLocalizer localizer,
            string prefix,
            Func<string, string, string, string, T> createEntry,
            string field1 = "Role",
            string field2 = "Organisation",
            string field3 = "Period",
            string field4 = "Summary") {
            return localizer.GetAllStrings(includeParentCultures: true)
                .Where(s => s.Name.StartsWith(prefix, StringComparison.Ordinal))
                .Select(s => s.Name[prefix.Length..].Split('.'))
                .Where(parts => parts.Length == 2 && int.TryParse(parts[0], out _))
                .Select(parts => parts[0])
                .Distinct(StringComparer.Ordinal)
                .OrderBy(n => n, StringComparer.Ordinal)
                .Select(n => createEntry(
                    localizer[$"{prefix}{n}.{field1}"].Value,
                    localizer[$"{prefix}{n}.{field2}"].Value,
                    localizer[$"{prefix}{n}.{field3}"].Value,
                    localizer[$"{prefix}{n}.{field4}"].Value))
                .ToList();
        }
    }
}
```

`ReadList` and `ReadEntries` discover content from the resx at construction time by key prefix, so adding or removing an education/work-history/volunteering/award entry or a skill is a resx-only change. Both use `GetAllStrings(includeParentCultures: true)` so the neutral resx keys are found even when the browser culture is more specific (e.g. `en-GB`). The `CvPath`/`CvFileName` constants stay in code because they are file paths, not localizable prose.

### 4.2 Proposed resource file: `MyCorner/Resources/ChristaProfileResources.resx`

Add a marker class `MyCorner/Resources/ChristaProfileResources.cs` (same pattern as `TardisConsoleRoom.cs`/`Workshop.cs`) and a matching `.resx`. The `Resources` suffix avoids a name clash with `MyCorner.Content.ChristaProfile` in files that import both namespaces; resx keys keep the shorter `ChristaProfile.` prefix. Keys follow the shape of the data:

| Key pattern | Value |
|---|---|
| `ChristaProfile.Education.{nn}.Qualification` | Qualification/course for entry `nn` |
| `ChristaProfile.Education.{nn}.Institution` | School/college/university for entry `nn` |
| `ChristaProfile.Education.{nn}.Period` | Dates for entry `nn` |
| `ChristaProfile.Education.{nn}.Summary` | Short description for entry `nn` |
| `ChristaProfile.WorkHistory.{nn}.Role` | Job title for entry `nn` |
| `ChristaProfile.WorkHistory.{nn}.Organisation` | Organisation for entry `nn` |
| `ChristaProfile.WorkHistory.{nn}.Period` | Dates for entry `nn` |
| `ChristaProfile.WorkHistory.{nn}.Summary` | Short description for entry `nn` |
| `ChristaProfile.Volunteering.{nn}.Role` | Volunteering role for entry `nn` |
| `ChristaProfile.Volunteering.{nn}.Organisation` | Organisation for entry `nn` |
| `ChristaProfile.Volunteering.{nn}.Period` | Dates for entry `nn` |
| `ChristaProfile.Volunteering.{nn}.Summary` | Short description for entry `nn` |
| `ChristaProfile.Awards.{nn}.Title` | Award or recognition name for entry `nn` |
| `ChristaProfile.Awards.{nn}.Issuer` | Awarding organisation/body for entry `nn` |
| `ChristaProfile.Awards.{nn}.Year` | Year received for entry `nn` |
| `ChristaProfile.Awards.{nn}.Summary` | Short description of the award for entry `nn` |
| `ChristaProfile.Skills.{nn}` | Technical skill `nn` |
| `ChristaProfile.SoftSkills.{nn}` | Soft skill `nn` |

`{nn}` is a zero-padded number starting at `01` (`01`, `02`, `03`, …) so lexicographic key ordering matches display order. Placeholder values are marked `TODO` in the resx so they are easy to find and replace. Adding or removing an entry or skill is **resx-only**: `ChristaProfile` discovers the keys at runtime, so no C# changes are needed. Keep the zero-padding when adding new keys.

Example entries:

```xml
<data name="ChristaProfile.Education.01.Qualification" xml:space="preserve">
  <value>TODO: Qualification or course</value>
</data>
<data name="ChristaProfile.Education.01.Institution" xml:space="preserve">
  <value>TODO: Institution</value>
</data>
<data name="ChristaProfile.Education.01.Period" xml:space="preserve">
  <value>TODO: Period</value>
</data>
<data name="ChristaProfile.Education.01.Summary" xml:space="preserve">
  <value>TODO: Short summary of the education entry.</value>
</data>
<data name="ChristaProfile.WorkHistory.01.Role" xml:space="preserve">
  <value>Software Developer</value>
</data>
<data name="ChristaProfile.WorkHistory.01.Organisation" xml:space="preserve">
  <value>TODO: Organisation</value>
</data>
<data name="ChristaProfile.WorkHistory.01.Period" xml:space="preserve">
  <value>TODO: Period</value>
</data>
<data name="ChristaProfile.WorkHistory.01.Summary" xml:space="preserve">
  <value>TODO: Short summary of responsibilities and impact.</value>
</data>
<data name="ChristaProfile.Awards.01.Title" xml:space="preserve">
  <value>TODO: Award name</value>
</data>
<data name="ChristaProfile.Awards.01.Issuer" xml:space="preserve">
  <value>TODO: Awarding organisation</value>
</data>
<data name="ChristaProfile.Awards.01.Year" xml:space="preserve">
  <value>TODO: Year</value>
</data>
<data name="ChristaProfile.Awards.01.Summary" xml:space="preserve">
  <value>TODO: Short summary of what the award recognises.</value>
</data>
<data name="ChristaProfile.Skills.01" xml:space="preserve">
  <value>C# / .NET</value>
</data>
```

### 4.3 `MyCorner/Resources/TardisConsoleRoom.resx`

Response prose is added under new keys, for example:

- `TardisConsoleRoom.TalkIntro` — greeting/topic menu.
- `TardisConsoleRoom.TalkEducationHeader` — education-history preamble.
- `TardisConsoleRoom.TalkWorkHistoryHeader` - work-history preamble.
- `TardisConsoleRoom.TalkSkillsHeader` — technical-skills preamble.
- `TardisConsoleRoom.TalkSoftSkillsHeader` — soft-skills preamble.
- `TardisConsoleRoom.TalkAwardsHeader` — awards/recognitions preamble.
- `TardisConsoleRoom.TalkVolunteeringHeader` — volunteering preamble.
- `TardisConsoleRoom.TalkCurrentProject` — current-project response.
- `TardisConsoleRoom.TalkCvMessage` — CV message with the download anchor, using format placeholders for `CvPath`, `CvFileName`, and the display name.
- `TardisConsoleRoom.TalkUnknownTopic` — unknown-topic error, with `{0}` for the HTML-encoded topic.
- `TardisConsoleRoom.Help` — extended to include the `talk [topic]`, `cv`, and `whoami`/`about` lines.
- `TardisConsoleRoom.Description` — optionally extended with the `talk` hint.

Formatting of structured entries into HTML can happen in `TARDISConsoleRoom` (or a small helper) using the localized preamble + `string.Join`.

Notes:
- Placeholders are explicitly marked `TODO` so they are easy to find and replace.
- `everything` does not need its own resx key; it reuses the existing section strings and the CV message, joined with blank lines.
- Only trusted resx content and compile-time constants are interpolated into `MarkupString` output; user input is never interpolated except the HTML-encoded unknown topic.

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

The `talk cv` handler and the top-level `cv` shortcut call this via `IJSRuntime` and also print an anchor as a fallback in case the browser blocks the programmatic download (popup/download restrictions) or JavaScript is unavailable. The anchor markup lives in the localized `TardisConsoleRoom.TalkCvMessage` value, with placeholders for `CvPath`, `CvFileName`, and the display name, and uses the `download` attribute so a manual click also downloads rather than navigating.

### 5.3 Why both
- Programmatic download gives the "download it for me" feel the feature asks for.
- The printed link guarantees the file is reachable even when the programmatic call is blocked, and is keyboard/screen-reader accessible.

E2E tests should stub `window.downloadFile` via `page.addInitScript` (as the existing suite stubs `openInNewTab`) and assert it is called with `ChristaProfile.CvPath` and `ChristaProfile.CvFileName`, without triggering a real download. Repeated `talk cv` commands are allowed to repeat both the JS call and the printed link; no downloaded-state is tracked.

## 6. Architecture changes

### 6.1 `MyCorner/Locations/TARDISConsoleRoom.cs`

Keep the current constructor signature and localization wiring:

```csharp
private readonly ChristaProfile profile;

public TARDISConsoleRoom(IJSRuntime js, IStringLocalizerFactory stringLocalizerFactory)
    : base(js, stringLocalizerFactory) {
    this.Room = stringLocalizerFactory.Create(typeof(TardisConsoleRoom));
    this.profile = new ChristaProfile(stringLocalizerFactory);
    Name = Room["TardisConsoleRoom.Name"].Value;
    Description = Room["TardisConsoleRoom.Description"].Value;
    this.InitialiseCommands();
}
```

Add `using System.Net;` and `using MyCorner.Content;`. Keep the existing `goto`/`go` registration unchanged. Register the talk commands, the `project` shortcut, and the top-level `cv`/`whoami`/`about` shortcuts alongside it, returning localized strings via `Room[...]` (and formatting `ChristaProfile`'s localized collections where needed):

```csharp
var talkVerbs = new[] { "talk", "ask", "chat" };
RegisterCommands(talkVerbs, args => {
    var topic = args.Length == 0
        ? "intro"
        : args[0].ToLowerInvariant();

    return topic switch {
        "intro" or "christa" =>
            Task.FromResult(CommandResult.Succeeded(Room["TardisConsoleRoom.TalkIntro"].Value)),
        "education" or "edu" or "school" or "university" or "college" or "qualifications" =>
            Task.FromResult(CommandResult.Succeeded(BuildEducationText())),
        "history" or "work" or "experience" or "jobs" or "career" =>
            Task.FromResult(CommandResult.Succeeded(BuildWorkHistoryText())),
        "skills" or "tech" or "stack" or "technologies" =>
            Task.FromResult(CommandResult.Succeeded(BuildSkillsText())),
        "softskills" or "soft" or "interpersonal" =>
            Task.FromResult(CommandResult.Succeeded(BuildSoftSkillsText())),
        "awards" or "achievements" or "honours" or "honors" =>
            Task.FromResult(CommandResult.Succeeded(BuildAwardsText())),
        "volunteering" or "volunteer" or "community" =>
            Task.FromResult(CommandResult.Succeeded(BuildVolunteeringText())),
        "project" or "current" or "working" or "wip" or "now" =>
            Task.FromResult(CommandResult.Succeeded(Room["TardisConsoleRoom.TalkCurrentProject"].Value)),
        "everything" or "all" =>
            Task.FromResult(CommandResult.Succeeded(BuildEverythingText())),
        "cv" or "resume" or "download" => DownloadCvAsync(),
        _ => Task.FromResult(CommandResult.Failed(
            Room["TardisConsoleRoom.TalkUnknownTopic", WebUtility.HtmlEncode(topic)].Value))
    };
});

RegisterCommand("project", _ =>
    Task.FromResult(CommandResult.Succeeded(Room["TardisConsoleRoom.TalkCurrentProject"].Value)));

RegisterCommand("cv", _ => DownloadCvAsync());

RegisterCommands(["whoami", "about"], _ =>
    Task.FromResult(CommandResult.Succeeded(Room["TardisConsoleRoom.TalkIntro"].Value)));

private async Task<CommandResult> DownloadCvAsync() {
    await js.InvokeVoidAsync("downloadFile", ChristaProfile.CvPath, ChristaProfile.CvFileName);
    return CommandResult.Succeeded(BuildCvMessage());
}

private string BuildCvMessage() {
    return Room["TardisConsoleRoom.TalkCvMessage",
        ChristaProfile.CvPath,
        ChristaProfile.CvFileName,
        ChristaProfile.CvFileName].Value;
}

private string BuildEverythingText() {
    return string.Join("\n\n", new[] {
        BuildEducationText(),
        BuildWorkHistoryText(),
        BuildSkillsText(),
        BuildSoftSkillsText(),
        BuildAwardsText(),
        BuildVolunteeringText(),
        Room["TardisConsoleRoom.TalkCurrentProject"].Value,
        BuildCvMessage(),
    });
}

protected override string GetLocationSpecificHelp() {
    return Room["TardisConsoleRoom.Help"].Value;
}
```

`BuildEducationText`, `BuildWorkHistoryText`, `BuildSkillsText`, `BuildSoftSkillsText`, `BuildAwardsText`, and `BuildVolunteeringText` combine the localized header with `profile.Education`, `profile.WorkHistory`, `profile.Skills`, `profile.SoftSkills`, `profile.Awards`, and `profile.Volunteering` respectively. `BuildEverythingText` composes every section (including `BuildCvMessage`) and deliberately does not call `downloadFile`; only `talk cv` and the `cv` shortcut call `DownloadCvAsync`. `whoami`/`about` reuse the intro string. All user-visible prose remains in resx.

### 6.2 `MyCorner/Content/ChristaProfile.cs` and `MyCorner/Resources/ChristaProfileResources.resx`
New localized accessor and resource file as in §4.1-§4.2.

### 6.3 `MyCorner/Resources/TardisConsoleRoom.resx`
Add the new `TardisConsoleRoom.Talk*` keys listed in §4.3, extend `TardisConsoleRoom.Help`, and optionally extend `TardisConsoleRoom.Description`.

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

1. Create `MyCorner/Content/ChristaProfile.cs` and `MyCorner/Resources/ChristaProfileResources.cs`/`.resx` with the localized profile accessor and placeholder content (§4.1-§4.2).
2. Add the new `TardisConsoleRoom.Talk*` keys, extend `TardisConsoleRoom.Help` with `talk`, `cv`, `whoami`, and `about`, and optionally extend `TardisConsoleRoom.Description` in `MyCorner/Resources/TardisConsoleRoom.resx` (§4.3, §6.3).
3. Add the `talk`/`ask`/`chat`/`project` commands (including the `everything`/`all` topic) plus the `cv` and `whoami`/`about` shortcuts to `TARDISConsoleRoom.cs` using `Room[...]` (§6.1).
4. Add `window.downloadFile` to `wwwroot/scripts/openInNewTab.js` (§5.2).
5. Add the CV PDF at `wwwroot/cv/christa-bridges-cv.pdf` (§5.1).
6. Add the `MyCorner.Tests` NUnit project and the unit tests covering the command/topic matrix, using the `WhenUsing...`/`And...`/`Then...` layout (§12.1-§12.2).
7. Extend the focused E2E coverage in `tests/e2e` (§12.3).
8. Update `AGENTS.md` to document the new unit test project/command (it currently says there is no test project) and the `WhenUsing...`/`And...`/`Then...` convention.
9. Build: `dotnet build MyCorner/MyCorner.csproj`.
10. Run unit tests: `dotnet test MyCorner.Tests/MyCorner.Tests.csproj`.
11. Run E2E tests: `cd tests/e2e && npx playwright test`.
12. Publish: `dotnet publish MyCorner -c Release`.
13. Run Lighthouse CI: `npx @lhci/cli autorun`.
14. Replace all `TODO`/placeholder content in `ChristaProfile.cs` with Christa's real data and finalise the CV PDF.

## 8. Edge cases

- **No argument:** `talk`/`ask`/`chat` print the greeting/menu, not an error; `whoami`/`about` print the same intro.
- **Unknown topic:** echo is HTML-encoded; response lists valid topics.
- **Case differences:** normalised via `ToLowerInvariant()`.
- **Multi-word input:** parser splits on first space only (`Split(' ', 2)`), so `talk work history` yields topic `work` and ignores `history`. This matches existing behaviour (e.g. `view project name` joins args) — if multi-word topics are wanted later, join args with a space before matching. The spec deliberately keeps single-token topics for simplicity; all canonical topics (`education`, `history`, `skills`, `softskills`, `awards`, `volunteering`, `project`, `cv`, `everything`) are single tokens.
- **Everything:** `talk everything` composes all sections, including the CV link, but does not auto-download. Use `talk cv` or `cv` to download the PDF.
- **Programmatic download blocked:** printed anchor remains usable.
- **Missing CV file:** link returns 404; build still succeeds. Acceptance criteria require the file to be present.
- **Other locations:** `talk`/`ask`/`chat`, `cv`, `whoami`, and `about` are not registered outside the TARDIS Console Room, so they fall through to the generic unknown-command message. This is intended.

## 9. Security / safety

- Only the unknown topic (user input) is echoed, and it is HTML-encoded via `WebUtility.HtmlEncode`.
- All other output comes from localized resx resources (including the profile content in `ChristaProfileResources.resx`) and trusted compile-time constants, so no injection risk.
- CV link is a relative path to a same-origin static asset; no open redirect.
- `downloadFile` only uses the provided URL/filename; both are compile-time constants in this spec.

## 10. Accessibility

- The printed CV anchor has descriptive link text ("Download Christa-Bridges-CV.pdf") and `rel="noopener noreferrer"`.
- Programmatic download is an enhancement, not the only path; the anchor is keyboard-focusable and screen-reader announced.
- No new interactive widgets are introduced; existing console input behaviour is unchanged.

## 11. Localisation note

The `move-ui-strings-to-resx` refactor has already landed on `master`, so this feature must follow it from the start:

- Add all new prose/help/error/CV-message strings (including the help entries for `talk`, `cv`, `whoami`, and `about`) to `MyCorner/Resources/TardisConsoleRoom.resx` and read them through the existing `IStringLocalizer Room` field in `TARDISConsoleRoom`.
- Put all profile content (education history, work history, technical skills, soft skills, awards, volunteering) in `MyCorner/Resources/ChristaProfileResources.resx`; `ChristaProfile.cs` holds only the typed records/accessor and the non-localizable `CvPath`/`CvFileName` constants.
- Do not hardcode user-visible profile strings in `ChristaProfile.cs`; the resx is the single source of truth for that content.
- Do not add a second copy of the strings in code or introduce a second localization mechanism.
- No new culture/language files are in scope; only add keys to the existing resource file.

## 12. Testing

This feature uses two layers:

- **NUnit unit tests** for the fast, exhaustive command/topic matrix (aliases, case-insensitivity, unknown topics, downloads, location isolation).
- **A focused Playwright E2E layer** for browser-only behaviour: one smoke test that the `help` surface exposes the new commands, one representative topic rendering, and the CV link/download helper.

E2E is intentionally limited because browser tests are slower and the unit layer already covers the combinations.

### 12.1 Test projects

**Unit tests (required)**
- Path: `MyCorner.Tests/MyCorner.Tests.csproj`
- Framework: NUnit (`Microsoft.NET.Test.Sdk`, `NUnit`, `NUnit3TestAdapter`)
- Target framework: `net10.0`
- Project reference: `../MyCorner/MyCorner.csproj`
- Solution: add the test project to `MyCorner.sln`
- Layout convention:
  - Tests live in a `WhenUsing...` folder, e.g. `MyCorner.Tests/WhenUsingTalkCommands/`.
  - Each `And...` file covers one behaviour area, e.g. `AndTalkingAboutTopics.cs`, `AndDownloadingTheCv.cs`.
  - Each test method starts with `Then` and states the expected outcome, e.g. `ThenItPrintsTheSkills`.
- Test doubles:
  - A recording `IJSRuntime` fake that captures `downloadFile` identifier/arguments.
  - The app's real resx (`TardisConsoleRoom.resx` and `ChristaProfileResources.resx`) via `IStringLocalizerFactory` so assertions use localized values, or a deterministic test localizer if the real factory is impractical. A deterministic localizer must implement `GetAllStrings(includeParentCultures: true)` with the profile keys, otherwise `ChristaProfile`'s discovery returns empty collections.

**End-to-end tests (existing Playwright Test, TypeScript)**
- Path: `tests/e2e/`
- Framework/config: `@playwright/test`, `tests/e2e/playwright.config.ts`, Chromium only, `baseURL: http://localhost:5219`, dev server launched via `webServer`.
- Specs: extend `tests/e2e/specs/console.spec.ts` (or add a focused `talk.spec.ts` in the same directory).
- Follow existing patterns: `data-testid` selectors, `submit()` helper, `output()` helper, `page.addInitScript` stubs, and console-error assertions.

### 12.2 Unit test cases (required)

All files live under `MyCorner.Tests/WhenUsingTalkCommands/`. Each `And*.cs` file groups one behaviour area.

**`AndTalkingAboutTopics.cs`**
- `ThenItPrintsTheIntroMenu` — `talk`/`ask`/`chat` with no args print the intro/menu.
- `ThenTheChristaTopicPrintsTheIntroMenu` — `christa` under each verb prints the intro.
- `ThenItPrintsTheEducation` — `education`/`edu`/`school`/`university`/`college`/`qualifications` under each verb print the education-history content.
- `ThenItPrintsTheWorkHistory` — `history`/`work`/`experience`/`jobs`/`career` under each verb print the work-history content.
- `ThenItPrintsTheSkills` — `skills`/`tech`/`stack`/`technologies` under each verb print the skills content.
- `ThenItPrintsTheSoftSkills` — `softskills`/`soft`/`interpersonal` under each verb print the soft-skills content.
- `ThenItPrintsTheAwards` — `awards`/`achievements`/`honours`/`honors` under each verb print the awards content.
- `ThenItPrintsTheVolunteering` — `volunteering`/`volunteer`/`community` under each verb print the volunteering content.
- `ThenItPrintsTheCurrentProject` — `project`/`current`/`working`/`wip`/`now` under each verb print the current-project response.
- `ThenItMatchesTopicsCaseInsensitively` — e.g. `TALK`, `Skills`.

**`AndUsingTheEverythingTopic.cs`**
- `ThenItPrintsEverySection` — `everything`/`all` under each verb include education history, work history, technical skills, soft skills, awards, volunteering, current project, and the CV message.
- `ThenItDoesNotTriggerADownload` — `talk everything` does not invoke `downloadFile`.

**`AndDownloadingTheCv.cs`**
- `ThenItPrintsTheCvMessage` — `cv`/`resume`/`download` under each verb print the CV message.
- `ThenItTriggersTheCvDownload` — each CV alias invokes `downloadFile` with `ChristaProfile.CvPath` and `ChristaProfile.CvFileName`.
- `ThenTheCvShortcutPrintsTheMessageAndTriggersTheDownload` — top-level `cv` behaves like `talk cv`.

**`AndUsingShortcuts.cs`**
- `ThenTheProjectShortcutPrintsTheCurrentProject` — `project` behaves like `talk project`.
- `ThenTheWhoAmIAndAboutAliasesPrintTheIntroMenu` — `whoami` and `about` behave like `talk`.

**`AndHandlingUnknownTopics.cs`**
- `ThenItReportsAnUnknownTopic` — unknown topic yields the localized "I'm not sure about ..." message.
- `ThenItEncodesUnknownTopicInput` — an unknown topic containing HTML is echoed HTML-encoded.

**`AndDisplayingHelp.cs`**
- `ThenTheHelpListsTheNewCommands` — `GetLocationSpecificHelp()` includes `talk [topic]`, `cv`, `whoami`, and `about`.

**`AndUsingOtherLocations.cs`**
- `ThenTalkAndShortcutsAreUnavailableInTheWorkshop` — `talk`/`ask`/`chat`, `cv`, `whoami`, and `about` are not registered in the Workshop.

**`AndAccessingTheProfile.cs`**
- `ThenTheProfileHasEducation` — education-history content is not empty.
- `ThenTheProfileHasWorkHistory` — work-history content is not empty.
- `ThenTheProfileHasSkills` — technical- and soft-skill content is not empty.
- `ThenTheProfileHasAwards` — awards content is not empty.
- `ThenTheProfileMatchesTheResx` — education, profile entries, awards, and skills match the values from `ChristaProfileResources.resx` rather than inline literals.
- `ThenTheProfileDiscoversResxEntries` — profile collection counts match the number of matching keys in the resx, proving content is discovered rather than enumerated in code.

Use parameterized tests (e.g. NUnit `[TestCase]`/`[TestCaseSource]`) for alias/verb combinations rather than duplicating test bodies.

### 12.3 Playwright E2E test cases (minimum)

Keep the browser layer small; these are the only mandatory new E2E cases:

- `Help_ShowsTalkCvAndAboutCommands` — extend the existing `help` test to assert the output includes `talk [topic]`, every topic (including `everything`), `cv`, and `whoami`/`about`.
- `TalkSkills_PrintsSkills` — one representative topic renders end to end.
- `TalkCv_PrintsLinkAndDownloads` — `talk cv` renders the downloadable CV link and calls the stubbed `window.downloadFile` with the expected path/filename.

All other topic/alias/location combinations are covered at the unit level in §12.2.

### 12.4 Testability notes

- `TARDISConsoleRoom` takes `IJSRuntime` and `IStringLocalizerFactory`; unit tests can construct it directly with a recording JS fake and a localizer factory. It constructs `ChristaProfile` from the same factory, so the real `ChristaProfileResources` resx is exercised.
- `Location.ExecuteAction` already returns `CommandResult.Failed(Common["General.CommandError"].Value)` from its catch block (`MyCorner/Locations/Location.cs`), so no bug workaround or bundled fix is needed.
- For unit tests, prefer `ResourceManagerStringLocalizerFactory` with the app's resources so assertions reflect the actual resx values; if that setup proves brittle, use a deterministic test localizer and keep the real resx content covered by the E2E help test.
- For the CV E2E test, stub JS interop in `page.addInitScript`: `window.downloadFile = (url, fileName) => { window.__downloads.push({ url, fileName }); };`. Assert on `window.__downloads`.
- The existing suite stubs `window.openInNewTab`; keep those stubs intact so `rickroll` tests remain unaffected.

### 12.5 Commands

```bash
# Unit tests (NUnit)
dotnet test MyCorner.Tests/MyCorner.Tests.csproj

# End-to-end tests (existing Playwright suite)
cd tests/e2e && npx playwright test

# Build / publish
dotnet build MyCorner/MyCorner.csproj
dotnet publish MyCorner -c Release
```

## 13. Acceptance criteria

- [ ] `MyCorner/Content/ChristaProfile.cs` exists and exposes localized education-history/work-history/technical-skills/soft-skills/awards/volunteering collections plus CV metadata constants (`CvPath`, `CvFileName`).
- [ ] `MyCorner/Resources/ChristaProfileResources.resx` (with its marker class) contains all profile content, and `ChristaProfile.cs` contains no user-visible profile string literals.
- [ ] Adding or removing an education/work-history/volunteering/award entry or skill requires only `ChristaProfileResources.resx` edits; no `ChristaProfile.cs` changes.
- [ ] `MyCorner/Resources/TardisConsoleRoom.resx` contains the new `TardisConsoleRoom.Talk*` keys and an extended `TardisConsoleRoom.Help` value.
- [ ] `TARDISConsoleRoom` registers `talk`/`ask`/`chat` and handles `intro`, `education`, `history`, `skills`, `softskills`, `awards`, `volunteering`, `project`, `cv`, and `everything` topics using localized strings.
- [ ] `TARDISConsoleRoom` registers the top-level `cv` shortcut and the `whoami`/`about` aliases.
- [ ] The `project` shortcut prints the current-project response; `cv` behaves like `talk cv`; `whoami`/`about` behave like `talk`.
- [ ] `help` in the TARDIS Console Room lists `talk [topic]` plus all valid topics (`education`, `history`, `skills`, `softskills`, `awards`, `volunteering`, `project`, `cv`, `everything`), and the `cv` and `whoami`/`about` shortcuts.
- [ ] In rooms other than the TARDIS Console Room (e.g. the Project Workshop), `talk`/`ask`/`chat`, `cv`, `whoami`, and `about` are not registered and produce the generic unknown-command message.
- [ ] Unknown topics produce a helpful, HTML-safe message listing valid topics.
- [ ] `wwwroot/scripts/openInNewTab.js` exposes `window.downloadFile`.
- [ ] `wwwroot/cv/christa-bridges-cv.pdf` exists (binary asset supplied).
- [ ] `talk cv` and the top-level `cv` shortcut print a download link and trigger `downloadFile` with `ChristaProfile.CvPath` and `ChristaProfile.CvFileName`.
- [ ] `talk everything` prints all sections (including education history, work history, technical skills, soft skills, awards, volunteering, current project, and the CV link) in one response and does not trigger the download.
- [ ] `MyCorner.Tests/MyCorner.Tests.csproj` (NUnit) exists and contains the unit test cases listed in §12.2.
- [ ] Unit tests use the `WhenUsing...` folder / `And...` file / `Then...` method convention.
- [ ] `dotnet test MyCorner.Tests/MyCorner.Tests.csproj` passes.
- [ ] `tests/e2e` Playwright suite contains the focused E2E cases listed in §12.3.
- [ ] `cd tests/e2e && npx playwright test` passes.
- [ ] `AGENTS.md` documents the new unit test project, the test command, and the `WhenUsing...`/`And...`/`Then...` convention.
- [ ] `dotnet build MyCorner/MyCorner.csproj` succeeds.
- [ ] `dotnet publish MyCorner -c Release` succeeds.
- [ ] Lighthouse CI accessibility >= 0.9 and best-practices >= 0.9 (performance >= 0.2 warn).
- [ ] Rendered output for existing commands (`goto`, `help`, `rickroll`) is unchanged apart from the intentional `help`/description additions.

## 14. Risks

- **Placeholder content:** ships with `TODO` entries until Christa's real data is added; must be replaced before publishing (§7 step 14).
- **CV binary size:** a large PDF may affect the Lighthouse performance score (threshold is a warn at 0.2); prefer an optimised PDF.
- **Stale content:** `TardisConsoleRoom.TalkCurrentProject` is compiled into the app, so updating it requires a rebuild and redeploy (consistent with other copy).
- **Download blocking:** some browsers/contexts block programmatic downloads; mitigated by the printed anchor.
- **Command surface growth:** adding `talk`/`ask`/`chat`, topic aliases, and the `cv`/`whoami`/`about` shortcuts increases the verb set; if it becomes unwieldy, consolidate to `talk [topic]` plus fewer top-level shortcuts.
- **Unit test coupling:** unit tests assert against localizer/resx values; copy changes may require assertion updates. Prefer stable substrings or localizer lookups over duplicating full prose.
- **Key ordering:** profile entries/lists are discovered from the resx and ordered by key name, so keep numeric suffixes zero-padded (`01`, `02`, …); unpadded keys would sort `10` before `2`. Keep keys under the documented prefixes so stray resx keys are not ignored or misread.
- **Resx drift:** if localization is expanded to new cultures later, these new keys must be translated too (§11).
