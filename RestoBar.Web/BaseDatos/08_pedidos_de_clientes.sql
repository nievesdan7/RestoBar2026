-- =====================================================================
-- RestoBar Web - Pedidos que hace el cliente con el QR de su mesa
--
-- La página lo ejecuta sola, y se puede ejecutar más de una vez.
-- No borra ni cambia los datos que ya cargaste.
-- =====================================================================

BEGIN;

-- La clave va en el QR en vez del número de mesa: así nadie pide para otra mesa
-- cambiando un número. La página la genera al abrir los códigos por primera vez.
ALTER TABLE amesas ADD COLUMN IF NOT EXISTS camsclaqr character varying(32);
CREATE UNIQUE INDEX IF NOT EXISTS UQ_amesas_claveqr ON amesas (camsclaqr);

COMMENT ON COLUMN amesas.camsclaqr IS 'Clave al azar del QR de la mesa; vacía si nunca se generó';
COMMENT ON COLUMN apedido.fapecodusu IS 'Usuario que registró el pedido; vacío si lo hizo el cliente con el QR de su mesa';

COMMIT;
