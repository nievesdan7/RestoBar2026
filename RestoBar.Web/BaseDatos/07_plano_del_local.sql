-- =====================================================================
-- RestoBar Web - Mesas según el plano del local
--
-- La página lo ejecuta sola, y se puede ejecutar más de una vez: los cambios
-- se hacen solo la primera, cuando todavía no existe la barra.
-- No borra mesas ni pedidos.
-- =====================================================================

BEGIN;

DO $$
BEGIN
	IF EXISTS (SELECT 1 FROM amesas WHERE pamscodmes = 'BARRA') THEN
		RETURN;
	END IF;

	-- Tipos nuevos: el tipo dice también cuántas personas entran
	ALTER TABLE amesas DROP CONSTRAINT IF EXISTS CK_amesas_tipo;
	ALTER TABLE amesas ALTER COLUMN camstipmes TYPE character varying(12);
	ALTER TABLE amesas ALTER COLUMN camstipmes SET DEFAULT 'CUADRADA';
	UPDATE amesas SET camstipmes = CASE WHEN camscapmes >= 6 THEN 'RECTANGULAR' ELSE 'CUADRADA' END;

	-- El plano tiene 14 mesas. Si alguna de la 11 a la 14 estaba inhabilitada, vuelve con sus pedidos.
	INSERT INTO amesas (pamscodmes, camsnommes, camstipmes) VALUES
		('M11', 'Mesa 11', 'REDONDA'),
		('M12', 'Mesa 12', 'REDONDA'),
		('M13', 'Mesa 13', 'REDONDA'),
		('M14', 'Mesa 14', 'RECTANGULAR')
	ON CONFLICT (pamscodmes) DO UPDATE SET camsestmes = true, camstipmes = excluded.camstipmes;

	-- La barra atiende como un solo lugar
	INSERT INTO amesas (pamscodmes, camsnommes, camstipmes) VALUES ('BARRA', 'Barra', 'BARRA');

	UPDATE amesas SET camscapmes = CASE camstipmes WHEN 'RECTANGULAR' THEN 6 WHEN 'BARRA' THEN 5 ELSE 4 END;

	ALTER TABLE amesas ADD CONSTRAINT CK_amesas_tipo
		CHECK (camstipmes IN ('CUADRADA', 'RECTANGULAR', 'REDONDA', 'BARRA'));
END $$;

COMMENT ON COLUMN amesas.pamscodmes IS 'Código de la mesa: M1, M2... o BARRA. De M1 a M14 tienen su lugar en el plano';
COMMENT ON COLUMN amesas.camscapmes IS 'Cantidad de personas que entran. Depende del tipo';
COMMENT ON COLUMN amesas.camstipmes IS 'Tipo de mesa, para su dibujo: CUADRADA, RECTANGULAR, REDONDA o BARRA';

COMMIT;
