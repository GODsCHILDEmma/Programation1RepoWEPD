# Instrucciones de instalación y ejecución

Descargar el repositorio desde GitHub mediante la opción Code → Download ZIP.

Extraer el archivo ZIP y acceder a la carpeta ProyectoFinal_Edunova.

Tener instalado Visual Studio con soporte para .NET 10 y desarrollo de aplicaciones de escritorio.

Instalar SQL Server Express y SQL Server Management Studio (SSMS).

Ejecutar el archivo RegistroParticipantesDB.sql, ubicado en la carpeta DataBase, para crear la base de datos en una instancia donde todavía no exista.

Configurar la cadena de conexión en el archivo RegistroContext.cs, ubicado en Registro.Datos, según el servidor SQL utilizado.

Abrir el archivo RegistrodeParticipantesCursos.slnx en Visual Studio.

Restaurar los paquetes NuGet mediante la opción Restore NuGet Packages.

Compilar la solución mediante Build → Rebuild Solution.

Establecer Registro.WindowsForms como proyecto de inicio mediante Set as Startup Project.

Presionar F5 para ejecutar la aplicación.

Verificar el funcionamiento del registro, edición, búsqueda, listado y eliminación de participantes.

Para utilizar el sistema desde otro dispositivo, será necesario configurar el acceso remoto a SQL Server, habilitar TCP/IP, autorizar la conexión en el firewall y utilizar la dirección IP del servidor en la cadena de conexión.




