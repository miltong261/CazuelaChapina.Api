# 🫔 Cazuela Chapina - API

API REST desarrollada en **.NET 9 (ASP.NET Core Web API)** para la gestión de ventas, productos, combos y reportes de la aplicación **Cazuela Chapina**.  
Incluye autenticación con **JWT**, conexión a **SQL Server**, uso de **Entity Framework Core**, y documentación interactiva con **Swagger**.

---

## 🚀 Tecnologías utilizadas

- **.NET 9**
- **Entity Framework Core 9**
- **SQL Server**
- **JWT (JSON Web Token)**
- **Swagger / OpenAPI**
- **BCrypt.Net** para encriptación de contraseñas
- **OpenRouter AI**

---

## 📁 Estructura del proyecto

```
CazuelaChapina.Api/
│
├── Controllers/         # Controladores principales (Auth, Ventas, Reportes, Productos, Usuarios)
├── Data/                # DbContext y configuración de EF Core
├── Dtos/                # Data Transfer Objects (Create, Update, Response)
├── Models/              # Entidades del dominio
├── Migrations/          # Migraciones de base de datos
├── Services/            # Lógica adicional o helpers
├── Program.cs           # Configuración principal del servidor
└── appsettings.json     # Configuración base (conexión, JWT, etc.)
```

---

## ⚙️ Configuración inicial

### 1️⃣ Clonar el repositorio

```bash
git clone https://github.com/miltong261/CazuelaChapina.Api.git
cd CazuelaChapina.Api
```

---

### 2️⃣ Crear archivo `.env`

Crea un archivo `.env` en la raíz del proyecto para almacenar las variables sensibles:

```env
ConnectionStrings__DefaultConnection=Server=(localdb)\local_server;Database=CazuelaChapina;Trusted_Connection=True;TrustServerCertificate=True;
Jwt__Key=EstaEsUnaLlaveSuperSecretaParaFirmarElTokenJWT123!
Jwt__Issuer=CazuelaChapina
Jwt__Audience=CazuelaChapinaUsers
OpenRouter__ApiKey=TU_API_KEY
Smtp__Host=host
Smtp__Port=port
Smtp__User=usuario
Smtp__Pass=password
Smtp__From=no-reply@fake_email.com

```
---

## 🧩 Migraciones y base de datos

Asegurarse de tener instalada la herramienta de EF Core:

```bash
dotnet tool install --global dotnet-ef
```

### Crear migración inicial
```bash
dotnet ef migrations add InitialCreate
```

### Aplicar migraciones - Se ha dejado un pull de datos (seeders) para poblar la BD
```bash
dotnet ef database update
```

---

## ▶️ Compilación y ejecución

1️⃣ Restaurar dependencias  
```bash
dotnet restore
```

2️⃣ Compilar el proyecto  
```bash
dotnet build
```

3️⃣ Ejecutar el servidor  
```bash
dotnet run
```

4️⃣ (Opcional) Ejecutar con recarga automática  
```bash
dotnet watch run
```

Por defecto, la API estará disponible en:

```
http://localhost:5257/swagger
```

---

## 📘 Documentación Swagger

Una vez iniciado el servidor, abrir:

🔗 **https://localhost:5257/swagger**

Desde ahí puede:
- Probar todos los endpoints
- Autenticarse con JWT usando el botón **Authorize**
- Ver modelos, DTOs y respuestas

usuario: usuario@email.com
contraseña: usuario12345

---

## 🔑 Autenticación JWT

El sistema usa **JWT Bearer** para proteger los endpoints.  
Debe iniciar sesión desde el endpoint `/api/auth/login` y copiar el token recibido.

Luego, en Swagger, presionar el botón **Authorize**, seleccionar el esquema `Bearer`,  
y pegar el token con el formato:

```
eyJhbGciOiJIUzI1NiIsInR5cCI6Ikp...
```

---

## 🧱 Datos de ejemplo (Seed)

El proyecto incluye datos iniciales de ejemplo:
- Tamales
- Bebidas
- Combos
- Usuarios de prueba (admin y vendedor)

Esto permite probar rápidamente sin registrar datos manualmente.

---

## 🧠 Detalles técnicos

- Contraseñas cifradas con **BCrypt.Net**
- Uso de **DTOs** para separar entidades de dominio
- **Entity Framework Core** gestiona relaciones y migraciones
- **JWT** configurado con claims, expiración y roles
- **Swagger** incluye autenticación Bearer integrada
- Uso de **OpenRouter** para generar resumenes de la extraída

---

## 🧩 Comandos útiles

| Comando | Descripción |
|----------|-------------|
| `dotnet restore` | Instalar dependencias |
| `dotnet build` | Compilar el proyecto |
| `dotnet run` | Ejecutar la API |
| `dotnet watch run` | Ejecutar con recarga automática |
| `dotnet ef migrations add <nombre>` | Crear una nueva migración |
| `dotnet ef database update` | Aplicar migraciones a la base de datos |

---

## 📘 Entorno de desarrollo recomendado

- Visual Studio 2022 o VS Code  
- SQL Server  
- .NET SDK 9.0  
- Postman o Swagger para pruebas  

---

## 👨‍💻 Autor

**Milton Girón**  
Desarrollador Full Stack  
Prueba técnica: *Cazuela Chapina - API*
