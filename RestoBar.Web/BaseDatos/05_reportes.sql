-- =====================================================================
-- RestoBar Web - Reportes: cantidad mínima de cada artículo
--
-- La página lo ejecuta sola. No borra ni cambia los datos que ya cargaste,
-- y se puede ejecutar más de una vez.
-- =====================================================================

BEGIN;

ALTER TABLE aproduc ADD COLUMN IF NOT EXISTS capdstomin integer NOT NULL DEFAULT 0;
ALTER TABLE aingred ADD COLUMN IF NOT EXISTS caigcanmin numeric(12,2) NOT NULL DEFAULT 0;
CREATE INDEX IF NOT EXISTS IX_apagos_fecha ON apagos (capgfeccre);

COMMENT ON COLUMN aproduc.capdstomin IS 'Avisar cuando el stock llegue a esta cantidad; 0 avisa solo al agotarse';
COMMENT ON COLUMN aingred.caigcanmin IS 'Avisar cuando el stock llegue a esta cantidad; 0 avisa solo al agotarse';

COMMIT;
