using Microsoft.Data.SqlClient;
using MvcNetCoreLinqToSqlInjection.Models;
using System.Data;

namespace MvcNetCoreLinqToSqlInjection.Repositories
{
    public class RepositoryDoctoresSqlServer
    {
        SqlConnection cn;
        SqlCommand com;
        DataTable tablaDoctores;
        public RepositoryDoctoresSqlServer()
        {
            string connectionString = "Data Source=LOCALHOST\\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            this.tablaDoctores = new DataTable();
            string sql = "SELECT * FROM DOCTOR";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, this.cn);
            this.tablaDoctores = new DataTable();
            adapter.Fill(this.tablaDoctores);
        }

        public List<Doctor> GetDoctores()
        {
            var consulta = from datos in this.tablaDoctores.AsEnumerable()
                           select datos;
            List<Doctor> doctores = new List<Doctor>();
            foreach (var row in consulta)
            {
                Doctor doct = new Doctor
                {
                    IdDoctor = row.Field<int>("DOCTOR_NO"),
                    Apellido = row.Field<string>("APELLIDO"),
                    Especialidad = row.Field<string>("ESPECIALIDAD"),
                    Salario = row.Field<int>("SALARIO"),
                    IdHospital = row.Field<int>("HOSPITAL_COD")
                };
                doctores.Add(doct);
            }
            return doctores;
        }
        public async Task CreateDoctorAync(int IdDoctor, string Apellido, string Especialidad, int Salario, int IdHospital)
        {
            string sql = "insert into DOCTOR values(@idhospital,@iddoctor,@apellido,@especialidad,@salario)";
            this.com.Parameters.AddWithValue("@idhospital", IdHospital);
            this.com.Parameters.AddWithValue("@iddoctor", IdDoctor);
            this.com.Parameters.AddWithValue("@apellido", Apellido);
            this.com.Parameters.AddWithValue("@especialidad", Especialidad);
            this.com.Parameters.AddWithValue("@salario", Salario);

            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();

            await this.com.ExecuteNonQueryAsync();

            await this.cn.CloseAsync();

            this.com.Parameters.Clear();
        }
    }
}
