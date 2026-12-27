-- =====================================================================
-- RestoBar Web - Mesas: tipo de cada una, y 10 en vez de 50
--
-- La página lo ejecuta sola, y se puede ejecutar más de una vez: los cambios
-- se hacen solo la primera, cuando todavía no existe la columna del tipo.
-- =====================================================================

BEGIN;

DO $$
BEGIN
	IF EXISTS (SELECT 1 FROM information_schema.columns
	           WHERE table_schema = current_schema() AND table_name = 'amesas' AND column_name = 'camstipmes') THEN
		RETURN;
	END IF;

	ALTER TABLE amesas ADD COLUMN camstipmes character varying(10) NOT NULL DEFAULT 'REDONDA'
		CONSTRAINT CK_amesas_tipo CHECK (camstipmes IN ('REDONDA', 'SILLONES', 'ESQUINA', 'BARRA'));

	-- De la 11 a la 50 se borran las que nunca se usaron
	DELETE FROM amesas m
	WHERE m.pamscodmes IN (SELECT 'M' || n FROM generate_series(11, 50) AS n)
	  AND m.camsnommes = 'Mesa ' || substr(m.pamscodmes, 2)
	  AND NOT EXISTS (SELECT 1 FROM apedido p WHERE p.capecodmes = m.pamscodmes);

	-- Las que tienen pedidos se inhabilitan, para conservar el historial.
	-- Si alguna tiene la cuenta abierta, sigue habilitada hasta que la cierren.
	UPDATE amesas m SET camsestmes = false
	WHERE m.pamscodmes IN (SELECT 'M' || n FROM generate_series(11, 50) AS n)
	  AND NOT EXISTS (
		SELECT 1 FROM apedido p
		WHERE p.capecodmes = m.pamscodmes AND p.capeestped <> 'CANCELADO'
		  AND (p.capeestped = 'EN PREPARACION' OR p.capetotped > coalesce(
			(SELECT sum(g.capgmonpag) FROM apagos g WHERE g.fapgcodped = p.papecodped AND g.capgestpag), 0)));

	-- Tipos de ejemplo. Se cambian desde la página, en Editar mesas.
	UPDATE amesas SET camstipmes = 'SILLONES' WHERE pamscodmes IN ('M2', 'M6', 'M8');
	UPDATE amesas SET camstipmes = 'ESQUINA' WHERE pamscodmes = 'M4';
	UPDATE amesas SET camstipmes = 'BARRA' WHERE pamscodmes = 'M10';
END $$;

COMMENT ON COLUMN amesas.camstipmes IS 'Tipo de mesa, para su dibujo: REDONDA, SILLONES, ESQUINA o BARRA';

COMMIT;
