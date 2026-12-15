# C005 — Formulario de orden sin tope de cinco campos

- **Fecha:** 2026-12-14
- **Decisión:** [D21](../docs/decisiones.md) y [D22](../docs/decisiones.md)
- **Estado:** Aprobada

## Qué dice el informe

La sección 4.2.3 (Riesgo E3, resistencia al cambio) propone una interfaz "optimizada para operar exclusivamente con el teclado" y afirma que "el formulario de captura del MVP se limitará a cinco campos esenciales para garantizar que el registro digital tome menos de 45 segundos, compitiendo directamente con la velocidad del cuaderno analógico". La sección 4.9 lo repite como KPI: tiempo de digitación menor a 45 segundos.

La sección 3.2.2, por su parte, describe el pedido con descripción de las prendas, cantidad, precio total pactado, adelanto depositado y saldo calculado.

## Qué se decide

- **El formulario no tiene tope de campos.** Se organiza en un encabezado (cliente, fecha de compromiso, materiales en stock, tiempo estimado y adelanto) y una o más líneas (tipo de prenda, cantidad, precio unitario, descripción del bordado, tamaño del bordado en centímetros, observaciones técnicas y diseño opcional con su archivo).
- El **precio unitario** es el campo; el total y el saldo se calculan en vivo. Si se acuerda un descuento, se registra como **monto** aparte, no alterando el precio unitario.
- La toma de pedido en el taller dura **de 3 a 5 minutos**, no 45 segundos.
- El control del riesgo E3 pasa a ser: operar solo con teclado, proponer valores por defecto y ordenar los campos por frecuencia de uso.

## Por qué

El límite de cinco campos no resiste la operación real. Un pedido puede incluir varias prendas y varios bordados, cada uno con su descripción, tamaño y observaciones técnicas; partir ese pedido en varias órdenes produce datos falsos (dos adelantos, dos cuentas por cobrar y un cliente con historial fragmentado). Además, el cuaderno tarda minutos, no segundos: la meta de 45 segundos no corresponde al trabajo que se hace en el mostrador.

## Dónde impacta

- `docs/reglas.md`: R01, R04, R05, R06, R10, R11 y R12.
- `docs/plan/kanban.md` S1-05 (entidades núcleo, ahora con `DetalleOrden`).
- `docs/plan/sprints.md` S2-06 (formulario) y S6-01 (atajos de teclado; ya no se mide contra 45 s).
- `AGENTS.md` (restricciones de diseño).
- Entidades del sprint 1: `OrdenPedido`, `DetalleOrden` y `Diseño`.
