using OfficeOpenXml;
using PagedList;
using StudentProj.Models;
using StudentProj.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;

namespace StudentProj.Controllers
{
    

    public class StudentController : Controller
    {
        private readonly StudentService _service = new StudentService();

        public ActionResult Index(string search, string course, int page = 1)
        {
            var students = _service.GetStudents();

            if (!string.IsNullOrEmpty(search))
                students = students.Where(x => x.Name.Contains(search));

            if (!string.IsNullOrEmpty(course))
                students = students.Where(x => x.Course == course);

            return View(students.OrderBy(x => x.Name).ToPagedList(page, 5));
        }

        public ActionResult Create() => View();

        [HttpPost]
        public ActionResult Create(Students student)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(student);

                _service.Create(student);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(student);
            }
        }


        public ActionResult Edit(int id) => View(_service.GetStudents().First(x => x.Id == id));

        [HttpPost]
        public ActionResult Edit(Students student)
        {
            if (!ModelState.IsValid) return View(student);

            _service.Update(student);
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var student = _service.GetStudents().FirstOrDefault(x => x.Id == id);
            if (student == null)
                return HttpNotFound();
            return View(student);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }


        public ActionResult UploadExcel()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UploadExcel(HttpPostedFileBase file)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            if (file == null || file.ContentLength == 0)
            {
                ViewBag.Error = "Please select an Excel file";
                return View();
            }

            var errorList = new List<string>();

            using (var package = new OfficeOpenXml.ExcelPackage(file.InputStream))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++)
                {
                    try
                    {
                        string name = worksheet.Cells[row, 1].Text;
                        string email = worksheet.Cells[row, 2].Text;
                        string dobText = worksheet.Cells[row, 3].Text;
                        string course = worksheet.Cells[row, 4].Text;
                        string mobile = worksheet.Cells[row, 5].Text;

                        // 🔴 Mandatory validation
                        if (string.IsNullOrEmpty(name) ||
                            string.IsNullOrEmpty(email) ||
                            string.IsNullOrEmpty(dobText) ||
                            string.IsNullOrEmpty(course) ||
                            string.IsNullOrEmpty(mobile))
                        {
                            errorList.Add($"Row {row}: Mandatory fields missing");
                            continue;
                        }

                        DateTime dob;
                        if (!DateTime.TryParse(dobText, out dob))
                        {
                            errorList.Add($"Row {row}: Invalid Date of Birth");
                            continue;
                        }

                        var student = new Students
                        {
                            Name = name,
                            Email = email,
                            DateOfBirth = dob,
                            Course = course,
                            MobileNumber = mobile
                        };

                        var service = new StudentService();
                        service.Create(student);
                    }
                    catch (Exception ex)
                    {
                        errorList.Add($"Row {row}: {ex.Message}");
                    }
                }
            }

            if (errorList.Any())
            {
                ViewBag.Errors = errorList;
                return View();
            }

            TempData["Success"] = "Students imported successfully";
            return RedirectToAction("Index");
        }

        public ActionResult ExportToExcel(string search, string course)
        {
            var students = _service.GetStudents();

            // 🔍 same filter jo Index me hai
            if (!string.IsNullOrEmpty(search))
                students = students.Where(x => x.Name.Contains(search));

            if (!string.IsNullOrEmpty(course))
                students = students.Where(x => x.Course == course);

            var list = students.ToList();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Students");

                // 🔹 Header
                worksheet.Cells[1, 1].Value = "Name";
                worksheet.Cells[1, 2].Value = "Email";
                worksheet.Cells[1, 3].Value = "DateOfBirth";
                worksheet.Cells[1, 4].Value = "Course";
                worksheet.Cells[1, 5].Value = "MobileNumber";

                int row = 2;
                foreach (var s in list)
                {
                    worksheet.Cells[row, 1].Value = s.Name;
                    worksheet.Cells[row, 2].Value = s.Email;
                    worksheet.Cells[row, 3].Value = s.DateOfBirth.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 4].Value = s.Course;
                    worksheet.Cells[row, 5].Value = s.MobileNumber;
                    row++;
                }

                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Students.xlsx"
                );
            }
        }


    }

}