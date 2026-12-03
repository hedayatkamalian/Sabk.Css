using Sabk.Css.Base;

namespace Sabk.Css.Base.Interfaces;

public interface Accept<T>
{
    Declaration SetValue(T value);
}
