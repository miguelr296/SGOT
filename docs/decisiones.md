# Anexo B — Registro de decisiones

[← Índice](../README.md)

Formato: fecha · decisión · alternativas consideradas · por qué. Siguiente: **D14**.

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
**Fecha:** heredada · **Fuente:** 5.2.2
**Decisión:** presentación (Razor Pages, Bootstrap), lógica de negocio (controladores y servicios) y acceso a datos (EF Core).
**Por qué:** separa responsabilidades y aloja los controles de riesgo en la capa de negocio.

## D06 — Cola y tiempos restantes se calculan, no se guardan
**Fecha:** heredada · **Fuente:** 5.3.1
**Decisión:** la posición en la cola y los minutos restantes se calculan en memoria desde las órdenes activas, su prioridad y sus puntadas.
**Por qué:** mantiene ligera la base de datos y evita datos obsoletos.

## D07 — Estados y métodos de pago como tablas catálogo
**Fecha:** heredada · **Fuente:** 5.3.2
**Decisión:** `EstadoOrden` y `MetodoPago` son tablas; la orden las referencia por clave foránea.
**Por qué:** evita errores de digitación y variantes de texto en los reportes.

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
**Fecha:** 2026-12-13 · **Fuente:** decisión del desarrollador (resuelve Q1) · **Corrección:** [C002](../correcciones/C002-cuatro-estados.md) · **Parcialmente sustituida por:** D15 (el estado del dinero pasa de catálogo a `enum`)
**Decisión:** el catálogo `EstadoOrden` tiene cuatro valores: En Cola, En Máquina, Terminado y Entregado. El estado del dinero va en un estado aparte, `EstadoPago` —que D15 fija como `enum`, no como tabla catálogo—, con Pendiente, Parcial y Liquidado. Una orden está **cerrada** cuando está Entregada y su `EstadoPago` es Liquidado (saldo 0).
**Alternativas:** tres estados (sin "Entregado"); usar el saldo como único criterio de cierre; guardar los estados como texto libre.
**Por qué:** el tablero distingue "listo para despacho" de "entregado al cliente", y el dinero no se mezcla con la producción. Mantiene R02 (cierre con saldo 0) y agrega la condición de entrega.

## D13 — Historial de estados como entidad
**Fecha:** 2026-12-13 · **Fuente:** decisión del desarrollador (resuelve Q2) · **Corrección:** [C003](../correcciones/C003-historial-de-estados.md)
**Decisión:** se crea la entidad `HistorialEstadoOrden` con `IdOrden`, `IdEstado`, `FechaHora` e `IdUsuario`; la migración inicial la crea. Cada cambio de estado inserta una fila y no se sobrescribe.
**Alternativas:** guardar solo la fecha del último cambio en `Orden`; una tabla de auditoría genérica.
**Por qué:** R08, R09 (120 min en máquina) y `CierreOperativo` necesitan la secuencia completa con fecha y hora; el historial también permite reconstruir quién cambió qué.

## D14 — Columnas del tablero en inglés
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador · **Corrección:** [C004](../correcciones/C004-columnas-en-ingles.md)
**Decisión:** el tablero usa los nombres por defecto de GitHub Projects: **Backlog, In progress, In review y Done**. Se elimina la opción `Ready`. Se mantienen cuatro columnas y los límites WIP: In progress = 1, In review = 2.
**Alternativas:** traducir las opciones a español (Por Hacer, En Desarrollo, En Pruebas, Finalizado).
**Por qué:** la plantilla de GitHub ya viene en inglés; renombrar obligaría a tocar opciones y automatizaciones. Los cuatro estados y su orden no cambian, solo la etiqueta visible.

## D15 — `EstadoPago` como enum, no tabla catálogo
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve la primera parte de Q9) · **Sustituye:** D12 solo en la parte de `EstadoPago`
**Decisión:** el estado del dinero se representa con el `enum EstadoPago` en C#: `Pendiente`, `Parcial` y `Liquidado`. No es tabla catálogo, no se siembra con `HasData` y `CuentaPorCobrar` no lleva FK hacia él. `Rol`, `TipoPrenda`, `EstadoOrden` y `MetodoPago` siguen siendo tablas catálogo.
**Alternativas:** tabla catálogo `EstadoPago` con FK desde `CuentaPorCobrar` (lo que decía D12); texto libre.
**Por qué:** los tres valores no cambian nunca y no los edita el usuario desde la aplicación; como enum el compilador impide valores inválidos, se evita una tabla y una FK que solo aportaban ceremonia. La regla de cierre (Entregado + saldo 0) no cambia.
**Nota:** cómo se guarda en SQL Server (entero por defecto de EF Core o texto con `HasConversion<string>()`) se fija al configurar la entidad en S1-04.

## D16 — Dos métodos de pago: efectivo y transferencia/Yape
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve Q10)
**Decisión:** el catálogo `MetodoPago` tiene dos valores: `Efectivo` y `Transferencia/Yape`. Los pagos por Plin se registran como `Transferencia/Yape`; no se crea una opción aparte ni "Transferencia Bancaria".
**Alternativas:** cuatro métodos (Efectivo, Yape, Plin, Transferencia Bancaria) como en 5.3.4; catálogo editable por el administrador.
**Por qué:** fuera del capítulo 5 el informe solo distingue caja física de dinero digital (3.2.4 y Exclusiones). Menos opciones reducen el error de clasificación que describe D1 y el reporte de caja sigue cuadrando.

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

## D22 — Tiempo estimado manual por orden, con cálculo automático de contraste
**Fecha:** 2026-12-14 · **Fuente:** decisión del desarrollador (resuelve Q15)
**Decisión:**
- `MinutosEstimados`: entero entre 15 y 600, lo fija el operador al crear la orden. Es el tiempo **total** del pedido: ponchado, ajustes de hilo, corte de pellón, corte de material, prensado en bastidores y bordado. No se redondea.
- `MinutosCalculados`: suma de las líneas que tienen matriz (puntadas ÷ puntadas por minuto) × (1 + buffer). Se guarda como referencia y **nunca** sobrescribe el estimado.
- Aviso asimétrico: fuerte si el calculado supera al estimado (no cabe en el total: puntadas mal cargadas o estimación optimista); suave si el calculado es menor al 25 % del estimado. El 25 % es un parámetro de configuración (Q3) que se recalibra en la semana 6 con datos reales.
- Se guardan `IdUsuarioEstimador` y `EstimadoEn`. Si se corrige el estimado se sobrescribe el valor y queda el último autor; un historial completo de estimaciones no entra al MVP.
**Alternativas:** solo empírico, sin cálculo; solo calculado (la orden espera la matriz); redondeo a 5 min.
**Por qué:** el método empírico es el que funciona en el taller y cubre etapas que el algoritmo no ve. El cálculo sirve de control de datos y de línea base para comparar estimado contra real más adelante, sin agregar funciones al MVP.

---

## Preguntas abiertas (resolver y pasar a Dnn)

Detectadas al leer el informe. Cada una indica cuándo debe resolverse.

| ID | Pregunta | Dónde se contradice o falta | Resolver en |
|---|---|---|---|
| Q3 | ¿Dónde viven los parámetros del negocio (puntadas/min, buffer, umbral de 120 min, inactividad, tarifa, meta mensual)? Propuesta: tabla de configuración o `appsettings.json`, nunca fijos en el código | No tienen tabla ni campo en el modelo | S1-03 |
| Q4 | ¿Con qué frecuencia se copia el `.bak` a la unidad externa? | 4.8 E dice semanal (RPO 24 h solo si el disco sobrevive); 6.2 dice diario | S5-05 |
| Q5 | ¿La doble entrada dura 1 o 2 semanas? | 4.1.3 y 6.2 piden 2; el WBS (3.4.2) deja solo la semana 6 | antes de S6-04 |
| Q6 | ¿Punto de acceso Wi-Fi o hotspot del celular? ¿Qué IP estática funciona si el celular de respaldo asigna otra subred? | 3.3.2 vs. 5.2.1 y Figura 4; 4.2.2 | S5-03 |
| Q7 | ¿Framework de pruebas y convención de nombres? | El informe no lo define | S2-01 |
| Q9 | ¿`IdOrden` en `CuentaPorCobrar` es obligatorio y único? (la parte de `EstadoPago` quedó resuelta: es `enum`, D15) | La Figura 8 contradecía el diccionario (5.3.4); con Code First los tipos se deciden en C# | S1-03 |
**Resueltas:** Q1 → D12 (cuatro estados). Q2 → D13 (entidad de historial). Q8 → D21 (varias líneas por orden). Q9 (parcial) → D15 (`EstadoPago` como `enum`). Q10 → D16 (dos métodos de pago). Q11 → D17 y luego D21 (pantalla de orden). Q12 → D18 (matriz opcional). Q13 → D19 (tipo de cliente y documento). Q14 → D20 (medición manual de RAM/CPU). Q15 → D22 (estimado manual por orden).
