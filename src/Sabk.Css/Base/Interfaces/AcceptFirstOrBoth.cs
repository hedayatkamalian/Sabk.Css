namespace Sabk.Css.Base.Interfaces;


public interface AcceptFirstOrBoth<TFirst, TSecond>
{
    Declaration SetValue(TFirst firstValue);
    Declaration SetValue(TFirst firstValue, TSecond secondValue);
}
