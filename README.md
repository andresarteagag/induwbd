# 🍳 INDUKITCHEN

Aplicación web para la gestión de una tienda de equipos de cocina industrial:
catálogo de productos, pedidos, usuarios con roles y mesa de soporte técnico.

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![ASP.NET MVC](https://img.shields.io/badge/ASP.NET%20MVC-5-blue?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=c-sharp&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.2-7952B3?logo=bootstrap&logoColor=white)
![jQuery](https://img.shields.io/badge/jQuery-3.4-0769AD?logo=jquery&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-green)

## 👤 Autor

Desarrollado por **Andrés Arteaga** ([@andresarteagag](https://github.com/andresarteagag)).

## 📌 Descripción

INDUKITCHEN es un proyecto académico que simula el backend y frontend de una
tienda en línea de equipos de cocina industrial (hornos, licuadoras,
freidoras, refrigeradores, etc.), con autenticación de usuarios por roles,
gestión de pedidos y un módulo de soporte técnico basado en tickets.

## ✨ Funcionalidades

- **Catálogo de productos**: listar, crear, editar, ver detalle y eliminar
  productos (nombre, descripción, precio, stock).
- **Pedidos**: cada usuario autenticado puede crear y consultar sus propios
  pedidos.
- **Usuarios y roles**: registro, inicio de sesión y perfil, con tres roles
  (`Cliente`, `Admin`, `SoporteTecnico`).
- **Correo de bienvenida**: al registrarse, el sistema envía un correo
  automático vía SMTP.
- **Soporte técnico**: los usuarios pueden abrir y consultar tickets de
  soporte.

## 🛠️ Tecnologías usadas

| Categoría           | Tecnología                                  |
|----------------------|----------------------------------------------|
| Backend              | ASP.NET MVC 5, C#, .NET Framework 4.7.2      |
| Base de datos        | SQL Server LocalDB + Entity Framework 6 (Code First) |
| Frontend             | Razor (`.cshtml`), Bootstrap 5, jQuery       |
| Validación           | jQuery Validation / Unobtrusive Validation   |
| Envío de correo      | `System.Net.Mail` (SMTP de Gmail)            |
| Gestión de paquetes  | NuGet                                        |
| IDE recomendado      | Visual Studio 2019/2022                      |

> El proyecto usa **Entity Framework 6 (Code First)** con **SQL Server
> LocalDB** como base de datos, en vez de listas en memoria. Ver
> [`MIGRACION_BASE_DATOS.md`](./MIGRACION_BASE_DATOS.md) para los pasos de
> configuración (solo se hacen una vez, la primera vez que abras el proyecto).

## 📂 Estructura del proyecto

```
induwbd/
├── induwbd.sln              # Solución de Visual Studio
├── README.md
├── .gitignore
└── induwbd/                  # Proyecto MVC
    ├── App_Start/            # Rutas, bundles y filtros
    ├── Controllers/          # Home, Producto, Pedido, Usuario, SoporteTecnico
    ├── Models/                # Producto, Pedido, Usuario, Role, SoporteTecnico...
    ├── Views/                  # Vistas Razor (.cshtml)
    ├── Content/                 # CSS (Bootstrap, estilos propios)
    ├── Scripts/                  # JS (jQuery, Bootstrap, validaciones)
    └── Web.config                # Configuración de la app
```

## 🚀 Cómo ejecutarlo

### Requisitos previos

- Visual Studio 2019/2022 (o superior), con la carga de trabajo
  **"ASP.NET and web development"**
- .NET Framework 4.7.2
- IIS Express (incluido con Visual Studio)

### Pasos

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/andresarteagag/<nombre-del-repo>.git
   cd <nombre-del-repo>
   ```
2. **Abrir la solución**: doble clic en `induwbd.sln`, o desde Visual Studio
   `Archivo → Abrir → Proyecto o solución`.
3. **Restaurar paquetes NuGet**: Visual Studio lo hace automáticamente al
   abrir la solución (clic derecho en la solución → *Restaurar paquetes NuGet*
   si no ocurre solo).
4. **Configurar el correo de bienvenida** (opcional, ver sección siguiente).
5. **Configurar la base de datos**: sigue los pasos de
   [`MIGRACION_BASE_DATOS.md`](./MIGRACION_BASE_DATOS.md) (solo la primera
   vez que abras el proyecto).
6. **Ejecutar**: presiona `F5` o el botón ▶ (IIS Express) en Visual Studio.
   El navegador abrirá automáticamente en `https://localhost:xxxx/`.

## 🔐 Configuración de credenciales (correo)

El envío del correo de bienvenida (`UsuarioController.EnviarCorreoDeBienvenida`)
usa credenciales SMTP que se leen desde `Web.config`, **no** están escritas
en el código:

```xml
<add key="IndukitchenEmail" value="tu-correo@gmail.com" />
<add key="IndukitchenEmailPassword" value="tu-contraseña-o-app-password" />
```

> ⚠️ No subas tus credenciales reales al repositorio. Si usas Gmail, genera
> una ["contraseña de aplicación"](https://myaccount.google.com/apppasswords)
> en vez de tu contraseña normal, y nunca la subas a un repo público.

## 🗺️ Posibles mejoras futuras

- Hashing de contraseñas (actualmente se guardan en texto plano).
- Panel de administración separado para el rol `Admin`.
- Tests unitarios para los controladores.

## 📄 Licencia

Este proyecto está disponible bajo la licencia MIT. Puedes usarlo, modificarlo
y distribuirlo libremente citando la autoría original.
