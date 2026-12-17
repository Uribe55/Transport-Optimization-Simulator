# Procedencia y atribución — Transport-Optimization-Simulator

Esta carpeta es una **copia sanitizada e independiente** preparada el 2026-12-15 a partir del proyecto académico original y actualizada el 2026-12-16 para su publicación como repositorio nuevo bajo la cuenta `Uribe55` (`https://github.com/Uribe55/Transport-Optimization-Simulator`). Se le asignó un **historial Git nuevo e independiente** en la rama `main`, sin heredar el historial `.git` original ni credenciales. El 2026-12-16 se autorizó y ejecutó el primer `git push -u origin main` al repositorio remoto **privado**; la visibilidad pública queda pendiente de autorización expresa del titular. El 2026-12-17 se autorizó actualizar esta documentación para reflejar el cierre de S-01 respecto de la credencial activa y se subió el cambio a `origin/main` sin alterar la visibilidad.

## Origen

| Dato | Valor |
|---|---|
| Repositorio de origen | `https://github.com/Uribe55/Algoritmos_de_Planificacion_Sistemas_Operativos.git` |
| Rama exportada | `integration/portfolio` |
| Commit exportado | `382795a49db263ee0d308b895b562503d9bdabaf` |
| Rama base | `origin/master` |
| Commit base | `bf719414ed481a9e76b136fefa20a08c6795c013` |
| Método de exportación | `git archive integration/portfolio` (solo archivos versionados; sin `.git`, `bin`, `obj`, `packages`, `TestResults`, credenciales ni temporales) |
| Historial nuevo | Rama `main`, iniciada localmente el 2026-12-16 con identidad `Uribe55 <160688488+Uribe55@users.noreply.github.com>`; publicada en el remoto privado `https://github.com/Uribe55/Transport-Optimization-Simulator` el 2026-12-16 (pendiente de autorización para visibilidad pública) |

## Atribución

- **Proyecto académico original:** trabajo de equipo de la Escuela Militar de Ingeniería (Unidad Académica Cochabamba).
- El historial original de `origin/master` conserva la autoría de `Uribe`, `Uribe55`, `cebicheman06` y `galahat177`; esta copia no incluye esos commits. La atribución por commit debe consultarse en el repositorio original.
- Las identidades `Uribe` (`Uribe@DESKTOP-9P6DTM6`) y `Uribe55` (`160688488+Uribe55@users.noreply.github.com`) corresponden a Eric Uribe Pessoa (confirmado el 2026-12-16).
- **Historial nuevo:** su commit inicial fue creado por `Uribe55` e importa la copia sanitizada con la procedencia documentada. No contiene el historial original ni se presenta como historial académico original.
- **Mejoras posteriores asistidas por IA:** los commits de la rama `integration/portfolio` y los ajustes de esta copia son trabajo de recuperación, documentación, correcciones puntuales y pruebas realizado en nombre del titular con asistencia de IA. Se distinguen del código académico original y no se atribuyen a terceros.

## Contenido y mejoras incorporadas

Se conservó el código de transporte (Vogel, Esquina Noroeste, Runge-Kutta), la capa PostgreSQL y la interfaz WinForms. Las mejoras posteriores son:

1. Externalización de credenciales a variables de entorno y configuración de ejemplo.
2. **Esquema original recuperado** del respaldo PostgreSQL original del proyecto (formato PGDMP, no incluido) mediante `pg_restore --schema-only`, sin registros ni credenciales. La reconstrucción provisional anterior se conserva como referencia en `database/reconstruccion_previa.sql`.
3. Datos semilla **ficticios** compatibles con el esquema original y script de verificación `database/verificacion.sql`.
4. Corrección de `D_Asignaciones.Actualizar` (columna de destino), separación de validaciones de origen/destino en `D_Cliente`, corrección de Vogel y de `NavegarListaXij_Demanda`.
5. Actualización compatible de dependencias para eliminar avisos NU1903.
6. Proyecto de pruebas MSTest con **24 pruebas** (19 funcionales/estáticas + 5 de integración con base de datos) y capturas reales de matrices, gráficas y resultados.
7. Script local `scripts/postgres-local.ps1` sin credenciales para iniciar, detener o consultar un clúster local ya inicializado.
8. Correcciones de la revisión manual (2026-12-16): rango amplio de fechas en los `DateTimePicker` de clientes (1753-01-01 a 9998-12-31) para ver y actualizar registros históricos; fecha del reporte formateada como `dd/MM/yyyy` mediante la expresión `=Format(Fields!fecha_clie.Value, "dd/MM/yyyy")` y columna ampliada para evitar cortes de línea, con validación del renderizado real a PDF y Excel desde el RDLC embebido; retiro del botón y mensaje emergente de depuración de la matriz; limpieza lógica de distribuidoras y destinos que conserva las asignaciones y restaura las filas base.

El respaldo binario original **no forma parte** de esta copia ni del repositorio. Los únicos datos incluidos son ficticios.

### Sanitización y adaptación para publicación (2026-12-16)

- Se eliminó del RDLC (`Representacion/Reportes/Rpt_Cliente.rdlc`) una ruta absoluta local de diseño (`<rd:SchemaPath>`) y se reemplazó por la ruta relativa `Representacion\Reportes\DS_Reportes.xsd`; el renderizado real del reporte se volvió a verificar.
- Se adaptaron `README.md`, `database/README.md` y `scripts/postgres-local.ps1` para que la instalación, configuración y ejecución sean reproducibles desde cero y no dependan de rutas internas ni del entorno de revisión local.
- Se actualizó la sección de autoría y procedencia en `README.md` para distinguir la autoría académica original de las mejoras posteriores asistidas por IA.

## Advertencia de seguridad importante (S-01)

El **historial original** del repositorio de origen contiene credenciales PostgreSQL locales embebidas en `Datos/Conexion.cs` (incidente S-01). Esta copia exportada no contiene esos archivos con credenciales y su historial Git nuevo no hereda ese incidente. El 2026-12-17 el titular rotó la contraseña del rol PostgreSQL local asociado a la base `bd_encomiendas` (localhost:5432) del proyecto original, cerró las sesiones previas de administración y verificó la conexión con las credenciales nuevas; por tanto, S-01 queda **cerrado respecto de la credencial activa**: la contraseña antigua está revocada y su permanencia en el historial original es un **antecedente histórico inactivo**, conservado sin reescribir el historial. Ese historial original no se publica ni se presenta como parte de este repositorio.

## Verificación de esta copia

- **Auditoría final de la copia:** 123 archivos; sin `.git` original, `bin`, `obj`, `packages`, `TestResults`, `.vs`, dumps, respaldos, `config/env.local.ps1` ni archivos temporales. Búsqueda de credenciales, tokens, claves privadas, cadenas de conexión reales, correos personales, rutas locales y datos personales: sin hallazgos tras la sanitización descrita. Solo quedan valores ficticios de ejemplo (`localhost`, `usuario_ejemplo`, `cambiar_esta_clave`). Metadatos de las capturas revisados: sin EXIF ni rutas locales.
- **Instalación desde cero en carpeta temporal:** `nuget restore packages.config -PackagesDirectory packages` (33 paquetes oficiales), MSBuild Debug correcto (0 errores; avisos preexistentes CS0169/CS0414) y ejecutable generado en `bin\Debug\WindowsFormsApp1.exe`.
- **Base de datos desde cero:** `createdb`, `database/schema.sql`, `database/seed.sql` y `database/verificacion.sql` ejecutados sin errores en una base temporal nueva; luego se eliminó la base temporal.
- **Pruebas:** **19 superadas y 5 omitidas** sin `PG_REVIEW_TESTS=1`; **24 superadas, 0 fallidas, 0 omitidas** con `PG_REVIEW_TESTS=1` contra la base temporal creada desde cero. La prueba del reporte valida el RDLC embebido y su renderizado real a PDF y Excel: `fecha_clie` aparece como `01/11/2025`, sin hora y en una sola línea.
- **Ejecución:** el ejecutable compilado inicia como proceso sin errores inmediatos (prueba de arranque en carpeta temporal; proceso detenido al finalizar).
- **Exportación original:** la copia se reexportó con `git archive` desde `integration/portfolio` @ `382795a` (122 archivos versionados, 0 diferencias frente al commit). El repositorio original se conserva sin cambios posteriores.
- **Publicación en el remoto privado (2026-12-16):** se ejecutó `git push -u origin main` con autorización expresa del titular. El clon temporal del remoto confirmó `HEAD` y árbol idénticos a los locales, 123 archivos versionados, 6 capturas, documentos clave presentes y ausencia de archivos prohibidos. Todos los commits de la rama tienen autor y committer `Uribe55 <160688488+Uribe55@users.noreply.github.com>` y una única raíz `1e92bf4`. La API pública de GitHub devuelve 404 sin autenticación, coherente con repositorio privado; no se cambió la visibilidad.
- **Actualización documental por cierre de S-01 (2026-12-17):** con autorización expresa del titular se actualizaron `README.md` y este documento para reflejar el cierre de S-01 respecto de la credencial activa y la conservación del historial original como antecedente inactivo; sin cambios en el código, sin reescribir el historial y sin cambiar la visibilidad. El commit se subió a `origin/main` y se verificó la coincidencia entre el remoto y el estado local.
- No se añadió licencia: los derechos pertenecen a los autores originales. Cualquier publicación requiere autorización del titular y de los coautores.
