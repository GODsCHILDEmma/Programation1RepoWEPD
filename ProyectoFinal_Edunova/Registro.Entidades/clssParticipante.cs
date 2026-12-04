namespace Registro.Entidades
{
    public class clssParticipante : clssPersona
    {
        public int Id { get; private set; }

        public clssParticipante (int id, string nombre,
            string apellido, int edad)
            : base(nombre, apellido, edad)
        {
            Id = id;
        }

        public override string NombreCompleto()
        {
            return Nombre + " " + Apellido;
        }
    }
}