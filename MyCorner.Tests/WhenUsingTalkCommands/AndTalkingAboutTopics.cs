using MyCorner.Content;
using NUnit.Framework;

namespace MyCorner.Tests.WhenUsingTalkCommands {
    [TestFixture]
    public class AndTalkingAboutTopics {
        private static IEnumerable<TestCaseData> VerbOnlyCases() =>
            TalkCommandTestContext.VerbTopicCases("intro");

        private static IEnumerable<TestCaseData> EducationCases() =>
            TalkCommandTestContext.VerbTopicCases("education", "edu", "school", "university", "college", "qualifications");

        private static IEnumerable<TestCaseData> WorkHistoryCases() =>
            TalkCommandTestContext.VerbTopicCases("history", "work", "experience", "jobs", "career");

        private static IEnumerable<TestCaseData> SkillsCases() =>
            TalkCommandTestContext.VerbTopicCases("skills", "tech", "stack", "technologies");

        private static IEnumerable<TestCaseData> SoftSkillsCases() =>
            TalkCommandTestContext.VerbTopicCases("softskills", "soft", "interpersonal");

        private static IEnumerable<TestCaseData> AwardsCases() =>
            TalkCommandTestContext.VerbTopicCases("awards", "achievements", "honours", "honors");

        private static IEnumerable<TestCaseData> VolunteeringCases() =>
            TalkCommandTestContext.VerbTopicCases("volunteering", "volunteer", "community");

        private static IEnumerable<TestCaseData> CurrentProjectCases() =>
            TalkCommandTestContext.VerbTopicCases("project", "current", "working", "wip", "now");

        [TestCaseSource(nameof(VerbOnlyCases))]
        public async Task ThenItPrintsTheIntroMenu(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);

            var result = await room.ExecuteAction(verb, [topic]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Is.EqualTo(TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkIntro")));
        }

        [TestCaseSource(nameof(VerbOnlyCases))]
        public async Task ThenTheChristaTopicPrintsTheIntroMenu(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);

            var result = await room.ExecuteAction(verb, ["christa"]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Is.EqualTo(TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkIntro")));
        }

        [TestCaseSource(nameof(EducationCases))]
        public async Task ThenItPrintsTheEducation(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);
            var profile = new ChristaProfile(TalkCommandTestContext.CreateLocalizerFactory());

            var result = await room.ExecuteAction(verb, [topic]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkEducationHeader")));
            foreach (var entry in profile.Education) {
                Assert.That(result.Message, Does.Contain(entry.Qualification));
                Assert.That(result.Message, Does.Contain(entry.Institution));
            }
        }

        [TestCaseSource(nameof(WorkHistoryCases))]
        public async Task ThenItPrintsTheWorkHistory(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);
            var profile = new ChristaProfile(TalkCommandTestContext.CreateLocalizerFactory());

            var result = await room.ExecuteAction(verb, [topic]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkWorkHistoryHeader")));
            foreach (var entry in profile.WorkHistory) {
                Assert.That(result.Message, Does.Contain(entry.Role));
                Assert.That(result.Message, Does.Contain(entry.Organisation));
            }
        }

        [TestCaseSource(nameof(SkillsCases))]
        public async Task ThenItPrintsTheSkills(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);
            var profile = new ChristaProfile(TalkCommandTestContext.CreateLocalizerFactory());

            var result = await room.ExecuteAction(verb, [topic]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkSkillsHeader")));
            foreach (var skill in profile.Skills) {
                Assert.That(result.Message, Does.Contain(skill));
            }
        }

        [TestCaseSource(nameof(SoftSkillsCases))]
        public async Task ThenItPrintsTheSoftSkills(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);
            var profile = new ChristaProfile(TalkCommandTestContext.CreateLocalizerFactory());

            var result = await room.ExecuteAction(verb, [topic]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkSoftSkillsHeader")));
            foreach (var skill in profile.SoftSkills) {
                Assert.That(result.Message, Does.Contain(skill));
            }
        }

        [TestCaseSource(nameof(AwardsCases))]
        public async Task ThenItPrintsTheAwards(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);
            var profile = new ChristaProfile(TalkCommandTestContext.CreateLocalizerFactory());

            var result = await room.ExecuteAction(verb, [topic]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkAwardsHeader")));
            foreach (var entry in profile.Awards) {
                Assert.That(result.Message, Does.Contain(entry.Title));
                Assert.That(result.Message, Does.Contain(entry.Issuer));
            }
        }

        [TestCaseSource(nameof(VolunteeringCases))]
        public async Task ThenItPrintsTheVolunteering(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);
            var profile = new ChristaProfile(TalkCommandTestContext.CreateLocalizerFactory());

            var result = await room.ExecuteAction(verb, [topic]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkVolunteeringHeader")));
            foreach (var entry in profile.Volunteering) {
                Assert.That(result.Message, Does.Contain(entry.Role));
                Assert.That(result.Message, Does.Contain(entry.Organisation));
            }
        }

        [TestCaseSource(nameof(CurrentProjectCases))]
        public async Task ThenItPrintsTheCurrentProject(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);

            var result = await room.ExecuteAction(verb, [topic]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Is.EqualTo(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkCurrentProject")));
        }

        [TestCase("TALK", "Skills")]
        [TestCase("Ask", "HISTORY")]
        [TestCase("Chat", "Everything")]
        public async Task ThenItMatchesTopicsCaseInsensitively(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);

            var result = await room.ExecuteAction(verb, [topic]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Is.Not.Empty);
        }
    }
}
