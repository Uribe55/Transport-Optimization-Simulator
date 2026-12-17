# Arquitectura

Aplicación Windows Forms en C# (.NET Framework 4.7.2) con dos flujos funcionales independientes (Transporte y Base de datos) dentro de una ventana principal común.

## Capas y carpetas

| Capa | Archivos | Responsabilidad |
|---|---|---|
| Presentación | `Program.cs`, `Form1.cs` (`Fmr_Principal`), `UC_*.cs`, `Fmr_Comparar.cs`, `Representacion/Reportes/Fmr_Reportes.cs`, `Frmrpt_Cliente.cs` | Interfaz WinForms + MaterialSkin; navegación por pila de `UserControl`; gráficas ScottPlot; visor RDLC. |
| Lógica / estructuras | `ListaTransporte.cs`, `NodoLista.cs`, `RungeKutta.cs`, `Pila.cs`, `Cola.cs`, `NodoPila.cs`, `NodoCliente.cs`, `NodoRungeKutta.cs`, `DatosGlobales.cs` | Métodos de transporte, balanceo, integración RK4 y estructuras enlazadas usadas por la navegación y los datos. |
| Acceso a datos | `Datos/Conexion.cs`, `Datos/D_Cliente.cs`, `D_Asignaciones.cs`, `D_Destino.cs`, `D_Distribuidora.cs`, `D_Reportes.cs`, `D_Resultados.cs` | Conexión Npgsql configurada por variables de entorno y operaciones CRUD/consultas con parámetros. |
| Modelo | `Entidades/E_Cliente.cs`, `E_Distribuidora.cs`, `E_Destino.cs`, `E_Asignaciones.cs`, `E_Resultado.cs` | Objetos de transferencia simples con propiedades públicas. |
| Reportes | `Representacion/Reportes/DS_Reportes.xsd`, `Rpt_Cliente.rdlc`, `DS_Reportes.Designer.cs` | Dataset y definición del reporte de clientes filtrado. |
| Recursos nativos | `SqlServerTypes/Loader.cs`, DLL en `packages/Microsoft.SqlServer.Types.../nativeBinaries` | Carga de `msvcr120.dll` y `SqlServerSpatial140.dll` (x86/x64) copiadas al directorio de salida mediante `<Link>` en el `.csproj`. |
| Base de datos | `database/schema.sql`, `database/seed.sql` | Esquema PostgreSQL original recuperado y datos semilla ficticios. |

## Navegación

`Fmr_Principal` mantiene una pila (`Pila`) de códigos de pantalla. Un método fábrica traduce cada código a un `UserControl`:

- Flujo Transporte: `UC_Seleccion` → `UC_OfertaDemanda` → `UC_MatrizCij` → `UC_MatrizXij` → `UC_Graficas` / `UC_Resultados`.
- Flujo Base de datos: `UC_TablaUsuario`, `UC_TablaDistribuidora`, `UC_TablaDestino`, `UC_ResultadosBD`.

`UC_MatrizXij` puede abrir `Fmr_Comparar` para contrastar resultados de los métodos. `UC_ResultadosBD` abre `Fmr_Reportes`, que a su vez muestra `Frmrpt_Cliente` con `Rpt_Cliente.rdlc`.

## Flujo de datos — módulo Base de datos

1. `Conexion.getInstancia().CrearConexion()` construye la cadena a partir de `PGHOST`, `PGPORT`, `PGDATABASE`, `PGUSER`, `PGPASSWORD`. Si faltan usuario o contraseña lanza `InvalidOperationException` con instrucciones.
2. Las clases `D_*` abren la conexión por uso (`using`), ejecutan SQL con parámetros (`@...`) y devuelven `DataTable` o mensajes de estado.
3. Tablas usadas: `tb_cliente`, `tb_distribuidora`, `tb_destino`, `tb_resultados`, `tb_asignaciones`.
4. El reporte llama a `func_reporte_cliente_filtrado(ctexto, p_nom_origen, p_ubi_origen, p_nom_dest, p_ubi_dest)` y enlaza el resultado al dataset `DS_Reportes` (`Listado_clie`); `fecha_clie` se declara como `System.DateTime` y se formatea con la expresión `=Format(Fields!fecha_clie.Value, "dd/MM/yyyy")`, con ancho de columna suficiente para mostrarla en una línea.

### Correspondencia con el esquema original recuperado

| Entidad | Tabla | Campos principales |
|---|---|---|
| `E_Cliente` | `tb_cliente` | `codigo_clie` (PK), nombres, `fecha_clie`, `peso`, `cantidad`, `codigo_origen`, `codigo_destino`, `activo` |
| `E_Distribuidora` | `tb_distribuidora` | `codigo_dist` (PK), `nom_dist`, `ubicacion`, `codigo_origen`, `activo` |
| `E_Destino` | `tb_destino` | `codigo_dest` (PK), `nom_dest`, `ubicacion`, `codigo_destino_final`, `activo` |
| `E_Resultado` | `tb_resultados` | `codigo_ejec` (PK), `metodo_vogel`, `metodo_eno` |
| `E_Asignaciones` | `tb_asignaciones` | `codigo_asig` (PK), FK a resultado, distribuidora y destino, `cantidad`, `costo_unitario` |

El detalle del esquema original, sus adaptaciones y limitaciones está en [`database/README.md`](../database/README.md).

## Algoritmos de transporte

- **Balanceo:** `Lista.EstaBalanceado()` compara oferta y demanda totales; `DiferenciaBalanceo()` calcula la diferencia y `ConstruirDesbalanceoOfertas` / `ConstruirDesbalanceoDemanda` agregan la fila o columna ficticia.
- **Vogel:** `Lista.MetodoVogel(filas, columnas, tipo)` calcula penalizaciones por fila/columna y asigna iterativamente.
- **Esquina Noroeste:** `Lista.MetodoEsquinaNoroeste` y sus variantes para oferta/demanda.
- **Proyección RK4:** `Runge_Kutta.RK4(a, b, y0D, y0O, N, alpha, beta, gamma, delta)` integra el sistema lineal `O' = -alpha·O + beta·t`, `D' = gamma·t - delta·D` y devuelve dos colas (`Cola`) con valores enteros redondeados usados como oferta/demanda proyectadas.

La navegación de `Lista` depende de controles MaterialSkin (recibe `MaterialListBox`, `MaterialLabel`), pero los métodos de cálculo (`EstaBalanceado`, `DiferenciaBalanceo`, `ConstruirDesbalanceoOfertas`/`Demanda`, `MetodoVogel`, `MetodoEsquinaNoroeste` y variantes) son independientes de la interfaz y se prueban por reflexión. En la validación de 2026-12-15 se corrigió un defecto de `MetodoVogel` en el caso de exceso de demanda: la búsqueda dentro de la columna con mayor penalización recorría solo las filas de costo originales (`i < filas`) y omitía la fila ficticia; ahora recorre `filasBalance`. También se corrigió `NavegarListaXij_Demanda`, que leía la asignación ficticia desde `nodosOferta` en lugar de `nodosDemanda`.

## Pruebas

`tests/PruebasUnitarias/PruebasUnitarias.csproj` referencia el proyecto principal y usa MSTest. Se ejecuta con `dotnet test` sin agregarlo al `.slnx` original.

## Decisiones de recuperación

- Se mantuvieron el namespace, el nombre del ensamblado y la estructura originales.
- En `WindowsFormsApp1.csproj` se eliminó el `HintPath` absoluto a `System.dll` (se resuelve por *targeting pack*) y se enlazaron los binarios nativos de `Microsoft.SqlServer.Types` desde `packages/` para que la compilación sea reproducible tras `nuget restore`.
- Los scripts SQL corresponden al esquema original recuperado del respaldo (solo estructura) y a datos semilla ficticios; la reconstrucción provisional anterior se conserva como referencia.
- Correcciones de la revisión manual (2026-12-16): rango amplio de fechas en los `DateTimePicker` de clientes (1753-01-01 a 9998-12-31), formato `dd/MM/yyyy` aplicado en la expresión de `fecha_clie` del RDLC (validado en el renderizado real a PDF/Excel sin hora y sin cortes de línea), retiro del botón/mensaje de depuración de matriz y limpieza lógica de distribuidoras/destinos que conserva las asignaciones.
