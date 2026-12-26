-- =====================================================================
-- RestoBar Web - Paso 5: compras para reponer el stock
--
-- Se ejecuta sobre "restobarweb", después de 03_negocio_e_impresoras.sql.
-- No borra ni cambia los datos que ya cargaste, y se puede ejecutar más de una vez.
-- =====================================================================

BEGIN;

-- Un proveedor suele ser una empresa: ya no hace falta registrarlo también como persona
ALTER TABLE aprovee ALTER COLUMN fapvcodper DROP NOT NULL;

-- Si se envía dos veces la misma compra, la base rechaza la segunda y el stock no sube doble
ALTER TABLE acompra ADD COLUMN IF NOT EXISTS cacmclaenv character varying(36);
CREATE UNIQUE INDEX IF NOT EXISTS UQ_acompra_envio ON acompra (cacmclaenv);
CREATE INDEX IF NOT EXISTS IX_acompra_fecha ON acompra (cacmfeccom);

-- Lo pagado por cada línea se guarda exacto. El precio por gramo es un resultado redondeado:
-- 3000 g por Bs 100 son 0,0333 por gramo, y al multiplicar de vuelta darían 99,90.
ALTER TABLE acomdet ADD COLUMN IF NOT EXISTS cacdsubtot numeric(12,2) NOT NULL DEFAULT 0;

COMMENT ON COLUMN aprovee.fapvcodper IS 'Persona que es el proveedor; vacío si es una empresa';
COMMENT ON COLUMN acompra.cacmclaenv IS 'Clave única de cada envío, para no registrar dos veces la misma compra';
COMMENT ON COLUMN acomdet.cacdcancom IS 'Cantidad comprada, en la unidad del ingrediente o en unidades del producto';
COMMENT ON COLUMN acomdet.cacdsubtot IS 'Monto pagado por la línea';

COMMIT;
