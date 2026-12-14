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
**Fecha:** 2026-12-13 · **Fuente:** decisión del desarrollador (resuelve Q1) · **Corrección:** [C002](../correcciones/C002-cuatro-estados.md)
**Decisión:** el catálogo `EstadoOrden` tiene cuatro valores: En Cola, En Máquina, Terminado y Entregado. El estado del dinero va en un catálogo aparte, `EstadoPago`, con Pendiente, Parcial y Liquidado. Una orden está **cerrada** cuando está Entregada y su `EstadoPago` es Liquidado (saldo 0).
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
| Q8 | ¿Una orden admite un solo diseño y un solo tipo de prenda? | 5.3.1 (1:N desde Diseño y TipoPrenda); limita pedidos mixtos | S1-03 |
| Q9 | ¿`EstadoPago` es tabla catálogo o `enum`? ¿`IdOrden` en `CuentaPorCobrar` es obligatorio y único? | La Figura 8 contradecía el diccionario (5.3.4); con Code First los tipos se deciden en C# | S1-03 |

**Resueltas:** Q1 → D12 (cuatro estados). Q2 → D13 (entidad de historial).
