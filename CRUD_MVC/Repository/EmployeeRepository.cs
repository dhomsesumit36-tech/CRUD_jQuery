using CRUD_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CRUD_MVC.Repository
{
    public class EmployeeRepository
    {
        private readonly IConfiguration _configuration;


        public EmployeeRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<Employee>> GetEmployees()
        {
            try
            {
                List<Employee> employeeList = new List<Employee>();
                string connectionString = _configuration.GetConnectionString("DefaultConnection");
                string Query = "Select * from Employee order by Id asc";

                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {

                    using (SqlCommand sqlCommand = new SqlCommand(Query, sqlConnection))
                    {
                        await sqlConnection.OpenAsync();
                        sqlCommand.CommandType = CommandType.Text;

                        using (SqlDataReader reader = await sqlCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Employee employee = new Employee();
                                employee.Id = Convert.ToInt32(reader["Id"]);
                                employee.EmployeeName = reader["EmployeeName"].ToString();
                                employee.BirthYear = Convert.ToInt32(reader["BirthYear"]);
                                employee.Age = Convert.ToInt32(reader["Age"]);
                                employee.EmailID = reader["EmailID"].ToString();
                                employee.Designation = reader["Designation"].ToString();
                                employeeList.Add(employee);
                            }
                        }

                    }
                }
                return employeeList;
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public async Task<string> CreateEmployee(Employee emp)
        {
            try
            {
                string conn = _configuration.GetConnectionString("DefaultConnection");
                string Query = "Insert into Employee values (@EmployeeName,@BirthYear,@Age,@EmailID,@Designation)";

                using(SqlConnection sqlConnection = new SqlConnection(conn))
                {
                    using (SqlCommand sqlCommand = new SqlCommand(Query, sqlConnection))
                    {
                        sqlCommand.CommandType = CommandType.Text;
                        sqlCommand.Parameters.AddWithValue("@EmployeeName",emp.EmployeeName);
                        sqlCommand.Parameters.AddWithValue("@BirthYear", emp.BirthYear);
                        sqlCommand.Parameters.AddWithValue("@Age", emp.Age);
                        sqlCommand.Parameters.AddWithValue("@EmailID", emp.EmailID);
                        sqlCommand.Parameters.AddWithValue("@Designation", emp.Designation);

                        await sqlConnection.OpenAsync();
                        await sqlCommand.ExecuteNonQueryAsync();
                    }
                }
                return "Succesfully Inserted";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<string> UpdateEmployee(Employee emp)
        {
            try
            {
                string conn = _configuration.GetConnectionString("DefaultConnection");
                string Query = "Update Employee set EmployeeName = @EmployeeName,BirthYear = @BirthYear,Age = @Age," +
                    "EmailID=@EmailID,Designation=@Designation where Id=@Id";

                using (SqlConnection sqlConnection = new SqlConnection(conn))
                {
                    using (SqlCommand sqlCommand = new SqlCommand(Query, sqlConnection))
                    {
                        sqlCommand.CommandType = CommandType.Text;
                        sqlCommand.Parameters.AddWithValue("@Id", emp.Id);
                        sqlCommand.Parameters.AddWithValue("@EmployeeName", emp.EmployeeName);
                        sqlCommand.Parameters.AddWithValue("@BirthYear", emp.BirthYear);
                        sqlCommand.Parameters.AddWithValue("@Age", emp.Age);
                        sqlCommand.Parameters.AddWithValue("@EmailID", emp.EmailID);
                        sqlCommand.Parameters.AddWithValue("@Designation", emp.Designation);

                        await sqlConnection.OpenAsync();
                        await sqlCommand.ExecuteNonQueryAsync();
                    }
                }
                return "Succesfully Inserted";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Employee> GetById(int id)
        {
            try
            {
                Employee employee = new Employee();
                string connectionString = _configuration.GetConnectionString("DefaultConnection");
                string Query = "Select * from Employee where Id = @Id ";

                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {

                    using (SqlCommand sqlCommand = new SqlCommand(Query, sqlConnection))
                    {
                        await sqlConnection.OpenAsync();
                        sqlCommand.CommandType = CommandType.Text;
                        sqlCommand.Parameters.AddWithValue("@Id", id);

                        using (SqlDataReader reader = await sqlCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                employee.Id = Convert.ToInt32(reader["Id"]);
                                employee.EmployeeName = reader["EmployeeName"].ToString();
                                employee.BirthYear = Convert.ToInt32(reader["BirthYear"]);
                                employee.Age = Convert.ToInt32(reader["Age"]);
                                employee.EmailID = reader["EmailID"].ToString();
                                employee.Designation = reader["Designation"].ToString();
                               
                            }
                        }

                    }
                }
                return employee;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }






        public async Task<string> DeleteEmployees(int id)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection");
                string Query = "Delete from Employee where ID = @Id";

                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {

                    using (SqlCommand sqlCommand = new SqlCommand(Query, sqlConnection))
                    {
                        
                        sqlCommand.CommandType = CommandType.Text;
                        sqlCommand.Parameters.AddWithValue("@Id", id);
                        await sqlConnection.OpenAsync();
                        await sqlCommand.ExecuteNonQueryAsync();

                    }
                }
                return "Successfully deleted";
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
