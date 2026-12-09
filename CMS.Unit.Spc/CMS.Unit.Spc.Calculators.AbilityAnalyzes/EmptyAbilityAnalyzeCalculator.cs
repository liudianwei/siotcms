namespace CMS.Unit.Spc.Calculators.AbilityAnalyzes;

public class EmptyAbilityAnalyzeCalculator : BasicAbilityAnalyzeCalculator
{
	protected override double CalculateSigma()
	{
		return 0.0;
	}
}
