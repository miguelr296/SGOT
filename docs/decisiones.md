# Anexo B — Registro de decisiones

[← Índice](../README.md)

Formato: fecha · decisión · alternativas consideradas · por qué. Siguiente: **D33**.

D01–D10 se **heredan del informe** (`PROYECTO_SGOT.pdf`) y ya vienen tomadas. Desde D11 se registran las decisiones del desarrollo.

## D01 — Stack Microsoft con costo de licencias cero
**Fecha:** heredada del informe (jun 2026) · **Fuente:** 3.3.1
**Decisión:** C# con ASP.NET Core 8, Entity Framework Core y SQL Server Express.
**Alternativas:** hosting en la nube; otros stacks.
**Por qué:** bajo consumo en la laptop del taller, Express soporta hasta 10 GB (sobra para el volumen) y no genera costos.

## D02 — Servidor local con acceso por red del hotspot
**Fecha:** heredada · **Fuente:** 3.3.2
**Decisión:** Kestrel en la laptop; el operador de apoyo entra por la IP local desde la zona Wi-Fi del celular.
**Alternativas:** router comercial, nube.
**Por qué:** cero inversión en red; el tráfico interno no gasta datos.

## D03 — Alcance MVP de cuatro módulos
**Fecha:** heredada · **Fuente:** 3.2
**Decisión:** seguridad, gestión comercial, monitoreo de producción y caja. Seis exclusiones explícitas.
**Por qué:** viabilidad en 120 HH y menor riesgo de desvío de alcance (F2).

## D04 — Desarrollo incremental Lean con Kanban, WIP = 1
**Fecha:** heredada · **Fuente:** 5.1
**Decisión:** iteraciones semanales; tablero Por Hacer / En Desarrollo / En Pruebas / Finalizado.
**Por qué:** un solo desarrollador y seis semanas; evita el cambio constante de contexto.

## D05 — Arquitectura en tres capas
**Fecha:** heredada · **Fuente:** 5.2.2 · **Sustituida por:** D25 (cuatro proyectos y puertos)
**Decisión:** presentación (Razor Pages, Bootstrap), lógica de negocio (controladores y servicios) y acceso a datos (EF Core).
**Por qué:** separa responsabilidades y aloja los controles de riesgo en la capa de negocio.
**Nota (2026-12-15):** D25 conserva la separación de responsabilidades pero fija cuatro proyectos y el sentido de las referencias; esta decisión no se cita como respaldo de la estructura.

## D06 — Cola y tiempos restantes se calculan, no se guardan
**Fecha:** heredada · **Fuente:** 5.3.1
**Decisión:** la posición en la cola y los minutos restantes se calculan en memoria desde las órdenes activas, su prioridad y sus puntadas.
**Por qué:** mantiene ligera la base de datos y evita datos obsoletos.

## D07 — Estados y métodos de pago como tablas catálogo
**Fecha:** heredada · **Fuente:** 5.3.2 · **Sustituida por:** D27 (enum)
**Decisión:** `EstadoOrden` y `MetodoPago` son tablas; la orden las referencia por clave foránea.
**Por qué:** evita errores de digitación y variantes de texto en los reportes.
**Nota (2026-12-15):** D27 sustituye esta decisión: `OrderStatus` y `PaymentMethod` son `enum`, sin tablas ni FK. El motivo original se mantiene (evitar texto libre), pero lo resuelve el compilador.

## D08 — Despliegue en doble entrada
**Fecha:** heredada · **Fuente:** 4.1.3, 3.4.2
**Decisión:** durante la marcha blanca se registra en el cuaderno y en el SGOT; el sistema pasa a ser único solo cuando ambos coinciden al 100 % en el cierre de caja.
**Por qué:** mitiga el riesgo de errores de saldos el día de la puesta en marcha (F3). *(Duración: ver Q5.)*

## D09 — Respaldo automático con BackgroundService
**Fecha:** heredada · **Fuente:** 4.8 E
**Decisión:** servicio en segundo plano que ejecuta `BACKUP DATABASE` al corte de caja y guarda un `.bak` con nombre cronológico.
**Por qué:** mitiga la pérdida de datos por falla de la laptop (D4). *(Copia externa: ver Q4.)*

## D10 — Cobros con transacciones y rollback
**Fecha:** heredada · **Fuente:** 4.8 A
**Decisión:** patrón Unit of Work y transacciones de EF Core en el módulo de cobros.
**Por qué:** si falla el registro de un pago, no queda ningún dato contable a medias.

## D11 — Code First con EF Core como fuente del esquema
**Fecha:** 2026-12-13 · **Fuente:** decisión del desarrollador · **Corrección:** [C001](../correcciones/C001-modelo-code-first.md)
**Decisión:** el modelo se define en C# (entidades, `DbContext` y configuraciones) y se materializa en SQL Server Express mediante migraciones de EF Core. El esquema del informe 5.3 se usa como referencia funcional, no como script ni como base existente.
**Alternativas:** Database First desde el esquema del informe; scripts SQL manuales como fuente de verdad.
**Por qué:** una sola fuente de verdad, esquema versionado con el código, cambios reproducibles y pruebas más simples.

## D12 — Cuatro estados de orden y estado de pago separado
**Fecha:** 2026-12-13 · **Fuente:** decisión del desarrollador (resuelve Q1) · **Corrección:** [C002](../correcciones/C002-cuatro-estados.md) · **Parcialmente sustituida por:** D15 (el estado del dinero pasa de catálogo a `enum`) y D27 (los estados de la orden también pasan a `enum`)
**Decisión:** el catálogo `EstadoOrden` tiene cuatro valores: En Cola, En Máquina, Terminado y Entregado. El estado del dinero va en un estado aparte, `EstadoPago` —que D15 fija como `enum`, no como tabla catálogo—, con Pendiente, Parcial y Liquidado. Una orden está **cerrada** cuando está Entregada y su `EstadoPago` es Liquidado (saldo 0).
**Alternativas:** tres estados (sin "Entregado"); usar el saldo como único criterio de cierre; guardar los estados como texto libre.
**Por qué:** el tablero distingue "listo para despacho" de "entregado al cliente", y el dinero no se mezcla con la producción. Mantiene R02 (cierre con saldo 0) y agrega la condición de entrega.

## D13 — Historial de estados como entidad
**Fecha:** 2026-12-13 · **Fuente:** decisión del desarrollador (resuelve Q2) · **Corrección:** [C003](../correcciones/C003-historial-de-estados.md) · **Parcialmente sustituida por:** D27 (el estado deja de ser FK)
**Decisión:** se crea la entidad `HistorialEstadoOrden` con `IdOrden`, `IdEstado`, `FechaHora` e `IdUsuario`; la migración inicial la crea. Cada cambio de estado inserta una fila y no se sobrescribe.
**Alternativas:** guardar solo la fecha del último cambio en `Orden`; una tabla de auditoría genérica.
**Por qué:** R08, R09 (120 min en máquina) y `CierreOperativo` necesitan la secuencia completa con fecha y hora; el historial también permite reconstruir quién cambió qué.

## D14 — Columnas del tablero en inglés
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador · **Corrección:** [C004](../correcciones/C004-columnas-en-ingles.md)
**Decisión:** el tablero usa los nombres por defecto de GitHub Projects: **Backlog, In progress, In review y Done**. Se elimina la opción `Ready`. Se mantienen cuatro columnas y los límites WIP: In progress = 1, In review = 2.
**Alternativas:** traducir las opciones a español (Por Hacer, En Desarrollo, En Pruebas, Finalizado).
**Por qué:** la plantilla de GitHub ya viene en inglés; renombrar obligaría a tocar opciones y automatizaciones. Los cuatro estados y su orden no cambian, solo la etiqueta visible.

## D15 — `EstadoPago` como enum, no tabla catálogo
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve la primera parte de Q9) · **Sustituye:** D12 solo en la parte de `EstadoPago` · **Parcialmente sustituida por:** D27 (estados y métodos como enum)
**Decisión:** el estado del dinero se representa con el `enum EstadoPago` en C#: `Pendiente`, `Parcial` y `Liquidado`. No es tabla catálogo, no se siembra con `HasData` y `CuentaPorCobrar` no lleva FK hacia él. `Rol`, `TipoPrenda`, `EstadoOrden` y `MetodoPago` siguen siendo tablas catálogo.
**Alternativas:** tabla catálogo `EstadoPago` con FK desde `CuentaPorCobrar` (lo que decía D12); texto libre.
**Por qué:** los tres valores no cambian nunca y no los edita el usuario desde la aplicación; como enum el compilador impide valores inválidos, se evita una tabla y una FK que solo aportaban ceremonia. La regla de cierre (Entregado + saldo 0) no cambia.
**Nota:** cómo se guarda en SQL Server (entero por defecto de EF Core o texto con `HasConversion<string>()`) se fija al configurar la entidad en S1-04.
**Nota (2026-12-15):** D27 sustituye la frase final: `OrderStatus` y `PaymentMethod` pasan a `enum`; `Role` y `GarmentType` siguen como tablas catálogo. El almacenamiento queda en texto (D27).

## D16 — Dos métodos de pago: efectivo y transferencia/Yape
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve Q10) · **Sustituida por:** D27 (enum)
**Decisión:** el catálogo `MetodoPago` tiene dos valores: `Efectivo` y `Transferencia/Yape`. Los pagos por Plin se registran como `Transferencia/Yape`; no se crea una opción aparte ni "Transferencia Bancaria".
**Alternativas:** cuatro métodos (Efectivo, Yape, Plin, Transferencia Bancaria) como en 5.3.4 (obsoleto por D11); catálogo editable por el administrador.
**Por qué:** fuera del capítulo 5 el informe solo distingue caja física de dinero digital (3.2.4 y Exclusiones). Menos opciones reducen el error de clasificación que describe D1 y el reporte de caja sigue cuadrando.
**Nota (2026-12-15):** D27 lo convierte en `enum PaymentMethod`; los dos valores no cambian.

## D17 — Pantalla de registro de orden: cinco campos tecleados más checklist y diseño
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve Q11) · **Sustituida por:** D21 (el tope de campos ya no aplica)
**Decisión:** la pantalla de registro de orden tiene cinco campos que se teclean: cliente, tipo de prenda, cantidad, precio pactado y adelanto; el saldo se calcula. En la misma pantalla se agregan dos controles de selección: "Materiales en stock" (Sí/No, obligatorio) y el diseño existente (opcional). El límite de 5 campos de 4.2.3 se interpreta como **campos tecleados**: los controles de selección no cuentan porque no consumen tiempo de digitación.
**Alternativas:** dejar el checklist fuera del formulario (4.4.2 lo pide dentro); subir el tope a siete campos.
**Por qué:** el objetivo de 4.2.3 es registrar en menos de 45 s; dos selecciones no rompen esa meta y evitan crear la orden en dos pantallas. Si en S6-01 la medición supera 45 s, se recorta primero el diseño.
**Nota (2026-12-14):** sustituida por D21. El tope de cinco campos y la meta de 45 s ya no aplican; ver [C005](../correcciones/C005-formulario-sin-tope.md).

## D18 — El archivo de matriz es opcional al registrar el diseño
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve Q12)
**Decisión:** el operador puede subir el archivo `.DST`/`.EMB` al registrar un diseño, y la carga es opcional. Un diseño nuevo se registra sin archivo y queda pendiente de ponchado; cuando el archivo llega, se sube y reemplaza. El archivo se guarda en una carpeta local del servidor y se registran nombre, extensión y ruta.
**Alternativas:** exigir el archivo al crear la orden (4.8 D); registrar solo el nombre como texto (4.3.3); no guardar archivos.
**Por qué:** en el taller el diseño se poncha después de tomar el pedido, así que exigirlo bloquearía la venta. Guardar el archivo evita buscar la matriz en otra carpeta; la digitalización de matrices sigue fuera de alcance.

## D19 — El tipo de cliente define el documento: DNI o RUC
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve Q13)
**Decisión:** el cliente tiene un `enum TipoCliente` (`Persona`, `Empresa`). Persona: DNI de 8 dígitos, opcional. Empresa: RUC de 11 dígitos, obligatorio. El teléfono de 9 dígitos es obligatorio para ambos. Se usa `enum` por el mismo criterio que D15.
**Alternativas:** un solo campo "documento" libre; exigir RUC a todos; solo DNI como en 5.3.4.
**Por qué:** 3.2.2 pide DNI/RUC y el taller atiende a personas y a empresas; el RUC tiene otra longitud y otro uso. Un tipo explícito evita validaciones contradictorias.

## D20 — El límite de RAM/CPU se verifica a mano en la semana 5
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve Q14)
**Decisión:** R22 no tiene prueba automática: en S5-07 se mide con el Administrador de tareas, con el sistema en operación normal (servidor y un dispositivo conectado), y el resultado se anota en el capítulo de la semana 5.
**Alternativas:** prueba de carga automatizada; contadores de rendimiento del sistema operativo.
**Por qué:** el equipo es del taller y el MVP no incluye monitoreo propio; una medición manual en la semana de red y persistencia cubre el control F1.

## D21 — Formulario de orden con encabezado y líneas, sin tope de campos
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve Q8) · **Corrección:** [C005](../correcciones/C005-formulario-sin-tope.md) · **Sustituye:** D17
**Decisión:** la orden se registra en una sola pantalla con un encabezado y una o más líneas:
- **Encabezado:** cliente, fecha de compromiso, materiales en stock (Sí/No), tiempo estimado (D22) y adelanto.
- **Línea de detalle (1:N):** tipo de prenda (catálogo), cantidad, precio unitario, descripción del bordado, tamaño del bordado (ancho × alto en cm), observaciones técnicas y diseño existente con su archivo `.DST`/`.EMB` (opcional).
- El total se calcula en vivo: Σ(cantidad × precio unitario) − descuento. El descuento se registra como **monto aparte**; no se altera el precio unitario para "cuadrar" un total.
- Un mismo diseño puede repetirse en varias líneas.
- No hay tope de campos. El formulario se opera solo con teclado para maximizar la velocidad de navegación.
**Alternativas:** cinco campos con una prenda por orden (4.2.3); precio total pactado como campo y unitario derivado; sin líneas, con una orden por prenda.
**Por qué:** los pedidos del taller son mixtos (varias prendas y varios bordados con especificaciones propias) y la toma real dura de 3 a 5 minutos. El precio unitario es el dato real de la negociación; con el descuento aparte, la caja cuadra aunque el total no sea divisible entre la cantidad.
**Nota (2026-12-16):** el adelanto del encabezado se registra como el primer `Payment` de la orden (D29); no es una columna de `Order`.

## D22 — Tiempo estimado manual por orden, con cálculo automático de contraste
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve Q15)
**Decisión:**
- `MinutosEstimados`: entero entre 15 y 600, lo fija el operador al crear la orden. Es el tiempo **total** del pedido: ponchado, ajustes de hilo, corte de pellón, corte de material, prensado en bastidores y bordado. No se redondea.
- `MinutosCalculados`: suma de las líneas que tienen matriz (puntadas ÷ puntadas por minuto) × (1 + buffer). Se guarda como referencia y **nunca** sobrescribe el estimado.
- Aviso asimétrico: fuerte si el calculado supera al estimado (no cabe en el total: puntadas mal cargadas o estimación optimista); suave si el calculado es menor al 25 % del estimado. El 25 % es un parámetro de configuración (D23) que se recalibra en la semana 6 con datos reales.
- Se guardan `IdUsuarioEstimador` y `EstimadoEn`. Si se corrige el estimado se sobrescribe el valor y queda el último autor; un historial completo de estimaciones no entra al MVP.
**Alternativas:** solo empírico, sin cálculo; solo calculado (la orden espera la matriz); redondeo a 5 min.
**Por qué:** el método empírico es el que funciona en el taller y cubre etapas que el algoritmo no ve. El cálculo sirve de control de datos y de línea base para comparar estimado contra real más adelante, sin agregar funciones al MVP.

## D23 — Parámetros del negocio en una tabla de configuración
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve Q3)
**Decisión:**
- Los parámetros que usan las reglas viven en la entidad `ParametroNegocio`: `IdParametro` (PK), `Clave` (varchar(40), UNIQUE), `Valor` (`DECIMAL(7,2)`, **nullable**), `Unidad` (varchar(12): `min`, `%`, `S/`, `puntadas/min`) y `Descripcion` (varchar(200)).
- Una fila por parámetro, con clave fija; no es un almacén clave-valor libre. Se siembran con `HasData`: `PuntadasPorMinuto`, `BufferImprevistos`, `UmbralAlertaMaquina` (120, del informe), `InactividadSesion`, `TarifaPorMillar`, `MetaMensualIngresos` y `UmbralContrasteTiempo` (25, de D22).
- `Valor = NULL` significa "sin calibrar": el cálculo que lo necesita no se ejecuta y la pantalla indica qué parámetro falta. Nunca se usa un valor por defecto escondido en el código (R28).
- Solo el rol Administrador edita el valor (R17). El cambio aplica sin reiniciar el servidor.
- Los valores que el informe sí fija se siembran; los que dependen del taller quedan en `NULL` hasta que se midan o se acuerden.
- **Nombres (D25):** los identificadores de tabla citados en esta decisión (entidad y columnas) son solo una aproximación en español; con Code First (D11) los definitivos surgen del código, con nombre en inglés, y se recogen en el diccionario del modelo (S1-08).
**Alternativas:** `appsettings.json` (solo editable en el servidor y exige reinicio); constantes en C#; tabla con `Valor` obligatorio y cero por defecto.
**Por qué:** el taller recalibra puntadas por minuto, buffer y tarifas con la operación real. Si esos valores exigen editar un archivo y reiniciar, se quedan congelados o se cambian a mano sin rastro de quién ni cuándo. `NULL` distingue "no lo sabemos" de "vale cero", que en un divisor o en una tarifa produce resultados falsos.

## D24 — `CuentaPorCobrar` se relaciona 1:1 con la orden mediante `IdOrden` obligatorio y único
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (cierra Q9)
**Decisión:** `CuentaPorCobrar.IdOrden` es FK obligatoria y UNIQUE hacia `OrdenPedido`. Una orden tiene exactamente una cuenta por cobrar y una cuenta pertenece a una sola orden; no se admite cuenta sin orden ni dos cuentas para la misma orden (la restricción UNIQUE lo impide).
**Alternativas:** cuenta compartida entre varias órdenes; cuenta opcional que aparece con el primer pago; relación 1:N.
**Por qué:** el saldo y el cierre se consolidan por orden (D12, R24), así que una cuenta compartida o suelta rompe el cálculo. Q9 nació de la Figura 08 (5.3.3) y del diccionario (5.3.4), que D11 declaró obsoletos como esquema: no queda ninguna sección vigente que contradiga esta decisión, por eso no se abre un `Cnn`. La relación conceptual 1:1 solo figuraba en 5.3.1, también obsoleta; la unicidad se sostiene en D12 y R24, no en el informe.

## D25 — Arquitectura hexagonal ligera, con objetivo de aprendizaje declarado
**Fecha:** 2026-12-15 · **Fuente:** decisión del desarrollador · **Sustituye:** D05 (arquitectura en tres capas)
**Revisión:** se revisa al cierre de la semana 4; cualquier cambio se registra como nueva Dnn con "Sustituye: D25".
**Decisión:** cuatro proyectos: `src/Clivera.Domain` (reglas de dinero y tiempos, sin EF Core ni ASP.NET),
`src/Clivera.Application` (casos de uso `RegisterPayment`, `ChangeOrderStatus`, `CloseOrder` y
`CalculateProductionQueue`, más los puertos), `src/Clivera.Infrastructure` (EF Core + SQL Server, reloj y
respaldo `.bak`) y `src/Clivera.Web` (Razor Pages). Las pruebas viven en `tests/Clivera.Domain.Tests` (D26).
- Puertos mínimos, por agregado y no por tabla: `IOrders` (cargar y guardar la orden con sus líneas y su
  cuenta por cobrar), `IUnitOfWork` (frontera de transacción del cobro, R01 y rollback) e `IClock`
  (probar la alerta de R09 sin esperar 120 min). Sin repositorios genéricos. El respaldo `.bak` no es un
  puerto: lo dispara un `BackgroundService`.
- EF Core mapea las entidades del dominio con configuraciones Fluent API en `Clivera.Infrastructure`; no hay
  modelo de persistencia paralelo ni Data Annotations en el dominio.
- Las consultas de lectura (tablero de producción, flujo de caja) usan proyecciones directas y no pasan por
  el dominio.
- SOLID como criterio: un caso de uso por operación (SRP) e interfaces solo donde hay una frontera real
  (DIP); no una interfaz por clase.
- Punto de control: si el alcance del MVP se expande, se congela la creación de puertos nuevos y lo demás se
  resuelve con servicios simples. Las pruebas de R01, R02, R05, R06 y R09 no se recortan.
- El código (proyectos, clases, entidades, puertos, casos de uso, pruebas y comentarios) se escribe en
  inglés; la documentación, los commits y la bitácora siguen en español.
- **Nota Code First (D11):** los nombres de entidades, puertos, casos de uso y métodos citados aquí son una
  aproximación ilustrativa; los definitivos surgen del código y se recogen en el diccionario del modelo (S1-08).
**Alternativas:** un solo proyecto Razor Pages (más simple, no ejercita la arquitectura); hexagonal de manual
con doble modelo y un caso de uso por clase (ceremonia sin beneficio con ~10 entidades).
**Por qué:** el riesgo F3 (errores de caja) y los de tiempo se protegen con reglas puras que se prueban sin
base de datos; el desarrollador declara el aprendizaje de hexagonal y SOLID como objetivo del proyecto.

## D26 — xUnit como framework de pruebas, aserciones nativas y dobles escritos a mano
**Fecha:** 2026-12-15 · **Fuente:** decisión del desarrollador (resuelve Q7)
**Decisión:** xUnit y `dotnet test`. Aserciones con `Assert` nativo y dobles escritos a mano; sin librerías
externas de aserciones ni de mocking por ahora (si se incorporan, se revisa su licencia en ese momento y se
registra). Nombres de prueba `Method_Condition_Result` en inglés, por ejemplo
`CalculateBalance_WithPartialAdvance_ReturnsPending`. Una clase de prueba por clase bajo prueba, con
Arrange/Act/Assert sin comentarios. Las pruebas viven en `tests/Clivera.Domain.Tests`; cuando existan los
casos de uso se agrega `tests/Clivera.Application.Tests`.
**Alternativas:** NUnit; MSTest; FluentAssertions o Moq para aserciones y dobles.
**Por qué:** menos dependencias y ninguna decisión de licencia atada ahora; los dobles a mano documentan el
contrato del puerto y obligan a que la interfaz sea pequeña.

## D27 — `OrderStatus` y `PaymentMethod` como enums, no tablas catálogo
**Fecha:** 2026-12-15 · **Fuente:** decisión del desarrollador · **Corrección:** [C006](../correcciones/C006-estados-y-metodos-como-enums.md) · **Sustituye:** D07, D12 y D16 en la parte de catálogo, D13 en la FK del estado y D15 en la frase que mantiene esas dos tablas
**Decisión:** los estados de la orden y los métodos de pago se representan con enums de C#:
- `OrderStatus`: `Queued` (En Cola), `InMachine` (En Máquina), `Finished` (Terminado), `Delivered` (Entregado). La secuencia de R08 se valida en el dominio, no con el Id.
- `PaymentMethod`: `Cash` (Efectivo) y `DigitalTransfer` (Transferencia/Yape).
- `PaymentStatus` sigue como enum (D15). No hay tablas de estados ni de métodos, y el historial de estados guarda el valor del enum, no una FK.
- Los tres enums se guardan como texto (`HasConversion<string>()`): la base queda legible y no depende del orden numérico.
- La interfaz muestra la etiqueta en español; el enum nunca se muestra crudo. El mapeo vive en `Clivera.Web` y se crea con las primeras pantallas (S2, S3).
**Alternativas:** tablas catálogo como en el informe (5.3, obsoleto como esquema por D11); texto libre.
**Por qué:** son listas cerradas fijadas por las reglas (D12, D16) y el usuario no las edita; el compilador impide valores inválidos y el dominio deja de depender de tablas de ceremonia. Es el mismo criterio con que D15 resolvió `PaymentStatus`.

## D28 — Imagen referencial del diseño
**Fecha:** 2026-12-16 · **Fuente:** decisión del desarrollador
**Decisión:** `Design` incluye `ImagePath` (varchar(500), nullable): la ruta local de una imagen opcional que sirve como referencia visual del bordado. La imagen no reemplaza la matriz `.DST`/`.EMB`, no se procesa ni se digitaliza y se guarda en la carpeta local de archivos del servidor, como la matriz (D18). Se registra junto con el diseño y es opcional.
**Alternativas:** no guardar imagen; guardarla como blob en la base; usar una URL externa.
**Por qué:** en el taller casi siempre se entrega una imagen de referencia para preparar el bordado; tenerla junto al diseño reduce confusiones sin agregar un módulo nuevo.

## D29 — El adelanto es un pago; no se etiqueta por pago
**Fecha:** 2026-12-16 · **Fuente:** decisión del desarrollador (interpreta R25)
**Decisión:** `Payment` no lleva `IsAdvance` ni un tipo de ingreso. El saldo de la orden es el total menos la suma de sus pagos; el adelanto es la suma de los pagos recibidos mientras no se cubra el total. Una orden puede tener uno o varios pagos; el primero suele ser el adelanto. El flujo de caja diario clasifica el ingreso con esa misma regla.
**Alternativas:** marcar cada pago como adelanto o saldo; una tabla catálogo de tipos de ingreso.
**Por qué:** en el taller el adelanto no es una entidad distinta del pago: es el dinero recibido antes de completar el total. Un campo de clasificación obligaría al operador a elegir y podría contradecir la suma real.

## D30 — Métricas derivadas del cierre operativo
**Fecha:** 2026-12-26 · **Fuente:** decisión del desarrollador
**Decisión:** `OperationalClosure` no recibe `DelayMinutes` ni `DeviationPercentage` por parámetro: los calcula en el constructor. `DelayMinutes = ActualMinutes − EstimatedMinutes` y `DeviationPercentage = DelayMinutes ÷ EstimatedMinutes × 100`, redondeado a 2 decimales (`decimal(6,2)`). Un `EstimatedMinutes <= 0` lanza `ArgumentOutOfRangeException`.
**Alternativas:** guardar los valores tal como los ingresa el usuario (puede contradecir los tiempos); dejar la desviación en 0 cuando el estimado es 0 (oculta un dato inválido).
**Por qué:** son atributos derivados (informe 5.3.1, funcional); calcularlos evita inconsistencias entre tiempo real, retraso y desviación.

## D31 — Pruebas de integridad referencial con SQLite en memoria
**Fecha:** 2026-12-26 · **Fuente:** decisión del desarrollador
**Decisión:** complementa D26: se agrega `tests/Clivera.Infrastructure.Tests` con `Microsoft.EntityFrameworkCore.Sqlite` 8.0.34 (licencia MIT; SQLite es de dominio público) para probar contra una base relacional las restricciones del modelo EF Core: PK, FK, UNIQUE y CHECK. SQLite vive solo en las pruebas, en memoria por conexión (`Data Source=:memory:`) y con `Foreign Keys=True`. La base del producto sigue siendo SQL Server Express y ninguna migración se aplica en las pruebas; la primera aplicación sigue en S2-01.
**Alternativas:** revisar solo metadatos del modelo (no comprueba que la base rechace una fila); usar SQL Server Express local (ata el `dotnet test` al servicio y a S2-01); usar el proveedor InMemory de EF Core (no aplica FK, UNIQUE ni CHECK).
**Por qué:** S1-07 exige verificar que la base rechaza un registro huérfano y que se cumple el 1:1 de R24; SQLite es relacional, gratuito y corre en el pipeline sin servidor.

## D32 — Restricciones CHECK e índice de cola en la base
**Fecha:** 2026-12-26 · **Fuente:** decisión del desarrollador
**Decisión:** se declaran con Fluent API y viajan en la migración `Constraints` (no aplicada; se aplica en S2-01):
- CHECK sobre las columnas enum guardadas como texto: `Customers.Type`, `Orders.Status`, `OrderStatusHistories.Status`, `Payments.Method` y `Receivables.Status`, con los nombres que genera `HasConversion<string>()` (D15, D27).
- CHECK de rango de `Designs.StitchCount`: `NULL` o entre 1 y 500 000 (R10, D18); el diseño sin matriz sigue permitido.
- CHECK de `OperationalClosures.EstimatedMinutes > 0` (D30).
- Índice `IX_Orders_Status_CommitmentDate` para listar las órdenes activas por fecha de compromiso (R07).
**Alternativas:** validar solo en el dominio (una carga directa o un script podrían saltarse la regla); usar tablas catálogo para los enum (descartado en D15 y D27); no indexar la cola (obligaría a recorrer toda la tabla).
**Por qué:** la base debe rechazar valores imposibles aunque otro adaptador escriba en ella; los CHECK refuerzan reglas ya decididas y el índice prepara la lectura del tablero (S3-01). La unicidad 1:1 de `Receivables` y `OperationalClosures` ya estaba configurada en S1-06 (R24, D24).

---

## Preguntas abiertas (resolver y pasar a Dnn)

Detectadas al leer el informe. Cada una indica cuándo debe resolverse.

| ID | Pregunta | Dónde se contradice o falta | Resolver en |
|---|---|---|---|
| Q4 | ¿Con qué frecuencia se copia el `.bak` a la unidad externa? | 4.8 E dice semanal (RPO 24 h solo si el disco sobrevive); 6.2 dice diario | S5-05 |
| Q5 | ¿La doble entrada dura 1 o 2 semanas? | 4.1.3 y 6.2 piden 2; el WBS (3.4.2) deja solo la semana 6 | antes de S6-04 |
| Q6 | ¿Punto de acceso Wi-Fi o hotspot del celular? ¿Qué IP estática funciona si el celular de respaldo asigna otra subred? | 3.3.2 vs. 5.2.1 y Figura 4; 4.2.2 | S5-03 |
| Q7 | ¿Framework de pruebas y convención de nombres? | El informe no lo define | Resuelta: D26 (adelantada a S1-04) |
**Resueltas:** Q1 → D12 (cuatro estados). Q2 → D13 (entidad de historial). Q3 → D23 (parámetros en tabla de configuración). Q7 → D26 (xUnit y nombres de prueba en inglés). Q8 → D21 (varias líneas por orden). Q9 → D15 (`EstadoPago` como `enum`) y D24 (`IdOrden` obligatorio y único). Q10 → D16 (dos métodos de pago). Q11 → D17 y luego D21 (pantalla de orden). Q12 → D18 (matriz opcional). Q13 → D19 (tipo de cliente y documento). Q14 → D20 (medición manual de RAM/CPU). Q15 → D22 (estimado manual por orden).
