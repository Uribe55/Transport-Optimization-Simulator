-- =============================================================================
-- DATOS SEMILLA FICTICIOS — Sistema de transporte de encomiendas
--
-- Todos los registros de este archivo son inventados para probar y revisar la
-- aplicación. No provienen de la base original ni de clientes reales.
--
-- Las filas base se derivan del comportamiento del propio programa:
--   * D_Distribuidora.LimpiarTabla() inserta "Cochabamba Base" (origen 1),
--     "La Paz Base" (origen 2) y "Tarija Base" (origen 3).
--   * D_Destino.LimpiarTabla() inserta los destinos 4 Santa Cruz, 5 Sucre y
--     6 Oruro, con codigo_destino_final igual a su propio código.
--   * Los destinos 7–9 y las distribuidoras 4–6 son filas "de usuario" que
--     permiten comprobar la priorización de la función de reportes.
--
-- `tb_cliente.codigo_destino` guarda el código de destino final (4–6), no la
-- PK de `tb_destino`; por eso los clientes usan 4, 5 o 6.
--
-- Uso: psql -v ON_ERROR_STOP=1 -d <base> -f database/seed.sql
-- =============================================================================

BEGIN;

-- Distribuidoras: tres base y tres creadas por el usuario
INSERT INTO tb_distribuidora (codigo_dist, nom_dist, ubicacion, codigo_origen, activo)
VALUES
    (1, 'Cochabamba Base',         'Cochabamba', 1, TRUE),
    (2, 'La Paz Base',             'La Paz',     2, TRUE),
    (3, 'Tarija Base',             'Tarija',     3, TRUE),
    (4, 'Distribuidora Andina',    'Cochabamba', 1, TRUE),
    (5, 'Distribuidora Altiplano', 'El Alto',    2, TRUE),
    (6, 'Distribuidora Valle',     'Tarija',     3, TRUE)
ON CONFLICT (codigo_dist) DO NOTHING;

-- Destinos: tres base (4–6) y tres creados por el usuario (7–9)
INSERT INTO tb_destino (codigo_dest, nom_dest, ubicacion, codigo_destino_final, activo)
VALUES
    (4, 'Santa Cruz',       'Santa Cruz', 4, TRUE),
    (5, 'Sucre',            'Sucre',      5, TRUE),
    (6, 'Oruro',            'Oruro',      6, TRUE),
    (7, 'Santa Cruz Norte', 'Warnes',     4, TRUE),
    (8, 'Sucre Centro',     'Sucre',      5, TRUE),
    (9, 'Oruro Industrial', 'Oruro',      6, TRUE)
ON CONFLICT (codigo_dest) DO NOTHING;

-- Clientes ficticios (orígenes 1–3, destinos finales 4–6)
INSERT INTO tb_cliente
    (codigo_clie, nombre_clie, apat_clie, amat_clie, fecha_clie, peso, cantidad, codigo_origen, codigo_destino, activo)
VALUES
    (1, 'Ana',   'Ejemplo',  'Prueba',    DATE '2025-11-01', 12.50, 2, 1, 4, TRUE),
    (2, 'Luis',  'Muestra',  'Ficticio',  DATE '2025-11-05',  8.00, 1, 2, 5, TRUE),
    (3, 'María', 'Demo',     'Sintética', DATE '2025-11-10',  3.75, 4, 3, 6, TRUE),
    (4, 'Carla', 'Ficticia', 'Datos',     DATE '2025-11-12',  5.20, 3, 1, 4, TRUE)
ON CONFLICT (codigo_clie) DO NOTHING;

-- Resultado y asignaciones ficticias
INSERT INTO tb_resultados (codigo_ejec, metodo_vogel, metodo_eno)
VALUES
    (1, 'Resultado ficticio Vogel', 'Resultado ficticio Esquina Noroeste')
ON CONFLICT (codigo_ejec) DO NOTHING;

INSERT INTO tb_asignaciones
    (codigo_asig, codigo_ejec, codigo_dist, codigo_dest, cantidad, costo_unitario)
VALUES
    (1, 1, 4, 7, 2, 15.00),
    (2, 1, 5, 8, 1, 18.50)
ON CONFLICT (codigo_asig) DO NOTHING;

-- Ajustar secuencias para que los próximos INSERT continúen tras los datos semilla
SELECT setval('public.tb_distribuidora_codigo_dist_seq', COALESCE((SELECT MAX(codigo_dist) FROM tb_distribuidora), 0) + 1, false);
SELECT setval('public.tb_destino_codigo_dest_seq',       COALESCE((SELECT MAX(codigo_dest) FROM tb_destino), 0) + 1, false);
SELECT setval('public.tb_cliente_codigo_clie_seq',       COALESCE((SELECT MAX(codigo_clie) FROM tb_cliente), 0) + 1, false);
SELECT setval('public.tb_resultados_codigo_ejec_seq',    COALESCE((SELECT MAX(codigo_ejec) FROM tb_resultados), 0) + 1, false);
SELECT setval('public.tb_asignaciones_codigo_asig_seq',  COALESCE((SELECT MAX(codigo_asig) FROM tb_asignaciones), 0) + 1, false);

COMMIT;
