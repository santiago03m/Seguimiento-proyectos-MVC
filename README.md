# MVCProjects

## Descripcion general
Portal web desarrollado con ASP.NET Core MVC que reúne los siguientes modulos:

- Lista de Tareas
- Calculadora de Propinas
- Generador de Contraseñas Seguras
- Gestor de Gastos
- Sistema de Reservas
- Gestor de Notas
- Calendario de Eventos
- Plataforma de Recetas
- Juego de Memoria
- Plataforma de Encuestas
- Cronometro Online

## Tecnologias utilizadas
- ASP.NET Core MVC
- .NET SDK 10.0.300
- Entity Framework Core
- SQL Server 2022
- Docker y Docker Compose
- DBeaver (opcional)

## Requisitos previos
- Docker Desktop
- SDK de .NET 10
- Git

## Instalacion desde cero
1. Clonar el repositorio:
   ```bash
   git clone <URL_DEL_REPOSITORIO>
   cd <NOMBRE_DEL_REPO>
   ```

2. Crear el archivo `.env` desde el ejemplo:
   ```bash
   # Windows PowerShell
   copy .env.example .env

   # Linux/Mac
   cp .env.example .env
   ```
   Edita `.env` y reemplaza `SA_PASSWORD` por una contraseña segura.

3. Levantar SQL Server con Docker Compose:
   ```bash
   docker compose up -d
   ```

4. Exportar la contraseña para la app (misma que en .env):
   ```powershell
   # PowerShell
   $env:SA_PASSWORD = (Get-Content .env | Where-Object { $_ -match '^SA_PASSWORD=' } | Select-Object -First 1).Split('=',2)[1]
   ```

5. Entrar al proyecto y restaurar paquetes:
   ```bash
   cd MVCProjects
   dotnet restore
   dotnet tool restore
   ```

6. Ejecutar migraciones:
   ```bash
   dotnet tool run dotnet-ef database update
   ```

7. Ejecutar la aplicacion:
   ```bash
   dotnet run
   ```

## Configuracion de Base de Datos
- SQL Server corre en Docker con el servicio `mvcprojects-sql`.
- Base de datos: `MVCProjectsDB`.
- Variables de entorno usadas en Docker Compose:
  - `SA_PASSWORD`
  - `ACCEPT_EULA`
  - `MSSQL_PID`

## Conexion desde DBeaver
- Host: `localhost`
- Puerto: `1433`
- Base de datos: `MVCProjectsDB`
- Usuario: `sa`
- Contraseña: la que configuraste en `.env`
- Trust Server Certificate: habilitado

## Estructura del proyecto
- `MVCProjects/Controllers`: controladores MVC
- `MVCProjects/Models`: modelos y view models
- `MVCProjects/Views`: vistas Razor
- `MVCProjects/Data`: `AppDbContext`
- `MVCProjects/Migrations`: migraciones de EF Core
- `MVCProjects/wwwroot`: archivos estaticos

## Descripcion de modulos
- **Lista de Tareas**: CRUD basico de tareas.
- **Calculadora de Propinas**: calcula propina y total (sin BD).
- **Generador de Contraseñas**: genera contraseñas seguras (sin BD).
- **Gestor de Gastos**: registra y lista gastos con resumen mensual.
- **Sistema de Reservas**: crea y confirma reservas.
- **Gestor de Notas**: crea, busca y filtra notas.
- **Calendario de Eventos**: crea, edita y resalta eventos proximos.
- **Plataforma de Recetas**: crea, filtra y detalla recetas.
- **Juego de Memoria**: juego frontend con pares (sin BD).
- **Plataforma de Encuestas**: crea encuestas, responde y muestra resultados.
- **Cronometro Online**: cronometro con vueltas (sin BD).

## Ejecucion
Comandos principales:
```bash
cd MVCProjects
dotnet restore
dotnet tool restore
dotnet tool run dotnet-ef database update
dotnet run
```

## Capturas
_Espacio reservado para futuras imagenes._

## Autor
_Tu nombre aqui._

## Notas de portabilidad
- No se incluyen credenciales reales en el repositorio.
- `.env` esta excluido por `.gitignore`.
- Asegurate de exportar `SA_PASSWORD` antes de ejecutar migraciones y la app.
