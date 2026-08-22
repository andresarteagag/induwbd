# 🗄️ Migración a base de datos real (SQL Server LocalDB + Entity Framework 6)

Este proyecto ya tiene todo preparado para usar Entity Framework 6:
la referencia al paquete, el `DbContext`, los controladores actualizados,
la cadena de conexión, y `Migrations/Configuration.cs` con los datos
iniciales (seed).

Solo faltan **2 pasos**, que se hacen en la **Consola del Administrador de
paquetes** (`Herramientas → Administrador de paquetes NuGet → Consola del
Administrador de paquetes`):

## 1. Restaurar paquetes NuGet

Si no se restauran solos al abrir la solución, clic derecho en la solución
→ "Restaurar paquetes NuGet". Esto descarga EntityFramework 6.4.4 (y el
resto de paquetes) a la carpeta `packages/`.

## 2. Generar y aplicar la migración

```powershell
Add-Migration InitialCreate
Update-Database
```

`Add-Migration` genera el código que crea las tablas; `Update-Database` lo
ejecuta contra LocalDB (crea `Indukitchen.mdf` dentro de `App_Data/`
automáticamente) y ejecuta el `Seed` con los datos iniciales.

## 3. Ejecutar

Presiona `F5`. La primera vez tardará un par de segundos más mientras crea
la base de datos.

---

### Ver los datos directamente (opcional)

`Ver → Explorador de objetos SQL Server` → expande
`(localdb)\MSSQLLocalDB` → `Bases de datos` → tu base `Indukitchen` →
`Tablas`.

### Si algo sale mal

- Si `Update-Database` da error de que la base ya existe con otro esquema,
  borra el archivo `App_Data\Indukitchen.mdf` (y su `.ldf` si aparece) y
  vuelve a correr `Update-Database`.
- Si `Add-Migration InitialCreate` dice que ya existe una migración con ese
  nombre, es porque ya la generaste antes en esta misma carpeta — solo
  corre `Update-Database` directamente.
- Si cambias un modelo más adelante (agregas una propiedad, etc.), corre
  `Add-Migration NombreDelCambio` y luego `Update-Database` de nuevo.

### ⚠️ Importante para la próxima vez

Si en el futuro pides más cambios y te doy un zip nuevo, cualquier
migración que hayas generado en tu carpeta local (`Migrations/*.cs` además
de `Configuration.cs`) **no viajará automáticamente** de vuelta a mí. Si
eso pasa, simplemente vuelve a correr `Add-Migration InitialCreate` y
`Update-Database` — no hace falta rehacer nada más.
