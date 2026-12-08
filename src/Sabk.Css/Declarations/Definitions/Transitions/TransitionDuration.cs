using Sabk.Css.Base.Enums;
using Sabk.Css.Declarations.Definitions.General;

namespace Sabk.Css.Declarations.Definitions.Transitions;

public class TransitionDuration : TimeListDeclaration
{
    public TransitionDuration() : base(CssProperties.transition_duration, allowNegative: false) { }
}
