# To-Do List API

API RESTful desarrollada en .NET 8 para gestionar una lista de tareas pendientes.

## Características

- ✅ CRUD completo para tareas
- ✅ Validación de datos
- ✅ Documentación con Swagger
- ✅ Códigos de estado HTTP apropiados
- ✅ Arquitectura limpia con separación de responsabilidades

## Endpoints Disponibles

### 1. Obtener todas las tareas
- **GET** `/api/tasks`
- **Descripción**: Devuelve todas las tareas registradas
- **Respuesta**: 200 OK con lista de tareas

### 2. Obtener tarea por ID
- **GET** `/api/tasks/{id}`
- **Descripción**: Devuelve una tarea específica por su ID
- **Respuesta**: 200 OK con la tarea o 404 Not Found

### 3. Crear nueva tarea
- **POST** `/api/tasks`
- **Descripción**: Crea una nueva tarea
- **Body**:
```json
{
    "title": "Mi nueva tarea"
}
```
- **Respuesta**: 201 Created con la tarea creada

### 4. Actualizar tarea
- **PUT** `/api/tasks/{id}`
- **Descripción**: Actualiza una tarea existente
- **Body**:
```json
{
    "title": "Tarea actualizada",
    "status": "Completada"
}
```
- **Respuesta**: 200 OK con la tarea actualizada

### 5. Eliminar tarea
- **DELETE** `/api/tasks/{id}`
- **Descripción**: Elimina una tarea
- **Respuesta**: 204 No Content

## Estados de Tarea

- **Pendiente**: Tarea que aún no se ha completado
- **Completada**: Tarea que ya se ha finalizado

## Códigos de Estado HTTP

- **200 OK**: Operación exitosa
- **201 Created**: Recurso creado exitosamente
- **204 No Content**: Operación exitosa sin contenido de respuesta
- **400 Bad Request**: Datos de entrada inválidos
- **404 Not Found**: Recurso no encontrado

## Cómo ejecutar el proyecto

1. Asegúrate de tener .NET 8 instalado
2. Navega al directorio del proyecto
3. Ejecuta: `dotnet run`
4. Abre tu navegador en: `https://localhost:7001/swagger`

## Estructura del Proyecto

```
To-Do List/
├── Controllers/
│   └── TasksController.cs    # Controlador principal
├── Models/
│   └── Task.cs              # Modelos de datos
├── Services/
│   └── TaskService.cs       # Lógica de negocio
├── Program.cs               # Configuración de la aplicación
└── README.md               # Este archivo
```

## Tecnologías Utilizadas

- .NET 8
- ASP.NET Core Web API
- Swagger/OpenAPI
- C# 12

## Próximas Mejoras

- [ ] Persistencia de datos con base de datos
- [ ] Autenticación y autorización
- [ ] Filtros y paginación
- [ ] Logging y monitoreo
- [ ] Tests unitarios
