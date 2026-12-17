# Transport-Optimization-Simulator

Aplicación de escritorio Windows Forms (.NET Framework 4.7.2, C#) desarrollada como proyecto académico de equipo de la Escuela Militar de Ingeniería (Unidad Académica Cochabamba). Integra dos módulos:

1. **Transporte:** resolución de problemas de transporte de encomiendas mediante los métodos de **Vogel** y **Esquina Noroeste**, con análisis de balanceo oferta/demanda y proyección de oferta y demanda mediante **Runge-Kutta de 4.º orden (RK4)**.
2. **Base de datos:** gestión de clientes, distribuidoras y destinos en PostgreSQL, registro de resultados de asignación y generación de un reporte RDLC filtrado.

> **Procedencia y autoría:** este repositorio es una copia sanitizada e independiente del proyecto académico original. Conserva el código y la autoría académica originales (historial del repositorio de origen: `Uribe`, `Uribe55`, `cebicheman06` y `galahat177`) y documenta por separado las mejoras posteriores de recuperación, corrección y pruebas asistidas por IA en [`PROCEDENCIA_PUBLICACION.md`](PROCEDENCIA_PUBLICACION.md). No incluye el historial Git original, credenciales ni datos reales.

> El nombre del ensamblado (`WindowsFormsApp1`) y el nombre del archivo de solución provienen del proyecto original y se conservaron para no romper la configuración de compilación.

## Requisitos

- Windows con .NET Framework 4.7.2 (o Visual Studio/MSBuild con los *targeting packs* de .NET Framework 4.7.2).
- Visual Studio o MSBuild. En este proyecto se probó con MSBuild 18.14 de Visual Studio 18 Insiders (`C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe`); en otra instalación use `msbuild` desde el *Developer PowerShell* o la ruta de su Visual Studio.
- `nuget.exe` (o la restauración de paquetes de Visual Studio) para restaurar los paquetes declarados en `packages.config`. Si no tiene `nuget.exe`, descárguelo de `https://dist.nuget.org/win-x86-commandline/latest/nuget.exe` en una carpeta temporal o del `PATH`.
- PostgreSQL 17 (u otra versión compatible) para el módulo de base de datos; las herramientas `psql`, `createdb` y `pg_restore` deben estar en el `PATH` (normalmente `C:\Program Files\PostgreSQL\17\bin`).
- Para ejecutar las pruebas: .NET SDK 11 (o compatible) con `dotnet test`.

Paquetes NuGet principales declarados en `packages.config`: `MaterialSkin.2`, `ScottPlot` 5.1.57 (+ `SkiaSharp`), `Npgsql` 7.0.10, `Microsoft.ReportingServices.ReportViewerControl.Winforms` 150.1537.0, `Microsoft.SqlServer.Types` 14.0.314.76 y `OpenTK` 3.1.0.

## Instalación y compilación

```powershell
# 1. Restaurar paquetes NuGet oficiales (crea la carpeta packages/)
nuget restore packages.config -PackagesDirectory packages -Source https://api.nuget.org/v3/index.json

# 2. Compilar (desde Developer PowerShell de Visual Studio, o invocando MSBuild.exe por su ruta)
msbuild WindowsFormsApp1.slnx /t:Build /p:Configuration=Debug /v:minimal
```

El ejecutable se genera en `bin\Debug\WindowsFormsApp1.exe`. La carpeta `packages/` está ignorada por Git y puede regenerarse con el comando anterior. Si su Visual Studio no reconoce `.slnx`, abra `WindowsFormsApp1.csproj` directamente o use una versión actual de MSBuild/Visual Studio.

> **Nota sobre dependencias:** en la Fase 11 se actualizaron `Npgsql` a 7.0.10, `System.Text.Json` a 8.0.6, `System.Text.Encodings.Web` a 8.0.0 y `Microsoft.Bcl.AsyncInterfaces` a 8.0.0 para eliminar los avisos NU1903 de vulnerabilidades conocidas. La restauración y compilación posteriores no muestran avisos NU1903 y las pruebas se ejecutan con normalidad.

## Configuración de la base de datos

El código no contiene credenciales: `Datos/Conexion.cs` lee la configuración de variables de entorno.

| Variable | Valor por omisión | Descripción |
|---|---|---|
| `PGHOST` | `localhost` | Servidor PostgreSQL |
| `PGPORT` | `5432` | Puerto |
| `PGDATABASE` | `bd_encomiendas` | Base de datos |
| `PGUSER` | — (obligatoria) | Usuario |
| `PGPASSWORD` | — (obligatoria) | Contraseña |

```powershell
# Ajustar los valores de ejemplo y cargarlos en la sesión actual
Copy-Item config\env.example.ps1 config\env.local.ps1
notepad config\env.local.ps1
. .\config\env.local.ps1

# Crear la base con el esquema original recuperado y datos ficticios
createdb -h $env:PGHOST -p $env:PGPORT -U $env:PGUSER bd_encomiendas
psql -v ON_ERROR_STOP=1 -h $env:PGHOST -p $env:PGPORT -U $env:PGUSER -d bd_encomiendas -f database\schema.sql
psql -v ON_ERROR_STOP=1 -h $env:PGHOST -p $env:PGPORT -U $env:PGUSER -d bd_encomiendas -f database\seed.sql
psql -v ON_ERROR_STOP=1 -h $env:PGHOST -p $env:PGPORT -U $env:PGUSER -d bd_encomiendas -f database\verificacion.sql
```

`database/schema.sql` reproduce el **esquema original** recuperado del respaldo PostgreSQL original del proyecto (formato PGDMP, no incluido en este repositorio) mediante `pg_restore --schema-only`, sin registros ni credenciales. `database/seed.sql` contiene solo datos ficticios. La reconstrucción provisional anterior se conserva como referencia en `database/reconstruccion_previa.sql`. El script `config/env.example.ps1` solo contiene valores de ejemplo; no versionar `config/env.local.ps1`.

Para pruebas o demostraciones opcionales se puede usar un clúster PostgreSQL aislado en un puerto no estándar. El script `scripts/postgres-local.ps1` permite iniciar, detener o consultar un clúster ya inicializado sin almacenar credenciales y recibe `-Port` y `-DataDir`; no es necesario para una instalación normal. Ver `database/README.md` para el detalle.

## Ejecución

```powershell
# Cargar la configuración local (no versionada) y ejecutar
. .\config\env.local.ps1
.\bin\Debug\WindowsFormsApp1.exe
```

Las DLL nativas de `SqlServerTypes` se copian junto al ejecutable durante la compilación. El módulo de transporte funciona sin conexión a base de datos; los formularios del módulo de base de datos requieren las variables `PGUSER`/`PGPASSWORD` y una base creada con `database/schema.sql`.

## Funcionalidades reales

### Flujo Transporte

1. `UC_Seleccion`: elección del flujo de transporte.
2. `UC_OfertaDemanda`: ingreso de oferta y demanda (incluye proyección con RK4).
3. `UC_MatrizCij`: ingreso de la matriz de costos unitarios.
4. `UC_MatrizXij`: visualización y edición de asignaciones; desde aquí se abre `Fmr_Comparar` para comparar resultados.
5. `UC_Graficas`: gráficas con ScottPlot.
6. `UC_Resultados`: resumen de resultados.

La lógica incluye detección de balanceo (`Lista.EstaBalanceado`, `DiferenciaBalanceo`), construcción de fila/columna ficticia para desbalanceo, `Lista.MetodoVogel`, `Lista.MetodoEsquinaNoroeste` (y variantes `_Ofertas`/`_Demanda`) y el integrador `Runge_Kutta.RK4` para los sistemas lineales de oferta y demanda.

### Flujo Base de datos

- `UC_TablaUsuario` (`D_Cliente`): CRUD de clientes con listado activo.
- `UC_TablaDistribuidora` (`D_Distribuidora`): CRUD de distribuidoras.
- `UC_TablaDestino` (`D_Destino`): CRUD de destinos.
- `UC_ResultadosBD`: consulta de resultados y asignaciones (`D_Asignaciones`, `D_Resultados`).
- `Fmr_Reportes` / `Frmrpt_Cliente` (`D_Reportes`, `DS_Reportes`, `Rpt_Cliente.rdlc`): reporte RDLC basado en la función SQL `func_reporte_cliente_filtrado`, con la fecha del cliente formateada como `dd/MM/yyyy` mediante una expresión sobre el valor (sin hora) y una columna de ancho suficiente para evitar cortes de línea.
- `UC_Resultados` (transporte): se retiró el botón y el mensaje emergente de depuración de la matriz; la vista conserva la comparación de Vogel y Esquina Noroeste.

## Pruebas

Proyecto MSTest independiente en `tests/PruebasUnitarias/` (no se añadió al `.slnx` para no alterar la compilación de la aplicación):

```powershell
dotnet test tests\PruebasUnitarias\PruebasUnitarias.csproj -v minimal

# Incluir las pruebas de integración contra una base local creada con schema.sql y seed.sql
$env:PG_REVIEW_TESTS = "1"
. .\config\env.local.ps1
dotnet test tests\PruebasUnitarias\PruebasUnitarias.csproj -v minimal
```

Cobertura actual:

- `Pila`: estado vacío, orden LIFO y desapilado en pila vacía.
- `Cola`: estado inicial, FIFO de clientes, cola Runge-Kutta con modificación de posición y clonado.
- `Runge_Kutta.RK4`: casos de valores constantes e integración de funciones lineales (invocada por reflexión porque la clase es interna).
- `Lista` (transporte, por reflexión): detección de balanceo, Vogel y Esquina Noroeste en caso balanceado, exceso de oferta y exceso de demanda; verificación de que las asignaciones respetan oferta y demanda.
- `DatosValidacionPruebas` (2): validación de rangos de origen (1-3) y destino (4-6) en `D_Cliente`.
- `BaseDatosPruebas` (2, integración): esquema original (tablas, tipos, restricciones y secuencias) y priorización de la función de reportes.
- `RevisionPruebas` (3 sin base + 3 de integración): los `DateTimePicker` de clientes admiten fechas históricas (rango 1753-01-01 a 9998-12-31) y conservan la fecha asignada; el reporte embebido declara `fecha_clie` como `System.DateTime`, usa la expresión `=Format(Fields!fecha_clie.Value, "dd/MM/yyyy")` y se valida su renderizado real a PDF y Excel sin hora y sin dividir la fecha; `UC_Resultados` no expone el botón ni el mensaje de depuración de matriz; CRUD de distribuidoras y destinos; y limpieza lógica que conserva las asignaciones y restaura las filas base.
- Las 5 pruebas de integración (`BaseDatosPruebas` y las 3 de base de `RevisionPruebas`) solo se ejecutan con `PG_REVIEW_TESTS=1` y las variables `PGHOST`, `PGPORT`, `PGDATABASE`, `PGUSER` y `PGPASSWORD` de una base local creada con `database/schema.sql` y `database/seed.sql`; si faltan, quedan como no concluyentes.

Resultado registrado el 2026-12-16: **24 superadas, 0 fallidas, 0 omitidas** (19 funcionales/estáticas + 5 de base de datos) contra una base local creada desde cero con `schema.sql` y `seed.sql`; sin `PG_REVIEW_TESTS=1` se ejecutan 19 y las 5 de integración quedan como no concluyentes. El 2026-12-15 se habían registrado 16 superadas tras corregir dos defectos demostrables sin cambiar la interfaz: `MetodoVogel` no consideraba la fila ficticia al resolver exceso de demanda (daba costo 370 en lugar de 290 para el caso de prueba) y `NavegarListaXij_Demanda` leía la asignación ficticia de la matriz equivocada.

## Arquitectura

Ver [`docs/ARQUITECTURA.md`](docs/ARQUITECTURA.md). En resumen:

- `Form1.cs` / `Fmr_Principal`: ventana principal (MaterialSkin) con navegación por pila de `UserControl`.
- `UC_*.cs`: pantallas de cada flujo.
- `ListaTransporte.cs`, `RungeKutta.cs`, `Pila.cs`, `Cola.cs`, `Nodo*.cs`: estructuras de datos y lógica de algoritmos.
- `Datos/D_*.cs`: acceso a PostgreSQL con `Npgsql` (consultas parametrizadas).
- `Entidades/E_*.cs`: modelos de cliente, distribuidora, destino, asignación y resultado.
- `Representacion/Reportes/`: reporte RDLC y su dataset.
- `SqlServerTypes/Loader.cs`: carga de los binarios nativos requeridos por `Microsoft.SqlServer.Types`.
- `database/`: esquema original recuperado, datos ficticios, verificación y reconstrucción previa conservada como referencia.
- `scripts/postgres-local.ps1`: utilidad opcional para iniciar, detener o consultar un clúster PostgreSQL local ya inicializado (sin credenciales).

## Seguridad y configuración

- Esta copia no contiene credenciales: `Datos/Conexion.cs` lee la conexión de variables de entorno y solo se incluye `config/env.example.ps1` con valores ficticios. `config/env.local.ps1` está ignorado por Git.
- **S-01 (repositorio original) — cerrado respecto de la credencial activa:** el historial del proyecto académico original (no incluido en este repositorio) conserva, como antecedente, credenciales PostgreSQL locales embebidas en un commit antiguo. El titular rotó la contraseña del rol local asociado al proyecto original, con lo que la credencial antigua quedó revocada y ese antecedente histórico es inactivo; además cerró las sesiones previas de administración y verificó la conexión con las credenciales nuevas. Este repositorio independiente no hereda ese historial ni contiene credenciales. El historial original no se reescribió; ver `PROCEDENCIA_PUBLICACION.md`.

## Limitaciones conocidas

- `database/schema.sql` reproduce el esquema y la función originales recuperados del respaldo del proyecto; las adaptaciones son solo de presentación (se documentan en `database/README.md`). El respaldo original con datos históricos no se versiona.
- En el esquema original las columnas `activo` son nulables y la función de reportes no filtra `activo` en distribuidoras ni destinos; se conserva el comportamiento original.
- En la recuperación posterior se corrigieron `D_Asignaciones.Actualizar` (ahora valida `tb_destino.codigo_dest` en lugar de la columna inexistente `codigo_destino`) y la validación de `D_Cliente` (origen 1-3 y destino 4-6 por separado, coherente con los combos fijos). Ambos casos se verificaron contra PostgreSQL 17 local temporal con datos ficticios.
- Los combos de origen/destino siguen fijos en el código (1-3 y 4-6); no se agregó gestión dinámica de esas listas.
- Los `DateTimePicker` de clientes usan el rango 1753-01-01 a 9998-12-31 para permitir registros históricos; las fechas de `database/seed.sql` no se modificaron.
- La limpieza de distribuidoras y destinos (`LimpiarTabla`) es lógica para conservar las asignaciones y respetar las claves foráneas: las filas de usuario quedan inactivas y las bases activas. Como la función original no filtra `activo` en esas dos tablas, un registro desactivado aún puede resolver nombres en el reporte.
- La lógica de transporte está acoplada a controles WinForms (MaterialSkin); no se refactorizó para no alterar el comportamiento.
- El código original tiene 40 bloques `catch` y métodos duplicados en `Form1`; no se limpiaron en esta recuperación.
- No se añadió licencia: los derechos pertenecen a los autores originales.

## Capturas

![Formulario de envío de la aplicación](docs/screenshots/menu_principal.png)

*Captura real tomada el 2026-12-15 ejecutando `bin\Debug\WindowsFormsApp1.exe` contra una base PostgreSQL local temporal con los datos semilla ficticios. Muestra la pantalla de registro de envío.*

![Matriz de costos Cij](docs/screenshots/matriz_cij.png)

*Matriz Cij completada con costos ficticios (4, 8, 9 / 7, 5, 6 / 3, 2, 5) en la aplicación en ejecución.*

![Matriz Xij y proyección con Runge-Kutta](docs/screenshots/matriz_xij.png)

*Matriz Xij tras pulsar **Generar**: valores de oferta y demanda proyectados con RK4.*

![Gráficas de proyección](docs/screenshots/graficas_rk4.png)

*Gráficas de ScottPlot para Cochabamba (oferta) y Santa Cruz (demanda) generadas en la vista de Gráficas.*

![Resultados de transporte](docs/screenshots/resultados_transporte.png)

*Resultados de Vogel y Esquina Noroeste con la comparación de costo total (Z = 450 en el caso mostrado).*

![Clientes en base de datos](docs/screenshots/tabla_clientes.png)

*Módulo de base de datos contra PostgreSQL 17 local temporal con los clientes ficticios de `database/seed.sql`.*

## Autoría y procedencia

- **Proyecto académico original:** trabajo de equipo de la Escuela Militar de Ingeniería (Unidad Académica Cochabamba). En el repositorio de origen, el historial de `origin/master` conserva la autoría de `Uribe`, `Uribe55`, `cebicheman06` y `galahat177`; las identidades `Uribe` y `Uribe55` corresponden a Eric Uribe Pessoa. La atribución por commit debe consultarse en el repositorio original.
- **Historial de este repositorio:** fue iniciado de forma independiente por `Uribe55` a partir de la copia sanitizada de la rama `integration/portfolio` (commit original `382795a`). No incluye el historial Git original.
- **Mejoras posteriores asistidas por IA:** la externalización de credenciales, la recuperación del esquema original sin datos, los datos semilla ficticios, las correcciones puntuales de lógica y reporte, la actualización de dependencias, las pruebas, las capturas y la documentación fueron realizadas como trabajo de recuperación y portafolio en nombre del titular con asistencia de IA. No se atribuyen a terceros ni se presentan como código académico original. El detalle está en [`PROCEDENCIA_PUBLICACION.md`](PROCEDENCIA_PUBLICACION.md).
