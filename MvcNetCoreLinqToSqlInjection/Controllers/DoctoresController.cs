using Microsoft.AspNetCore.Mvc;
using MvcNetCoreLinqToSqlInjection.Models;
using MvcNetCoreLinqToSqlInjection.Repositories;

namespace MvcNetCoreLinqToSqlInjection.Controllers
{
    public class DoctoresController : Controller
    {
        //RepositoryDoctoresSqlServer repo;
        //RepositoryDoctoresOracle repo;
        IRepositoryDoctores repo;

        //Recibimos nuestro repository
        public DoctoresController(IRepositoryDoctores repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            List<Doctor> doctores = this.repo.GetDoctores();
            return View(doctores);
        }
        public IActionResult DoctoresEspecialidad()
        {
            List<Doctor> doctores = this.repo.GetDoctores();
            return View(doctores);
        }
        [HttpPost]
        public IActionResult DoctoresEspecialidad(string especialidad)
        {
            List<Doctor> doctores = this.repo.GetDoctoresEspecialidad(especialidad);
            return View(doctores);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Doctor doc)
        {
            await this.repo.CreateDoctorAync(doc.IdDoctor, doc.Apellido, doc.Especialidad, doc.Salario, doc.IdHospital);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteDoctor(int iddoctor)
        {
            await this.repo.DeleteDoctorAsync(iddoctor);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UpdateDoctor(int iddoctor)
        {
            Doctor doc = this.repo.FindDoctor(iddoctor);
            return View(doc);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateDoctor(Doctor doc)
        {
            await this.repo.UpdateDoctorAsync(doc.IdDoctor, doc.Apellido, doc.Especialidad, doc.Salario, doc.IdHospital);
            return RedirectToAction("Index");
        }
    }
}
