# Base de datos — esquema original recuperado

> **Estado (2026-12-16):** el esquema de este directorio ya **no es una
> reconstrucción**. Se extrajo del respaldo PostgreSQL original del proyecto
> (formato CUSTOM/PGDMP, base `bd_encomiendas`, PostgreSQL 17.11, no incluido
> en este repositorio) con `pg_restore --schema-only`, sin registros,
> propietarios ni credenciales. La reconstrucción provisional anterior se
> conserva como referencia en `reconstruccion_previa.sql` y **no debe usarse
> para crear bases**.

## Contenido

| Archivo | Descripción |
|---|---|
| `schema.sql` | Esquema original: 5 tablas, 5 secuencias, PK/FK y la función `func_reporte_cliente_filtrado`. |
| `seed.sql` | Datos **ficticios** compatibles: filas base (orígenes 1–3, destinos 4–6) y filas de usuario para probar la priorización de reportes. |
| `verificacion.sql` | Comprueba tablas, tipos, restricciones, secuencias y el comportamiento de la función de reportes. Se ejecuta en una transacción que se revierte. |
| `reconstruccion_previa.sql` | Reconstrucción provisional basada en el código, conservada solo como referencia histórica. |

## Requisitos

- PostgreSQL 17 (probado con 17.11). `psql`, `createdb` y `pg_restore` deben
  estar en el `PATH` (normalmente se instalan en
  `C:\Program Files\PostgreSQL\17\bin`).
- Una base **vacía**: `schema.sql` no es idempotente, igual que el esquema
  original.

## Creación de una base local

```powershell
# 1. Crear una base vacía (usuario local de ejemplo)
createdb -h localhost -p 5432 -U postgres bd_encomiendas

# 2. Crear el esquema original
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d bd_encomiendas -f database\schema.sql

# 3. Cargar datos ficticios
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d bd_encomiendas -f database\seed.sql

# 4. Verificar esquema y función de reportes
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d bd_encomiendas -f database\verificacion.sql
```

## Uso opcional de un clúster aislado

Para pruebas o demostraciones puede usarse un clúster PostgreSQL propio,
fuera del repositorio y en un puerto no estándar, creado previamente con
`initdb` y con su propio usuario/base. El script `scripts/postgres-local.ps1`
solo inicia, detiene o consulta el estado del clúster; no almacena
credenciales y acepta `-Port` y `-DataDir`:

```powershell
# Iniciar / detener / consultar un clúster local ya inicializado
.\scripts\postgres-local.ps1 -Action start -Port 55436 -DataDir "$env:TEMP\bd_encomiendas_local\data"
.\scripts\postgres-local.ps1 -Action stop  -Port 55436 -DataDir "$env:TEMP\bd_encomiendas_local\data"
.\scripts\postgres-local.ps1 -Action status -Port 55436 -DataDir "$env:TEMP\bd_encomiendas_local\data"
```

Para una instalación normal no es necesario: use su servidor PostgreSQL local
y cree la base con el procedimiento anterior.

## Configuración de la aplicación

`Datos/Conexion.cs` lee la conexión de variables de entorno:

| Variable | Valor por omisión | Descripción |
|---|---|---|
| `PGHOST` | `localhost` | Servidor |
| `PGPORT` | `5432` | Puerto |
| `PGDATABASE` | `bd_encomiendas` | Base de datos |
| `PGUSER` | — (obligatoria) | Usuario |
| `PGPASSWORD` | — (obligatoria) | Contraseña |

```powershell
Copy-Item config\env.example.ps1 config\env.local.ps1
notepad config\env.local.ps1
. .\config\env.local.ps1     # configuración local (no versionada)
```

## Tablas y reglas del esquema original

| Tabla | Columnas principales |
|---|---|
| `tb_cliente` | `codigo_clie` (serial, PK), datos personales, `fecha_clie`, `peso`, `cantidad`, `codigo_origen`, `codigo_destino`, `activo` |
| `tb_distribuidora` | `codigo_dist` (serial, PK), `nom_dist`, `ubicacion`, `codigo_origen`, `activo` |
| `tb_destino` | `codigo_dest` (serial, PK), `nom_dest`, `ubicacion`, `codigo_destino_final`, `activo` |
| `tb_resultados` | `codigo_ejec` (serial, PK), `metodo_vogel`, `metodo_eno`, `activo` |
| `tb_asignaciones` | `codigo_asig` (serial, PK), `codigo_ejec`/`codigo_dist`/`codigo_dest` (FK), `cantidad`, `costo_unitario` |

Reglas que el esquema y la función imponen:

- `tb_cliente.codigo_destino` guarda el **código de destino final** (4 Santa
  Cruz, 5 Sucre, 6 Oruro), no la PK de `tb_destino`. La función une por
  `tb_destino.codigo_destino_final`.
- `tb_cliente.codigo_origen` no es FK: el programa fija los orígenes 1–3.
- `tb_resultados` incluye `activo boolean DEFAULT true`, columna que la
  reconstrucción anterior había omitido.
- La función prioriza distribuidoras cuyo nombre **no** contiene «Base» y
  destinos con `codigo_dest > 6`; si no existen, usa las filas base.
- Los filtros de la función son opcionales: `NULL` o cadena vacía no filtran.

## Diferencias frente a la reconstrucción previa

| Elemento | Reconstrucción previa | Esquema original |
|---|---|---|
| `tb_resultados.activo` | No existía | `boolean DEFAULT true` |
| `tb_resultados.metodo_vogel` / `metodo_eno` | `TEXT` | `varchar(200)` |
| `tb_asignaciones.costo_unitario` | `numeric(12,2)` | `numeric(10,2)` |
| `tb_distribuidora.nom_dist` / `ubicacion` | Nulables | `NOT NULL` |
| `tb_destino.ubicacion` | Nulable | `NOT NULL` |
| Columnas `activo` | `NOT NULL DEFAULT true` | `DEFAULT true` (nulables) |
| Índices adicionales (`idx_*`) | Cuatro índices | No existen |
| Función de reportes | `LANGUAGE sql`, unión por `codigo_dest` | `LANGUAGE plpgsql`, unión por `codigo_destino_final`, priorización explícita |
| Nombres de parámetros | `p_texto`, `p_nom_destino`, … | `ctexto`, `p_nom_dest`, … |

## Limitaciones conocidas

- El respaldo original contiene datos históricos de la base `bd_encomiendas`;
  **no se versiona** en el repositorio. Solo se extrajo el esquema.
- Las columnas `activo` son nulables en el esquema original; la aplicación
  siempre escribe `true` o `false`, pero un `NULL` no se contabiliza como
  inactivo.
- La función original no filtra `activo` en `tb_distribuidora` ni en
  `tb_destino`; se conserva ese comportamiento.
- La limpieza (`LimpiarTabla`) de distribuidoras y destinos es lógica para
  conservar `tb_asignaciones` y respetar las claves foráneas: las filas de
  usuario quedan con `activo = false` y las filas base se restauran activas.
  Por la limitación anterior, un registro desactivado aún puede resolver
  nombres en el reporte.
- `tb_cliente` no tiene FK hacia `tb_destino` porque `codigo_destino` apunta al
  código final. La integridad de ese valor la valida el programa (4–6).
- No se incluyen usuarios, contraseñas ni datos reales.
