using System.Collections.Generic;
using CMS.Project;

namespace CMS.Data.Stressing;

public delegate void OnCleaned(CMS.Project.Project project, IEnumerable<string> ids);
