using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
       
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult EmployeeData()
        {
            return View();
        }

        public ActionResult SaveEmployeeData(EmployeeModel EmployeeData)
        {

            try
            {   string Query = string.Empty;
                string conn = "Data Source=DESKTOP-5KN68PI\\SQLEXPRESS;Initial Catalog=Employee;Integrated Security=True";
                using (SqlConnection con = new SqlConnection(conn))
                {
                    if (EmployeeData.Id != null && Convert.ToInt32(EmployeeData.Id) > 0)
                    {
                        Query = "Update EmployeeDetails Set Name= '" + EmployeeData.Name + "',Code ='" + EmployeeData.Code + "',salary='"+ EmployeeData.Salary + "'  Where Id = '" + EmployeeData.Id + "'  ";
                    }
                    else {
                     Query = "INSERT INTO EmployeeDetails(Name, Code,Designation,Salary,CreatedOn,CreatedBy,IsActive)" +
                       " VALUES('" + EmployeeData.Name + "', '" + EmployeeData.Code + "','" + EmployeeData.Designation + "','" + EmployeeData.Salary + "','" + DateTime.Now + "','Nitin','1')";
                    }
                  
                    SqlCommand cmd = new SqlCommand(Query, con);
                    con.Open();
                    int isRowAffected = cmd.ExecuteNonQuery();
                    if (isRowAffected > 0)
                    {
                        return Json(new { success = true, message = "Data saved Successfully" }, JsonRequestBehavior.AllowGet);
                    }
                    else {

                        return Json(new { success = false, message = "Unable to save data" }, JsonRequestBehavior.AllowGet);
                    }
                    
                }
                

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Unable to save data" }, JsonRequestBehavior.AllowGet);

            }

        }

        public ActionResult getEmployeeList()
        {
            // Create a list to hold multiple employee records
            List<EmployeeModel> list = new List<EmployeeModel>();

            // Create an instance of EmployeeModel (currently shared for all rows - see NOTE below)
            EmployeeModel emp = new EmployeeModel();

            // Define the SQL Server connection string (hardcoded here)
            string conn = "Data Source=DESKTOP-5KN68PI\\SQLEXPRESS;Initial Catalog=Employee;Integrated Security=True";

            // Establish a connection to the SQL Server using the connection string
            using (SqlConnection con = new SqlConnection(conn))
            {
                // Prepare a SQL command to select all rows from EmployeeDetails table
                SqlCommand cmd = new SqlCommand("select * from EmployeeDetails", con);

                // Open the database connection
                con.Open();

                // Execute the SQL command and retrieve data using SqlDataReader
                SqlDataReader rdr = cmd.ExecuteReader();

                // Loop through each record returned by the query
                while (rdr.Read())
                {
                    // NOTE: You should create a new 'emp' object inside the loop to avoid overwriting
                    emp = new EmployeeModel();

                    // Read values from each column and assign to model properties
                    emp.Id = Convert.ToString(rdr["Id"]);                 // Convert Id to string
                    emp.Name = rdr["Name"].ToString();                    // Get Name
                    emp.Code = rdr["Code"].ToString();                    // Get Code
                    emp.Designation = rdr["Designation"].ToString();      // Get Designation
                    emp.Salary = Convert.ToString(rdr["Salary"]);         // Convert Salary to string

                    // Add the populated employee object to the list
                    list.Add(emp);
                }
            }
            return Json(new { Status = true, Data = list }, JsonRequestBehavior.AllowGet);

            // Return the list of employees as a JSON object to the frontend
            // return Json(new { success = true, message = "Data fetched", data = list }, JsonRequestBehavior.AllowGet);

        }


    }

}