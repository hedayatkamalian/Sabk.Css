using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Base;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Constants.Grids;

namespace Sabk.Css.Declarations.Definitions.Grids;

public class GridAutoFlow : Declaration, Accept<GridAutoFlowValues>
{
    public GridAutoFlow() : base(CssProperties.grid_auto_flow) { }

    public Declaration SetValue(GridAutoFlowValues value)
    {
        return SetValueBase(DeclarationValues.Keyword(value));
    }
}
