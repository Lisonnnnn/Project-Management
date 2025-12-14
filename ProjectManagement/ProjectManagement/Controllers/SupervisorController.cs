using Microsoft.Ajax.Utilities;
using ProjectManagement.Authority;
using ProjectManagement.EF;
using ProjectManagement.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Xml.Schema;

namespace ProjectManagement.Controllers
{
    
    public class SupervisorController : Controller
    {
        ProjectManagementEntities2 db = new ProjectManagementEntities2();

        [HttpGet]
       
        public ActionResult CreateProject()
        {
            return View();
        }
        [HttpPost]
       
        public ActionResult CrateProject(string Title,string StartDate,string EndDate)
        {
            var project = new Project()
            {
                Title= Title,
                StatusId=1,
                StartDate = DateTime.Now,
                EndDate = Convert.ToDateTime(EndDate),
                SupervisorId = 1

            };
            db.Projects.Add(project);
            db.SaveChanges();
            return View();
        }
    
        public ActionResult Projects()
        {

            return View();
        }

   
        public ActionResult Details()
        {
          
            
                var data = (from u in db.Projects
                            where u.StatusId == 1
                            select u).ToList();
            
                return View(data);



           


        }

        public ActionResult FinishedProject()
        {
            var data = (from u in db.Projects
                        where u.StatusId == 3
                        select u).ToList();
            return View(data);
        }

        public ActionResult ViewRequest(int id)
        {//id=project id

            var request = (from m in db.ProjectMembers
                           where m.PId == id 
                           select m).ToList();

            return View(request);

        }

        [HttpPost]
        public ActionResult AcceptByAdmin(int MId,int PId)
        {
            var info = (from ai in db.ProjectMembers
                        where ai.MId == MId && ai.PId == PId
                        select ai).SingleOrDefault();
            var Members = (from m in db.ProjectMembers
                           where m.PId == PId && m.EnrollmentStatus == 6
                           select m).ToList();
            var TotalMembers = Members.Count;
            var MemberInProject = (from mip in db.ProjectMembers
                                   where mip.MId == MId && mip.EnrollmentStatus == 6
                                   select mip).Count();

            if (MemberInProject > 6)
            {
                TempData["projectlimit"] = "This following user " + info.User.Username + " has reached the maximum project limit";
                return RedirectToAction("ViewRequest", new { id = PId });
            }

            if (TotalMembers >=4)
            {
                TempData["limit"] = "Project reached its maximum size 4 ";
                return RedirectToAction("ViewRequest", new { id = PId });

            }
            if (info != null)
            {
                info.EnrollmentStatus = 6;
            }
            db.Entry(info).State = EntityState.Modified;
            db.SaveChanges();




            return RedirectToAction("ViewRequest", new { id = PId });
           
        }
        [HttpPost]
        public ActionResult DeclineByAdmin(int MId, int PId)
        {
            var info = (from ai in db.ProjectMembers
                        where ai.MId == MId && ai.PId == PId
                        select ai).SingleOrDefault();
            if (info != null)
            {
                info.EnrollmentStatus = 5;

            }
            db.Entry(info).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("ViewRequest", new { id = PId });

        }
        
        public ActionResult OngoingProject()
        {
            var data = (from u in db.Projects
                        where u.StatusId == 2
                        select u).ToList();
            return View(data);
        }

        public ActionResult StartProject(int id)
        {
            var TotalMember = (from tm in db.ProjectMembers
                               where tm.PId == id
                               select tm).Count();
            if (TotalMember < 2)
            {
                TempData["membererror"] = "Minimum 2 members needed to start the project";
                return RedirectToAction("Details", "Supervisor");
            }
            var findProject = db.Projects.Find(id);
            if (findProject != null)
            {
                findProject.StatusId = 2;
            }
            db.Entry(findProject).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Details", "Supervisor");
        }




    }
}