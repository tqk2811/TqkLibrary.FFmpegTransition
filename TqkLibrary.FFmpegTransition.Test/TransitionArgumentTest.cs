using System.Collections.Generic;
using System.Globalization;
using TqkLibrary.FFmpegTransition.Enums;
using TqkLibrary.FFmpegTransition.Interfaces;
using TqkLibrary.FFmpegTransition.Transitions;

namespace TqkLibrary.FFmpegTransition.Test
{
    /// <summary>Builds the filter graph only (no ffmpeg run) and checks the generated command line.</summary>
    [TestClass]
    public class TransitionArgumentTest
    {
        static string BuildCommandline(ITransition transition, TimeSpan totalDuration, double fps)
        {
            FFmpegArg ffmpegArg = new FFmpegArg().OverWriteOutput();
            ImageMap first = ffmpegArg.AddImagesInput(new ImageFileInput("first.mp4")).First();
            ImageMap second = ffmpegArg.AddImagesInput(new ImageFileInput("second.mp4")).First();
            ImageMap result = transition.MakeTransition(first, second, totalDuration, fps);
            ffmpegArg.AddOutput(new ImageFileOutput("out.mp4", result));
            return string.Join(" ", ffmpegArg.GetFullCommandline(false));
        }

        static IEnumerable<object[]> ExpressionTransitions()
        {
            yield return new object[] { new ClockTransition() };
            yield return new object[] { new ClockTransition() { Contrary = true } };
            yield return new object[] { new CrossFadeTransition() { KeepAlpha = true } };
            foreach (CollapseExpandMode mode in Enum.GetValues<CollapseExpandMode>())
            {
                yield return new object[] { new CollapseTransition(mode) };
                yield return new object[] { new ExpandTransition(mode) };
            }
        }

        [TestMethod]
        [DynamicData(nameof(ExpressionTransitions), DynamicDataSourceType.Method)]
        public void DurationIsFormattedInvariant(ITransition transition)
        {
            CultureInfo oldCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("fr-FR");
                string commandline = BuildCommandline(transition, TimeSpan.FromSeconds(1.5), 24);
                StringAssert.Contains(commandline, "1.5");
                Assert.IsFalse(commandline.Contains("1,5"), commandline);
            }
            finally
            {
                CultureInfo.CurrentCulture = oldCulture;
            }
        }

        static IEnumerable<object[]> InvalidArguments()
        {
            yield return new object[] { 0.0, 24.0 };
            yield return new object[] { -1.0, 24.0 };
            yield return new object[] { 1.0, 0.0 };
            yield return new object[] { 1.0, -24.0 };
            yield return new object[] { 1.0, double.NaN };
            yield return new object[] { 1.0, double.PositiveInfinity };
        }

        [TestMethod]
        [DynamicData(nameof(InvalidArguments), DynamicDataSourceType.Method)]
        public void InvalidDurationOrFpsThrows(double seconds, double fps)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => BuildCommandline(new CrossFadeTransition(), TimeSpan.FromSeconds(seconds), fps));
        }

        [TestMethod]
        public void UndefinedModeThrowsArgumentOutOfRange()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => BuildCommandline(new CollapseTransition((CollapseExpandMode)100), TimeSpan.FromSeconds(1), 24));
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => BuildCommandline(new ExpandTransition((CollapseExpandMode)100), TimeSpan.FromSeconds(1), 24));
        }
    }
}
