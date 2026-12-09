namespace CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

public interface IUserBehaviorAnalysisRecorder
{
	void WriteLog(UserBehaviorAnalysisLog line);
}
