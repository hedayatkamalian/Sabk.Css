using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Texts.LineHeights;

public class LineHeight : NumeralDeclaration, Accept<NumeralValue>
{
    public LineHeight() : base(CssProperties.line_height) { }
}
