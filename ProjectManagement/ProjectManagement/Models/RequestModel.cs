using ProjectManagement.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectManagement.Models
{
	public class RequestModel
	{
		public List<ProjectMember> pendingMembers { get; set; }

	}
}