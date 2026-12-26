-- =====================================================================
-- RestoBar Web - Paso 4: datos del local e impresoras térmicas
--
-- Se ejecuta sobre "restobarweb", después de 02_mesas_y_pedidos.sql.
-- No borra ni cambia los datos que ya cargaste, y se puede ejecutar más de una vez.
-- =====================================================================

BEGIN;

-- Una sola fila: los datos que salen en los recibos
CREATE TABLE IF NOT EXISTS anegoci
(
	pangcodneg integer NOT NULL DEFAULT 1,
	cangnomneg character varying(60) NOT NULL,
	cangdirneg character varying(150) NOT NULL DEFAULT '',
	cangtelneg character varying(50) NOT NULL DEFAULT '',
	cangnitneg character varying(30) NOT NULL DEFAULT '',
	cangpieneg character varying(150) NOT NULL DEFAULT '',
	CONSTRAINT PK_anegoci PRIMARY KEY (pangcodneg),
	CONSTRAINT CK_anegoci_una_fila CHECK (pangcodneg = 1)
);
INSERT INTO anegoci (cangnomneg, cangpieneg) VALUES ('RestoBar', 'Gracias por su visita')
ON CONFLICT (pangcodneg) DO NOTHING;

CREATE TABLE IF NOT EXISTS aimpres
(
	paimcodimp character varying(25) NOT NULL,
	caimnomimp character varying(50) NOT NULL,
	caimdesimp character varying(10) NOT NULL,
	caimtipcon character varying(10) NOT NULL,
	caimdirimp character varying(150) NOT NULL,
	caimpueimp integer NOT NULL DEFAULT 9100,
	caimcolimp integer NOT NULL DEFAULT 48,
	caimestimp boolean NOT NULL DEFAULT true,
	CONSTRAINT PK_aimpres PRIMARY KEY (paimcodimp),
	CONSTRAINT CK_aimpres_destino CHECK (caimdesimp IN ('COCINA', 'CAJA')),
	CONSTRAINT CK_aimpres_conexion CHECK (caimtipcon IN ('RED', 'WINDOWS')),
	CONSTRAINT CK_aimpres_puerto CHECK (caimpueimp BETWEEN 1 AND 65535),
	CONSTRAINT CK_aimpres_columnas CHECK (caimcolimp IN (32, 48))
);

COMMENT ON TABLE anegoci IS 'Datos del local que salen en los recibos; tiene una sola fila';
COMMENT ON COLUMN anegoci.pangcodneg IS 'Siempre 1';
COMMENT ON COLUMN anegoci.cangnomneg IS 'Nombre del local';
COMMENT ON COLUMN anegoci.cangdirneg IS 'Dirección; vacía no sale en el recibo';
COMMENT ON COLUMN anegoci.cangtelneg IS 'Teléfono; vacío no sale en el recibo';
COMMENT ON COLUMN anegoci.cangnitneg IS 'NIT; vacío no sale en el recibo';
COMMENT ON COLUMN anegoci.cangpieneg IS 'Mensaje al final del recibo';
COMMENT ON TABLE aimpres IS 'Impresoras térmicas para imprimir directo, sin ventana del navegador';
COMMENT ON COLUMN aimpres.paimcodimp IS 'Código de la impresora';
COMMENT ON COLUMN aimpres.caimnomimp IS 'Nombre visible, por ejemplo Cocina';
COMMENT ON COLUMN aimpres.caimdesimp IS 'Qué imprime: COCINA comandas, CAJA recibos';
COMMENT ON COLUMN aimpres.caimtipcon IS 'Conexión: RED por cable de red, WINDOWS instalada en la PC servidor';
COMMENT ON COLUMN aimpres.caimdirimp IS 'Dirección IP si es de RED, o su nombre en Windows';
COMMENT ON COLUMN aimpres.caimpueimp IS 'Puerto de red, normalmente 9100';
COMMENT ON COLUMN aimpres.caimcolimp IS 'Letras por línea: 48 para papel de 80 mm, 32 para 58 mm';
COMMENT ON COLUMN aimpres.caimestimp IS 'Estado: true habilitada, false inhabilitada';

COMMIT;
