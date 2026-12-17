-- =============================================================================
-- ESQUEMA RECONSTRUIDO durante el proceso de recuperación del proyecto.
--
-- Este archivo NO es el esquema original: no se encontró ningún script SQL en
-- el repositorio ni en su historial Git. Se reconstruyó a partir de las
-- consultas, entidades y formularios del código fuente (carpetas Datos/,
-- Entidades/ y Representacion/Reportes/).
--
-- Motor: PostgreSQL (probado con PostgreSQL 17).
-- Uso: psql -v ON_ERROR_STOP=1 -f database/schema.sql
-- =============================================================================

BEGIN;

CREATE TABLE IF NOT EXISTS tb_cliente (
    codigo_clie    SERIAL PRIMARY KEY,
    nombre_clie    VARCHAR(100) NOT NULL,
    apat_clie      VARCHAR(100) NOT NULL,
    amat_clie      VARCHAR(100) NOT NULL,
    fecha_clie     DATE NOT NULL,
    peso           NUMERIC(10, 2) NOT NULL,
    cantidad       INTEGER NOT NULL,
    codigo_origen  INTEGER NOT NULL,
    codigo_destino INTEGER NOT NULL,
    activo         BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS tb_distribuidora (
    codigo_dist   SERIAL PRIMARY KEY,
    nom_dist      VARCHAR(100),
    ubicacion     VARCHAR(100),
    codigo_origen INTEGER NOT NULL,
    activo        BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS tb_destino (
    codigo_dest          SERIAL PRIMARY KEY,
    nom_dest             VARCHAR(100) NOT NULL,
    ubicacion            VARCHAR(100),
    codigo_destino_final INTEGER NOT NULL,
    activo               BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS tb_resultados (
    codigo_ejec  SERIAL PRIMARY KEY,
    metodo_vogel TEXT,
    metodo_eno   TEXT
);

CREATE TABLE IF NOT EXISTS tb_asignaciones (
    codigo_asig     SERIAL PRIMARY KEY,
    codigo_ejec     INTEGER NOT NULL REFERENCES tb_resultados (codigo_ejec),
    codigo_dist     INTEGER NOT NULL REFERENCES tb_distribuidora (codigo_dist),
    codigo_dest     INTEGER NOT NULL REFERENCES tb_destino (codigo_dest),
    cantidad        INTEGER NOT NULL,
    costo_unitario  NUMERIC(12, 2) NOT NULL
);

CREATE INDEX IF NOT EXISTS idx_cliente_origen ON tb_cliente (codigo_origen);
CREATE INDEX IF NOT EXISTS idx_cliente_destino ON tb_cliente (codigo_destino);
CREATE INDEX IF NOT EXISTS idx_distribuidora_origen ON tb_distribuidora (codigo_origen);
CREATE INDEX IF NOT EXISTS idx_asignaciones_ejec ON tb_asignaciones (codigo_ejec);

-- -----------------------------------------------------------------------------
-- Función usada por Datos/D_Reportes.cs (reporte RDLC Rpt_Cliente.rdlc).
-- Devuelve las columnas esperadas por el dataset DS_Reportes:
-- codigo_clie, nombre_clie, apat_clie, amat_clie, fecha_clie, peso, cantidad,
-- codigo_origen, nom_origen, ubicacion_origen, codigo_destino, nom_dest,
-- ubicacion_dest.
--
-- Reconstrucción: el cuerpo original no estaba en el repositorio. Criterios
-- adoptados:
--   * Un parámetro NULL o vacío no filtra.
--   * Los filtros de texto usan ILIKE con comodines.
--   * El origen se toma de la distribuidora activa con menor codigo_dist para
--     el codigo_origen del cliente (las filas base "Cochabamba Base",
--     "La Paz Base" y "Tarija Base" creadas por D_Distribuidora).
--   * El destino se une por tb_cliente.codigo_destino = tb_destino.codigo_dest.
-- -----------------------------------------------------------------------------
CREATE OR REPLACE FUNCTION func_reporte_cliente_filtrado(
    p_texto        TEXT,
    p_nom_origen   TEXT,
    p_ubi_origen   TEXT,
    p_nom_destino  TEXT,
    p_ubi_destino  TEXT
)
RETURNS TABLE (
    codigo_clie       INTEGER,
    nombre_clie       TEXT,
    apat_clie         TEXT,
    amat_clie         TEXT,
    fecha_clie        DATE,
    peso              NUMERIC(10, 2),
    cantidad          INTEGER,
    codigo_origen     INTEGER,
    nom_origen        TEXT,
    ubicacion_origen  TEXT,
    codigo_destino    INTEGER,
    nom_dest          TEXT,
    ubicacion_dest    TEXT
)
LANGUAGE sql
STABLE
AS $$
    SELECT
        c.codigo_clie,
        c.nombre_clie::TEXT,
        c.apat_clie::TEXT,
        c.amat_clie::TEXT,
        c.fecha_clie,
        c.peso,
        c.cantidad,
        c.codigo_origen,
        COALESCE(o.nom_dist, '')::TEXT AS nom_origen,
        COALESCE(o.ubicacion, '')::TEXT AS ubicacion_origen,
        c.codigo_destino,
        COALESCE(d.nom_dest, '')::TEXT AS nom_dest,
        COALESCE(d.ubicacion, '')::TEXT AS ubicacion_dest
    FROM tb_cliente c
    LEFT JOIN LATERAL (
        SELECT dist.nom_dist, dist.ubicacion
        FROM tb_distribuidora dist
        WHERE dist.codigo_origen = c.codigo_origen
          AND dist.activo = TRUE
        ORDER BY dist.codigo_dist
        LIMIT 1
    ) o ON TRUE
    LEFT JOIN tb_destino d
        ON d.codigo_dest = c.codigo_destino
       AND d.activo = TRUE
    WHERE c.activo = TRUE
      AND (
            p_texto IS NULL OR p_texto = ''
            OR c.nombre_clie ILIKE '%' || p_texto || '%'
            OR c.apat_clie ILIKE '%' || p_texto || '%'
            OR c.amat_clie ILIKE '%' || p_texto || '%'
            OR c.codigo_clie::TEXT LIKE '%' || p_texto || '%'
          )
      AND (p_nom_origen IS NULL OR p_nom_origen = '' OR o.nom_dist ILIKE '%' || p_nom_origen || '%')
      AND (p_ubi_origen IS NULL OR p_ubi_origen = '' OR o.ubicacion ILIKE '%' || p_ubi_origen || '%')
      AND (p_nom_destino IS NULL OR p_nom_destino = '' OR d.nom_dest ILIKE '%' || p_nom_destino || '%')
      AND (p_ubi_destino IS NULL OR p_ubi_destino = '' OR d.ubicacion ILIKE '%' || p_ubi_destino || '%')
    ORDER BY c.codigo_clie;
$$;

COMMIT;
