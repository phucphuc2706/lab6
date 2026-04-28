using ex6.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace ex6.Controllers
{
    public class ReportController : Controller
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["MyRpt"].ConnectionString;

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GenerateReport(DateTime fromDate, DateTime toDate)
        {
            List<Student> students = new List<Student>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Student WHERE BirthDate BETWEEN @fromDate AND @toDate";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
                cmd.Parameters.AddWithValue("@toDate", toDate);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        Id = (int)reader["Id"],
                        Name = (string)reader["Name"],
                        BirthDate = (DateTime)reader["BirthDate"]
                    });
                }
                reader.Close();
            }

            return View("ReportView", students);
        }
    }
}