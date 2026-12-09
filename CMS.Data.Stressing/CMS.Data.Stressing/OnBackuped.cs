using System.Collections.Generic;
using CMS.Project;

namespace CMS.Data.Stressing;

public delegate void OnBackuped(CMS.Project.Project project, string outputPath, IEnumerable<string> ids);
