using Sabk.Css.Values.Types;
using Shouldly;

namespace Sabk.Css.Tests.Values;

public class FunctionValueTest
{
    public enum functionNames { fun_name, draw };

    [Fact]
    public void Should_Accept_Parameterless_Function()
    {
        var functionValue = new FunctionValue<functionNames>(functionNames.fun_name);


        functionValue.Value().ShouldBe("fun-name()");
    }

    [Theory]
    [InlineData(new object[] { 1, 2, 4.3 }, functionNames.fun_name, "fun-name(1, 2, 4.3)")]
    [InlineData(new object[] { "circular" }, functionNames.draw, "draw(circular)")]
    public void Should_Accept_Multiple_Parameters(object[] parameters, functionNames function, string expected)
    {
        var functionValue = new FunctionValue<functionNames>(function, parameters);


        functionValue.Value().ShouldBe(expected);
    }

    [Fact]
    public void Function_Names_Should_Render_With_Dashes()
    {
        new FunctionValue<BackgroundImageFunctions>(BackgroundImageFunctions.linear_gradient, "red", "blue").Value().ShouldBe("linear-gradient(red, blue)");
        new FunctionValue<FilterFunctions>(FilterFunctions.drop_shadow, "2px 2px 4px black").Value().ShouldBe("drop-shadow(2px 2px 4px black)");
    }

    [Fact]
    public void Mixed_Case_Function_Names_Should_Render_Unchanged()
    {
        new FunctionValue<TransformFunctions>(TransformFunctions.translateX, NumeralLengthValue.Pixel(5)).Value().ShouldBe("translateX(5px)");
    }

}
