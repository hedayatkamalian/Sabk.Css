using Sabk.Css.Declarations.Definitions.Transitions;
using Sabk.Css.Values.Constants.Animations;
using Sabk.Css.Values.Constants.Transitions;

namespace Sabk.Css.Tests.Declarations;

public class TransitionTests
{
    [Fact]
    public void TransitionProperty_Should_Has_Correct_Output()
    {
        var transitionProperty = new TransitionProperty();

        transitionProperty.SetValue(CssProperties.background_color);
        transitionProperty.ToString().ShouldBe("transition-property : background-color;");

        transitionProperty.SetValue(CssProperties.opacity, CssProperties.transform);
        transitionProperty.ToString().ShouldBe("transition-property : opacity, transform;");

        transitionProperty.SetAll();
        transitionProperty.ToString().ShouldBe("transition-property : all;");

        transitionProperty.SetNone();
        transitionProperty.ToString().ShouldBe("transition-property : none;");
    }

    [Fact]
    public void TransitionDuration_And_Delay_Should_Has_Correct_Output()
    {
        var transitionDuration = new TransitionDuration();
        transitionDuration.SetValue(TimeValue.Milliseconds(300));
        transitionDuration.ToString().ShouldBe("transition-duration : 300ms;");

        transitionDuration.SetValue(TimeValue.Seconds(1), TimeValue.Milliseconds(250));
        transitionDuration.ToString().ShouldBe("transition-duration : 1s, 250ms;");

        var transitionDelay = new TransitionDelay();
        transitionDelay.SetValue(TimeValue.Seconds(0.5));
        transitionDelay.ToString().ShouldBe("transition-delay : 0.5s;");
    }

    [Fact]
    public void TransitionTimingFunction_Should_Has_Correct_Output()
    {
        var timingFunction = new TransitionTimingFunction();

        timingFunction.SetValue(TimingFunctionValues.ease_in_out);
        timingFunction.ToString().ShouldBe("transition-timing-function : ease-in-out;");

        timingFunction.SetValue(TimingFunctionValues.ease_in, TimingFunctionValues.step_end);
        timingFunction.ToString().ShouldBe("transition-timing-function : ease-in, step-end;");

        timingFunction.SetValue(TimingFunctionValues.ease_out);
        timingFunction.ToString().ShouldBe("transition-timing-function : ease-out;");

        timingFunction.SetValue(TimingFunctionValues.step_start);
        timingFunction.ToString().ShouldBe("transition-timing-function : step-start;");
    }

    [Fact]
    public void TransitionBehavior_Should_Has_Correct_Output()
    {
        var transitionBehavior = new TransitionBehavior();

        transitionBehavior.SetValue(TransitionBehaviorValues.allow_discrete);
        transitionBehavior.ToString().ShouldBe("transition-behavior : allow-discrete;");

        transitionBehavior.SetValue(TransitionBehaviorValues.allow_discrete, TransitionBehaviorValues.allow_discrete);
        transitionBehavior.ToString().ShouldBe("transition-behavior : allow-discrete, allow-discrete;");

        transitionBehavior.SetNormal();
        transitionBehavior.ToString().ShouldBe("transition-behavior : normal;");
    }

    [Fact]
    public void Transition_Lists_Invalid_Input_Should_Throw()
    {
        Should.Throw<ArgumentException>(() => new TransitionDuration().SetValue(new TimeValue[0]));
        Should.Throw<ArgumentException>(() => new TransitionDelay().SetValue(TimeValue.Seconds(1), null!));
        Should.Throw<ArgumentNullException>(() => new TransitionDuration().SetValue((TimeValue)null!));
    }

    [Fact]
    public void TransitionDuration_Negative_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new TransitionDuration().SetValue(TimeValue.Milliseconds(-100)));
        Should.Throw<ArgumentOutOfRangeException>(() => new TransitionDuration().SetValue(TimeValue.Seconds(1), TimeValue.Seconds(-1)));
    }

    [Fact]
    public void TransitionDelay_Negative_Should_Has_Correct_Output()
    {
        new TransitionDelay().SetValue(TimeValue.Milliseconds(-100)).ToString().ShouldBe("transition-delay : -100ms;");
    }
}
