
namespace Sabk.Css.Values.Functions;

public enum FilterFunctions
{
    [Obsolete("none is a keyword, not a function: use Filter.SetNone().")]
    none,
    blur,
    brightness,
    contrast,
    drop_shadow,
    grayscale,
    hue_rotate,
    invert,
    opacity,
    saturate,
    sepia,
    url
}
