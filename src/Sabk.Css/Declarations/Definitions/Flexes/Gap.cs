using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class Gap : NumeralDeclaration, AcceptNormal,
    AcceptFirstOrBoth<NumeralLengthValue, NumeralLengthValue>,
    AcceptFirstOrBoth<NumeralLengthValue, PercentValue>,
    AcceptFirstOrBoth<PercentValue, PercentValue>,
    AcceptFirstOrBoth<PercentValue, NumeralLengthValue>
{
    public Gap () :base(Base.Enums.CssProperties.gap)
    {
    }

    public Declaration SetValue(NumeralLengthValue row, NumeralLengthValue column)
    {
        return SetValueBase(ValueList.Space(row ?? throw new ArgumentNullException(nameof(row)), column ?? throw new ArgumentNullException(nameof(column))));
    }

    public Declaration SetValue(NumeralLengthValue row, PercentValue column)
    {
        return SetValueBase(ValueList.Space(row ?? throw new ArgumentNullException(nameof(row)), column ?? throw new ArgumentNullException(nameof(column))));
    }

    public Declaration SetValue(PercentValue row, PercentValue column)
    {
        return SetValueBase(ValueList.Space(row ?? throw new ArgumentNullException(nameof(row)), column ?? throw new ArgumentNullException(nameof(column))));
    }

    public Declaration SetValue(PercentValue row, NumeralLengthValue column)
    {
        return SetValueBase(ValueList.Space(row ?? throw new ArgumentNullException(nameof(row)), column ?? throw new ArgumentNullException(nameof(column))));
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
