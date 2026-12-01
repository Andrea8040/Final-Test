# Automatización de SauceDemo con C# y .NET

Suite de pruebas UI automatizadas para [SauceDemo](https://www.saucedemo.com/) con C#, .NET 10, NUnit y Selenium WebDriver.

## Casos cubiertos

- **UC-1 — Contraseña vacía:** escribe usuario y contraseña, limpia el campo de contraseña, envía el formulario y valida que el mensaje contenga `Password is required`. Se ejecuta con distintos nombres de usuario mediante casos de prueba parametrizados.
- **UC-2 — Inicio de sesión válido:** inicia sesión como usuario estándar y verifica el menú hamburguesa, la etiqueta `Swag Labs`, el carrito, el selector de ordenamiento y los productos.
- **UC-3 — Agregar producto al carrito:** inicia sesión, abre los detalles de productos de prueba, los agrega y verifica que el contador del carrito muestre `1`.

## Estructura

```text
FinalTestEpam/
├── Pages/
│   ├── InventoryPage.cs
│   ├── LoginPage.cs
│   ├── PageObject.cs
│   └── ProductDetailsPage.cs
├── Support/
│   ├── BrowserFactory.cs
│   └── TestLogger.cs
├── Tests/
│   ├── LoginTests.cs
│   ├── SauceDemoTestBase.cs
│   └── ShoppingCartTests.cs
└── FinalTestEpam.csproj
```

Los page objects aíslan los selectores y las interacciones con la página; las pruebas y sus datos están en `Tests`. NUnit ejecuta hasta dos casos en paralelo, y cada prueba crea y cierra su propia sesión de Chrome para evitar compartir estado entre pruebas.

## Requisitos

- .NET SDK 10
- Google Chrome instalado
- Acceso a Internet durante la primera ejecución para restaurar paquetes y permitir que Selenium Manager resuelva el controlador del navegador
-   Desde Windows, usar PowerShell o el terminal integrado de VS Code.

## Ejecutar

Desde la raíz del repositorio:

```powershell
dotnet test .\FinalTestEpam\FinalTestEpam.csproj
```

Para ejecutar con una ventana visible:

```powershell
$env:SAUCEDEMO_HEADLESS = "false"
dotnet test .\FinalTestEpam\FinalTestEpam.csproj
```


La ejecución headless está activada por defecto. Los mensajes con hora UTC, nombre de prueba y acciones se escriben en la salida de progreso de NUnit.

## Datos de acceso

Por defecto, las pruebas usan el usuario estándar público de SauceDemo (`standard_user` / `secret_sauce`). Se pueden sustituir con variables de entorno:

```powershell
$env:SAUCEDEMO_USERNAME = "standard_user"
$env:SAUCEDEMO_PASSWORD = "secret_sauce"
dotnet test .\FinalTestEpam\FinalTestEpam.csproj
```
## Casos de prueba

### UC-1: Login con username y password vacio

- Abre la pagina principal de SauceDemo.
- Ingresa el usuario `standard_user`.
- Deja el campo password vacio.
- Hace clic en Login.
- Verifica que se muestre el mensaje `Password is required`.

### UC-2: Login con credenciales validas

- Inicia sesion con `standard_user` y `secret_sauce`.
- Verifica que el menu hamburguesa sea visible.
- Verifica que el texto del logo sea `Swag Labs`.
- Verifica que el icono del carrito sea visible.
- Verifica que el selector de ordenamiento este visible.
- Verifica que se carguen los productos del inventario.

### UC-3: Agregar un producto al carrito

- Inicia sesion con credenciales validas.
- Abre el detalle del primer producto.
- Hace clic en el boton Add to cart.
- Verifica que el badge del carrito muestre la cantidad `1`.


