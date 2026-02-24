using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Ajax19.Models;

namespace web.Models
{


    public class DbLayer
    {
        SqlConnection connection;
        SqlCommand command;
        public DbLayer()
        {
            connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConStr"].ConnectionString);
        }
        public DbLayer (string ConStr)
        {
            connection = new SqlConnection(ConStr);// Multiple DB connections
        }
        private void InitializeCommand(string proc_name, params SqlParameter[] parameters)// intilize
        {
            command = new SqlCommand(proc_name, connection);
            command.CommandType = CommandType.StoredProcedure;
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

        }
        //insert update delete
        public int ExecuteDML(string proc_name, params SqlParameter[] parameters)
        {
            InitializeCommand(proc_name, parameters);
            connection.Open();
            int result = command.ExecuteNonQuery();
            connection.Close();
            return result;
        }

        // first row ka first column return  Total Students in BCA = 12
        // “BCA course me kitne students hain?”
        public object ExecuteScalar(string proc_name, params SqlParameter[] parameters) //jab count, max Jab query / stored procedure sirf ek value return kare.
        {
            InitializeCommand(proc_name, parameters);
            connection.Open();
            object result = command.ExecuteScalar();
            connection.Close();
            return (result);
        }
     
        public object ExecuteScalar(string proc_name)// Total record count Total Students = 50
        {               
            command = new SqlCommand(proc_name, connection);
            command.CommandType = CommandType.StoredProcedure;
            connection.Open();
            object result = command.ExecuteScalar();
            connection.Close();
            return (result);
        }
        //Execute select and stored in datatable
        public DataTable ExecuteSelect(string proc_name, SqlParameter[] parameters) // jab paramter ki jarurat ho
        {
            InitializeCommand(proc_name, parameters);

          
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
        public DataTable ExecuteSelect(string proc_name)// “Is method ka use tab hota hai jab hume database se bina kisi condition ke saara data chahiye hota hai.”
        {
            command = new SqlCommand(proc_name, connection);
            command.CommandType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            adapter.Fill(dt);
            return dt;
        }
        // read the data from student table

        //public List<StudentModel> GetStudents(string proc_name, SqlParameter[] parameters)
        //{
        //    InitializeCommand(proc_name, parameters);
        //    connection.Open();
        //    SqlDataReader dr = command.ExecuteReader();// sql data reader
        //    List<StudentModel> students = new List<StudentModel>();
        //    while (dr.Read())
        //    {
        //        StudentModel student = new StudentModel();
        //        student.name = dr["name"].ToString();
        //        student.mobileno = dr["mobileno"] == DBNull.Value ? 0 : Convert.ToInt64(dr["mobileno"]);
        //        student.emailid = dr["emailid"].ToString();
        //        student.high_qualification = dr["high_qualification"] == DBNull.Value ? null : dr["high_qualification"].ToString();
        //        student.gender = dr["gender"] == DBNull.Value ? null : dr["gender"].ToString();
        //        student.dob = dr["dob"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["dob"]);
        //        student.regdate = dr["regdate"] == DBNull.Value ? null : dr["regdate"].ToString();
        //        student.userid = dr["userid"].ToString();
        //        student.course = dr["course"].ToString();
        //        student.hobbies = dr["hobbies"].ToString();

        //        students.Add(student);
        //    }
        //    dr.Close();
        //    connection.Close();
        //    return students;
        //}


        //public List<StudentModel> GetStudents(string proc_name)
        //{
        //    InitializeCommand(proc_name,null);
        //    connection.Open();
        //    SqlDataReader dr = command.ExecuteReader();
        //    List<StudentModel> students = new List<StudentModel>();
        //    //Saare students store karne ke liye list
        //    while (dr.Read())  // Har Read() ek row ko represent karta hai
        //    {
        //        StudentModel student = new StudentModel();
        //        student.name = dr["name"].ToString();  // SQL column se value uthata hai
        //        student.mobileno = dr["mobileno"] == DBNull.Value ? 0 : Convert.ToInt64(dr["mobileno"]);
        //        student.emailid = dr["emailid"].ToString();
        //        student.high_qualification = dr["high_qualification"] == DBNull.Value ? null : dr["high_qualification"].ToString();
        //        student.gender = dr["gender"] == DBNull.Value ? null : dr["gender"].ToString();
        //        student.dob = dr["dob"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["dob"]);
        //        student.regdate = dr["regdate"] == DBNull.Value ? null : dr["regdate"].ToString();
        //        student.userid = dr["userid"].ToString();
        //        student.course = dr["course"].ToString();
        //        student.hobbies = dr["hobbies"].ToString();

        //        students.Add(student);
        //    }
        //    dr.Close();
        //    connection.Close();
        //    return students;
        //}

        //create a method to read the data form tbl_registration list<RegistrationModel>
        // all data show 
        public List<RegisterModel> GetStudentData(string proc_name, params SqlParameter[] parameters)
        {
            InitializeCommand(proc_name, parameters);
            connection.Open();
            SqlDataReader dr = command.ExecuteReader();
       
            List<RegisterModel> list = new List<RegisterModel>();
            while (dr.Read())
            {
                RegisterModel row = new RegisterModel();
                row.name = dr["name"].ToString();
                row.gender = dr["gender"].ToString();
                row.dob1 = Convert.ToDateTime(dr["dob"]).ToString("yyyy-MM-dd");
                row.email = dr["email"].ToString();
                row.password = Convert.ToInt32(dr["password"].ToString());
                row.college = dr["college"].ToString();
                row.course = dr["course"].ToString();
                row.year = Convert.ToInt32(dr["year"].ToString());
                row.address = dr["address"].ToString();
                list.Add(row);

            }
            connection.Close();
            return list;
        }

    }
}

