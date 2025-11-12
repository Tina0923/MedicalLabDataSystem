using _111316118.Models;
using Microsoft.AspNetCore.Mvc;

namespace _111316118.Controllers
{
    public class BloodtestsController : Controller
    {
        private readonly AppDbContext _context;

        public BloodtestsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Bloodtests/Create
        public IActionResult CreateBloodtest(string patientId)
        {
            // 如果需要在创建页面显示其他信息，可以在此查询并传递给视图
            ViewBag.PatientId = patientId;

            return View();
        }

        // POST: Bloodtests/CreateBloodtest
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateBloodtest([Bind("TestDate,GlucoseLevel,SystolicPressure,DiastolicPressure,Hemoglobin,WhiteBloodCellCount,RedBloodCellCount,PlateletCount,MeanCorpuscularVolume,Hematocrit,PatientId")] Bloodtest bloodtest)
        {
            if (ModelState.IsValid)
            {
                _context.Bloodtest.Add(bloodtest);
                _context.SaveChanges();

                // 保存成功后重定向到患者详情页
                return RedirectToAction("Details", "Patients", new { id = bloodtest.PatientId });
            }

            // 如果验证失败，返回创建页面
            ViewBag.PatientId = bloodtest.PatientId; // 确保设置 ViewBag.PatientId
            return View(bloodtest);
        }

    }
}
