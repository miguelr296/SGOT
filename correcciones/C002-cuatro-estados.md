# C002 — Cuatro estados de orden

- **Fecha:** 2026-12-13
- **Decisión:** [D12](../docs/decisiones.md) (resuelve Q1)
- **Estado:** Aprobada · **Actualizada por:** [D15](../docs/decisiones.md) (2026-12-14) y [D27](../docs/decisiones.md) (2026-12-15)

## Qué dice el informe

La sección 3.2.3 y el modelo lógico 5.3.1 describen tres estados: En Cola, En Máquina y Terminado. El diccionario de datos 5.3.4 agrega "Entregado", sin aclarar si es un estado de producción o un hito de entrega.

## Qué se decide

- `EstadoOrden` tiene cuatro valores: **En Cola, En Máquina, Terminado, Entregado**.
- El estado del dinero va en el `enum EstadoPago`: **Pendiente, Parcial, Liquidado**. Ya no es tabla catálogo: **D15** sustituyó esa parte de la decisión.
- Una orden está **cerrada** cuando está Entregada y su `EstadoPago` es Liquidado (saldo 0).

**Nota (2026-12-15):** D27 convierte los cuatro estados en el `enum OrderStatus`; los valores y el orden no cambian.

## Por qué

El tablero distingue "listo para despacho" (Terminado) de "entregado al cliente" (Entregado), y el dinero no se mezcla con la producción. Se conserva R02: no se cierra con saldo distinto de 0.

## Dónde impacta

- `docs/reglas.md` R08: la secuencia pasa a cuatro estados.
- `docs/reglas.md` R02: el cierre exige además estar Entregado.
- Entidades y siembra de datos del sprint 1.
- Tablero de producción (S3-01) y cierre de orden (S4-04).
