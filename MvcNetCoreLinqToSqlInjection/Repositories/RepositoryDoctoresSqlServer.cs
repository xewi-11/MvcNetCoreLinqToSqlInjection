using Microsoft.Data.SqlClient;
using MvcNetCoreLinqToSqlInjection.Models;
using System.Data;

namespace MvcNetCoreLinqToSqlInjection.Repositories
{

    #region STORED PROCEDURE


    //    create procedure SP_DELETE_DOCTOR
    //(@iddoctor int)
    //as
    //  delete from DOCTOR where DOCTOR_NO=@iddoctor
    //go

    //    create procedure SP_UPDATE_DOCTOR
    //(@idHospital int, @idDoctor int, @Apellido nvarchar(50),@Especialidad nvarchar(50),@Salario int)
    //as 
    //  UPDATE DOCTOR set HOSPITAL_COD = @idHospital, DOCTOR_NO = @idDoctor, APELLIDO = @Apellido, ESPECIALIDAD = @Especialidad, SALARIO = @Salario where DOCTOR_NO = @idDoctor
    //go

    #endregion
    public class RepositoryDoctoresSqlServer : IRepositoryDoctores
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

        public async Task DeleteDoctorAsync(int idDoctor)
        {
            string sql = "SP_DELETE_DOCTOR";
            this.com.Parameters.AddWithValue("@iddoctor", idDoctor);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task UpdateDoctorAsync(int IdDoctor, string Apellido, string Especialidad, int Salario, int IdHospital)
        {
            string sql = "SP_UPDATE_DOCTOR";
            this.com.Parameters.AddWithValue("@idHospital", IdHospital);
            this.com.Parameters.AddWithValue("@idDoctor", IdDoctor);
            this.com.Parameters.AddWithValue("@Apellido", Apellido);
            this.com.Parameters.AddWithValue("@Especialidad", Especialidad);
            this.com.Parameters.AddWithValue("@Salario", Salario);

            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public Doctor FindDoctor(int idDoctor)
        {
            var consulta = (from datos in this.tablaDoctores.AsEnumerable()
                            where datos.Field<int>("DOCTOR_NO") == idDoctor
                            select datos).First();

            Doctor doc = new Doctor();
            var row = consulta;
            doc.IdDoctor = row.Field<int>("DOCTOR_NO");
            doc.Apellido = row.Field<string>("APELLIDO");
            doc.Especialidad = row.Field<string>("ESPECIALIDAD");
            doc.Salario = row.Field<int>("SALARIO");
            doc.IdHospital = row.Field<int>("HOSPITAL_COD");
            return doc;

        }

        public List<Doctor> GetDoctoresEspecialidad(string especialidad)
        {


            var consulta = from datos in this.tablaDoctores.AsEnumerable()
                           where (datos.Field<string>("ESPECIALIDAD"))
                           .ToUpper().StartsWith(especialidad.ToUpper())
                           select datos;
            List<Doctor> doctores = new List<Doctor>();
            foreach (var row in consulta)
            {
                Doctor doc = new Doctor
                {
                    IdDoctor = row.Field<int>("DOCTOR_NO"),
                    Apellido = row.Field<string>("APELLIDO"),
                    Especialidad = row.Field<string>("ESPECIALIDAD"),
                    Salario = row.Field<int>("SALARIO"),
                    IdHospital = row.Field<int>("HOSPITAL_COD")
                };
                doctores.Add(doc);
            }
            return doctores;
        }
    }
}
