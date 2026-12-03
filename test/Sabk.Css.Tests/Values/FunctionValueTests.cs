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


        functionValue.Value().ShouldBe($"{functionNames.fun_name}()");
    }

    [Theory]
    [InlineData(new object[] { 1, 2, 4.3 }, functionNames.fun_name, "fun_name(1, 2, 4.3)")]
    [InlineData(new object[] { "circular" }, functionNames.draw, "draw(circular)")]
    public void Should_Accept_Multiple_Parameters(object[] parameters, functionNames function, string expected)
    {
        var functionValue = new FunctionValue<functionNames>(function, parameters);


        functionValue.Value().ShouldBe(expected);
    }

}
