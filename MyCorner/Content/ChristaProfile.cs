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
