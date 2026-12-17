using MyCorner.Content;
using NUnit.Framework;

namespace MyCorner.Tests.WhenUsingTalkCommands {
    [TestFixture]
    public class AndUsingTheEverythingTopic {
        private static IEnumerable<TestCaseData> EverythingCases() =>
            TalkCommandTestContext.VerbTopicCases("everything", "all");

        [TestCaseSource(nameof(EverythingCases))]
        public async Task ThenItPrintsEverySection(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);

            var result = await room.ExecuteAction(verb, [topic]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkEducationHeader")));
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkWorkHistoryHeader")));
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkSkillsHeader")));
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkSoftSkillsHeader")));
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkAwardsHeader")));
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkVolunteeringHeader")));
            Assert.That(result.Message, Does.Contain(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkCurrentProject")));
            Assert.That(result.Message, Does.Contain(ChristaProfile.CvFileName));
        }

        [TestCase("talk")]
        [TestCase("ask")]
        [TestCase("chat")]
        public async Task ThenItDoesNotTriggerADownload(string verb) {
            var room = TalkCommandTestContext.CreateRoom(out var js);

            await room.ExecuteAction(verb, ["everything"]);

            Assert.That(js.Calls.Any(call => call.Identifier == "downloadFile"), Is.False);
        }
    }
}
