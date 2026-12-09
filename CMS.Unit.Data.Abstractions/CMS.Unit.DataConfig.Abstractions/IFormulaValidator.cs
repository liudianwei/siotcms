namespace CMS.Unit.DataConfig.Abstractions;

public interface IFormulaValidator
{
	(bool, string) Validate(string? formula);
}
