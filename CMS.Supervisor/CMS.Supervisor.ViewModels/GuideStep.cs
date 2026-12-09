namespace CMS.Supervisor.ViewModels;

public enum GuideStep
{
	Welcome,
	ChoiceDBType,
	ConfirmDbInfo,
	InstallingDB,
	InstallSuccess,
	InstallFail,
	EnterConnectionInfo,
	Setting,
	ImportProject,
	RestoreData,
	RestoringData,
	RestoreDataSuccess,
	RestoreDataFail,
	Finish
}
