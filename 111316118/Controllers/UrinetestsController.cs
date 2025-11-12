using _111316118.Models;
using Microsoft.AspNetCore.Mvc;

namespace _111316118.Controllers
{
    public class UrinetestsController : Controller
    {
        private readonly AppDbContext _context;

        public UrinetestsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Urinetests/Create
        public IActionResult CreateUrinetest(string patientId)
        {
            // 如果需要在创建页面显示其他信息，可以在此查询并传递给视图
            ViewBag.PatientId = patientId;

            return View();
        }

        // POST: Urinetests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUrinetest([Bind("TestDate,Creatinine,UricAcid,BloodUreaNitrogen,SGOT,SGPT,SexuallyTransmittedDisease,PatientId")] Urinetest urinetest)
        {
            if (ModelState.IsValid)
            {
                _context.Urinetest.Add(urinetest);
                _context.SaveChanges();

                // 保存成功后重定向到患者详情页
                return RedirectToAction("Details", "Patients", new { id = urinetest.PatientId });
            }

            // 如果验证失败，返回创建页面
            ViewBag.PatientId = urinetest.PatientId; // 确保设置 ViewBag.PatientId
            return View(urinetest);
        }
    }
}
