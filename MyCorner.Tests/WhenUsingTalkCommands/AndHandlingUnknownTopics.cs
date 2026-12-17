using NUnit.Framework;

namespace MyCorner.Tests.WhenUsingTalkCommands {
    [TestFixture]
    public class AndHandlingUnknownTopics {
        [Test]
        public async Task ThenItReportsAnUnknownTopic() {
            var room = TalkCommandTestContext.CreateRoom(out _);

            var result = await room.ExecuteAction("talk", ["nonsense"]);

            Assert.That(result.Success, Is.False);
            Assert.That(result.Message, Is.EqualTo(
                TalkCommandTestContext.RoomText("TardisConsoleRoom.TalkUnknownTopic", "nonsense")));
        }

        [Test]
        public async Task ThenItEncodesUnknownTopicInput() {
            var room = TalkCommandTestContext.CreateRoom(out _);

            var result = await room.ExecuteAction("talk", ["<script>alert(1)</script>"]);

            Assert.That(result.Success, Is.False);
            Assert.That(result.Message, Does.Contain("&lt;script&gt;alert(1)&lt;/script&gt;"));
            Assert.That(result.Message, Does.Not.Contain("<script>"));
        }
    }
}
