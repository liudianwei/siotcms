namespace CMS.Units.UserBehaviorAnalysis.Abstractions.Browser;

public interface IUserBehaviorAnalysisRecorder
{
	void WriteLog(UserBehaviorAnalysisLog line);
}
