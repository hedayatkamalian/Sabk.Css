using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sabk.Css.Declarations.Definitions.Flexes;

public class Gap : NumeralDeclaration, AcceptNormal
{
    public Gap () :base(Base.Enums.CssProperties.gap)
    { 
    }

    public Declaration SetNormal()
    {
        return SetNormalBase();
    }
}
