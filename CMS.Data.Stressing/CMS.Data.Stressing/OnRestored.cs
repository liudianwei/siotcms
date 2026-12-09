using CMS.Project;

namespace CMS.Data.Stressing;

public delegate void OnRestored(CMS.Project.Project project, string sourceFilePath, UnpackResult result);
