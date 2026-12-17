-- =============================================================================
-- VERIFICACIÓN DEL ESQUEMA Y DE LA FUNCIÓN DE REPORTES
--
-- Comprueba que la base cargada con `schema.sql` y `seed.sql` tiene las
-- tablas, columnas, tipos, restricciones y secuencias del esquema original, y
-- que `func_reporte_cliente_filtrado` aplica las reglas del sistema:
--   * prioriza distribuidoras cuyo nombre no contiene "Base";
--   * prioriza destinos creados por el usuario (codigo_dest > 6) y une por
--     `codigo_destino_final`;
--   * excluye clientes con activo = false;
--   * un filtro NULL o vacío no filtra.
--
-- Todas las filas de prueba se insertan dentro de una transacción que se
-- revierte al final: la base queda intacta.
--
-- Uso: psql -v ON_ERROR_STOP=1 -d <base> -f database/verificacion.sql
-- =============================================================================

BEGIN;

DO $verificacion$
DECLARE
    v_entero  integer;
    v_texto   text;
    v_defecto text;
BEGIN
    -- 1. Tablas del esquema original -----------------------------------------
    SELECT count(*) INTO v_entero
    FROM information_schema.tables
    WHERE table_schema = 'public'
      AND table_name IN ('tb_cliente', 'tb_distribuidora', 'tb_destino',
                         'tb_resultados', 'tb_asignaciones');
    IF v_entero <> 5 THEN
        RAISE EXCEPTION 'Se esperaban 5 tablas y se encontraron %', v_entero;
    END IF;

    -- 2. Tipos y nulabilidad de columnas clave -------------------------------
    SELECT data_type INTO v_texto
    FROM information_schema.columns
    WHERE table_schema = 'public' AND table_name = 'tb_resultados'
      AND column_name = 'activo';
    IF v_texto IS DISTINCT FROM 'boolean' THEN
        RAISE EXCEPTION 'tb_resultados.activo debe ser boolean (encontrado: %)', v_texto;
    END IF;

    SELECT column_default INTO v_defecto
    FROM information_schema.columns
    WHERE table_schema = 'public' AND table_name = 'tb_resultados'
      AND column_name = 'activo';
    IF v_defecto IS DISTINCT FROM 'true' THEN
        RAISE EXCEPTION 'tb_resultados.activo debe tener DEFAULT true (encontrado: %)', v_defecto;
    END IF;

    SELECT numeric_precision || ',' || numeric_scale INTO v_texto
    FROM information_schema.columns
    WHERE table_schema = 'public' AND table_name = 'tb_asignaciones'
      AND column_name = 'costo_unitario';
    IF v_texto IS DISTINCT FROM '10,2' THEN
        RAISE EXCEPTION 'tb_asignaciones.costo_unitario debe ser numeric(10,2) (encontrado: %)', v_texto;
    END IF;

    SELECT character_maximum_length INTO v_entero
    FROM information_schema.columns
    WHERE table_schema = 'public' AND table_name = 'tb_resultados'
      AND column_name = 'metodo_vogel';
    IF v_entero IS DISTINCT FROM 200 THEN
        RAISE EXCEPTION 'tb_resultados.metodo_vogel debe ser varchar(200) (encontrado: %)', v_entero;
    END IF;

    SELECT is_nullable INTO v_texto
    FROM information_schema.columns
    WHERE table_schema = 'public' AND table_name = 'tb_destino'
      AND column_name = 'codigo_destino_final';
    IF v_texto IS DISTINCT FROM 'NO' THEN
        RAISE EXCEPTION 'tb_destino.codigo_destino_final debe ser NOT NULL (encontrado: %)', v_texto;
    END IF;

    -- 3. Claves primarias y foráneas ----------------------------------------
    SELECT count(*) INTO v_entero
    FROM information_schema.table_constraints
    WHERE constraint_schema = 'public' AND constraint_type = 'PRIMARY KEY';
    IF v_entero <> 5 THEN
        RAISE EXCEPTION 'Se esperaban 5 claves primarias y se encontraron %', v_entero;
    END IF;

    SELECT count(*) INTO v_entero
    FROM information_schema.table_constraints
    WHERE constraint_schema = 'public' AND constraint_type = 'FOREIGN KEY'
      AND table_name = 'tb_asignaciones';
    IF v_entero <> 3 THEN
        RAISE EXCEPTION 'tb_asignaciones debe tener 3 claves foráneas (encontradas: %)', v_entero;
    END IF;

    -- 4. Secuencias y valores por defecto -----------------------------------
    SELECT count(*) INTO v_entero
    FROM information_schema.sequences
    WHERE sequence_schema = 'public'
      AND sequence_name IN ('tb_cliente_codigo_clie_seq',
                            'tb_distribuidora_codigo_dist_seq',
                            'tb_destino_codigo_dest_seq',
                            'tb_resultados_codigo_ejec_seq',
                            'tb_asignaciones_codigo_asig_seq');
    IF v_entero <> 5 THEN
        RAISE EXCEPTION 'Se esperaban 5 secuencias y se encontraron %', v_entero;
    END IF;

    SELECT count(*) INTO v_entero
    FROM information_schema.columns
    WHERE table_schema = 'public'
      AND column_name IN ('codigo_clie', 'codigo_dist', 'codigo_dest',
                          'codigo_ejec', 'codigo_asig')
      AND column_default LIKE 'nextval(%';
    IF v_entero <> 5 THEN
        RAISE EXCEPTION 'Se esperaban 5 columnas con DEFAULT nextval y se encontraron %', v_entero;
    END IF;

    -- 5. Función de reportes ------------------------------------------------
    SELECT count(*) INTO v_entero
    FROM pg_proc p
    JOIN pg_namespace n ON n.oid = p.pronamespace
    WHERE n.nspname = 'public' AND p.proname = 'func_reporte_cliente_filtrado';
    IF v_entero <> 1 THEN
        RAISE EXCEPTION 'La función func_reporte_cliente_filtrado no existe o está duplicada';
    END IF;
END
$verificacion$;

-- 6. Comportamiento de la función de reportes --------------------------------
-- Filas base (idempotentes; se revierten con la transacción)
INSERT INTO tb_distribuidora (codigo_dist, nom_dist, ubicacion, codigo_origen, activo)
VALUES (1, 'Cochabamba Base', 'Cochabamba', 1, TRUE)
ON CONFLICT (codigo_dist) DO NOTHING;

INSERT INTO tb_destino (codigo_dest, nom_dest, ubicacion, codigo_destino_final, activo)
VALUES (4, 'Santa Cruz', 'Santa Cruz', 4, TRUE)
ON CONFLICT (codigo_dest) DO NOTHING;

-- Filas de verificación: una distribuidora y un destino creados por el usuario
INSERT INTO tb_distribuidora (codigo_dist, nom_dist, ubicacion, codigo_origen, activo)
VALUES (9002, 'Distribuidora Verificación', 'Cochabamba', 1, TRUE);

INSERT INTO tb_destino (codigo_dest, nom_dest, ubicacion, codigo_destino_final, activo)
VALUES (9002, 'Santa Cruz Verificación', 'Warnes', 4, TRUE);

-- Cliente activo y cliente inactivo con el mismo texto
INSERT INTO tb_cliente
    (codigo_clie, nombre_clie, apat_clie, amat_clie, fecha_clie, peso,
     cantidad, codigo_origen, codigo_destino, activo)
VALUES
    (9001, 'Cliente Verificación', 'Esquema', 'Función', DATE '2026-01-01',
     1.00, 1, 1, 4, TRUE),
    (9002, 'Cliente Verificación Inactivo', 'Esquema', 'Función', DATE '2026-01-01',
     1.00, 1, 1, 4, FALSE);

DO $reportes$
DECLARE
    v_origen  text;
    v_destino text;
    v_total   integer;
    v_esperado_origen  text;
    v_esperado_destino text;
BEGIN
    -- Origen esperado: menor codigo_dist entre las distribuidoras del origen 1
    -- cuyo nombre no contiene "Base".
    SELECT d.nom_dist INTO v_esperado_origen
    FROM tb_distribuidora d
    WHERE d.codigo_origen = 1
      AND d.nom_dist NOT ILIKE '%Base%'
    ORDER BY d.codigo_dist
    LIMIT 1;

    -- Destino esperado: menor codigo_dest > 6 con codigo_destino_final = 4.
    SELECT t.nom_dest INTO v_esperado_destino
    FROM tb_destino t
    WHERE t.codigo_destino_final = 4
      AND t.codigo_dest > 6
    ORDER BY t.codigo_dest
    LIMIT 1;

    SELECT r.nom_origen, r.nom_dest INTO v_origen, v_destino
    FROM func_reporte_cliente_filtrado(NULL, NULL, NULL, NULL, NULL) r
    WHERE r.codigo_clie = 9001;

    IF v_origen IS NULL OR v_destino IS NULL THEN
        RAISE EXCEPTION 'La función no devolvió el cliente de verificación';
    END IF;

    IF v_origen ILIKE '%Base%' THEN
        RAISE EXCEPTION 'La función no priorizó la distribuidora no-Base (devolvió: %)', v_origen;
    END IF;

    IF v_origen IS DISTINCT FROM v_esperado_origen THEN
        RAISE EXCEPTION 'Origen inesperado: % (esperado: %)', v_origen, v_esperado_origen;
    END IF;

    IF v_destino = 'Santa Cruz' THEN
        RAISE EXCEPTION 'La función no priorizó el destino con codigo_dest > 6';
    END IF;

    IF v_destino IS DISTINCT FROM v_esperado_destino THEN
        RAISE EXCEPTION 'Destino inesperado: % (esperado: %)', v_destino, v_esperado_destino;
    END IF;

    -- El cliente inactivo no debe aparecer y el filtro de texto debe funcionar.
    SELECT count(*) INTO v_total
    FROM func_reporte_cliente_filtrado('Verificación', NULL, NULL, NULL, NULL);
    IF v_total <> 1 THEN
        RAISE EXCEPTION 'El filtro de texto o el filtro activo = true es incorrecto (filas: %)', v_total;
    END IF;

    -- Un filtro vacío equivale a NULL.
    SELECT count(*) INTO v_total
    FROM func_reporte_cliente_filtrado('', '', '', '', '');
    IF v_total < 1 THEN
        RAISE EXCEPTION 'Los filtros vacíos no deben excluir filas (filas: %)', v_total;
    END IF;

    RAISE NOTICE 'Verificación correcta: esquema original y priorización de reportes.';
END
$reportes$;

ROLLBACK;
