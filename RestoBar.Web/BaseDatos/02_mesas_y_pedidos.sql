-- =====================================================================
-- RestoBar Web - Paso 3: mesas y pedidos
--
-- Se ejecuta sobre "restobarweb", después de 01_estructura.sql.
-- No borra ni cambia los datos que ya cargaste, y se puede ejecutar más de una vez.
-- =====================================================================

BEGIN;

-- Si el wifi falla y el celular envía dos veces el mismo pedido, llega con la misma
-- clave: la base rechaza el segundo y no se cocina ni se descuenta doble.
ALTER TABLE apedido ADD COLUMN IF NOT EXISTS capeclaenv character varying(36);
CREATE UNIQUE INDEX IF NOT EXISTS UQ_apedido_envio ON apedido (capeclaenv);
CREATE INDEX IF NOT EXISTS IX_apedido_fecha ON apedido (capefeccre);

-- Lo que descontó cada línea de un pedido. Al cancelar se devuelve exactamente esto,
-- aunque la receta haya cambiado después.
CREATE TABLE IF NOT EXISTS aconsum
(
	pacscodcon character varying(25) NOT NULL,
	facscoddet character varying(25) NOT NULL,
	facscoding character varying(25),
	facscodpro character varying(25),
	cacscancon numeric(12,2) NOT NULL,
	CONSTRAINT PK_aconsum PRIMARY KEY (pacscodcon),
	CONSTRAINT CK_aconsum_cantidad CHECK (cacscancon > 0),
	CONSTRAINT CK_aconsum_uno_solo CHECK ((facscoding IS NULL) <> (facscodpro IS NULL)),
	CONSTRAINT FK_aconsum_apeddet FOREIGN KEY (facscoddet)
		REFERENCES apeddet (ppdecoddet) ON DELETE CASCADE,
	CONSTRAINT FK_aconsum_aingred FOREIGN KEY (facscoding)
		REFERENCES aingred (paigcoding) ON DELETE RESTRICT,
	CONSTRAINT FK_aconsum_aproduc FOREIGN KEY (facscodpro)
		REFERENCES aproduc (papdcodpro) ON DELETE RESTRICT
);
CREATE INDEX IF NOT EXISTS IX_aconsum_detalle ON aconsum (facscoddet);

-- 50 mesas numeradas de corrido. Se pueden cambiar desde la página.
INSERT INTO amesas (pamscodmes, camsnommes, camscapmes)
SELECT 'M' || n, 'Mesa ' || n, 4 FROM generate_series(1, 50) AS n
ON CONFLICT (pamscodmes) DO NOTHING;

COMMENT ON COLUMN apedido.capeclaenv IS 'Clave única de cada envío, para no registrar dos veces el mismo pedido';
COMMENT ON TABLE aconsum IS 'Stock que descontó cada línea de un pedido; cada fila es un ingrediente o un producto';
COMMENT ON COLUMN aconsum.pacscodcon IS 'Código del consumo';
COMMENT ON COLUMN aconsum.facscoddet IS 'Línea del pedido que lo descontó';
COMMENT ON COLUMN aconsum.facscoding IS 'Ingrediente descontado; vacío si fue un producto';
COMMENT ON COLUMN aconsum.facscodpro IS 'Producto por unidad descontado; vacío si fue un ingrediente';
COMMENT ON COLUMN aconsum.cacscancon IS 'Cantidad descontada';

COMMIT;
