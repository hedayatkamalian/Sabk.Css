using Sabk.Css.Base.Enums;
using Sabk.Css.Declarations.Definitions.General;

namespace Sabk.Css.Declarations.Definitions.Transitions;

public class TransitionTimingFunction : TimingFunctionDeclaration
{
    public TransitionTimingFunction() : base(CssProperties.transition_timing_function) { }
}
