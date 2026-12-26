-- =====================================================================
-- RestoBar Web - Estructura completa de la base de datos (PostgreSQL)
--
-- Se ejecuta UNA vez, sobre una base de datos nueva y vacía llamada
-- "restobarweb". Si algo falla, no se crea nada (todo va en una transacción).
--
-- Nomenclatura (la misma del proyecto original):
--   Tabla    a + nombre abreviado            aproduc = productos
--   Columna  tipo + tabla + dato + sufijo    papdcodpro = p + apd + cod + pro
--   Tipo     p = clave primaria, f = clave foránea, c = campo común
-- El significado de cada columna está al final, en los COMMENT, y también en
-- docs/diccionario-de-datos.md.
-- =====================================================================

BEGIN;

-- ---------------------------------------------------------------------
-- 1. Tablas que ya estaban en RestoBar2026BD.sql (sin cambios)
-- ---------------------------------------------------------------------

CREATE TABLE xnumcor
(
	pxnctipcor character varying(25) NOT NULL,
	cxncnumcor numeric(9,0),
	CONSTRAINT PK_xnumcor PRIMARY KEY (pxnctipcor)
);

CREATE TABLE acatpro
(
	pacpcodcat character varying(25) NOT NULL,
	cacpnomcat character varying(100) NOT NULL,
	cacpestcat boolean DEFAULT true,
	CONSTRAINT PK_categoria PRIMARY KEY (pacpcodcat)
);

CREATE TABLE aproduc
(
	papdcodpro character varying(25) NOT NULL,
	capdnompro character varying(100),
	capddespro character varying(500),
	capdpreven numeric(9,2) DEFAULT 0.0,
	capdpremin numeric(9,2) DEFAULT 0.0,
	capdconinv boolean DEFAULT true,
	capdstopro integer DEFAULT 0,
	capdestpro boolean DEFAULT true,
	capdcodbar character varying(100),
	capdvolpro numeric(9,2) DEFAULT 0.0,
	capdunimed character varying(5),
	capdmarpro character varying(100),
	capdfotpro character varying,
	capdfeccre timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
	capdfecmod timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
	fapdcodcat character varying(25) NOT NULL,
	CONSTRAINT PK_producto PRIMARY KEY (papdcodpro),
	CONSTRAINT FK_producto_categoria FOREIGN KEY (fapdcodcat)
		REFERENCES acatpro (pacpcodcat) ON DELETE RESTRICT
);

CREATE TABLE aperson
(
	papscodper character varying(25) NOT NULL,
	capsestper boolean DEFAULT true,
	capstipper character varying(20) DEFAULT 'NATURAL',
	capstipdoc character varying(10),
	capsnumdoc character varying(20) NOT NULL,
	capsnomper character varying(150) NOT NULL,
	capsapepat character varying(100),
	capsapemat character varying(100),
	capsdirper character varying(255),
	capstelper character varying(20),
	capscorele character varying(100),
	capsfeccre timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
	capsfecmod timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_aperson PRIMARY KEY (papscodper),
	CONSTRAINT UQ_aperson_numdoc UNIQUE (capsnumdoc)
);

CREATE TABLE aprovee
(
	papvcodpro character varying(25) NOT NULL,
	fapvcodper character varying(25) NOT NULL,
	capvestpro boolean DEFAULT true,
	capvrazsoc character varying(50),
	capvnitpro character varying(50),
	capvbannom character varying(100),
	capvnumcue character varying(50),
	capvnomcon character varying(100),
	capvtelcon character varying(20),
	capvfeccre timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
	capvfecmod timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_aprovee PRIMARY KEY (papvcodpro),
	CONSTRAINT FK_aprovee_aperson FOREIGN KEY (fapvcodper)
		REFERENCES aperson (papscodper) ON DELETE RESTRICT
);

CREATE TABLE aemplea
(
	paelcodemp character varying(25) NOT NULL,
	faelcodper character varying(25) NOT NULL,
	caeltipemp character varying(50),
	caelfecing date NOT NULL,
	caelfecsal date,
	caelsalemp numeric(10,2) DEFAULT 0.00,
	caelestemp boolean DEFAULT true,
	caelfeccre timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
	caelfecmod timestamp without time zone DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_aemplea PRIMARY KEY (paelcodemp),
	CONSTRAINT FK_aemplea_aperson FOREIGN KEY (faelcodper)
		REFERENCES aperson (papscodper) ON DELETE RESTRICT
);

-- ---------------------------------------------------------------------
-- 2. Tablas que el código ya usaba, pero faltaban en el script
-- ---------------------------------------------------------------------

CREATE TABLE aususis
(
	pauscodusu character varying(25) NOT NULL,
	fauscodper character varying(25) NOT NULL,
	causnomlog character varying(30) NOT NULL,
	causpasswo character varying(255) NOT NULL,
	causactpas boolean NOT NULL DEFAULT true,
	causrolusu character varying(20) NOT NULL,
	causselusu character varying(50) NOT NULL,
	causestusu boolean NOT NULL DEFAULT true,
	causfeccre timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	causfecmod timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_aususis PRIMARY KEY (pauscodusu),
	CONSTRAINT UQ_aususis_persona UNIQUE (fauscodper),
	CONSTRAINT CK_aususis_rol CHECK (causrolusu IN ('ADMINISTRADOR', 'MESERO', 'CLIENTE')),
	CONSTRAINT FK_aususis_aperson FOREIGN KEY (fauscodper)
		REFERENCES aperson (papscodper) ON DELETE RESTRICT
);
-- "Danilo" y "danilo" cuentan como el mismo usuario
CREATE UNIQUE INDEX UQ_aususis_login ON aususis (lower(causnomlog));

CREATE TABLE aingred
(
	paigcoding character varying(25) NOT NULL,
	caignoming character varying(100) NOT NULL,
	caigcaning numeric(12,2) NOT NULL DEFAULT 0,
	caigunimed character varying(5) NOT NULL DEFAULT 'GR',
	caigesting boolean NOT NULL DEFAULT true,
	caigfeccre timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	caigfecmod timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_aingred PRIMARY KEY (paigcoding)
);

CREATE TABLE areceta
(
	parecodrec character varying(25) NOT NULL,
	farecodpro character varying(25) NOT NULL,
	carecaning numeric(12,2) NOT NULL DEFAULT 0,
	careestrec boolean NOT NULL DEFAULT true,
	carefeccre timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	carefecmod timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_areceta PRIMARY KEY (parecodrec),
	CONSTRAINT UQ_areceta_producto UNIQUE (farecodpro),
	CONSTRAINT FK_areceta_aproduc FOREIGN KEY (farecodpro)
		REFERENCES aproduc (papdcodpro) ON DELETE RESTRICT
);

CREATE TABLE arecdet
(
	pardcoddet character varying(25) NOT NULL,
	fardcodrec character varying(25) NOT NULL,
	fardcoding character varying(25) NOT NULL,
	cardcaning numeric(12,2) NOT NULL,
	cardfeccre timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	cardfecmod timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_arecdet PRIMARY KEY (pardcoddet),
	CONSTRAINT UQ_arecdet_receta_ingrediente UNIQUE (fardcodrec, fardcoding),
	CONSTRAINT CK_arecdet_cantidad CHECK (cardcaning > 0),
	CONSTRAINT FK_arecdet_areceta FOREIGN KEY (fardcodrec)
		REFERENCES areceta (parecodrec) ON DELETE CASCADE,
	CONSTRAINT FK_arecdet_aingred FOREIGN KEY (fardcoding)
		REFERENCES aingred (paigcoding) ON DELETE RESTRICT
);
CREATE INDEX IX_arecdet_ingrediente ON arecdet (fardcoding);

-- Tabla nueva: las mesas del local. Va aquí porque apedido la necesita.
CREATE TABLE amesas
(
	pamscodmes character varying(10) NOT NULL,
	camsnommes character varying(50) NOT NULL,
	camscapmes integer NOT NULL DEFAULT 4,
	camsestmes boolean NOT NULL DEFAULT true,
	CONSTRAINT PK_amesas PRIMARY KEY (pamscodmes),
	CONSTRAINT CK_amesas_capacidad CHECK (camscapmes > 0)
);

CREATE TABLE apedido
(
	papecodped character varying(25) NOT NULL,
	capecodmes character varying(10) NOT NULL,
	fapecodusu character varying(25),
	capeestped character varying(20) NOT NULL DEFAULT 'EN PREPARACION',
	capeobsped character varying(200) NOT NULL DEFAULT '',
	capetotped numeric(12,2) NOT NULL DEFAULT 0,
	capefeccre timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	capefecmod timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_apedido PRIMARY KEY (papecodped),
	CONSTRAINT CK_apedido_estado CHECK (capeestped IN ('EN PREPARACION', 'ENTREGADO', 'CANCELADO')),
	CONSTRAINT CK_apedido_total CHECK (capetotped >= 0),
	CONSTRAINT FK_apedido_amesas FOREIGN KEY (capecodmes)
		REFERENCES amesas (pamscodmes) ON DELETE RESTRICT,
	CONSTRAINT FK_apedido_aususis FOREIGN KEY (fapecodusu)
		REFERENCES aususis (pauscodusu) ON DELETE RESTRICT
);
CREATE INDEX IX_apedido_estado_fecha ON apedido (capeestped, capefeccre);
CREATE INDEX IX_apedido_mesa ON apedido (capecodmes);

CREATE TABLE apeddet
(
	ppdecoddet character varying(25) NOT NULL,
	fpdecodped character varying(25) NOT NULL,
	fpdecodpro character varying(25) NOT NULL,
	cpdecanpro integer NOT NULL,
	cpdepreuni numeric(9,2) NOT NULL,
	cpdefeccre timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_apeddet PRIMARY KEY (ppdecoddet),
	CONSTRAINT CK_apeddet_cantidad CHECK (cpdecanpro > 0),
	CONSTRAINT CK_apeddet_precio CHECK (cpdepreuni >= 0),
	CONSTRAINT FK_apeddet_apedido FOREIGN KEY (fpdecodped)
		REFERENCES apedido (papecodped) ON DELETE CASCADE,
	CONSTRAINT FK_apeddet_aproduc FOREIGN KEY (fpdecodpro)
		REFERENCES aproduc (papdcodpro) ON DELETE RESTRICT
);
CREATE INDEX IX_apeddet_pedido ON apeddet (fpdecodped);
CREATE INDEX IX_apeddet_producto ON apeddet (fpdecodpro);

-- ---------------------------------------------------------------------
-- 3. Tablas nuevas para la web (además de amesas, creada arriba)
-- ---------------------------------------------------------------------

-- Un pedido puede tener varios pagos: así se divide la cuenta o se paga
-- una parte en efectivo y otra con QR.
CREATE TABLE apagos
(
	papgcodpag character varying(25) NOT NULL,
	fapgcodped character varying(25) NOT NULL,
	fapgcodusu character varying(25) NOT NULL,
	capgmetpag character varying(10) NOT NULL,
	capgmonpag numeric(12,2) NOT NULL,
	capgrefpag character varying(100) NOT NULL DEFAULT '',
	capgestpag boolean NOT NULL DEFAULT true,
	capgfeccre timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_apagos PRIMARY KEY (papgcodpag),
	CONSTRAINT CK_apagos_metodo CHECK (capgmetpag IN ('EFECTIVO', 'QR')),
	CONSTRAINT CK_apagos_monto CHECK (capgmonpag > 0),
	CONSTRAINT FK_apagos_apedido FOREIGN KEY (fapgcodped)
		REFERENCES apedido (papecodped) ON DELETE RESTRICT,
	CONSTRAINT FK_apagos_aususis FOREIGN KEY (fapgcodusu)
		REFERENCES aususis (pauscodusu) ON DELETE RESTRICT
);
CREATE INDEX IX_apagos_pedido ON apagos (fapgcodped);

CREATE TABLE acompra
(
	pacmcodcom character varying(25) NOT NULL,
	facmcodpro character varying(25) NOT NULL,
	facmcodusu character varying(25) NOT NULL,
	cacmnumfac character varying(50) NOT NULL DEFAULT '',
	cacmfeccom date NOT NULL DEFAULT CURRENT_DATE,
	cacmtotcom numeric(12,2) NOT NULL DEFAULT 0,
	cacmestcom boolean NOT NULL DEFAULT true,
	cacmfeccre timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	cacmfecmod timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_acompra PRIMARY KEY (pacmcodcom),
	CONSTRAINT CK_acompra_total CHECK (cacmtotcom >= 0),
	CONSTRAINT FK_acompra_aprovee FOREIGN KEY (facmcodpro)
		REFERENCES aprovee (papvcodpro) ON DELETE RESTRICT,
	CONSTRAINT FK_acompra_aususis FOREIGN KEY (facmcodusu)
		REFERENCES aususis (pauscodusu) ON DELETE RESTRICT
);
CREATE INDEX IX_acompra_proveedor ON acompra (facmcodpro);

-- Cada línea compra UN ingrediente o UN producto (una bebida, por ejemplo).
CREATE TABLE acomdet
(
	pacdcoddet character varying(25) NOT NULL,
	facdcodcom character varying(25) NOT NULL,
	facdcoding character varying(25),
	facdcodpro character varying(25),
	cacdcancom numeric(12,2) NOT NULL,
	cacdpreuni numeric(12,4) NOT NULL,
	cacdfeccre timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT PK_acomdet PRIMARY KEY (pacdcoddet),
	CONSTRAINT CK_acomdet_cantidad CHECK (cacdcancom > 0),
	CONSTRAINT CK_acomdet_precio CHECK (cacdpreuni >= 0),
	CONSTRAINT CK_acomdet_uno_solo CHECK ((facdcoding IS NULL) <> (facdcodpro IS NULL)),
	CONSTRAINT FK_acomdet_acompra FOREIGN KEY (facdcodcom)
		REFERENCES acompra (pacmcodcom) ON DELETE CASCADE,
	CONSTRAINT FK_acomdet_aingred FOREIGN KEY (facdcoding)
		REFERENCES aingred (paigcoding) ON DELETE RESTRICT,
	CONSTRAINT FK_acomdet_aproduc FOREIGN KEY (facdcodpro)
		REFERENCES aproduc (papdcodpro) ON DELETE RESTRICT
);
CREATE INDEX IX_acomdet_compra ON acomdet (facdcodcom);

-- ---------------------------------------------------------------------
-- 4. Diccionario de datos (pgAdmin lo muestra en cada tabla y columna)
-- ---------------------------------------------------------------------

COMMENT ON TABLE xnumcor IS 'Último número usado por cada tabla para generar códigos';
COMMENT ON COLUMN xnumcor.pxnctipcor IS 'Nombre de la tabla que usa el correlativo';
COMMENT ON COLUMN xnumcor.cxncnumcor IS 'Último número entregado';

COMMENT ON TABLE acatpro IS 'Categorías de productos';
COMMENT ON COLUMN acatpro.pacpcodcat IS 'Código de la categoría';
COMMENT ON COLUMN acatpro.cacpnomcat IS 'Nombre de la categoría';
COMMENT ON COLUMN acatpro.cacpestcat IS 'Estado: true habilitada, false inhabilitada';

COMMENT ON TABLE aproduc IS 'Productos que se venden: platos y bebidas';
COMMENT ON COLUMN aproduc.papdcodpro IS 'Código del producto';
COMMENT ON COLUMN aproduc.capdnompro IS 'Nombre';
COMMENT ON COLUMN aproduc.capddespro IS 'Descripción';
COMMENT ON COLUMN aproduc.capdpreven IS 'Precio de venta';
COMMENT ON COLUMN aproduc.capdpremin IS 'Precio mínimo de venta';
COMMENT ON COLUMN aproduc.capdconinv IS 'Control de inventario: true bebidas (stock propio), false comidas (usan receta)';
COMMENT ON COLUMN aproduc.capdstopro IS 'Stock disponible, para bebidas';
COMMENT ON COLUMN aproduc.capdestpro IS 'Estado: true habilitado, false inhabilitado';
COMMENT ON COLUMN aproduc.capdcodbar IS 'Código de barras';
COMMENT ON COLUMN aproduc.capdvolpro IS 'Volumen o contenido';
COMMENT ON COLUMN aproduc.capdunimed IS 'Unidad de medida del volumen';
COMMENT ON COLUMN aproduc.capdmarpro IS 'Marca';
COMMENT ON COLUMN aproduc.capdfotpro IS 'Foto en texto Base64';
COMMENT ON COLUMN aproduc.capdfeccre IS 'Fecha de creación';
COMMENT ON COLUMN aproduc.capdfecmod IS 'Fecha de última modificación';
COMMENT ON COLUMN aproduc.fapdcodcat IS 'Categoría del producto';

COMMENT ON TABLE aperson IS 'Datos personales de usuarios, empleados y proveedores';
COMMENT ON COLUMN aperson.papscodper IS 'Código de la persona';
COMMENT ON COLUMN aperson.capsestper IS 'Estado: true habilitada, false inhabilitada';
COMMENT ON COLUMN aperson.capstipper IS 'Tipo de persona: NATURAL o EXTRANJERA';
COMMENT ON COLUMN aperson.capstipdoc IS 'Tipo de documento: CI o PASAPORTE';
COMMENT ON COLUMN aperson.capsnumdoc IS 'Número de documento, no se repite';
COMMENT ON COLUMN aperson.capsnomper IS 'Nombres';
COMMENT ON COLUMN aperson.capsapepat IS 'Apellido paterno';
COMMENT ON COLUMN aperson.capsapemat IS 'Apellido materno';
COMMENT ON COLUMN aperson.capsdirper IS 'Dirección';
COMMENT ON COLUMN aperson.capstelper IS 'Teléfono';
COMMENT ON COLUMN aperson.capscorele IS 'Correo electrónico';
COMMENT ON COLUMN aperson.capsfeccre IS 'Fecha de creación';
COMMENT ON COLUMN aperson.capsfecmod IS 'Fecha de última modificación';

COMMENT ON TABLE aprovee IS 'Proveedores';
COMMENT ON COLUMN aprovee.papvcodpro IS 'Código del proveedor';
COMMENT ON COLUMN aprovee.fapvcodper IS 'Persona que es el proveedor';
COMMENT ON COLUMN aprovee.capvestpro IS 'Estado: true habilitado, false inhabilitado';
COMMENT ON COLUMN aprovee.capvrazsoc IS 'Razón social';
COMMENT ON COLUMN aprovee.capvnitpro IS 'NIT';
COMMENT ON COLUMN aprovee.capvbannom IS 'Nombre del banco';
COMMENT ON COLUMN aprovee.capvnumcue IS 'Número de cuenta bancaria';
COMMENT ON COLUMN aprovee.capvnomcon IS 'Nombre del contacto';
COMMENT ON COLUMN aprovee.capvtelcon IS 'Teléfono del contacto';
COMMENT ON COLUMN aprovee.capvfeccre IS 'Fecha de creación';
COMMENT ON COLUMN aprovee.capvfecmod IS 'Fecha de última modificación';

COMMENT ON TABLE aemplea IS 'Datos laborales de los empleados';
COMMENT ON COLUMN aemplea.paelcodemp IS 'Código del empleado';
COMMENT ON COLUMN aemplea.faelcodper IS 'Persona que es el empleado';
COMMENT ON COLUMN aemplea.caeltipemp IS 'Cargo: COCINERO, BARTENDER, MESERO, ADMIN o CAJERO';
COMMENT ON COLUMN aemplea.caelfecing IS 'Fecha de ingreso';
COMMENT ON COLUMN aemplea.caelfecsal IS 'Fecha de salida';
COMMENT ON COLUMN aemplea.caelsalemp IS 'Salario';
COMMENT ON COLUMN aemplea.caelestemp IS 'Estado: true activo, false inactivo';
COMMENT ON COLUMN aemplea.caelfeccre IS 'Fecha de creación';
COMMENT ON COLUMN aemplea.caelfecmod IS 'Fecha de última modificación';

COMMENT ON TABLE aususis IS 'Usuarios que pueden entrar al sistema';
COMMENT ON COLUMN aususis.pauscodusu IS 'Código del usuario';
COMMENT ON COLUMN aususis.fauscodper IS 'Persona dueña del usuario; cada persona tiene un solo usuario';
COMMENT ON COLUMN aususis.causnomlog IS 'Nombre con el que inicia sesión';
COMMENT ON COLUMN aususis.causpasswo IS 'Hash de la contraseña; nunca se guarda la contraseña real';
COMMENT ON COLUMN aususis.causactpas IS 'true si debe crear una contraseña nueva al entrar';
COMMENT ON COLUMN aususis.causrolusu IS 'Rol: ADMINISTRADOR, MESERO o CLIENTE';
COMMENT ON COLUMN aususis.causselusu IS 'Sello de seguridad: al cambiar, cierra las sesiones abiertas del usuario';
COMMENT ON COLUMN aususis.causestusu IS 'Estado: true habilitado, false inhabilitado';
COMMENT ON COLUMN aususis.causfeccre IS 'Fecha de creación';
COMMENT ON COLUMN aususis.causfecmod IS 'Fecha de última modificación';

COMMENT ON TABLE aingred IS 'Ingredientes de cocina y su stock';
COMMENT ON COLUMN aingred.paigcoding IS 'Código del ingrediente';
COMMENT ON COLUMN aingred.caignoming IS 'Nombre';
COMMENT ON COLUMN aingred.caigcaning IS 'Cantidad en stock';
COMMENT ON COLUMN aingred.caigunimed IS 'Unidad de medida del stock, por ejemplo GR';
COMMENT ON COLUMN aingred.caigesting IS 'Estado: true habilitado, false inhabilitado';
COMMENT ON COLUMN aingred.caigfeccre IS 'Fecha de creación';
COMMENT ON COLUMN aingred.caigfecmod IS 'Fecha de última modificación';

COMMENT ON TABLE areceta IS 'Receta de un producto; cada producto tiene como máximo una';
COMMENT ON COLUMN areceta.parecodrec IS 'Código de la receta';
COMMENT ON COLUMN areceta.farecodpro IS 'Producto que se prepara con la receta';
COMMENT ON COLUMN areceta.carecaning IS 'Peso total de los ingredientes';
COMMENT ON COLUMN areceta.careestrec IS 'Estado: true habilitada, false inhabilitada';
COMMENT ON COLUMN areceta.carefeccre IS 'Fecha de creación';
COMMENT ON COLUMN areceta.carefecmod IS 'Fecha de última modificación';

COMMENT ON TABLE arecdet IS 'Ingredientes de cada receta';
COMMENT ON COLUMN arecdet.pardcoddet IS 'Código del detalle';
COMMENT ON COLUMN arecdet.fardcodrec IS 'Receta a la que pertenece';
COMMENT ON COLUMN arecdet.fardcoding IS 'Ingrediente usado';
COMMENT ON COLUMN arecdet.cardcaning IS 'Cantidad del ingrediente para preparar una unidad';
COMMENT ON COLUMN arecdet.cardfeccre IS 'Fecha de creación';
COMMENT ON COLUMN arecdet.cardfecmod IS 'Fecha de última modificación';

COMMENT ON TABLE amesas IS 'Mesas del local';
COMMENT ON COLUMN amesas.pamscodmes IS 'Código de la mesa, por ejemplo M1';
COMMENT ON COLUMN amesas.camsnommes IS 'Nombre visible, por ejemplo Mesa 1';
COMMENT ON COLUMN amesas.camscapmes IS 'Cantidad de personas que entran';
COMMENT ON COLUMN amesas.camsestmes IS 'Estado: true en uso, false fuera de uso';

COMMENT ON TABLE apedido IS 'Pedidos';
COMMENT ON COLUMN apedido.papecodped IS 'Código del pedido';
COMMENT ON COLUMN apedido.capecodmes IS 'Mesa del pedido. Es clave foránea aunque empiece con c: conserva el nombre que ya usaba el código';
COMMENT ON COLUMN apedido.fapecodusu IS 'Usuario que registró el pedido';
COMMENT ON COLUMN apedido.capeestped IS 'Estado: EN PREPARACION, ENTREGADO o CANCELADO';
COMMENT ON COLUMN apedido.capeobsped IS 'Observación, por ejemplo sin cebolla';
COMMENT ON COLUMN apedido.capetotped IS 'Total del pedido';
COMMENT ON COLUMN apedido.capefeccre IS 'Fecha y hora del pedido';
COMMENT ON COLUMN apedido.capefecmod IS 'Fecha de última modificación';

COMMENT ON TABLE apeddet IS 'Productos de cada pedido';
COMMENT ON COLUMN apeddet.ppdecoddet IS 'Código del detalle';
COMMENT ON COLUMN apeddet.fpdecodped IS 'Pedido al que pertenece';
COMMENT ON COLUMN apeddet.fpdecodpro IS 'Producto pedido';
COMMENT ON COLUMN apeddet.cpdecanpro IS 'Cantidad pedida';
COMMENT ON COLUMN apeddet.cpdepreuni IS 'Precio unitario en el momento de la venta';
COMMENT ON COLUMN apeddet.cpdefeccre IS 'Fecha de creación';

COMMENT ON TABLE apagos IS 'Pagos de los pedidos; un pedido puede tener varios';
COMMENT ON COLUMN apagos.papgcodpag IS 'Código del pago';
COMMENT ON COLUMN apagos.fapgcodped IS 'Pedido que se paga';
COMMENT ON COLUMN apagos.fapgcodusu IS 'Usuario que cobró';
COMMENT ON COLUMN apagos.capgmetpag IS 'Método de pago: EFECTIVO o QR';
COMMENT ON COLUMN apagos.capgmonpag IS 'Monto pagado';
COMMENT ON COLUMN apagos.capgrefpag IS 'Número de comprobante del pago con QR';
COMMENT ON COLUMN apagos.capgestpag IS 'Estado: true válido, false anulado';
COMMENT ON COLUMN apagos.capgfeccre IS 'Fecha y hora del pago';

COMMENT ON TABLE acompra IS 'Compras a proveedores';
COMMENT ON COLUMN acompra.pacmcodcom IS 'Código de la compra';
COMMENT ON COLUMN acompra.facmcodpro IS 'Proveedor';
COMMENT ON COLUMN acompra.facmcodusu IS 'Usuario que registró la compra';
COMMENT ON COLUMN acompra.cacmnumfac IS 'Número de factura o recibo';
COMMENT ON COLUMN acompra.cacmfeccom IS 'Fecha de la compra';
COMMENT ON COLUMN acompra.cacmtotcom IS 'Total de la compra';
COMMENT ON COLUMN acompra.cacmestcom IS 'Estado: true válida, false anulada';
COMMENT ON COLUMN acompra.cacmfeccre IS 'Fecha de creación';
COMMENT ON COLUMN acompra.cacmfecmod IS 'Fecha de última modificación';

COMMENT ON TABLE acomdet IS 'Detalle de cada compra; cada línea es un ingrediente o un producto';
COMMENT ON COLUMN acomdet.pacdcoddet IS 'Código del detalle';
COMMENT ON COLUMN acomdet.facdcodcom IS 'Compra a la que pertenece';
COMMENT ON COLUMN acomdet.facdcoding IS 'Ingrediente comprado; vacío si la línea es de un producto';
COMMENT ON COLUMN acomdet.facdcodpro IS 'Producto comprado; vacío si la línea es de un ingrediente';
COMMENT ON COLUMN acomdet.cacdcancom IS 'Cantidad comprada';
COMMENT ON COLUMN acomdet.cacdpreuni IS 'Precio de compra por unidad';
COMMENT ON COLUMN acomdet.cacdfeccre IS 'Fecha de creación';

COMMIT;
