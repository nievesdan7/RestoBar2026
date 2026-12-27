# Diccionario de datos de RestoBar Web

Cada nombre de columna se arma con cuatro partes. Por ejemplo, `papdcodpro` es `p` (clave primaria) + `apd` (tabla productos) + `cod` (código) + `pro` (producto).

| Primera letra | Significado |
|---|---|
| `p` | Clave primaria: identifica cada fila |
| `f` | Clave foránea: apunta a otra tabla |
| `c` | Campo común |

Terminaciones frecuentes: `est` es estado, `nom` es nombre, `can` es cantidad, `tot` es total, `feccre` es fecha de creación y `fecmod` es fecha de modificación.

Una deuda no se guarda en una columna: se calcula restando al total del pedido (`capetotped`) la suma de sus pagos válidos en `apagos`.


## `xnumcor`

Último número usado por cada tabla para generar códigos.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `pxnctipcor` | varchar(25) | Sí | Nombre de la tabla que usa el correlativo |
| `cxncnumcor` | numeric(9,0) | No | Último número entregado |

## `xactbas`

Scripts de la carpeta `BaseDatos` que la página ya ejecutó. La crea la propia página.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `pxabnomarc` | varchar(100) | Sí | Nombre del script |
| `cxabfeceje` | timestamp | Sí | Fecha y hora en que se ejecutó |

## `acatpro`

Categorías de productos.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `pacpcodcat` | varchar(25) | Sí | Código de la categoría |
| `cacpnomcat` | varchar(100) | Sí | Nombre de la categoría |
| `cacpestcat` | boolean | No | Estado: true habilitada, false inhabilitada |

## `aproduc`

Productos que se venden: platos y bebidas.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `papdcodpro` | varchar(25) | Sí | Código del producto |
| `capdnompro` | varchar(100) | No | Nombre |
| `capddespro` | varchar(500) | No | Descripción |
| `capdpreven` | numeric(9,2) | No | Precio de venta |
| `capdpremin` | numeric(9,2) | No | Precio mínimo de venta |
| `capdconinv` | boolean | No | Control de inventario: true bebidas (stock propio), false comidas (usan receta) |
| `capdstopro` | integer | No | Stock disponible, para bebidas |
| `capdestpro` | boolean | No | Estado: true habilitado, false inhabilitado |
| `capdcodbar` | varchar(100) | No | Código de barras |
| `capdvolpro` | numeric(9,2) | No | Volumen o contenido |
| `capdunimed` | varchar(5) | No | Unidad de medida del volumen |
| `capdmarpro` | varchar(100) | No | Marca |
| `capdfotpro` | varchar | No | Foto en texto Base64 |
| `capdfeccre` | timestamp | No | Fecha de creación |
| `capdfecmod` | timestamp | No | Fecha de última modificación |
| `fapdcodcat` | varchar(25) | Sí | Categoría del producto. Apunta a `acatpro` |
| `capdstomin` | integer | Sí | Avisar cuando el stock llegue a esta cantidad; 0 avisa solo al agotarse |

## `aperson`

Datos personales de usuarios, empleados y proveedores.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `papscodper` | varchar(25) | Sí | Código de la persona |
| `capsestper` | boolean | No | Estado: true habilitada, false inhabilitada |
| `capstipper` | varchar(20) | No | Tipo de persona: NATURAL o EXTRANJERA |
| `capstipdoc` | varchar(10) | No | Tipo de documento: CI o PASAPORTE |
| `capsnumdoc` | varchar(20) | Sí | Número de documento, no se repite |
| `capsnomper` | varchar(150) | Sí | Nombres |
| `capsapepat` | varchar(100) | No | Apellido paterno |
| `capsapemat` | varchar(100) | No | Apellido materno |
| `capsdirper` | varchar(255) | No | Dirección |
| `capstelper` | varchar(20) | No | Teléfono |
| `capscorele` | varchar(100) | No | Correo electrónico |
| `capsfeccre` | timestamp | No | Fecha de creación |
| `capsfecmod` | timestamp | No | Fecha de última modificación |

## `aprovee`

Proveedores.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `papvcodpro` | varchar(25) | Sí | Código del proveedor |
| `fapvcodper` | varchar(25) | No | Persona que es el proveedor; vacío si es una empresa. Apunta a `aperson` |
| `capvestpro` | boolean | No | Estado: true habilitado, false inhabilitado |
| `capvrazsoc` | varchar(50) | No | Razón social |
| `capvnitpro` | varchar(50) | No | NIT |
| `capvbannom` | varchar(100) | No | Nombre del banco |
| `capvnumcue` | varchar(50) | No | Número de cuenta bancaria |
| `capvnomcon` | varchar(100) | No | Nombre del contacto |
| `capvtelcon` | varchar(20) | No | Teléfono del contacto |
| `capvfeccre` | timestamp | No | Fecha de creación |
| `capvfecmod` | timestamp | No | Fecha de última modificación |

## `aemplea`

Datos laborales de los empleados.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `paelcodemp` | varchar(25) | Sí | Código del empleado |
| `faelcodper` | varchar(25) | Sí | Persona que es el empleado. Apunta a `aperson` |
| `caeltipemp` | varchar(50) | No | Cargo: COCINERO, BARTENDER, MESERO, ADMIN o CAJERO |
| `caelfecing` | date | Sí | Fecha de ingreso |
| `caelfecsal` | date | No | Fecha de salida |
| `caelsalemp` | numeric(10,2) | No | Salario |
| `caelestemp` | boolean | No | Estado: true activo, false inactivo |
| `caelfeccre` | timestamp | No | Fecha de creación |
| `caelfecmod` | timestamp | No | Fecha de última modificación |

## `aususis`

Usuarios que pueden entrar al sistema.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `pauscodusu` | varchar(25) | Sí | Código del usuario |
| `fauscodper` | varchar(25) | Sí | Persona dueña del usuario; cada persona tiene un solo usuario. Apunta a `aperson` |
| `causnomlog` | varchar(30) | Sí | Nombre con el que inicia sesión |
| `causpasswo` | varchar(255) | Sí | Hash de la contraseña; nunca se guarda la contraseña real |
| `causactpas` | boolean | Sí | true si debe crear una contraseña nueva al entrar |
| `causrolusu` | varchar(20) | Sí | Rol: ADMINISTRADOR, MESERO o CLIENTE |
| `causselusu` | varchar(50) | Sí | Sello de seguridad: al cambiar, cierra las sesiones abiertas del usuario |
| `causestusu` | boolean | Sí | Estado: true habilitado, false inhabilitado |
| `causfeccre` | timestamp | Sí | Fecha de creación |
| `causfecmod` | timestamp | Sí | Fecha de última modificación |

## `aingred`

Ingredientes de cocina y su stock.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `paigcoding` | varchar(25) | Sí | Código del ingrediente |
| `caignoming` | varchar(100) | Sí | Nombre |
| `caigcaning` | numeric(12,2) | Sí | Cantidad en stock |
| `caigunimed` | varchar(5) | Sí | Unidad de medida del stock, por ejemplo GR |
| `caigesting` | boolean | Sí | Estado: true habilitado, false inhabilitado |
| `caigfeccre` | timestamp | Sí | Fecha de creación |
| `caigfecmod` | timestamp | Sí | Fecha de última modificación |
| `caigcanmin` | numeric(12,2) | Sí | Avisar cuando el stock llegue a esta cantidad; 0 avisa solo al agotarse |

## `areceta`

Receta de un producto; cada producto tiene como máximo una.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `parecodrec` | varchar(25) | Sí | Código de la receta |
| `farecodpro` | varchar(25) | Sí | Producto que se prepara con la receta. Apunta a `aproduc` |
| `carecaning` | numeric(12,2) | Sí | Peso total de los ingredientes |
| `careestrec` | boolean | Sí | Estado: true habilitada, false inhabilitada |
| `carefeccre` | timestamp | Sí | Fecha de creación |
| `carefecmod` | timestamp | Sí | Fecha de última modificación |

## `arecdet`

Ingredientes de cada receta.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `pardcoddet` | varchar(25) | Sí | Código del detalle |
| `fardcodrec` | varchar(25) | Sí | Receta a la que pertenece. Apunta a `areceta` |
| `fardcoding` | varchar(25) | Sí | Ingrediente usado. Apunta a `aingred` |
| `cardcaning` | numeric(12,2) | Sí | Cantidad del ingrediente para preparar una unidad |
| `cardfeccre` | timestamp | Sí | Fecha de creación |
| `cardfecmod` | timestamp | Sí | Fecha de última modificación |

## `amesas`

Mesas del local.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `pamscodmes` | varchar(10) | Sí | Código de la mesa: M1, M2... o BARRA. De M1 a M14 tienen su lugar en el plano |
| `camsnommes` | varchar(50) | Sí | Nombre visible, por ejemplo Mesa 1 |
| `camscapmes` | integer | Sí | Cantidad de personas que entran. Depende del tipo |
| `camsestmes` | boolean | Sí | Estado: true en uso, false fuera de uso |
| `camstipmes` | varchar(12) | Sí | Tipo de mesa, para su dibujo: CUADRADA, RECTANGULAR, REDONDA o BARRA |
| `camsclaqr` | varchar(32) | No | Clave al azar del QR de la mesa; vacía si nunca se generó |

## `apedido`

Pedidos.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `papecodped` | varchar(25) | Sí | Código del pedido |
| `capecodmes` | varchar(10) | Sí | Mesa del pedido. Es clave foránea aunque empiece con c: conserva el nombre que ya usaba el código. Apunta a `amesas` |
| `fapecodusu` | varchar(25) | No | Usuario que registró el pedido; vacío si lo hizo el cliente con el QR de su mesa. Apunta a `aususis` |
| `capeestped` | varchar(20) | Sí | Estado: EN PREPARACION, ENTREGADO o CANCELADO |
| `capeobsped` | varchar(200) | Sí | Observación, por ejemplo sin cebolla |
| `capetotped` | numeric(12,2) | Sí | Total del pedido |
| `capefeccre` | timestamp | Sí | Fecha y hora del pedido |
| `capefecmod` | timestamp | Sí | Fecha de última modificación |
| `capeclaenv` | varchar(36) | No | Clave única de cada envío, para no registrar dos veces el mismo pedido |

## `apeddet`

Productos de cada pedido.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `ppdecoddet` | varchar(25) | Sí | Código del detalle |
| `fpdecodped` | varchar(25) | Sí | Pedido al que pertenece. Apunta a `apedido` |
| `fpdecodpro` | varchar(25) | Sí | Producto pedido. Apunta a `aproduc` |
| `cpdecanpro` | integer | Sí | Cantidad pedida |
| `cpdepreuni` | numeric(9,2) | Sí | Precio unitario en el momento de la venta |
| `cpdefeccre` | timestamp | Sí | Fecha de creación |

## `aconsum`

Stock que descontó cada línea de un pedido; cada fila es un ingrediente o un producto.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `pacscodcon` | varchar(25) | Sí | Código del consumo |
| `facscoddet` | varchar(25) | Sí | Línea del pedido que lo descontó. Apunta a `apeddet` |
| `facscoding` | varchar(25) | No | Ingrediente descontado; vacío si fue un producto. Apunta a `aingred` |
| `facscodpro` | varchar(25) | No | Producto por unidad descontado; vacío si fue un ingrediente. Apunta a `aproduc` |
| `cacscancon` | numeric(12,2) | Sí | Cantidad descontada |

## `apagos`

Pagos de los pedidos; un pedido puede tener varios.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `papgcodpag` | varchar(25) | Sí | Código del pago |
| `fapgcodped` | varchar(25) | Sí | Pedido que se paga. Apunta a `apedido` |
| `fapgcodusu` | varchar(25) | Sí | Usuario que cobró. Apunta a `aususis` |
| `capgmetpag` | varchar(10) | Sí | Método de pago: EFECTIVO o QR |
| `capgmonpag` | numeric(12,2) | Sí | Monto pagado |
| `capgrefpag` | varchar(100) | Sí | Número de comprobante del pago con QR |
| `capgestpag` | boolean | Sí | Estado: true válido, false anulado |
| `capgfeccre` | timestamp | Sí | Fecha y hora del pago |

## `acompra`

Compras a proveedores.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `pacmcodcom` | varchar(25) | Sí | Código de la compra |
| `facmcodpro` | varchar(25) | Sí | Proveedor. Apunta a `aprovee` |
| `facmcodusu` | varchar(25) | Sí | Usuario que registró la compra. Apunta a `aususis` |
| `cacmnumfac` | varchar(50) | Sí | Número de factura o recibo |
| `cacmfeccom` | date | Sí | Fecha de la compra |
| `cacmtotcom` | numeric(12,2) | Sí | Total de la compra |
| `cacmestcom` | boolean | Sí | Estado: true válida, false anulada |
| `cacmfeccre` | timestamp | Sí | Fecha de creación |
| `cacmfecmod` | timestamp | Sí | Fecha de última modificación |
| `cacmclaenv` | varchar(36) | No | Clave única de cada envío, para no registrar dos veces la misma compra |

## `acomdet`

Detalle de cada compra; cada línea es un ingrediente o un producto.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `pacdcoddet` | varchar(25) | Sí | Código del detalle |
| `facdcodcom` | varchar(25) | Sí | Compra a la que pertenece. Apunta a `acompra` |
| `facdcoding` | varchar(25) | No | Ingrediente comprado; vacío si la línea es de un producto. Apunta a `aingred` |
| `facdcodpro` | varchar(25) | No | Producto comprado; vacío si la línea es de un ingrediente. Apunta a `aproduc` |
| `cacdcancom` | numeric(12,2) | Sí | Cantidad comprada, en la unidad del ingrediente o en unidades del producto |
| `cacdpreuni` | numeric(12,4) | Sí | Precio de compra por unidad |
| `cacdfeccre` | timestamp | Sí | Fecha de creación |
| `cacdsubtot` | numeric(12,2) | Sí | Monto pagado por la línea |

## `amermas`

Mermas: stock que se descontó por roturas, vencimientos o pérdidas.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `pamrcodmer` | varchar(25) | Sí | Código de la merma |
| `famrcoding` | varchar(25) | No | Ingrediente perdido; vacío si fue un producto. Apunta a `aingred` |
| `famrcodpro` | varchar(25) | No | Producto por unidad perdido; vacío si fue un ingrediente. Apunta a `aproduc` |
| `famrcodusu` | varchar(25) | Sí | Usuario que la registró. Apunta a `aususis` |
| `camrcanmer` | numeric(12,2) | Sí | Cantidad descontada, en la unidad del ingrediente o en unidades del producto |
| `camrmotmer` | varchar(10) | Sí | Motivo: ROTURA, VENCIDO, CONTEO (se contó y había menos) u OTRO |
| `camrobsmer` | varchar(200) | Sí | Detalle; obligatorio si el motivo es OTRO |
| `camrestmer` | boolean | Sí | Estado: true válida, false anulada (su stock volvió) |
| `camrfeccre` | timestamp | Sí | Fecha de creación |
| `camrfecmod` | timestamp | Sí | Fecha de última modificación |
| `camrclaenv` | varchar(36) | Sí | Clave única de cada envío, para no descontar dos veces la misma merma |

## `anegoci`

Datos del local que salen en los recibos; tiene una sola fila.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `pangcodneg` | integer | Sí | Siempre 1 |
| `cangnomneg` | varchar(60) | Sí | Nombre del local |
| `cangdirneg` | varchar(150) | Sí | Dirección; vacía no sale en el recibo |
| `cangtelneg` | varchar(50) | Sí | Teléfono; vacío no sale en el recibo |
| `cangnitneg` | varchar(30) | Sí | NIT; vacío no sale en el recibo |
| `cangpieneg` | varchar(150) | Sí | Mensaje al final del recibo |

## `aimpres`

Impresoras térmicas para imprimir directo, sin ventana del navegador.

| Columna | Tipo | Obligatorio | Descripción |
|---|---|---|---|
| `paimcodimp` | varchar(25) | Sí | Código de la impresora |
| `caimnomimp` | varchar(50) | Sí | Nombre visible, por ejemplo Cocina |
| `caimdesimp` | varchar(10) | Sí | Qué imprime: COCINA comandas, CAJA recibos |
| `caimtipcon` | varchar(10) | Sí | Conexión: RED por cable de red, WINDOWS instalada en la PC servidor |
| `caimdirimp` | varchar(150) | Sí | Dirección IP si es de RED, o su nombre en Windows |
| `caimpueimp` | integer | Sí | Puerto de red, normalmente 9100 |
| `caimcolimp` | integer | Sí | Letras por línea: 48 para papel de 80 mm, 32 para 58 mm |
| `caimestimp` | boolean | Sí | Estado: true habilitada, false inhabilitada |
