using NUnit.Framework;

namespace MyCorner.Tests.WhenUsingTalkCommands {
    [TestFixture]
    public class AndUsingShortcuts {
        [Test]
        public async Task ThenTheProjectShortcutPrintsTheCurrentProject() {
            var room = TalkCommandTestContext.CreateRoom(out _);

            var result = await room.ExecuteAction("project", []);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Is.EqualTo(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkCurrentProject")));
        }

        [TestCase("whoami")]
        [TestCase("about")]
        public async Task ThenTheWhoAmIAndAboutAliasesPrintTheIntroMenu(string verb) {
            var room = TalkCommandTestContext.CreateRoom(out _);

            var result = await room.ExecuteAction(verb, []);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Is.EqualTo(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkIntro")));
        }
    }
}
