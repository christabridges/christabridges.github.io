using MyCorner.Content;
using NUnit.Framework;

namespace MyCorner.Tests.WhenUsingTalkCommands {
    [TestFixture]
    public class AndDownloadingTheCv {
        private static IEnumerable<TestCaseData> CvCases() =>
            TalkCommandTestContext.VerbTopicCases("cv", "resume", "download");

        [TestCaseSource(nameof(CvCases))]
        public async Task ThenItPrintsTheCvMessage(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out _);

            var result = await room.ExecuteAction(verb, [topic]);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Does.Contain($"href=\"{ChristaProfile.CvPath}\""));
            Assert.That(result.Message, Does.Contain($"download=\"{ChristaProfile.CvFileName}\""));
            Assert.That(result.Message, Does.Contain(ChristaProfile.CvFileName));
        }

        [TestCaseSource(nameof(CvCases))]
        public async Task ThenItTriggersTheCvDownload(string verb, string topic) {
            var room = TalkCommandTestContext.CreateRoom(out var js);

            await room.ExecuteAction(verb, [topic]);

            var download = js.Calls.SingleOrDefault(call => call.Identifier == "downloadFile");
            Assert.That(download.Identifier, Is.EqualTo("downloadFile"));
            Assert.That(download.Args, Is.EqualTo(new object?[] {
                ChristaProfile.CvPath,
                ChristaProfile.CvFileName,
            }));
        }

        [Test]
        public async Task ThenTheCvShortcutPrintsTheMessageAndTriggersTheDownload() {
            var room = TalkCommandTestContext.CreateRoom(out var js);

            var result = await room.ExecuteAction("cv", []);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Does.Contain(ChristaProfile.CvFileName));
            var download = js.Calls.Single(call => call.Identifier == "downloadFile");
            Assert.That(download.Args, Is.EqualTo(new object?[] {
                ChristaProfile.CvPath,
                ChristaProfile.CvFileName,
            }));
        }
    }
}
