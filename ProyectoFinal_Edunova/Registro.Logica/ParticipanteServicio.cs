using Registro.Entidades;
using Registro.Datos;

namespace Registro.Logica
{
    public class ParticipanteServicio
    {
        ParticipanteDatos datos = new ParticipanteDatos();

        // Buscar por ID
        public clssParticipante? BuscarParticipante(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return datos.BuscarParticipante(id);
        }

        // Buscar por Nombre
        public List<clssParticipante> BuscarParticipante(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return new List<clssParticipante>();
            }

            return datos.BuscarParticipante(nombre);
        }
        public List<clssInscripcion> BuscarInscripcion(int id)
        {
            if (id <= 0)
            {
                return new List<clssInscripcion>();
            }

            return datos.BuscarInscripcion(id);
        }

        public List<clssInscripcion> BuscarInscripcion(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return new List<clssInscripcion>();
            }

            return datos.BuscarInscripcion(nombre.Trim());
        }

        // Agregar estudiante
        public void AddNewEstudiante(string nombre,
    string apellido, int edad, int cursoId)
        {
            nombre = nombre.Trim();
            apellido = apellido.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new Exception("El nombre no puede estar vacío.");
            }

            if (string.IsNullOrWhiteSpace(apellido))
            {
                throw new Exception("El apellido no puede estar vacío.");
            }

            if (edad <= 0 || edad > 120)
            {
                throw new Exception("La edad no es válida.");
            }

            if (cursoId <= 0)
            {
                throw new Exception("Seleccione un curso válido.");
            }

            if (datos.ExisteParticipante(nombre, apellido, edad))
            {
                throw new Exception("Este participante ya está registrado.");
            }

            datos.AddNewEstudiante(nombre, apellido, edad, cursoId);
        }

        // Listar cursos disponibles
        public List<clssCurso> ListAllCourses()
        {
            return datos.ListAllCourses();
        }

        // Comprobar conexión
        public bool ComprobarConexion()
        {
            return datos.ComprobarConexion();
        }
        public void EditCInsritos(int id, string nombre,
    string apellido, int edad, int cursoId)
        {
            nombre = nombre.Trim();
            apellido = apellido.Trim();

            if (id <= 0)
            {
                throw new Exception("ID no valido.");
            }

            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new Exception("El nombre no puede estar vacío.");
            }

            if (string.IsNullOrWhiteSpace(apellido))
            {
                throw new Exception("El apellido no puede estar vacío.");
            }

            if (edad <= 0 || edad > 120)
            {
                throw new Exception("Edad no valida.");
            }

            if (cursoId <= 0)
            {
                throw new Exception("Curso no valido.");
            }

            if (datos.ExisteParticipante(id, nombre, apellido, edad))
            {
                throw new Exception("Ya existe otro participante con esos datos.");
            }

            datos.EditCInsritos(id, nombre, apellido, edad, cursoId);
        }

        public List<clssInscripcion> ListAllInscritos()
        {
            return datos.ListAllInscritos();
        }

        public void DeleteInscritos(int id)
        {
            if (id <= 0)
            {
                throw new Exception("ID no valido.");
            }

            datos.DeleteInscritos(id);
        }
    }

}