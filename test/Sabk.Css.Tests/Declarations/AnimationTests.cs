using Sabk.Css.Declarations.Definitions.Animations;
using Sabk.Css.Values.Constants.Animations;

namespace Sabk.Css.Tests.Declarations;

public class AnimationTests
{
    [Fact]
    public void AnimationName_Should_Has_Correct_Output()
    {
        var animationName = new AnimationName();

        animationName.SetValue("slide-in");
        animationName.ToString().ShouldBe("animation-name : slide-in;");

        animationName.SetValue("fade", "bounce");
        animationName.ToString().ShouldBe("animation-name : fade, bounce;");

        animationName.SetNone();
        animationName.ToString().ShouldBe("animation-name : none;");
    }

    [Fact]
    public void AnimationName_Invalid_Input_Should_Throw()
    {
        Should.Throw<ArgumentException>(() => new AnimationName().SetValue("none"));
        Should.Throw<ArgumentException>(() => new AnimationName().SetValue("Inherit"));
        Should.Throw<ArgumentException>(() => new AnimationName().SetValue("default"));
        Should.Throw<ArgumentException>(() => new AnimationName().SetValue("1st"));
        Should.Throw<ArgumentException>(() => new AnimationName().SetValue("fade", "a b"));
    }

    [Fact]
    public void AnimationDuration_And_Delay_Should_Has_Correct_Output()
    {
        var animationDuration = new AnimationDuration();
        animationDuration.SetValue(TimeValue.Seconds(2));
        animationDuration.ToString().ShouldBe("animation-duration : 2s;");

        var animationDelay = new AnimationDelay();
        animationDelay.SetValue(TimeValue.Milliseconds(-100), TimeValue.Seconds(1));
        animationDelay.ToString().ShouldBe("animation-delay : -100ms, 1s;");
    }

    [Fact]
    public void AnimationTimingFunction_Should_Has_Correct_Output()
    {
        var timingFunction = new AnimationTimingFunction();

        timingFunction.SetValue(TimingFunctionValues.linear);
        timingFunction.ToString().ShouldBe("animation-timing-function : linear;");

        timingFunction.SetValue(TimingFunctionValues.ease, TimingFunctionValues.ease_in_out);
        timingFunction.ToString().ShouldBe("animation-timing-function : ease, ease-in-out;");
    }

    [Fact]
    public void AnimationIterationCount_Should_Has_Correct_Output()
    {
        var iterationCount = new AnimationIterationCount();

        iterationCount.SetValue(NumeralValue.Make(2.5));
        iterationCount.ToString().ShouldBe("animation-iteration-count : 2.5;");

        iterationCount.SetValue(NumeralValue.Make(1), NumeralValue.Make(3));
        iterationCount.ToString().ShouldBe("animation-iteration-count : 1, 3;");

        iterationCount.SetInfinite();
        iterationCount.ToString().ShouldBe("animation-iteration-count : infinite;");

        Should.Throw<ArgumentOutOfRangeException>(() => iterationCount.SetValue(NumeralValue.Make(-1)));
    }

    [Fact]
    public void AnimationDirection_Should_Has_Correct_Output()
    {
        var animationDirection = new AnimationDirection();

        animationDirection.SetValue(AnimationDirectionValues.alternate_reverse);
        animationDirection.ToString().ShouldBe("animation-direction : alternate-reverse;");

        animationDirection.SetValue(AnimationDirectionValues.reverse, AnimationDirectionValues.alternate);
        animationDirection.ToString().ShouldBe("animation-direction : reverse, alternate;");

        animationDirection.SetNormal();
        animationDirection.ToString().ShouldBe("animation-direction : normal;");
    }

    [Fact]
    public void AnimationFillMode_PlayState_Composition_Should_Has_Correct_Output()
    {
        var fillMode = new AnimationFillMode();
        fillMode.SetValue(AnimationFillModeValues.forwards);
        fillMode.ToString().ShouldBe("animation-fill-mode : forwards;");

        fillMode.SetValue(AnimationFillModeValues.both, AnimationFillModeValues.none);
        fillMode.ToString().ShouldBe("animation-fill-mode : both, none;");

        var playState = new AnimationPlayState();
        playState.SetValue(AnimationPlayStateValues.paused);
        playState.ToString().ShouldBe("animation-play-state : paused;");

        playState.SetValue(AnimationPlayStateValues.running, AnimationPlayStateValues.paused);
        playState.ToString().ShouldBe("animation-play-state : running, paused;");

        var composition = new AnimationComposition();
        composition.SetValue(AnimationCompositionValues.accumulate);
        composition.ToString().ShouldBe("animation-composition : accumulate;");

        composition.SetValue(AnimationCompositionValues.replace, AnimationCompositionValues.add);
        composition.ToString().ShouldBe("animation-composition : replace, add;");
    }

    [Fact]
    public void AnimationTimeline_Should_Has_Correct_Output()
    {
        var timeline = new AnimationTimeline();

        timeline.SetValue("--scroller");
        timeline.ToString().ShouldBe("animation-timeline : --scroller;");

        timeline.SetValue("--a", "--b");
        timeline.ToString().ShouldBe("animation-timeline : --a, --b;");

        timeline.SetAuto();
        timeline.ToString().ShouldBe("animation-timeline : auto;");

        timeline.SetNone();
        timeline.ToString().ShouldBe("animation-timeline : none;");

        Should.Throw<ArgumentException>(() => timeline.SetValue("scroller"));
        Should.Throw<ArgumentException>(() => timeline.SetValue("--"));
    }

    [Fact]
    public void AnimationDuration_Negative_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new AnimationDuration().SetValue(TimeValue.Seconds(-1)));
        Should.Throw<ArgumentOutOfRangeException>(() => new AnimationDuration().SetValue(TimeValue.Seconds(1), TimeValue.Milliseconds(-5)));
        Should.Throw<ArgumentOutOfRangeException>(() => new AnimationDelay().SetValue(TimeValue.Seconds(double.NaN)));
    }

    [Fact]
    public void AnimationIterationCount_NonFinite_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new AnimationIterationCount().SetValue(NumeralValue.Make(double.NaN)));
        Should.Throw<ArgumentOutOfRangeException>(() => new AnimationIterationCount().SetValue(NumeralValue.Make(double.PositiveInfinity)));
    }
}
