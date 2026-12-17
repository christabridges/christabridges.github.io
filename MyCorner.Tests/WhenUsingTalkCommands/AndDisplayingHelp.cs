using NUnit.Framework;

namespace MyCorner.Tests.WhenUsingTalkCommands {
    [TestFixture]
    public class AndDisplayingHelp {
        [Test]
        public async Task ThenTheHelpListsTheNewCommands() {
            var room = TalkCommandTestContext.CreateRoom(out _);

            var result = await room.ExecuteAction("help", []);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Does.Contain("talk [topic]"));
            foreach (var topic in new[] { "education", "history", "skills", "softskills", "awards", "volunteering", "project", "cv", "everything" }) {
                Assert.That(result.Message, Does.Contain(topic));
            }
            Assert.That(result.Message, Does.Contain("cv:"));
            Assert.That(result.Message, Does.Contain("whoami"));
            Assert.That(result.Message, Does.Contain("about"));
        }
    }
}
