### **Sistema de Gestión de Estudiantes con Base de Datos SQL Server y Envío de Correos**

##### **Resumen**

Esta aplicación de escritorio, desarrollada en C\# y Windows Forms, ofrece una solución robusta para la gestión académica de estudiantes. El sistema permite registrar, visualizar, actualizar y eliminar registros de estudiantes, almacenando toda la información de manera persistente en una base de datos **SQL Server**. Entre sus funcionalidades avanzadas se incluyen la generación de reportes dinámicos, la creación de fichas individuales en formato .txt y el envío de estas fichas por correo electrónico.

##### **Funcionalidades Principales**

* **Registro completo:** Permite registrar estudiantes con campos como nombre, edad, 3 notas, género y actividades extracurriculares.  
* **Visualización de datos:** Muestra la información en una tabla (DataGridView) y una lista de nombres (ListBox), con selección sincronizada entre ambas.  
* **Gestión de registros (CRUD):** Implementa operaciones completas de Crear, Leer, Actualizar y Eliminar estudiantes directamente en la base de datos.  
* **Cálculo de estado académico:** Calcula automáticamente el promedio y determina si el estudiante está "Aprobado" o "Reprobado", mostrando un indicador visual.  
* **Persistencia en Base de Datos:** Toda la información se guarda de forma segura y escalable en una base de datos **SQL Server**, reemplazando el antiguo sistema de archivos CSV.  
* **Generación de reportes:** Un módulo de reportes genera un resumen del estado académico de todos los estudiantes.  
* **Generación de fichas:** Crea un archivo .txt con la información detallada del estudiante seleccionado.  
* **Envío de correos:** Permite enviar la ficha generada como archivo adjunto a cualquier dirección de correo, utilizando credenciales SMTP configurables.  
* **Búsqueda y Log:** Incluye una función de búsqueda por nombre y un panel de registro de actividades (log).

##### **Estructura del Código**

La solución está organizada en dos proyectos para promover la modularidad:

1. **GestorEstudiantes (Proyecto Principal):** Contiene el formulario Form1 con toda la interfaz de usuario y la lógica de eventos.  
2. **DataSerializers (Biblioteca de Clases \- DLL):** Encapsula toda la lógica de acceso a datos en la clase estática DbSerializer. Este enfoque separa la presentación de la lógica de negocio, haciendo el código más limpio y mantenible.

##### **Configuración e Instalación**

Para ejecutar este proyecto, sigue los siguientes pasos:

###### **Prerrequisitos**

* Microsoft Visual Studio 2019 o superior.  
* .NET Framework 4.7.2 o superior.  
* SQL Server (cualquier edición, incluyendo Express).  
* SQL Server Management Studio (SSMS).

###### **Paso 1: Configurar la Base de Datos**

1. Abre SSMS y conéctate a tu instancia de SQL Server.  
2. Abre el archivo script\_database.sql (que debes generar siguiendo las instrucciones del taller) en una nueva ventana de consulta.  
3. Ejecuta el script. Esto creará la base de datos GestorEstudiantesDB y la tabla Estudiantes con la estructura necesaria.

###### **Paso 2: Configurar la Cadena de Conexión**

1. Abre el archivo App.config en el proyecto GestorEstudiantes.  
2. Busca la línea \<add name="GestorEstudiantesConnection"... /\>.  
3. Modifica el valor de Data Source para que coincida con el nombre de tu instancia de SQL Server. Por ejemplo: Data Source=ING-WILSON\\SQLEXPRESS;.  
   \<connectionStrings\>  
     \<add name="GestorEstudiantesConnection"   
          connectionString="Data Source=TU\_NOMBRE\_DE\_SERVIDOR;Initial Catalog=GestorEstudiantesDB;Integrated Security=True"  
          providerName="System.Data.SqlClient" /\>  
   \</connectionStrings\>

###### **Paso 3: Configurar el Envío de Correos (Opcional)**

1. En el mismo archivo App.config, ajusta los valores de smtpUser, smtpPass, smtpHost y smtpPort con las credenciales de un servidor SMTP válido para probar la funcionalidad de envío de correos.

###### **Paso 4: Compilar y Ejecutar**

1. Abre la solución en Visual Studio.  
2. En el menú superior, ve a **Build \> Rebuild Solution**.  
3. Ejecuta el proyecto. La aplicación se conectará a la base de datos y estará lista para usar.