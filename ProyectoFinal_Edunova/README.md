# En el Explorador de soluciones de Visual Studio:
# Haz clic derecho sobre la solución.
# Selecciona Restore NuGet Packages.
# Esto descargará las dependencias necesarias, incluyendo Entity Framework Core. 




Edunova

Impulsando tu futuro.

Edunova es un sistema de gestión de participantes e inscripciones para cursos, desarrollado para facilitar los procesos administrativos de academias, institutos técnicos y centros de capacitación.
La aplicación permite registrar, editar, eliminar, buscar y visualizar participantes, así como gestionar sus inscripciones en los cursos disponibles. Cuenta con validaciones de datos, prevención de registros duplicados y almacenamiento permanente de información mediante una base de datos SQL Server.
El proyecto fue desarrollado utilizando C#, .NET 10, Windows Forms, Entity Framework Core y SQL Server Express.
Su estructura se encuentra organizada en diferentes capas: entidades, datos, lógica y presentación. Esta separación permite mantener un código organizado, facilitar su mantenimiento y permitir la incorporación de nuevas funcionalidades.
Durante su desarrollo se aplicaron los principios de la programación orientada a objetos, incluyendo encapsulamiento, herencia, abstracción, polimorfismo, constructores, clases abstractas y sobrecarga de métodos.
El sistema está preparado para una arquitectura cliente-servidor de dos niveles mediante el protocolo TCP/IP. La conexión local ha sido comprobada correctamente, quedando pendiente la prueba desde un segundo dispositivo.
La base de datos, denominada RegistroParticipantesDB, está compuesta por las tablas Participantes, Cursos e Inscripciones. El script necesario para su creación se encuentra disponible en la carpeta Database del repositorio.
Para ejecutar el proyecto, es necesario:

1. Descargar o clonar el repositorio.
2. Contar con Visual Studio, .NET 10 y SQL Server Express.
3. Ejecutar el script SQL en una instancia donde no exista la base de datos.
4. Configurar la cadena de conexión en RegistroContext.cs.
5. Abrir el archivo de solución RegistrodeParticipantesCursos.slnx.
6. Restaurar los paquetes NuGet.
7. Establecer Registro.WindowsForms como proyecto de inicio.
8. Compilar y ejecutar la aplicación.

Este proyecto tiene como objetivo modernizar la gestión de inscripciones mediante una solución tecnológica funcional, organizada y fácil de utilizar.

Proyecto final de Programación I.
Instituto Tecnológico de las Américas (ITLA).




