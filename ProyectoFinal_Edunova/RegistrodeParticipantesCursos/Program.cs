using Registro.Entidades;
using Registro.Logica;

try
{

    ParticipanteServicio servicio = new ParticipanteServicio();

    if (servicio.ComprobarConexion())
    {
        Console.WriteLine("Conexion exitosa con SQL Server.");
    }
    else
    {
        Console.WriteLine("No se pudo conectar con SQL Server.");
        return;
    }

    DisplayHeader();

    bool wantToContinue = true;

    while (wantToContinue)
    {
        DisplayMenu();
        int chosenOption = Convert.ToInt32(Console.ReadLine());

        // Se limpia la pantalla despues de cada seleccion
        Console.Clear();

        switch (chosenOption)
        {
            case 1:
                AddNewEstudiante();
                break;
            case 2:
                EditCInsritos();
                break;
            case 3:
                ListAllInscritos();
                break;
            case 4:
                DeleteInscritos();
                break;
            case 5:
                ListAllCourses();
                break;
            case 6:
                SearchEstudiante();
                break;

            case 7:
                wantToContinue = false;
                Console.WriteLine("Cerrando la aplicación...");
                Console.WriteLine("Presione cualquier tecla para salir...");
                Console.ReadKey();
                break;
        }
    }

    static void DisplayHeader()
    {
        Console.WriteLine("");
        Console.WriteLine("");
        Console.WriteLine("=== REGISTRO DE PARTICIPANTES ===");
        Console.WriteLine("Sistema de inscripción para cursos");
        Console.WriteLine("Administración de participantes y cursos");
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n=== MENU PRINCIPAL ===");
        Console.WriteLine("SELECCIONE UNA OPCION A CONTINUACION...");
        Console.WriteLine("1. Agregar nuevo estudiante");
        Console.WriteLine("2. Editar Inscritos");
        Console.WriteLine("3. Listar todos los Inscritos");
        Console.WriteLine("4. Eliminar Estudiante Inscrito");
        Console.WriteLine("5. Ver Cursos Disponibles");
        Console.WriteLine("6. Buscar Estudiante");
        Console.WriteLine("7. Salir");
    }

    static void AddNewEstudiante()
    {
        Console.WriteLine("");
        Console.WriteLine("==AGREGAR UN ESTUDIANTE==");

        ParticipanteServicio servicio = new ParticipanteServicio();

        Console.WriteLine("Ingrese el Nombre");
        string Name = Console.ReadLine() ?? "";

        Console.WriteLine("Ingrese el Apellido");
        string LastName = Console.ReadLine() ?? "";

        Console.WriteLine("Ingrese la Edad del Estudiante");

        if (!int.TryParse(Console.ReadLine(), out int newAge))
        {
            Console.WriteLine("Edad no valida.");
            return;
        }

        Console.WriteLine("---Cursos Disponibles Actualmente---");

        ListAllCourses();

        Console.WriteLine("Seleccione el numero del Curso");

        if (!int.TryParse(Console.ReadLine(), out int courseOption))
        {
            Console.WriteLine("Curso no valido.");
            return;
        }

        try
        {
            servicio.AddNewEstudiante(
                Name, LastName, newAge, courseOption);

            Console.WriteLine("");
            Console.WriteLine("Estudiante Agregado Exitosamente");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static void EditCInsritos()
    {
        Console.WriteLine("");
        Console.WriteLine("==EDITAR UN ESTUDIANTE==");

        ParticipanteServicio servicio = new ParticipanteServicio();

        Console.WriteLine("Ingrese el ID del Estudiante a editar");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no valido.");
            return;
        }

        clssParticipante? estudiante =
            servicio.BuscarParticipante(id);

        if (estudiante == null)
        {
            Console.WriteLine("Estudiante no encontrado.");
            return;
        }

        Console.WriteLine("Editando a: " + estudiante.NombreCompleto());

        Console.WriteLine("Ingrese el nuevo Nombre");
        string Name = Console.ReadLine() ?? "";

        Console.WriteLine("Ingrese el nuevo Apellido");
        string LastName = Console.ReadLine() ?? "";

        Console.WriteLine("Ingrese la nueva Edad");

        if (!int.TryParse(Console.ReadLine(), out int newAge))
        {
            Console.WriteLine("Edad no valida.");
            return;
        }

        ListAllCourses();

        Console.WriteLine("Seleccione el nuevo curso");

        if (!int.TryParse(Console.ReadLine(), out int cursoId))
        {
            Console.WriteLine("Curso no valido.");
            return;
        }
        try
        {
            servicio.EditCInsritos(id, Name, LastName, newAge, cursoId);

            Console.WriteLine("Estudiante Editado Exitosamente");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static void ListAllInscritos()
    {
        Console.WriteLine("");
        Console.WriteLine("==LISTA DE INSCRITOS==");

        ParticipanteServicio servicio = new ParticipanteServicio();

        List<clssInscripcion> inscripcionesList =
            servicio.ListAllInscritos();

        if (inscripcionesList.Count == 0)
        {
            Console.WriteLine("No hay estudiantes inscritos aún.");
            return;
        }

        foreach (clssInscripcion inscripcion in inscripcionesList)
        {
            Console.WriteLine("--------------------------");
            Console.WriteLine($"ID: {inscripcion.Participante.Id}");
            Console.WriteLine($"Nombre: {inscripcion.Participante.Nombre}");
            Console.WriteLine($"Apellido: {inscripcion.Participante.Apellido}");
            Console.WriteLine($"Edad: {inscripcion.Participante.Edad}");
            Console.WriteLine($"Curso: {inscripcion.Curso.Nombre}");
        }

        Console.WriteLine("");
        Console.WriteLine($"Total de Inscritos: {inscripcionesList.Count}");
    }

    static void DeleteInscritos()
    {
        Console.WriteLine("");
        Console.WriteLine("==ELIMINAR UN ESTUDIANTE==");

        ParticipanteServicio servicio = new ParticipanteServicio();

        Console.WriteLine("Ingrese el ID del Estudiante a eliminar");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no valido.");
            return;
        }

        clssParticipante? estudiante =
            servicio.BuscarParticipante(id);

        if (estudiante == null)
        {
            Console.WriteLine("Estudiante no encontrado.");
            return;
        }

        Console.WriteLine("Estudiante: " + estudiante.NombreCompleto());

        Console.WriteLine("¿Desea eliminar este estudiante? (S/N)");

        string respuesta = Console.ReadLine() ?? "";

        if (respuesta.ToUpper() != "S")
        {
            Console.WriteLine("Operacion cancelada.");
            return;
        }

        try
        {
            servicio.DeleteInscritos(id);

            Console.WriteLine("Estudiante Eliminado Exitosamente");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static void ListAllCourses()
    {
        Console.WriteLine("");
        Console.WriteLine("===Cursos Disponibles===");

        ParticipanteServicio servicio = new ParticipanteServicio();

        List<clssCurso> cursosList = servicio.ListAllCourses();

        foreach (clssCurso curso in cursosList)
        {
            Console.WriteLine($"{curso.Id}. {curso.Nombre}");
        }
    }

    static void SearchEstudiante()
    {
        Console.WriteLine("==BUSCAR ESTUDIANTE==");
        Console.WriteLine("1. Buscar por ID");
        Console.WriteLine("2. Buscar por Nombre");

        int option = Convert.ToInt32(Console.ReadLine());

        ParticipanteServicio servicio = new ParticipanteServicio();

        switch (option)
        {
            case 1:

                Console.WriteLine("Ingrese el ID del Estudiante");

                int id = Convert.ToInt32(Console.ReadLine());

                clssParticipante? estudiante =
                    servicio.BuscarParticipante(id);

                if (estudiante == null)
                {
                    Console.WriteLine("Estudiante no encontrado.");
                    return;
                }

                Console.WriteLine("ID: " + estudiante.Id);
                Console.WriteLine("Nombre: " + estudiante.NombreCompleto());
                Console.WriteLine("Edad: " + estudiante.Edad);

                break;

            case 2:

                Console.WriteLine("Ingrese el Nombre del Estudiante");

                string nombre = Console.ReadLine() ?? "";

                List<clssParticipante> estudiantesList =
                    servicio.BuscarParticipante(nombre);

                if (estudiantesList.Count == 0)
                {
                    Console.WriteLine("No se encontraron estudiantes.");
                    return;
                }

                foreach (clssParticipante e in estudiantesList)
                {
                    Console.WriteLine("-------------------");
                    Console.WriteLine("ID: " + e.Id);
                    Console.WriteLine("Nombre: " + e.NombreCompleto());
                    Console.WriteLine("Edad: " + e.Edad);
                }

                break;

            default:

                Console.WriteLine("Opcion no valida.");

                break;
        }
    }
}
catch (ArgumentException ex)
{
    Console.WriteLine("");
    Console.WriteLine("Has introducido un caracter no valido: " + ex.Message);
}
catch (Exception ex)
{
    Console.WriteLine("");
    Console.WriteLine("Ocurrió un error: " + ex.Message);
}
finally
{
    Console.Clear();
    Console.WriteLine("");
    Console.WriteLine("Proceso Finalizado.");
}
