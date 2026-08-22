# INDU Kitchen (induwbd)

Aplicación web ASP.NET MVC (.NET Framework 4.7.2) para la gestión de una
tienda de equipos de cocina industrial: catálogo de productos, pedidos,
usuarios/roles y soporte técnico.

## Estructura del proyecto

```
induwbd/
├── induwbd.sln              # Solución de Visual Studio
├── induwbd/                 # Proyecto MVC
│   ├── App_Start/           # Configuración de rutas, bundles y filtros
│   ├── Controllers/         # HomeController, ProductoController,
│   │                        # PedidoController, UsuarioController,
│   │                        # SoporteTecnicoController
│   ├── Models/               # Producto, Pedido, Usuario, Role, SoporteTecnico...
│   ├── Views/                 # Vistas Razor (.cshtml)
│   ├── Content/                # CSS (Bootstrap, estilos propios)
│   ├── Scripts/                 # JS (jQuery, Bootstrap, validaciones)
│   └── Web.config                # Configuración de la app
```

## Requisitos

- Visual Studio 2019/2022 (o superior) con la carga de trabajo
  ".NET desktop development" / "ASP.NET and web development"
- .NET Framework 4.7.2
- NuGet (los paquetes se restauran automáticamente al abrir la solución)

## Cómo ejecutarlo

1. Abrir `induwbd.sln` en Visual Studio.
2. Esperar a que NuGet restaure los paquetes (`packages/` se genera
   localmente y **no** se versiona en el repositorio).
3. Configurar `Web.config` → `<appSettings>` con tus propias credenciales
   de correo (ver sección siguiente).
4. Ejecutar con F5 (IIS Express).

## Configuración de credenciales (correo)

El envío del correo de bienvenida (`UsuarioController.EnviarCorreoDeBienvenida`)
usa credenciales SMTP que se leen desde `Web.config`, **no** están escritas
en el código:

```xml
<add key="IndukitchenEmail" value="tu-correo@gmail.com" />
<add key="IndukitchenEmailPassword" value="tu-contraseña-o-app-password" />
```

> ⚠️ No subas tus credenciales reales al repositorio. Si usas Gmail,
> genera una "contraseña de aplicación" en vez de tu contraseña normal.

## Notas

- Este proyecto usa almacenamiento en memoria (`List<T>` estáticas en los
  controladores) en lugar de una base de datos; los datos se reinician
  cada vez que la aplicación se recicla.
