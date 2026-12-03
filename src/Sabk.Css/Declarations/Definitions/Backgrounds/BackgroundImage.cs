using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Functions;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Backgrounds;

public class BackgroundImage : Declaration, Accept<FunctionValue<BackgroundImageFunctions>>
{
    public BackgroundImage() : base(CssProperties.background_image)
    {
    }

    public Declaration SetValue(FunctionValue<BackgroundImageFunctions> value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(string path)
    {
        var value = new FunctionValue<BackgroundImageFunctions>(BackgroundImageFunctions.url, $"\"{path}\"");
        return SetValueBase(value);
    }

    public Declaration SetValue(IEnumerable<string> paths)
    {
        var values = paths.Select(p => new FunctionValue<BackgroundImageFunctions>(BackgroundImageFunctions.url, $"\"{p}\"").Value());
        return SetValueBase(string.Join(", ", values));
    }
}
