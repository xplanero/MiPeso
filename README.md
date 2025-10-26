# MiPeso

Aplicación WinForms (NET 8) para gestionar personas y sus pesadas.

Requisitos
- .NET 8 SDK
- Visual Studio 2022/2023 (Windows) con soporte para WinForms

Cómo compilar y ejecutar (local)
1. Abre la solución en Visual Studio y compila en Release.
2. O desde la CLI:
   - dotnet restore
   - dotnet build -c Release
   - dotnet run --project MiPeso/MiPeso.csproj

Notas
- La base de datos SQLite se crea automáticamente en `Datos/peso_personas.sqlite` dentro de la carpeta de ejecución.
- Si mantienes benchmarks en el repo (BenchmarkSuite1), elimínalo de la solución si no lo necesitas: `dotnet sln remove BenchmarkSuite1/BenchmarkSuite1.csproj`

CI
- Se incluye una GitHub Action en `.github/workflows/dotnet.yml` que compila el proyecto en Windows con .NET 8.

Contribuir
- Lee `CONTRIBUTING.md` para normas rápidas.