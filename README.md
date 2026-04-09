# 🍺 API Cervezas - Gestión de Inventario

Esta es una **Web API** robusta desarrollada con **.NET** que implementa un sistema de gestión para un catálogo de cervezas. El proyecto fue diseñado con el objetivo de demostrar habilidades en el desarrollo backend, manejo de bases de datos relacionales y principios de arquitectura limpia.

---

## 🚀 Tecnologías Utilizadas

* **Lenguaje:** C#
* **Framework:** .NET 8 (o la versión que estés usando)
* **ORM:** Entity Framework Core
* **Base de Datos:** SQL Server
* **Documentación:** Swagger / OpenAPI
* **Arquitectura:** Modelo-Vista-Controlador (MVC) adaptado para API.

---

## 🛠️ Características Principales

* **Operaciones CRUD Completas:** Creación, lectura, actualización y eliminación de registros.
* **Arquitectura Desacoplada:** Separación de responsabilidades entre Controladores y Modelos de datos.
* **Programación Asíncrona:** Implementación de `async/await` para optimizar el rendimiento y la escalabilidad del servidor.
* **Inyección de Dependencias:** Gestión eficiente del contexto de la base de datos y servicios.
* **Validación de Modelos:** Asegura la integridad de los datos antes de persistirlos en SQL Server.

---

## 🏗️ Arquitectura y Patrones

El proyecto sigue los principios **SOLID** y **Clean Code** para garantizar que el código sea mantenible y fácil de testear:

1.  **Mantenibilidad:** Código organizado en carpetas lógicas (Controllers, Models, Data).
2.  **Seguridad:** Uso de migraciones de Entity Framework para un control de versiones preciso de la base de datos.
3.  **Documentación Automática:** Integración con Swagger para facilitar el testeo de los endpoints de forma interactiva.



---

## ⚙️ Configuración y Ejecución

### Prerrequisitos
* .NET SDK (versión 8.0 o superior)
* SQL Server (LocalDB o Instancia de servidor)

### Pasos para ejecutar
1.  Clonar el repositorio:
    `git clone https://github.com/B3nmelej/API_cervezas.git`
2.  Navegar a la carpeta del proyecto:
    `cd API_cervezas`
3.  Actualizar la cadena de conexión en `appsettings.json` (si es necesario).
4.  Ejecutar las migraciones para crear la base de datos:
    `dotnet ef database update`
5.  Iniciar la aplicación:
    `dotnet run`

La API estará disponible en `https://localhost:5001/swagger` para pruebas.

---

## 📧 Contacto

Desarrollado por **Johnny Arguello** – Ingeniero Informático.
 [GitHub](https://github.com/B3nmelej)
