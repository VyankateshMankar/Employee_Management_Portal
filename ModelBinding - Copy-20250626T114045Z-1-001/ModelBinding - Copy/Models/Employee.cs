using Microsoft.Data.SqlClient;
using System.Data;
//sir code
namespace ModelBinding.Models
{
    public class Employee
    {
        public int EmpNo {  get; set; }
        public String Name {  get; set; }
        public decimal Basic {  get; set; }
        public int DeptNo { get; set; }

        public static List<Employee> GetAllEmployees()
        {
            List<Employee> emps = new List<Employee>();

            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = @"Data Source = (localdb)\ProjectModels; Initial Catalog = IACSDJUNE25; Integrated Security = True;";
            //cn.ConnectionString = @"Data Source=(localdb)\MSSQLLocalDb;Initial Catalog=IACSDJUNE25;Integrated Security=True";
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from Employees ";
                SqlDataReader dr = cmd.ExecuteReader();
                //dr.HasRows
                while (dr.Read())
                {
                    Employee obj = new Employee();
                    //obj.EmpNo = (int)dr[0];
                    //obj.EmpNo = (int)dr["EmpNo"];
                    //obj.EmpNo = dr.GetInt32(0);
                    obj.EmpNo = dr.GetInt32("EmpNo");
                    obj.Name = dr.GetString("Name");
                    obj.Basic = dr.GetDecimal("Basic"); 
                    obj.DeptNo = dr.GetInt32("DeptNo");

                    emps.Add(obj);
                    //emps.Add(new Employee { EmpNo=dr.GetInt32("EmpNo")...})
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                cn.Close();
            }



            return emps;
        }
        public static Employee GetSingleEmployee(int EmpNo)
        {
            Employee obj = null;
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = @"Data Source = (localdb)\ProjectModels; Initial Catalog = IACSDJUNE25; Integrated Security = True;";
            // cn.ConnectionString = @"Data Source=(localdb)\MSSQLLocalDb;Initial Catalog=IACSDJUNE25;Integrated Security=True";
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from Employees where EmpNo=@EmpNo ";

                cmd.Parameters.AddWithValue("@EmpNo", EmpNo);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj = new Employee();
                    obj.EmpNo = dr.GetInt32("EmpNo");
                    obj.Name = dr.GetString("Name");
                    obj.Basic = dr.GetDecimal("Basic");
                    obj.DeptNo = dr.GetInt32("DeptNo");
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                cn.Close();
            }
            return obj;
        }
        public static void Insert(Employee obj)
        {
            SqlConnection cn = new SqlConnection();
            //cn.ConnectionString = @"Data Source=(localdb)\MSSQLLocalDb;Initial Catalog=IACSDJUNE25;Integrated Security=True";
            cn.ConnectionString = @"Data Source = (localdb)\ProjectModels; Initial Catalog = IACSDJUNE25; Integrated Security = True;";
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "insert into Employees values(@EmpNo, @Name, @Basic, @DeptNo)";

                cmd.Parameters.AddWithValue("@EmpNo", obj.EmpNo);
                cmd.Parameters.AddWithValue("@Name", obj.Name);
                cmd.Parameters.AddWithValue("@Basic", obj.Basic);
                cmd.Parameters.AddWithValue("@DeptNo", obj.DeptNo);

                cmd.ExecuteNonQuery();
                //Console.WriteLine("success");
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                cn.Close();
            }

        }
        public static void Update(Employee obj)
        {
            SqlConnection cn = new SqlConnection();
            // cn.ConnectionString = @"Data Source=(localdb)\MSSQLLocalDb;Initial Catalog=IACSDJUNE25;Integrated Security=True";
            cn.ConnectionString = @"Data Source = (localdb)\ProjectModels; Initial Catalog = IACSDJUNE25; Integrated Security = True;";
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "update Employees set Name= @Name, Basic= @Basic, DeptNo= @DeptNo where EmpNo=@EmpNo";

                cmd.Parameters.AddWithValue("@Name", obj.Name);
                cmd.Parameters.AddWithValue("@Basic", obj.Basic);
                cmd.Parameters.AddWithValue("@DeptNo", obj.DeptNo);
                cmd.Parameters.AddWithValue("@EmpNo", obj.EmpNo);

                cmd.ExecuteNonQuery();
                //Console.WriteLine("success");
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                cn.Close();
            }

        }
        public static void Delete2(Employee obj)
        {
            SqlConnection cn = new SqlConnection();
            //cn.ConnectionString = @"Data Source=(localdb)\MSSQLLocalDb;Initial Catalog=IACSDJUNE25;Integrated Security=True";
            cn.ConnectionString = @"Data Source = (localdb)\ProjectModels; Initial Catalog = IACSDJUNE25; Integrated Security = True;";
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "delete from Employees where EmpNo=@EmpNo";

                cmd.Parameters.AddWithValue("@EmpNo", obj.EmpNo);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                cn.Close();
            }

        }
        public static void Delete(int EmpNo)
        {
            SqlConnection cn = new SqlConnection();
            // cn.ConnectionString = @"Data Source=(localdb)\MSSQLLocalDb;Initial Catalog=IACSDJUNE25;Integrated Security=True";
            cn.ConnectionString = @"Data Source = (localdb)\ProjectModels; Initial Catalog = IACSDJUNE25; Integrated Security = True;";
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "delete from Employees where EmpNo=@EmpNo";

                cmd.Parameters.AddWithValue("@EmpNo", EmpNo);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                cn.Close();
            }

        }


    }
}
