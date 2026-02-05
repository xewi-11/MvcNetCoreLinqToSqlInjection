namespace MvcNetCoreLinqToSqlInjection.Models
{
    public class Deportivo : ICoche


    {

        public Deportivo()
        {

            this.Marca = "Nissan Skyline";
            this.Modelo = "R34";
            this.Velocidad = 0;
            this.VelocidadMaxima = 380;
            this.Imagen = "descarga1.jfif";

        }

        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Imagen { get; set; }
        public int Velocidad { get; set; }
        public int VelocidadMaxima { get; set; }

        public void Acelerar()
        {
            this.Velocidad += 50;
            if (this.Velocidad >= this.VelocidadMaxima)
            {
                this.Velocidad = this.VelocidadMaxima;
            }
        }

        public void Frenar()
        {
            this.Velocidad -= 25;
            if (this.Velocidad < 0)
            {
                this.Velocidad = 0;
            }
        }
    }
}
