-- =====================================================================
-- RestoBar Web - Mermas: lo que se rompe, se vence o se pierde
--
-- La página lo ejecuta sola, y se puede ejecutar más de una vez.
-- No borra ni cambia los datos que ya cargaste.
-- =====================================================================

BEGIN;

CREATE TABLE IF NOT EXISTS amermas
(
	pamrcodmer character varying(25) NOT NULL,
	famrcoding character varying(25),
	famrcodpro character varying(25),
	famrcodusu character varying(25) NOT NULL,
	camrcanmer numeric(12,2) NOT NULL,
	camrmotmer character varying(10) NOT NULL,
	camrobsmer character varying(200) NOT NULL DEFAULT '',
	camrestmer boolean NOT NULL DEFAULT true,
	camrfeccre timestamp without time zone NOT NULL DEFAULT now(),
	camrfecmod timestamp without time zone NOT NULL DEFAULT now(),
	camrclaenv character varying(36) NOT NULL,
	CONSTRAINT PK_amermas PRIMARY KEY (pamrcodmer),
	CONSTRAINT UQ_amermas_envio UNIQUE (camrclaenv),
	CONSTRAINT CK_amermas_cantidad CHECK (camrcanmer > 0),
	CONSTRAINT CK_amermas_motivo CHECK (camrmotmer IN ('ROTURA', 'VENCIDO', 'CONTEO', 'OTRO')),
	CONSTRAINT CK_amermas_uno_solo CHECK ((famrcoding IS NULL) <> (famrcodpro IS NULL)),
	CONSTRAINT FK_amermas_aingred FOREIGN KEY (famrcoding)
		REFERENCES aingred (paigcoding) ON DELETE RESTRICT,
	CONSTRAINT FK_amermas_aproduc FOREIGN KEY (famrcodpro)
		REFERENCES aproduc (papdcodpro) ON DELETE RESTRICT,
	CONSTRAINT FK_amermas_aususis FOREIGN KEY (famrcodusu)
		REFERENCES aususis (pauscodusu) ON DELETE RESTRICT
);
CREATE INDEX IF NOT EXISTS IX_amermas_fecha ON amermas (camrfeccre);

COMMENT ON TABLE amermas IS 'Mermas: stock que se descontó por roturas, vencimientos o pérdidas';
COMMENT ON COLUMN amermas.pamrcodmer IS 'Código de la merma';
COMMENT ON COLUMN amermas.famrcoding IS 'Ingrediente perdido; vacío si fue un producto';
COMMENT ON COLUMN amermas.famrcodpro IS 'Producto por unidad perdido; vacío si fue un ingrediente';
COMMENT ON COLUMN amermas.famrcodusu IS 'Usuario que la registró';
COMMENT ON COLUMN amermas.camrcanmer IS 'Cantidad descontada, en la unidad del ingrediente o en unidades del producto';
COMMENT ON COLUMN amermas.camrmotmer IS 'Motivo: ROTURA, VENCIDO, CONTEO (se contó y había menos) u OTRO';
COMMENT ON COLUMN amermas.camrobsmer IS 'Detalle; obligatorio si el motivo es OTRO';
COMMENT ON COLUMN amermas.camrestmer IS 'Estado: true válida, false anulada (su stock volvió)';
COMMENT ON COLUMN amermas.camrfeccre IS 'Fecha de creación';
COMMENT ON COLUMN amermas.camrfecmod IS 'Fecha de última modificación';
COMMENT ON COLUMN amermas.camrclaenv IS 'Clave única de cada envío, para no descontar dos veces la misma merma';

COMMIT;
