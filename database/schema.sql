-- =============================================================================
-- ESQUEMA ORIGINAL RECUPERADO — Sistema de transporte de encomiendas
--
-- Origen: respaldo PostgreSQL en formato CUSTOM (PGDMP) conservado como
-- `Originales/Backcup_encomiendas.sql`. Pese a la extensión `.sql`, el archivo
-- es binario y no debe importarse con `psql`.
--
-- El esquema se extrajo en modo solo lectura, sin registros ni propietarios:
--
--   pg_restore --schema-only --no-owner --no-privileges --no-tablespaces \
--              -f esquema.sql Originales/Backcup_encomiendas.sql
--
-- Metadatos del respaldo: base `bd_encomiendas`, PostgreSQL 17.11, 43 entradas
-- de catálogo. No se extrajeron filas, usuarios, contraseñas ni datos de
-- clientes.
--
-- Este archivo reproduce tablas, secuencias, valores por defecto, restricciones
-- y la función de reportes tal como aparecen en el respaldo. Las únicas
-- adaptaciones son de presentación:
--   * se agrupan las definiciones y se añaden comentarios;
--   * se omiten las instrucciones de entorno (`SET`, `\restrict`) y la
--     propiedad de los objetos (`Owner`), que dependen del servidor;
--   * se conserva el orden lógico tablas → secuencias → restricciones →
--     función, en lugar del orden interno del volcado.
--
-- La reconstrucción provisional anterior se conserva como referencia en
-- `database/reconstruccion_previa.sql` y no debe usarse para crear bases.
--
-- Requiere una base vacía. Uso:
--   psql -v ON_ERROR_STOP=1 -d <base> -f database/schema.sql
-- =============================================================================

BEGIN;

-- -----------------------------------------------------------------------------
-- Tablas
--
-- `tb_cliente.codigo_destino` no es una clave foránea: almacena el código de
-- destino final (4 Santa Cruz, 5 Sucre, 6 Oruro). La relación real se resuelve
-- con `tb_destino.codigo_destino_final`, tal como hace la función de reportes.
-- `tb_cliente.codigo_origen` tampoco es FK: el programa fija los orígenes 1–3
-- (Cochabamba, La Paz, Tarija) y no existe una tabla de orígenes.
-- -----------------------------------------------------------------------------

CREATE TABLE public.tb_cliente (
    codigo_clie integer NOT NULL,
    nombre_clie character varying(100) NOT NULL,
    apat_clie character varying(100) NOT NULL,
    amat_clie character varying(100) NOT NULL,
    fecha_clie date NOT NULL,
    peso numeric(10,2) NOT NULL,
    cantidad integer NOT NULL,
    codigo_origen integer NOT NULL,
    codigo_destino integer NOT NULL,
    activo boolean DEFAULT true
);

CREATE TABLE public.tb_distribuidora (
    codigo_dist integer NOT NULL,
    nom_dist character varying(100) NOT NULL,
    ubicacion character varying(100) NOT NULL,
    codigo_origen integer NOT NULL,
    activo boolean DEFAULT true
);

CREATE TABLE public.tb_destino (
    codigo_dest integer NOT NULL,
    nom_dest character varying(100) NOT NULL,
    ubicacion character varying(100) NOT NULL,
    activo boolean DEFAULT true,
    codigo_destino_final integer NOT NULL
);

CREATE TABLE public.tb_resultados (
    codigo_ejec integer NOT NULL,
    metodo_vogel character varying(200),
    metodo_eno character varying(200),
    activo boolean DEFAULT true
);

CREATE TABLE public.tb_asignaciones (
    codigo_asig integer NOT NULL,
    codigo_ejec integer NOT NULL,
    codigo_dist integer NOT NULL,
    codigo_dest integer NOT NULL,
    cantidad integer NOT NULL,
    costo_unitario numeric(10,2) NOT NULL
);

-- -----------------------------------------------------------------------------
-- Secuencias y valores por defecto
-- -----------------------------------------------------------------------------

CREATE SEQUENCE public.tb_cliente_codigo_clie_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

CREATE SEQUENCE public.tb_distribuidora_codigo_dist_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

CREATE SEQUENCE public.tb_destino_codigo_dest_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

CREATE SEQUENCE public.tb_resultados_codigo_ejec_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

CREATE SEQUENCE public.tb_asignaciones_codigo_asig_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

ALTER SEQUENCE public.tb_cliente_codigo_clie_seq OWNED BY public.tb_cliente.codigo_clie;
ALTER SEQUENCE public.tb_distribuidora_codigo_dist_seq OWNED BY public.tb_distribuidora.codigo_dist;
ALTER SEQUENCE public.tb_destino_codigo_dest_seq OWNED BY public.tb_destino.codigo_dest;
ALTER SEQUENCE public.tb_resultados_codigo_ejec_seq OWNED BY public.tb_resultados.codigo_ejec;
ALTER SEQUENCE public.tb_asignaciones_codigo_asig_seq OWNED BY public.tb_asignaciones.codigo_asig;

ALTER TABLE ONLY public.tb_cliente
    ALTER COLUMN codigo_clie SET DEFAULT nextval('public.tb_cliente_codigo_clie_seq'::regclass);

ALTER TABLE ONLY public.tb_distribuidora
    ALTER COLUMN codigo_dist SET DEFAULT nextval('public.tb_distribuidora_codigo_dist_seq'::regclass);

ALTER TABLE ONLY public.tb_destino
    ALTER COLUMN codigo_dest SET DEFAULT nextval('public.tb_destino_codigo_dest_seq'::regclass);

ALTER TABLE ONLY public.tb_resultados
    ALTER COLUMN codigo_ejec SET DEFAULT nextval('public.tb_resultados_codigo_ejec_seq'::regclass);

ALTER TABLE ONLY public.tb_asignaciones
    ALTER COLUMN codigo_asig SET DEFAULT nextval('public.tb_asignaciones_codigo_asig_seq'::regclass);

-- -----------------------------------------------------------------------------
-- Claves primarias y foráneas
-- -----------------------------------------------------------------------------

ALTER TABLE ONLY public.tb_cliente
    ADD CONSTRAINT tb_cliente_pkey PRIMARY KEY (codigo_clie);

ALTER TABLE ONLY public.tb_distribuidora
    ADD CONSTRAINT tb_distribuidora_pkey PRIMARY KEY (codigo_dist);

ALTER TABLE ONLY public.tb_destino
    ADD CONSTRAINT tb_destino_pkey PRIMARY KEY (codigo_dest);

ALTER TABLE ONLY public.tb_resultados
    ADD CONSTRAINT tb_resultados_pkey PRIMARY KEY (codigo_ejec);

ALTER TABLE ONLY public.tb_asignaciones
    ADD CONSTRAINT tb_asignaciones_pkey PRIMARY KEY (codigo_asig);

ALTER TABLE ONLY public.tb_asignaciones
    ADD CONSTRAINT tb_asignaciones_codigo_dest_fkey
    FOREIGN KEY (codigo_dest) REFERENCES public.tb_destino(codigo_dest);

ALTER TABLE ONLY public.tb_asignaciones
    ADD CONSTRAINT tb_asignaciones_codigo_dist_fkey
    FOREIGN KEY (codigo_dist) REFERENCES public.tb_distribuidora(codigo_dist);

ALTER TABLE ONLY public.tb_asignaciones
    ADD CONSTRAINT tb_asignaciones_codigo_ejec_fkey
    FOREIGN KEY (codigo_ejec) REFERENCES public.tb_resultados(codigo_ejec);

-- -----------------------------------------------------------------------------
-- Función de reportes original (Datos/D_Reportes.cs, reporte Rpt_Cliente.rdlc)
--
-- Devuelve las 13 columnas que espera el dataset DS_Reportes.
-- Reglas propias del sistema original:
--   * Origen: para el `codigo_origen` del cliente se prefiere una
--     distribuidora cuyo nombre NO contenga "Base"; si no existe, se usa la
--     fila base. El desempate es por `codigo_dist`.
--   * Destino: se une por `codigo_destino_final = tb_cliente.codigo_destino`
--     (no por la PK `codigo_dest`), prefiriendo los destinos creados por el
--     usuario (`codigo_dest > 6`) sobre los base 4–6.
--   * Solo se listan clientes con `activo = true`.
--   * Cada filtro es opcional: si llega NULL o cadena vacía, no filtra.
-- -----------------------------------------------------------------------------

CREATE FUNCTION public.func_reporte_cliente_filtrado(
    ctexto character varying,
    p_nom_origen character varying,
    p_ubi_origen character varying,
    p_nom_dest character varying,
    p_ubi_dest character varying
) RETURNS TABLE(
    codigo_clie integer,
    nombre_clie character varying,
    apat_clie character varying,
    amat_clie character varying,
    fecha_clie date,
    peso numeric,
    cantidad integer,
    codigo_origen integer,
    nom_origen character varying,
    ubicacion_origen character varying,
    codigo_destino integer,
    nom_dest character varying,
    ubicacion_dest character varying
)
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
    SELECT
        c.codigo_clie,
        c.nombre_clie,
        c.apat_clie,
        c.amat_clie,
        c.fecha_clie,
        c.peso,
        c.cantidad,
        c.codigo_origen,

        -- ORIGEN: preferir distribuidoras que no sean "Base"; si no hay
        -- ninguna, se usa la Base.
        ori.nom_origen,
        ori.ubicacion_origen,

        c.codigo_destino,

        -- DESTINO: preferir los destinos creados por el usuario
        -- (codigo_dest > 6); si no hay, se usa el destino base.
        dest.nom_dest,
        dest.ubicacion_dest
    FROM tb_cliente c

    LEFT JOIN LATERAL (
        SELECT
            d.codigo_origen,
            d.nom_dist   AS nom_origen,
            d.ubicacion  AS ubicacion_origen
        FROM tb_distribuidora d
        WHERE d.codigo_origen = c.codigo_origen
        ORDER BY (d.nom_dist ILIKE '%Base%') ASC, d.codigo_dist
        LIMIT 1
    ) ori ON TRUE

    LEFT JOIN LATERAL (
        SELECT
            t.codigo_destino_final AS codigo_destino,
            t.nom_dest,
            t.ubicacion AS ubicacion_dest
        FROM tb_destino t
        WHERE t.codigo_destino_final = c.codigo_destino
        ORDER BY (t.codigo_dest > 6) DESC, t.codigo_dest
        LIMIT 1
    ) dest ON TRUE

    WHERE c.activo = true
      AND (
            ctexto IS NULL
         OR ctexto = ''
         OR c.nombre_clie ILIKE '%' || ctexto || '%'
         OR c.apat_clie  ILIKE '%' || ctexto || '%'
         OR CAST(c.codigo_clie AS text) LIKE '%' || ctexto || '%'
      )
      AND (p_nom_origen IS NULL OR ori.nom_origen ILIKE '%' || p_nom_origen || '%')
      AND (p_ubi_origen IS NULL OR ori.ubicacion_origen ILIKE '%' || p_ubi_origen || '%')
      AND (p_nom_dest IS NULL OR dest.nom_dest ILIKE '%' || p_nom_dest || '%')
      AND (p_ubi_dest IS NULL OR dest.ubicacion_dest ILIKE '%' || p_ubi_dest || '%')
    ORDER BY c.codigo_clie;
END;
$$;

COMMIT;
