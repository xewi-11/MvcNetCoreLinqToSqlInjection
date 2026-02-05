namespace MvcNetCoreLinqToSqlInjection.Models
{
    public interface ICoche
    {// la interfaz no tiene ambito de metodo
        //ni lleva public,private, solo declaracion

        string Marca { get; set; }
        string Modelo { get; set; }
        string Imagen { get; set; }
        int Velocidad { get; set; }
        int VelocidadMaxima { get; set; }

        void Acelerar();
        void Frenar();
    }
}
