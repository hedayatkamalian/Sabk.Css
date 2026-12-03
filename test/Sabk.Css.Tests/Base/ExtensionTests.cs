using Sabk.Css.Base;
using Sabk.Css.Values.Constants.Displays;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sabk.Css.Tests.Base;

public class ExtensionTests
{
    public IList<Declaration> declarationList = new List<Declaration>()
    {
        AllDeclarations.Display.SetValue(DisplayValues.table_cell),
        AllDeclarations.Color.SetValue(CssColorValues.red),
        AllDeclarations.Width.SetValue(NumeralLengthValue.Pixel(100)),
        AllDeclarations.MaxWidth.SetValue(NumeralLengthValue.Pixel(200))
    };

    [Fact]
    public void Extension_HasDeclaration_Should_Work_Correctly()
    {
        var width = declarationList.HasDeclaration(CssProperties.width);
        var height = declarationList.HasDeclaration(CssProperties.height);

        width.ShouldBeTrue();
        height.ShouldBeFalse();
    }

    [Fact]
    public void Extension_RemoveDeclaration_Should_Work_Correctly()
    {
        var clonedDeclaration = declarationList.RemoveDeclaration(CssProperties.max_width);

        clonedDeclaration?.Count().ShouldBe(declarationList.Count()-1);
        clonedDeclaration?.Any(p=>p.Property == CssProperties.max_width.ToString()).ShouldBeFalse();
        
    }

    [Fact]
    public void Extension_AddOrReplaceDeclaration_Should_Work_Correctly()
    {
        var updatedDeclaration = declarationList.AddOrReplaceDeclaration(AllDeclarations.Width.SetValue(NumeralLengthValue.Pixel(150)));

        updatedDeclaration?.Count().ShouldBe(declarationList.Count());
        updatedDeclaration?.First(p => p.Property == CssProperties.width.ToString()).Value?.ToString().ShouldBe("150px");

        var addedDeclaration = declarationList.AddOrReplaceDeclaration(AllDeclarations.Height.SetValue(NumeralLengthValue.Pixel(200)));

        addedDeclaration?.Count().ShouldBe(declarationList.Count() + 1);
        addedDeclaration?.First(p => p.Property == CssProperties.height.ToString()).Value?.ToString().ShouldBe("200px");

    }

    [Fact]
    public void Extension_ToSign_With_Undefined_SelectorType_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => ((SelectorType)99).ToSign());
    }

    [Fact]
    public void Extension_ToSign_With_Undefined_SelectorCombinatorType_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => ((SelectorCombinatorTypes)99).ToSign());
    }
}
