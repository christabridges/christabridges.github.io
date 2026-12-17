using MyCorner.Content;
using NUnit.Framework;

namespace MyCorner.Tests.WhenUsingTalkCommands {
    [TestFixture]
    public class AndAccessingTheProfile {
        private static ChristaProfile CreateProfile() =>
            new(TalkCommandTestContext.CreateLocalizerFactory());

        [Test]
        public void ThenTheProfileHasEducation() {
            var profile = CreateProfile();

            Assert.That(profile.Education, Is.Not.Empty);
        }

        [Test]
        public void ThenTheProfileHasWorkHistory() {
            var profile = CreateProfile();

            Assert.That(profile.WorkHistory, Is.Not.Empty);
            Assert.That(profile.Volunteering, Is.Not.Empty);
        }

        [Test]
        public void ThenTheProfileHasSkills() {
            var profile = CreateProfile();

            Assert.That(profile.Skills, Is.Not.Empty);
            Assert.That(profile.SoftSkills, Is.Not.Empty);
        }

        [Test]
        public void ThenTheProfileHasAwards() {
            var profile = CreateProfile();

            Assert.That(profile.Awards, Is.Not.Empty);
        }

        [Test]
        public void ThenTheProfileMatchesTheResx() {
            var profile = CreateProfile();
            var resx = TalkCommandTestContext.ProfileLocalizer();

            for (var i = 0; i < profile.Education.Count; i++) {
                var number = (i + 1).ToString("D2");
                var entry = profile.Education[i];
                Assert.That(entry.Qualification, Is.EqualTo(resx[$"ChristaProfile.Education.{number}.Qualification"].Value));
                Assert.That(entry.Institution, Is.EqualTo(resx[$"ChristaProfile.Education.{number}.Institution"].Value));
                Assert.That(entry.Period, Is.EqualTo(resx[$"ChristaProfile.Education.{number}.Period"].Value));
                Assert.That(entry.Summary, Is.EqualTo(resx[$"ChristaProfile.Education.{number}.Summary"].Value));
            }

            for (var i = 0; i < profile.WorkHistory.Count; i++) {
                var number = (i + 1).ToString("D2");
                var entry = profile.WorkHistory[i];
                Assert.That(entry.Role, Is.EqualTo(resx[$"ChristaProfile.WorkHistory.{number}.Role"].Value));
                Assert.That(entry.Organisation, Is.EqualTo(resx[$"ChristaProfile.WorkHistory.{number}.Organisation"].Value));
                Assert.That(entry.Period, Is.EqualTo(resx[$"ChristaProfile.WorkHistory.{number}.Period"].Value));
                Assert.That(entry.Summary, Is.EqualTo(resx[$"ChristaProfile.WorkHistory.{number}.Summary"].Value));
            }

            for (var i = 0; i < profile.Volunteering.Count; i++) {
                var number = (i + 1).ToString("D2");
                var entry = profile.Volunteering[i];
                Assert.That(entry.Role, Is.EqualTo(resx[$"ChristaProfile.Volunteering.{number}.Role"].Value));
                Assert.That(entry.Organisation, Is.EqualTo(resx[$"ChristaProfile.Volunteering.{number}.Organisation"].Value));
                Assert.That(entry.Period, Is.EqualTo(resx[$"ChristaProfile.Volunteering.{number}.Period"].Value));
                Assert.That(entry.Summary, Is.EqualTo(resx[$"ChristaProfile.Volunteering.{number}.Summary"].Value));
            }

            for (var i = 0; i < profile.Awards.Count; i++) {
                var number = (i + 1).ToString("D2");
                var entry = profile.Awards[i];
                Assert.That(entry.Title, Is.EqualTo(resx[$"ChristaProfile.Awards.{number}.Title"].Value));
                Assert.That(entry.Issuer, Is.EqualTo(resx[$"ChristaProfile.Awards.{number}.Issuer"].Value));
                Assert.That(entry.Year, Is.EqualTo(resx[$"ChristaProfile.Awards.{number}.Year"].Value));
                Assert.That(entry.Summary, Is.EqualTo(resx[$"ChristaProfile.Awards.{number}.Summary"].Value));
            }

            for (var i = 0; i < profile.Skills.Count; i++) {
                Assert.That(profile.Skills[i], Is.EqualTo(resx[$"ChristaProfile.Skills.{(i + 1):D2}"].Value));
            }

            for (var i = 0; i < profile.SoftSkills.Count; i++) {
                Assert.That(profile.SoftSkills[i], Is.EqualTo(resx[$"ChristaProfile.SoftSkills.{(i + 1):D2}"].Value));
            }
        }

        [Test]
        public void ThenTheProfileDiscoversResxEntries() {
            var profile = CreateProfile();
            var keys = TalkCommandTestContext.ProfileLocalizer()
                .GetAllStrings(includeParentCultures: true)
                .Select(s => s.Name)
                .Distinct()
                .ToList();

            Assert.That(keys.Count(k => k.StartsWith("ChristaProfile.Education.")),
                Is.EqualTo(profile.Education.Count * 4));
            Assert.That(keys.Count(k => k.StartsWith("ChristaProfile.WorkHistory.")),
                Is.EqualTo(profile.WorkHistory.Count * 4));
            Assert.That(keys.Count(k => k.StartsWith("ChristaProfile.Volunteering.")),
                Is.EqualTo(profile.Volunteering.Count * 4));
            Assert.That(keys.Count(k => k.StartsWith("ChristaProfile.Awards.")),
                Is.EqualTo(profile.Awards.Count * 4));
            Assert.That(keys.Count(k => k.StartsWith("ChristaProfile.Skills.")),
                Is.EqualTo(profile.Skills.Count));
            Assert.That(keys.Count(k => k.StartsWith("ChristaProfile.SoftSkills.")),
                Is.EqualTo(profile.SoftSkills.Count));
        }
    }
}
