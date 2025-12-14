using ProjectManagement.Authority;
using ProjectManagement.EF;
using ProjectManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;

namespace ProjectManagement.Controllers
{
    public class MemberController : Controller
    {
        // GET: Member
        ProjectManagementEntities2 db = new ProjectManagementEntities2();

        [LoginVerify]
        public ActionResult ViewOpenProjects()
        {
            var user = (User)Session["user"];
            var openProjects = (from u in db.Projects
                        where u.StatusId == 1 
                        select u).ToList();

            var userEnrollments = (from p in db.ProjectMembers
                                    where p.MId == user.Id 
                                    select p).ToList();

            var unfinished = (from p in db.ProjectMembers
                                   where p.MId == user.Id && p.EnrollmentStatus==6
                                   select p).ToList();





            var existing = (from ex in db.ProjectMembers
                            where ex.MId == user.Id
                            select ex).ToList();

            var viewModel = new ProjectViewModel()
            {
                openProjects = openProjects,
                ProjectCount = unfinished.Count,
                userEnrollments= userEnrollments

            };

            return View(viewModel);



           
            
            
          

          
           
        }
        public ActionResult Dashboard()
        {
            return View();
        }
        public ActionResult JoinProject(int id)
        {
            var user = (User)Session["user"];

            var unfinished = (from p in db.ProjectMembers
                              where p.MId == user.Id && p.EnrollmentStatus == 6
                              select p).ToList();
           
            var count = unfinished.Count;
            if (count > 6)
            {
                TempData["error"] = "you cannot request for join new project as you have 6 unfinished projects";
                return RedirectToAction("ViewOpenProjects", "Member");
            }

            var request = new ProjectMember()
            {
                PId = id,
                MId = user.Id,
                EnrollmentStatus=4

            };
            db.ProjectMembers.Add(request);
            db.SaveChanges();





            return RedirectToAction("ViewOpenProjects","Member");
            


        }
        

        
       
    }
}