using System.Net;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using MyCorner.Commands;
using MyCorner.Content;
using MyCorner.Resources;

namespace MyCorner.Locations {
    public class TARDISConsoleRoom : Location {
        protected readonly IStringLocalizer Room;
        private readonly ChristaProfile profile;

        public TARDISConsoleRoom(IJSRuntime js, IStringLocalizerFactory stringLocalizerFactory)
            : base(js, stringLocalizerFactory) {
            this.Room = stringLocalizerFactory.Create(typeof(TardisConsoleRoom));
            this.profile = new ChristaProfile(stringLocalizerFactory);
            Name = Room["TardisConsoleRoom.Name"].Value;
            Description = Room["TardisConsoleRoom.Description"].Value;
            this.InitialiseCommands();
        }

        protected override void RegisterLocationCommands() {
            RegisterCommands(["goto", "go"], args => {
                if (args.Length == 0) {
                    return Task.FromResult(CommandResult.Failed(Common["General.GoWherePrompt"].Value));
                }

                if (args[0].ToLower() == "workshop" || args[0].ToLower() == "west") {
                    return Task.FromResult(CommandResult.Succeeded(
                        Room["TardisConsoleRoom.GotoWorkshop"].Value,
                        new Workshop(js, StringLocalizerFactory)
                    ));
                }
                return Task.FromResult(CommandResult.Failed(Common["General.CantGoThere"].Value));
            });

            RegisterCommands(["talk", "ask", "chat"], args => {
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
        }

        private async Task<CommandResult> DownloadCvAsync() {
            await js.InvokeVoidAsync("downloadFile", ChristaProfile.CvPath, ChristaProfile.CvFileName);
            return CommandResult.Succeeded(BuildCvMessage());
        }

        private string BuildEducationText() {
            var entries = profile.Education.Select(entry =>
                $"<strong>{entry.Qualification}</strong>, {entry.Institution} ({entry.Period})<br>{entry.Summary}");
            return string.Join("<br><br>", new[] { Room["TardisConsoleRoom.TalkEducationHeader"].Value }
                .Concat(entries));
        }

        private string BuildWorkHistoryText() {
            var entries = profile.WorkHistory.Select(entry =>
                $"<strong>{entry.Role}</strong>, {entry.Organisation} ({entry.Period})<br>{entry.Summary}");
            return string.Join("<br><br>", new[] { Room["TardisConsoleRoom.TalkWorkHistoryHeader"].Value }
                .Concat(entries));
        }

        private string BuildSkillsText() {
            return BuildListText(
                Room["TardisConsoleRoom.TalkSkillsHeader"].Value,
                profile.Skills);
        }

        private string BuildSoftSkillsText() {
            return BuildListText(
                Room["TardisConsoleRoom.TalkSoftSkillsHeader"].Value,
                profile.SoftSkills);
        }

        private string BuildAwardsText() {
            var entries = profile.Awards.Select(entry =>
                $"<strong>{entry.Title}</strong>, {entry.Issuer} ({entry.Year})<br>{entry.Summary}");
            return string.Join("<br><br>", new[] { Room["TardisConsoleRoom.TalkAwardsHeader"].Value }
                .Concat(entries));
        }

        private string BuildVolunteeringText() {
            var entries = profile.Volunteering.Select(entry =>
                $"<strong>{entry.Role}</strong>, {entry.Organisation} ({entry.Period})<br>{entry.Summary}");
            return string.Join("<br><br>", new[] { Room["TardisConsoleRoom.TalkVolunteeringHeader"].Value }
                .Concat(entries));
        }

        private static string BuildListText(string header, IEnumerable<string> items) {
            return string.Join("<br>", new[] { header }.Concat(items.Select(item => $"- {item}")));
        }

        private string BuildEverythingText() {
            return string.Join("<br><br>", new[] {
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

        private string BuildCvMessage() {
            return Room["TardisConsoleRoom.TalkCvMessage",
                ChristaProfile.CvPath,
                ChristaProfile.CvFileName,
                ChristaProfile.CvFileName].Value;
        }

        protected override string GetLocationSpecificHelp() {
            return Room["TardisConsoleRoom.Help"].Value;
        }
    }
}
