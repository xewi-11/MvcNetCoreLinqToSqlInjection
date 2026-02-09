using MvcNetCoreLinqToSqlInjection.Models;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace MvcNetCoreLinqToSqlInjection.Repositories
{
    #region STORED PROCEDURE


    //create or replace procedure SP_DELETE_DOCTOR(
    //p_iddoctor DOCTOR.DOCTOR_NO%type)
    //as
    //begin
    //delete from DOCTOR where DOCTOR_NO = p_iddoctor;
    //commit;
    //end ;

    //    create or replace procedure SP_UPDATE_DOCTOR
    //(p_idhospital HOSPITAL.HOSPITAL_COD%type,
    // p_iddoctor DOCTOR.DOCTOR_NO%type,
    // p_apellido DOCTOR.APELLIDO%type,
    // p_especialidad DOCTOR.ESPECIALIDAD%type,
    // p_salario DOCTOR.SALARIO%type)
    // as
    // begin
    // update DOCTOR set HOSPITAL_COD = p_idhospital, DOCTOR_NO=p_iddoctor,APELLIDO = p_apellido, ESPECIALIDAD = p_especialidad, SALARIO = p_salario where DOCTOR_NO = p_iddoctor;
    // commit;
    // end ;

    #endregion
    public class RepositoryDoctoresOracle : IRepositoryDoctores
    {

        private OracleConnection cn;
        private OracleCommand com;
        private DataTable tablaDoctores;
        public RepositoryDoctoresOracle()
        {
            string connectionString = @"Data Source=LOCALHOST:1521/FREEPDB1; Persist Security Info=true;User Id=SYSTEM;Password=oracle";

            this.cn = new OracleConnection(connectionString);
            this.com = new OracleCommand();
            this.com.Connection = cn;
            this.tablaDoctores = new DataTable();
            string sql = "SELECT * FROM DOCTOR";
            OracleDataAdapter adapter = new OracleDataAdapter(sql, this.cn);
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
            string sql = "insert into DOCTOR values(:idhospital,:iddoctor,:apellido,:especialidad,:salario)";
            //AQUI VAN LOS PARAMETROS...
            OracleParameter pamIdHospital = new OracleParameter(":idhospital", IdHospital);
            OracleParameter pamIdDoctor = new OracleParameter(":iddoctor", IdDoctor);
            OracleParameter pamApellido = new OracleParameter(":apellido", Apellido);
            OracleParameter pamEspecialidad = new OracleParameter(":especialidad", Especialidad);
            OracleParameter pamSalario = new OracleParameter(":salario", Salario);
            this.com.Parameters.Add(pamIdHospital);
            this.com.Parameters.Add(pamIdDoctor);
            this.com.Parameters.Add(pamApellido);
            this.com.Parameters.Add(pamEspecialidad);
            this.com.Parameters.Add(pamSalario);

            //para oracle no funciona AddWithValue
            //this.com.Parameters.AddWithValue("@idHospital", idHospital);
            //this.com.Parameters.AddWithValue("@idDoctor", idDoctor);
            //this.com.Parameters.AddWithValue("@apellido", apellido);
            //this.com.Parameters.AddWithValue("@especialidad", especialidad);
            //this.com.Parameters.AddWithValue("@salario", salario);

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
            OracleParameter pamIdDoctor = new OracleParameter(":p_iddoctor", idDoctor);
            this.com.Parameters.Add(pamIdDoctor);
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
            OracleParameter pamIdHospital = new OracleParameter(":p_idhospital", IdHospital);
            OracleParameter pamIdDoctor = new OracleParameter(":p_iddoctor", IdDoctor);
            OracleParameter pamApellido = new OracleParameter(":p_apellido", Apellido);
            OracleParameter pamEspecialidad = new OracleParameter(":p_especialidad", Especialidad);
            OracleParameter pamSalario = new OracleParameter(":p_Salario", Salario);
            this.com.Parameters.Add(pamIdHospital);
            this.com.Parameters.Add(pamIdDoctor);
            this.com.Parameters.Add(pamApellido);
            this.com.Parameters.Add(pamEspecialidad);
            this.com.Parameters.Add(pamSalario);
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
