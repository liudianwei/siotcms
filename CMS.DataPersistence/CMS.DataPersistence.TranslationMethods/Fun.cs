namespace CMS.DataPersistence.TranslationMethods;

public readonly struct Fun(string? text, TranslationMethods translationMethods)
{
	public string? Text { get; } = text;

	public TranslationMethods TranslationMethods { get; } = translationMethods;

	public override string? ToString()
	{
		return Text;
	}

	public static Fun operator +(Fun fun, object obj)
	{
		return new Fun(fun.Text + "+" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator +(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + "+" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator +(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + "+" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator -(Fun fun, object obj)
	{
		return new Fun(fun.Text + "-" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator -(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + "-" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator -(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + "-" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator *(Fun fun, object obj)
	{
		return new Fun(fun.Text + "*" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator *(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + "*" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator *(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + "*" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator /(Fun fun, object obj)
	{
		return new Fun(fun.Text + "/" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator /(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + "/" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator /(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + "/" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator %(Fun fun, object obj)
	{
		return new Fun(fun.Text + "%" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator %(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + "%" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator %(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + "%" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator &(Fun fun, object obj)
	{
		return new Fun(fun.Text + "&" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator &(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + "&" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator &(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + "&" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator ^(Fun fun, object obj)
	{
		return new Fun(fun.Text + "^" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator ^(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + "^" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator ^(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + "^" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator >(Fun fun, object obj)
	{
		return new Fun(fun.Text + ">" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator >(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + ">" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator >(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + ">" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator <(Fun fun, object obj)
	{
		return new Fun(fun.Text + "<" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator <(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + "<" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator <(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + "<" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator <=(Fun fun, object obj)
	{
		return new Fun(fun.Text + "<=" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator <=(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + "<=" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator <=(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + "<=" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator >=(Fun fun, object obj)
	{
		return new Fun(fun.Text + ">=" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator >=(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + ">=" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator >=(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + ">=" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator ==(Fun fun, object obj)
	{
		return new Fun(fun.Text + "=" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator ==(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + "=" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator ==(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + "=" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator !=(Fun fun, object obj)
	{
		return new Fun(fun.Text + "!=" + fun.TranslationMethods.FunOrWrap(obj), fun.TranslationMethods);
	}

	public static Fun operator !=(object obj, Fun fun)
	{
		return new Fun(fun.TranslationMethods.FunOrWrap(obj) + "!=" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator !=(Fun obj, Fun fun)
	{
		return new Fun(obj.Text + "!=" + fun.Text, fun.TranslationMethods);
	}

	public static Fun operator !(Fun fun)
	{
		return new Fun("!" + fun.Text, fun.TranslationMethods);
	}

	public static implicit operator string?(Fun fun)
	{
		return fun.Text;
	}
}
