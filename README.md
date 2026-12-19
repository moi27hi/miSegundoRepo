# Inventario y registro contable

Aplicación de escritorio para Windows que lleva el inventario de productos y, más adelante, los registros contables (partida doble).

Está hecha en **C# con .NET 8** y la interfaz en **WPF**.

## Estructura de la solución

```
InventarioContable.sln
├── src/
│   ├── InventarioContable.App    Interfaz WPF (net8.0-windows). Ventanas y ViewModels.
│   ├── InventarioContable.Core   Lógica de negocio: entidades y reglas (net8.0). No depende de nada más.
│   └── InventarioContable.Data   Acceso a datos (net8.0). Hoy guarda en memoria; aquí irá SQLite.
└── tests/
    └── InventarioContable.Tests  Pruebas unitarias con xUnit.
```

Las dependencias van en un solo sentido: `App → Data → Core` y `App → Core`. La lógica de negocio no sabe nada de la interfaz ni de la base de datos, así que se puede probar sola.

## Requisitos

- Windows 10 u 11 para ejecutar la app.
- [SDK de .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0) (8.0.100 o más nuevo).
- Opcional: Visual Studio 2022 (17.8 o más nuevo) con la carga de trabajo **Desarrollo de escritorio de .NET**, o VS Code con la extensión C# Dev Kit.

## Compilar

```powershell
dotnet build InventarioContable.sln
```

## Ejecutar

```powershell
dotnet run --project src/InventarioContable.App
```

En Visual Studio: abre `InventarioContable.sln`, marca `InventarioContable.App` como proyecto de inicio y pulsa F5.

La ventana muestra una lista de productos de ejemplo con su existencia y el valor total del inventario. Los datos aún no se guardan: se pierden al cerrar la app.

## Pruebas

```powershell
dotnet test InventarioContable.sln
```

## Compilar desde Linux o macOS

El proyecto WPF solo se **ejecuta** en Windows, pero la solución completa se puede **compilar** en otros sistemas gracias a `EnableWindowsTargeting` (en `Directory.Build.props`). Las pruebas sí corren en cualquier sistema.

## Integración continua

Cada pull request y cada cambio en `main` se compila y se prueba en Windows con GitHub Actions (`.github/workflows/build.yml`).
