namespace Registro.Entidades
{
    public abstract class clssPersona
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad { get; set; }

        public clssPersona(string nombre,
            string apellido, int edad)
        {
            Nombre = nombre;
            Apellido = apellido;
            Edad = edad;
        }

        public abstract string NombreCompleto();
    }
}