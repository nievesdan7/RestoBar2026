# RestoBar Web

Página web del restobar para PC y celular. Está hecha con C# (ASP.NET Core, .NET 10) y PostgreSQL. No modifica ni necesita el programa de escritorio.

## Instalar por primera vez

1. **Visual Studio.** Abre *Visual Studio Installer > Modificar* y marca **Desarrollo de ASP.NET y web**.
2. **Base de datos.** En pgAdmin crea una base de datos vacía llamada `restobarweb`. No hace falta ejecutar ningún script: la página crea las tablas la primera vez que se abre. Tu base anterior, `restobar2026`, no se toca.
3. **Proyecto.** Abre `RestoBar.Web/RestoBar.Web.slnx` en Visual Studio.
4. **Contraseña de PostgreSQL.** Clic derecho en el proyecto `RestoBar.Web`, *Administrar secretos de usuario*, y pega esto con tu contraseña:

   ```json
   {
     "BaseDatos:Clave": "tu contraseña de PostgreSQL"
   }
   ```

   Ese archivo queda en tu PC, fuera de la carpeta del proyecto, y nunca se sube a GitHub. Si tu servidor, puerto o usuario son distintos, cámbialos en `appsettings.json`.
5. **Ejecutar.** Presiona F5. Se abre `http://localhost:5080` y te pide crear al administrador.

**Si el servidor se apaga solo al elegir una foto** ("localhost rechazó la conexión"), ejecuta con Ctrl+F5 en lugar de F5. Es un problema conocido entre Visual Studio y Brave, y no pierde lo que ya guardaste.

## Actualizar

Haz *Pull* y presiona F5. Si la nueva versión trae cambios en la base de datos, la página los aplica sola en la primera visita, sin borrar lo que ya cargaste. Si algo falla, muestra qué script fue y por qué.

## Entrar desde el celular

1. Conecta el celular al mismo wifi que la PC.
2. En la PC abre una consola, escribe `ipconfig` y busca *Dirección IPv4*, por ejemplo `192.168.1.10`.
3. En el celular entra a `http://192.168.1.10:5080` con la dirección de tu PC.

Si no carga, permite el acceso cuando lo pregunte el Firewall de Windows y comprueba que la red esté marcada como *Privada*. No hace falta internet.

La conexión dentro del local usa HTTP, sin cifrar. Por eso el wifi del personal debe tener contraseña y estar separado del wifi de los clientes. Para que los clientes pidan con el QR, su wifi tiene que llegar a la PC: configura el router para que desde esa red solo se pueda entrar a la PC por el puerto 5080. Las redes "de invitados" normalmente bloquean eso.

## Cómo está organizado

| Carpeta | Qué contiene |
|---|---|
| `BaseDatos/` | Scripts de la base de datos, numerados. La página ejecuta en orden los que falten |
| `docs/` | Diccionario de datos: qué significa cada tabla y columna |
| `Modulos/` | Lógica y consultas SQL, una carpeta por módulo |
| `Pages/` | Pantallas. Cada `.cshtml` es lo que se ve y su `.cshtml.cs` es lo que hace |
| `Comun/` | Lo que comparten los módulos: roles, menú, tablas y generador de códigos |
| `wwwroot/css/tema.css` | Colores, letras y bordes de toda la página |
| `Program.cs` | Arranque: conexión, permisos y orden de cada solicitud |

**Cambiar el estilo:** colores, letras y texturas están en `wwwroot/css/tema.css`. El logo es `wwwroot/img/logo.webp`: reemplázalo por otro con el mismo nombre. El nombre del local se cambia en la página, en *Ajustes > Local*.

**Agregar un módulo:** crea su carpeta en `Modulos/` y en `Pages/`, agrega su línea en `Comun/CatalogoModulos.cs` para que salga en el menú, y declara su permiso en `Program.cs`.

**Cambiar la base de datos:** agrega un script nuevo en `BaseDatos/` con el número siguiente. No edites los anteriores, porque ya se ejecutaron. Debe poder repetirse sin dañar nada (`IF NOT EXISTS`, `ON CONFLICT DO NOTHING`) e ir entre `BEGIN` y `COMMIT`.

**Mostrar datos en una tabla:** define en el repositorio del módulo su consulta, dónde busca y cómo ordena (`DefinicionTabla`). La página usa `_Buscador`, `<th ordenar="...">` y `_Paginas`. `Modulos/Categorias/` y `Pages/Categorias/` son el ejemplo más corto.

## Cargar la carta

1. **Categorías:** por ejemplo Platos y Bebidas.
2. **Ingredientes:** con su unidad (gramos, mililitros o unidades).
3. **Productos:** elige *Se prepara* para un plato o cóctel, o *Por unidad* para una gaseosa o cerveza.
4. **Recetas:** al crear un producto que se prepara, se abre su receta para agregar los ingredientes de **una** unidad.
5. **Stock:** todo empieza en 0 y solo aumenta con una compra. Lo que ya tenías al empezar se carga como una compra a un proveedor llamado, por ejemplo, *Inventario inicial*. Si no sabes cuánto costó, escribe 0 en lo pagado.

Nada se borra: se inhabilita. Así los pedidos antiguos conservan sus productos.

**Mesas:** vienen las 14 del plano y la barra. En *Pedidos > Editar mesas* se cambian de nombre o se inhabilitan, y se elige su tipo: cuadrada para 4, rectangular para 6 o circular para 4. Las mesas que agregues salen debajo del dibujo, en *Otras mesas*.

## Atender una mesa

1. **Mesas:** toca una mesa y pulsa *Nuevo pedido*. Es un dibujo del local, y la mesa se eleva al señalarla. La barra también recibe pedidos. El color dice su estado: naranja si hay algo en preparación, y crema si ya se entregó todo y falta cobrar. Lo que debe se ve al abrirla y, en el celular, también debajo del dibujo. En el celular, el local se agranda con dos dedos o con los botones, y se mueve con un dedo.
2. **Cocina:** muestra lo que está en preparación y se actualiza sola. Al servirlo, pulsa *Entregado*.
3. **Cobrar:** en la mesa elige efectivo o QR. Para dividir la cuenta, cobra una parte y después el resto.

La mesa queda libre cuando todo está entregado y pagado. Solo el administrador puede anular un pago, desde *Historial*.

Un producto que se prepara pero no tiene receta también se puede pedir, y en ese caso no descuenta nada.

## Pedidos de los clientes con QR

1. En *Pedidos > Editar mesas > Códigos QR* pulsa *Imprimir*. Sale una tarjeta por mesa. La página detecta sola la dirección de la PC; si está en varias redes, elige la de los clientes en *Red de esta PC*.
2. El cliente se conecta al wifi, escanea el de su mesa, elige y pulsa *Enviar a cocina*. Las etiquetas de arriba muestran una categoría o *Todos*. No se registra ni inicia sesión.
3. El pedido pasa directo a *Cocina*, como *Cliente, desde su mesa*. El cliente ve si está en preparación o entregado y cuánto falta pagar. Si fue por error, el mesero lo cancela y el stock vuelve.

- **Si la dirección de la PC cambia**, la pantalla muestra los códigos nuevos, pero los ya impresos dejan de abrir. Para evitarlo, reserva su dirección en el router.
- **Si alguien usa mal un código**, elige la mesa y pulsa *Cambiar los códigos*. El anterior deja de servir.
- **Solo mirar:** `/Carta` muestra la misma carta, sin mesa y sin poder pedir.

## Registrar una compra

1. **Proveedores:** en *Compras > Proveedores* crea a quién le compras.
2. **Compras:** pulsa *Nueva compra*, elige el proveedor y agrega una línea por cada ingrediente o producto. Escribe la cantidad y lo que pagaste por toda la línea, como sale en la factura.
3. Al guardar, el stock aumenta solo. Puedes escribir kilos o litros: se convierten a gramos o mililitros.

Un plato que *Se prepara* no aparece en la lista, porque lo que se compra son sus ingredientes.

**Si la registraste mal**, ábrela y pulsa *Anular compra*: resta lo que había sumado. Si ya se vendió una parte y el stock no alcanza para restarlo, no se puede anular. En ese caso registra lo que sobra como una pérdida.

## Registrar una pérdida

Cuando algo se rompe, se vence o falta al contar, en *Compras > Pérdidas* pulsa *Registrar pérdida*. Elige qué fue, la cantidad y el motivo. Se descuenta del stock y queda en la lista con la fecha y quién la registró. Solo el administrador puede hacerlo.

Si la escribiste mal, pulsa *Anular* en la lista: el stock vuelve y la pérdida queda como anulada.

## Reportes

Solo los ve el administrador.

- **Ventas:** total por día, gráfico y lo cobrado en efectivo y con QR. Si eliges más de dos meses, se agrupa por mes.
- **Más vendidos:** por unidades o por monto.
- **Stock bajo:** lo agotado y lo que llegó a su mínimo. El mínimo se escribe en *Avisar cuando queden*, al modificar un ingrediente o un producto por unidad.

Los dos primeros se pueden imprimir o guardar en PDF. Cada día termina a las 6:00 de la mañana siguiente: un pedido del domingo a la 1:00 cuenta para la noche del sábado. Esa hora se cambia en `Modulos/Reportes/Rango.cs`, en `Cierre`.

## Imprimir comandas y recibos

**Datos del local.** En *Ajustes > Local* el administrador escribe nombre, dirección, teléfono, NIT y el mensaje final. Lo que quede vacío no sale en el recibo.

**Con una impresora normal o en PDF.** Abre la cuenta, el recibo o la comanda y pulsa *Imprimir o guardar en PDF*. En la ventana del navegador elige tu impresora, o *Guardar como PDF*. No hay que registrar nada en la página.

- **Comanda:** el enlace está en cada pedido de la mesa. No lleva precios.
- **Cuenta:** en la mesa, junto al cobro. Muestra lo que falta pagar.
- **Recibo:** el botón aparece después de cobrar, y también en *Historial*, dentro de cada pedido.

Si el navegador agrega la fecha y la dirección de la página en los bordes, desmarca *Encabezados y pies de página* en esa ventana.

**Con una térmica, directo.** *Esta parte todavía no se probó con una impresora real.* Se registra en *Ajustes > Impresoras*, por cable de red o instalada en la PC servidor. Las de *Comandas* imprimen solas al enviar cada pedido, aunque el mesero esté en su celular. Las de *Recibos* imprimen con el botón *Enviar a la térmica*. Al comprarla, comprueba que sea compatible con **ESC/POS** y usa *Imprimir prueba*. Si está apagada, el pedido se guarda igual y se avisa.

## Para la defensa

**¿Qué pasa al iniciar sesión?** `Ingresar.cshtml.cs` busca al usuario, comprueba la contraseña y crea una cookie cifrada con su código y su rol. En cada página, `Sesion.cs` vuelve a consultar la base: si inhabilitas a alguien, queda fuera en su siguiente clic.

**¿Cómo se guardan las contraseñas?** Como un hash (PBKDF2 con sal), que no se puede revertir. El programa de escritorio usa Base64, que cualquiera puede decodificar. Por eso los usuarios del escritorio no sirven aquí y se crean de nuevo.

**¿Cómo se controlan los roles?** Toda página exige haber iniciado sesión, salvo las marcadas con `[AllowAnonymous]`. Los permisos por carpeta están en `Program.cs`. Ocultar una opción del menú es solo comodidad: aunque alguien escriba la dirección a mano, el servidor lo rechaza.

**¿Cómo se evita la inyección SQL?** Lo que escribe la persona viaja como parámetro (`@login`) y nunca se pega dentro del texto de la consulta.

**¿Y si dos personas guardan a la vez?** El código de cada registro se genera con una sola instrucción SQL sobre `xnumcor`, así que no se repite.

**¿Por qué un pedido puede tener varios pagos?** Así se puede dividir la cuenta o pagar una parte en efectivo y otra con QR.

**¿Cómo se descuenta el stock?** Hay dos casos. Un producto *Por unidad* tiene su propio stock (`capdstopro`). Uno que *Se prepara* no tiene: descuenta los ingredientes de su receta. El sistema impide que un producto sea las dos cosas a la vez. Si no alcanza, el pedido no se guarda y se avisa qué falta.

**¿Por qué el stock no está en el formulario de modificar?** Si alguien cambia un precio mientras se vende, guardaría también un stock viejo. Además, el stock solo debe aumentar con una compra, para que siempre se sepa de dónde salió. Lo que se pierde se registra aparte, con su motivo y quién lo anotó (`amermas`).

**¿Cómo se ordena una tabla sin riesgo de inyección SQL?** Una columna no se puede enviar como parámetro, así que lo que llega en la dirección solo sirve para elegir entre las opciones escritas en el código (`Comun/Tabla.cs`).

**¿Dónde se guardan las fotos?** En la base de datos, en Base64, como en el escritorio. El navegador las achica antes de enviarlas (`wwwroot/js/foto.js`).

**¿Qué es una transacción y dónde se usa?** Un pedido guarda la cabecera, sus líneas y descuenta stock. Todo va en una transacción: se hace completo o no se hace nada (`PedidoRepositorio.CrearAsync`).

**¿Y si dos meseros piden la última cerveza a la vez?** El primero bloquea esa fila hasta terminar (`for update`). El segundo espera, ve el stock actualizado y recibe el aviso de que no alcanza.

**¿Y si el celular envía dos veces el mismo pedido?** Cada pedido lleva una clave única (`capeclaenv`). La base rechaza la segunda copia.

**¿Qué pasa con el stock al cancelar?** Se devuelve exactamente lo descontado, que quedó anotado en `aconsum`, aunque la receta haya cambiado después.

**¿Por qué el precio está en `apeddet` si ya está en `aproduc`?** Porque el precio del producto puede cambiar y las ventas antiguas deben conservar el que se cobró.

**¿Cómo aumenta el stock una compra?** `CompraRepositorio.CrearAsync` guarda la compra, su detalle y el aumento de stock en una sola transacción. Usa el mismo orden de bloqueos que los pedidos, así que se puede vender y comprar a la vez.

**¿Por qué se guarda lo pagado y también el precio por unidad?** Porque el precio por gramo se redondea. 3000 gramos por Bs 100 son 0,0333 por gramo, y al multiplicar de vuelta darían Bs 99,90. El monto exacto está en `cacdsubtot`.

**¿Por qué una compra se anula y no se borra?** Para que quede registro de lo que pasó. Al anularla solo cambia su estado (`cacmestcom`) y se resta su stock.

**¿Por qué el recibo sale igual en papel, PDF y térmica?** `Documentos.cs` arma una lista de líneas (`Ticket`) sin decidir cómo se imprimen. La página las muestra como HTML y `EscPos.cs` las convierte para la térmica.

**¿Cómo pide un cliente sin iniciar sesión?** El QR lleva una clave de 20 caracteres al azar que identifica la mesa (`amesas.camsclaqr`), no su número. Cambiar un número en la dirección no sirve para pedir en otra mesa. Solo esa página y las fotos de la carta están abiertas: el resto exige sesión.

**¿Y si un cliente cambia el precio o la cantidad en su navegador?** El precio no se envía: el servidor lo toma de la base. Las cantidades se vuelven a comprobar, hasta 20 por producto, y una mesa puede tener hasta 5 pedidos de clientes en preparación.

**¿Qué es ESC/POS?** El lenguaje de las impresoras térmicas. Son bytes: por ejemplo, 27 y 64 la reinician, y 29 y 86 cortan el papel. La página los envía desde la PC servidor por la red (puerto 9100) o por la cola de impresión de Windows.

**¿El recibo es una factura?** No, y lo dice al final. Una factura legal requiere conectarse con Impuestos Nacionales, que está fuera de este proyecto.

**¿Cómo sabe la página qué scripts faltan?** Anota en `xactbas` cada script que ejecuta. En la primera visita después de iniciar compara esa lista con los archivos de `BaseDatos/` y ejecuta los que faltan (`Comun/ActualizadorBaseDatos.cs`). Cada script va en una transacción: si falla, no deja cambios a medias.

**¿Por qué lo vendido y lo cobrado pueden ser distintos?** Porque un pedido se puede tomar hoy y pagar mañana, o pagar en partes. Lo vendido sale de `apedido` y lo cobrado de `apagos`, cada uno en su fecha. Se suman por separado (`ReporteRepositorio.VentasAsync`): si se unieran directamente, un pedido con dos pagos contaría doble.

**¿Cómo está hecho el salón en 3D?** Es un dibujo SVG en vista isométrica: parece 3D, pero no usa un motor 3D, así que abre rápido en cualquier celular. El local y los muebles están en `wwwroot/img/local.svg`. `Modulos/Pedidos/Plano.cs` tiene el lugar de cada mesa y los letreros, y pasa las medidas del piso a la pantalla con dos fórmulas: `x = (a - b) × 0,866` y `y = (a + b) / 2 - altura`. Para mover una mesa se cambian sus dos números en `lugares`. `Pages/Shared/_Salon.cshtml` arma el dibujo por capas y pone un enlace por mesa.

**¿Con qué está hecho el gráfico?** Con HTML y CSS, sin librerías. Cada barra es un elemento cuya altura es un porcentaje, y por eso funciona sin internet.
