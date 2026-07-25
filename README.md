# Calculadora UNIMEX — .NET MAUI + API

La solución conserva el aspecto azul/neón, el login, el registro, el servicio que
devuelve una imagen aleatoria de un coche (Pexels) y ahora incluye también la
**calculadora de calificaciones** (portada del proyecto MVC `calculadora-pablom`)
como una pantalla nativa más de la app.

## Arquitectura

- `CalculadoraUnimex.App`: app .NET MAUI para Android y Windows.
  - `MainPage`: login.
  - `RegisterPage`: registro.
  - `CarPage`: imagen aleatoria de un coche (Pexels), con botón para continuar.
  - `CalculatorPage`: calculadora de calificaciones (5 materias, parcial 40% +
    examen 60%, cálculo de lo que necesitas en el examen, promedio general,
    recomendación y guardado automático en la base de datos).
- `CalculadoraUnimex.Api`: API ASP.NET Core que se conecta a SQL Server usando
  la cadena integrada de Windows.
  - `AuthController`: login/registro.
  - `CarController` + `PexelsService`: consume la API de Pexels
    (`api.pexels.com`) para traer una foto aleatoria de un coche.
  - `CalificacionesController`: guarda y recupera las calificaciones de cada
    alumno (identificado por su correo) en la tabla `Calificaciones`.
- `Database`: script de tabla y procedimientos almacenados, incluida la tabla
  `Calificaciones`.

Android no puede conectarse directamente a `MSI\SQLEXPRESS` con
`Integrated Security=True`; por eso la API debe ejecutarse en la PC donde está
SQL Server, y la app (login + Pexels + calculadora) solo funciona mientras esa
API esté corriendo y accesible en la red.

## Preparación

1. Abre SQL Server Management Studio y ejecuta
   `Database/CrearBaseYStoredProcedures.sql` sobre `CalculadoraLoginDB` (crea
   `Usuarios` y `Calificaciones`, y los procedimientos de login/registro).
2. Comprueba la cadena de conexión en `CalculadoraUnimex.Api/appsettings.json`
   y la API Key de Pexels (`Pexels:ApiKey`) — ya viene configurada, pero puedes
   generar la tuya en https://www.pexels.com/api/ si lo prefieres.
3. Abre una terminal en `CalculadoraUnimex.Api` y ejecuta:
   ```powershell
   dotnet restore
   dotnet run
   ```
   Debe escuchar en `http://0.0.0.0:5098`.
4. Abre otra terminal en `CalculadoraUnimex.App` y ejecuta:
   ```powershell
   dotnet workload restore
   dotnet build -f net10.0-android
   ```
5. Inicia el emulador desde VS Code con la extensión .NET MAUI o compila desde
   Visual Studio.

## Generar el APK para instalar en tu teléfono

Estos pasos se ejecutan en **tu PC** (no aquí en el chat, que no tiene el SDK
de Android/.NET MAUI instalado ni acceso a internet para descargarlo):

1. En `CalculadoraUnimex.App/Services/ApiService.cs`, revisa/actualiza la IP
   `10.12.98.55` por la IPv4 actual de tu PC en la red Wi-Fi (`ipconfig` en
   CMD). El teléfono y la PC deben estar en la misma red, y el puerto 5098
   debe estar permitido en el Firewall de Windows.
2. Deja la API (`CalculadoraUnimex.Api`) corriendo con `dotnet run`.
3. Desde una terminal en `CalculadoraUnimex.App`, genera el APK (listo para
   pruebas/instalación manual):
   ```powershell
   dotnet publish -f net10.0-android -c Release
   ```
   El APK queda en:
   ```
   CalculadoraUnimex.App/bin/Release/net10.0-android/publish/
   ```
4. Copia ese `.apk` a tu teléfono (por USB, correo, Drive, etc.) e instálalo
   manualmente (activa "Instalar apps de orígenes desconocidos" si Android lo
   pide), o conecta el teléfono por USB con la depuración activada y despliega
   directo desde Visual Studio (botón ▶ con tu dispositivo seleccionado) o con
   `adb install ruta\al\archivo.apk`.

## Instalaciones recomendadas (en tu PC, no en este chat)

- .NET 10 SDK.
- Visual Studio 2022 (o VS Code con la extensión **.NET MAUI**, **C# Dev
  Kit** y **C#**).
- Android SDK, Android Emulator y JDK (vía Visual Studio Installer o Android
  Studio).
- Workload: `dotnet workload install maui-android`.
- SQL Server Express y SQL Server Management Studio.

## Observación de seguridad

Se mantuvo el campo `Password` para compatibilidad con la base existente. Para
producción debe almacenarse un hash seguro, nunca la contraseña en texto
plano.
