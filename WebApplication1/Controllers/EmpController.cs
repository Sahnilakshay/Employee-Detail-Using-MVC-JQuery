using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using System.Data;
using System.Data.SqlClient;
using Newtonsoft.Json;

namespace WebApplication1.Controllers
{
    public class EmpController : Controller
    {
        SqlConnection aa = new SqlConnection("data source=DESKTOP-EQS5TST\\SQLEXPRESS;initial catalog=meta1;integrated security=true");
        // GET: Emp
        public ActionResult Index()
        {
            return View();
        }

        public void addemployee(Emp obj)
		{
            aa.Open();
            SqlCommand cmd = new SqlCommand("insert_proc", aa);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@name", obj.name);
            cmd.Parameters.AddWithValue("@age", obj.age);
            cmd.Parameters.AddWithValue("@country", obj.country);
            cmd.Parameters.AddWithValue("@state", obj.state);
            cmd.ExecuteNonQuery();
            aa.Close();
            
		}

        public void updateemployee(Emp obj)
		{
            aa.Open();
            SqlCommand cmd = new SqlCommand("Update_get", aa);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@name", obj.name);
            cmd.Parameters.AddWithValue("@age", obj.age);
            cmd.Parameters.AddWithValue("@country", obj.country);
            cmd.Parameters.AddWithValue("@state", obj.state);
            cmd.Parameters.AddWithValue("@Id", obj.Id);
            cmd.ExecuteNonQuery();
            aa.Close();
        }

        public void deleteemployee(Emp obj)
		{
            aa.Open();
            SqlCommand cmd = new SqlCommand("delete_proc", aa);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", obj.Id);
            cmd.ExecuteNonQuery();
            aa.Close();
		}

        public JsonResult countryget()
		{
            aa.Open();
            SqlCommand cmd = new SqlCommand("country_get", aa);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter sd = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            aa.Close();
            string data = JsonConvert.SerializeObject(dt);
            return Json(data, JsonRequestBehavior.AllowGet);
		}

        public JsonResult stateget(int Id)
		{
            aa.Open();
            SqlCommand cmd = new SqlCommand("state_get", aa);
            SqlDataAdapter sd = new SqlDataAdapter(cmd);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@cid", Id);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            aa.Close();
            string data = JsonConvert.SerializeObject(dt);
            return Json(data, JsonRequestBehavior.AllowGet);
		}

        public JsonResult editemployee(Emp obj)
		{
            aa.Open();
            SqlCommand cmd = new SqlCommand("edit_proc", aa);
            SqlDataAdapter sd = new SqlDataAdapter(cmd);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", obj.Id);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            aa.Close();
            string data = JsonConvert.SerializeObject(dt);
            return Json(data, JsonRequestBehavior.AllowGet);
		}

        public JsonResult showemployee()
		{
            aa.Open();
            SqlCommand cmd = new SqlCommand("show_get", aa);
            SqlDataAdapter sd = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            aa.Close();
            string data = JsonConvert.SerializeObject(dt);
            return Json(data, JsonRequestBehavior.AllowGet);
		}


    }
}