using Microsoft.EntityFrameworkCore;
using Registro.Entidades;

namespace Registro.Datos
{
    public class ParticipanteDatos
    {
        // Buscar por ID
        public clssParticipante? BuscarParticipante(int id)
        {
            using (RegistroContext db = new RegistroContext())
            {
                return db.Participantes
                    .AsNoTracking()
                    .FirstOrDefault(e => e.Id == id);
            }
        }

        // Buscar por Nombre
        public List<clssParticipante> BuscarParticipante(string nombre)
        {
            using (RegistroContext db = new RegistroContext())
            {
                return db.Participantes
                    .AsNoTracking()
                    .Where(e => e.Nombre.Contains(nombre))
                    .ToList();
            }
        }


        public void AddNewEstudiante(string nombre,
     string apellido, int edad, int cursoId)
        {
            using (RegistroContext db = new RegistroContext())
            {
                clssCurso? cursoSelected = db.Cursos
                    .FirstOrDefault(c => c.Id == cursoId);

                if (cursoSelected == null)
                {
                    throw new Exception("El curso no existe.");
                }

                clssParticipante nuevoEstudiante =
                    new clssParticipante(0, nombre, apellido, edad);

                db.Participantes.Add(nuevoEstudiante);

                clssInscripcion nuevaInscripcion =
                    new clssInscripcion(0, nuevoEstudiante, cursoSelected);

                db.Inscripciones.Add(nuevaInscripcion);

                db.SaveChanges();
            }
        }
        public List<clssCurso> ListAllCourses()
        {
            using (RegistroContext db = new RegistroContext())
            {
                return db.Cursos
                    .AsNoTracking()
                    .OrderBy(c => c.Id)
                    .ToList();
            }
        }

        public bool ComprobarConexion()
        {
            using (RegistroContext db = new RegistroContext())
            {
                return db.Database.CanConnect();
            }
        }
        public void EditCInsritos(int id, string nombre,
     string apellido, int edad, int cursoId)
        {
            using (RegistroContext db = new RegistroContext())
            {
                clssParticipante? estudiante = db.Participantes
                    .FirstOrDefault(e => e.Id == id);

                if (estudiante == null)
                {
                    throw new Exception("Estudiante no encontrado.");
                }

                clssCurso? cursoSelected = db.Cursos
                    .FirstOrDefault(c => c.Id == cursoId);

                if (cursoSelected == null)
                {
                    throw new Exception("El curso no existe.");
                }

                clssInscripcion? inscripcion = db.Inscripciones
                    .FirstOrDefault(i => i.Participante.Id == id);

                if (inscripcion == null)
                {
                    throw new Exception("Inscripcion no encontrada.");
                }

                estudiante.Nombre = nombre;
                estudiante.Apellido = apellido;
                estudiante.Edad = edad;

                inscripcion.Curso = cursoSelected;

                db.SaveChanges();
            }
        }
        public List<clssInscripcion> ListAllInscritos()
        {
            using (RegistroContext db = new RegistroContext())
            {
                return db.Inscripciones
                    .AsNoTracking()
                    .Include(i => i.Participante)
                    .Include(i => i.Curso)
                    .OrderBy(i => i.Participante.Id)
                    .ToList();
            }
        }
        public void DeleteInscritos(int id)
        {
            using (RegistroContext db = new RegistroContext())
            {
                clssParticipante? estudiante = db.Participantes
                    .FirstOrDefault(e => e.Id == id);

                if (estudiante == null)
                {
                    throw new Exception("Estudiante no encontrado.");
                }

                List<clssInscripcion> inscripcionesList = db.Inscripciones
                    .Where(i => i.Participante.Id == id)
                    .ToList();

                db.Inscripciones.RemoveRange(inscripcionesList);

                db.Participantes.Remove(estudiante);

                db.SaveChanges();
            }
        }
        public bool ExisteParticipante(string nombre,
     string apellido, int edad)
        {
            using (RegistroContext db = new RegistroContext())
            {
                return db.Participantes.Any(e =>
                    e.Nombre == nombre &&
                    e.Apellido == apellido &&
                    e.Edad == edad);
            }
        }
        public bool ExisteParticipante(int id, string nombre,
     string apellido, int edad)
        {
            using (RegistroContext db = new RegistroContext())
            {
                return db.Participantes.Any(e =>
                    e.Id != id &&
                    e.Nombre == nombre &&
                    e.Apellido == apellido &&
                    e.Edad == edad);
            }

        }
        public List<clssInscripcion> BuscarInscripcion(int id)
        {
            using (RegistroContext db = new RegistroContext())
            {
                return db.Inscripciones
                    .AsNoTracking()
                    .Include(i => i.Participante)
                    .Include(i => i.Curso)
                    .Where(i => i.Participante.Id == id)
                    .ToList();
            }
        }

        public List<clssInscripcion> BuscarInscripcion(string nombre)
        {
            using (RegistroContext db = new RegistroContext())
            {
                return db.Inscripciones
                    .AsNoTracking()
                    .Include(i => i.Participante)
                    .Include(i => i.Curso)
                    .Where(i => i.Participante.Nombre.Contains(nombre))
                    .ToList();

            }
        }
    }

}
