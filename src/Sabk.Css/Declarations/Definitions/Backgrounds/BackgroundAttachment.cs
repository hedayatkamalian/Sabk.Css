using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Backgrounds;

namespace Sabk.Css.Declarations.Definitions.Backgrounds;

public class BackgroundAttachment : Declaration, Accept<BackgroundAttachmentValues>
{
    public BackgroundAttachment() : base(CssProperties.background_attachment)
    {
    }

    public Declaration SetValue(BackgroundAttachmentValues value)
    {
        return SetValueBase(value.ToString());
    }
}
