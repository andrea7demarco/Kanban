# tl2-proyecto-2024-andrea7demarco
Proyecto Kanban - ASP.NET

Este proyecto consiste en la implementación de un gestor de tableros Kanban como una aplicación web desarrollada en ASP.NET Core. Su objetivo principal es proporcionar una herramienta visual para gestionar tareas y proyectos, permitiendo a los usuarios organizar y colaborar en diferentes áreas de una empresa. 

1. Descripción General del Sistema
El sistema está diseñado para gestionar tableros Kanban, una metodología visual que permite organizar tareas en columnas que representan estados, como:

Por hacer (To Do)
En progreso (Doing)
Revisión (Review)
Completado (Done)

Cada tarea se representa como una tarjeta dentro de un tablero, y los usuarios pueden mover las tareas entre columnas para reflejar su progreso. El sistema está pensado para ser intuitivo y colaborativo, facilitando la gestión de proyectos en equipo.

Roles de Usuario
El sistema cuenta con dos roles principales:

Administrador:

Tiene acceso total al sistema.
Puede crear nuevos usuarios y asignar roles.
Gestiona todos los tableros y tareas, sin restricciones.

Operador:

Solo puede gestionar los tableros que ha creado o en los que tiene tareas asignadas.
Tiene permisos limitados para modificar tareas en tableros ajenos.

2. Funcionalidades del Sistema
El sistema ofrece las siguientes funcionalidades clave:

Acceso al Sistema
Solo los usuarios autenticados pueden acceder al sistema.

Los usuarios no logueados no pueden ver ni interactuar con ninguna funcionalidad.

La autenticación se realiza mediante cookies, lo que permite mantener la sesión del usuario activa durante 30 minutos.

Gestión de Usuarios
El Administrador es el único que puede crear nuevos usuarios y asignar roles (Administrador u Operador).

Los usuarios se almacenan en una base de datos con información como:

Nombre de usuario.

Contraseña (protegida).

Rol (Administrador u Operador).

Gestión de Tableros
Los usuarios pueden crear, editar y eliminar tableros.

Cada tablero tiene un propietario (el usuario que lo creó) y puede contener múltiples tareas.

Los usuarios solo pueden ver los tableros de los que son propietarios o en los que tienen tareas asignadas.

Gestión de Tareas
Las tareas se organizan en columnas según su estado:

Ideas: Tareas en fase de planificación.
Por hacer (To Do): Tareas pendientes.
En progreso (Doing): Tareas en ejecución.
Revisión (Review): Tareas en fase de revisión.
Completado (Done): Tareas finalizadas.
Los usuarios pueden crear, editar y eliminar tareas.
Las tareas pueden asignarse a otros usuarios, pero solo el propietario del tablero puede realizar esta acción.

Permisos y Restricciones:
Los usuarios tienen permisos limitados según su rol:

Tableros ajenos: Solo lectura.

Tareas no asignadas en tableros ajenos: Solo lectura.

Tareas asignadas: Permiso de lectura y modificación, pero solo para cambiar el estado de la tarea.

3. Estructura del Proyecto
El proyecto está organizado en varias carpetas clave, cada una con una función específica:

Controllers/
Contiene los controladores de la aplicación, que manejan las solicitudes del usuario y devuelven las vistas correspondientes. Algunos controladores importantes son:

BaseController: Controlador base que heredan otros controladores para incluir funcionalidades comunes.

LoginController: Gestiona el inicio y cierre de sesión de los usuarios.

TableroController: Gestiona la creación, edición y eliminación de tableros.

TareaController: Gestiona la creación, edición y movimiento de tareas.

UsuarioController: Gestiona la creación, edición y movimiento de usuarios.

Models/
Define las entidades del sistema, que representan los datos principales:

Usuario: Representa a los usuarios del sistema (ID, nombre de usuario, contraseña y rol).

Tablero: Representa los tableros creados (ID, ID del propietario, nombre y descripción).

Tarea: Representa las tareas dentro de un tablero (ID, ID del tablero, nombre, descripción, estado, color y ID del usuario asignado).

Services/
Incluye servicios que encapsulan la lógica de negocio del sistema:

AuthService: Gestiona la autenticación y autorización de usuarios.


Views/
Contiene las vistas de la aplicación, que son las interfaces de usuario que permiten a los usuarios interactuar con el sistema. Las vistas están desarrolladas con Razor (un lenguaje de plantillas de ASP.NET) y pueden utilizar frameworks como Bootstrap o Tailwind para el diseño.

wwwroot/
Almacena los archivos estáticos de la aplicación, como:

CSS: Estilos para la interfaz de usuario.

JavaScript: Funcionalidades dinámicas en el frontend.

Imágenes: Recursos gráficos utilizados en las vistas.

Repositories/
Contiene las consultas a la base de datos (en este caso, Kanban.db). Los repositorios se encargan de interactuar con la base de datos para realizar operaciones como:

Obtener listas de usuarios, tableros o tareas.

Insertar, actualizar o eliminar registros.

4. Tecnologías Utilizadas
El proyecto utiliza las siguientes tecnologías y herramientas:

ASP.NET Core MVC: Para la arquitectura web y la gestión de solicitudes HTTP.

Entity Framework Core: Para la interacción con la base de datos SQLite.

Autenticación con Cookies: Para gestionar las sesiones de los usuarios.

Bootstrap o Tailwind: Para el diseño de la interfaz de usuario.

Inyección de Dependencias: Para mejorar la escalabilidad y mantenibilidad del código.

5. Flujo de Trabajo
Inicio de Sesión:

El usuario ingresa sus credenciales (nombre de usuario y contraseña).
El sistema verifica las credenciales y, si son válidas, inicia la sesión del usuario.

Gestión de Tableros:

El usuario puede crear nuevos tableros, editar los existentes o eliminarlos.
Solo el propietario del tablero puede realizar estas acciones.

Gestión de Tareas:

El usuario puede agregar tareas a un tablero, asignarlas a otros usuarios y moverlas entre columnas.
Solo el propietario del tablero puede asignar tareas, pero cualquier usuario asignado puede cambiar el estado de la tarea.

Visualización de Tableros:

Los usuarios pueden ver los tableros de los que son propietarios o en los que tienen tareas asignadas.
Los tableros ajenos solo se pueden ver en modo de lectura.