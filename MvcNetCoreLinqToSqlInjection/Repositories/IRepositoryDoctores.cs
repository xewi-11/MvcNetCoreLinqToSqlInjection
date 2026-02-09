using MvcNetCoreLinqToSqlInjection.Models;

namespace MvcNetCoreLinqToSqlInjection.Repositories
{
    public interface IRepositoryDoctores
    {



        List<Doctor> GetDoctores();

        Task CreateDoctorAync(int IdDoctor, string Apellido, string Especialidad, int Salario, int IdHospital);

        Doctor FindDoctor(int idDoctor);

        Task UpdateDoctorAsync(int IdDoctor, string Apellido, string Especialidad, int Salario, int IdHospital);

        Task DeleteDoctorAsync(int idDoctor);


        List<Doctor> GetDoctoresEspecialidad(string especialidad);
    }
}
