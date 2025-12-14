using ProjectManagement.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectManagement.Models
{
	public class ProjectViewModel
	{
		public List<Project> openProjects { get; set; }
		public int ProjectCount { get; set; }
		public List<ProjectMember> userEnrollments { get; set; }
	}
}