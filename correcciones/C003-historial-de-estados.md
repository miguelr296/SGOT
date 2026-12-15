# C003 — Historial de estados

- **Fecha:** 2026-12-13
- **Decisión:** [D13](../docs/decisiones.md) (resuelve Q2)
- **Estado:** Aprobada · **Actualizada por:** [D27](../docs/decisiones.md) (2026-12-15)

## Qué dice el informe

La sección 3.2.3 promete que cada cambio de estado guarda fecha y hora, pero el modelo de datos 5.3 no tiene ninguna tabla ni campo para eso. R08, R09 (alerta de 120 min en máquina) y `CierreOperativo` dependen de ese dato.

## Qué se decide

Se crea la entidad `HistorialEstadoOrden` con:

| Campo | Uso |
|---|---|
| `IdHistorial` | Clave primaria |
| `IdOrden` | Orden afectada (FK) |
| `IdEstado` | Estado nuevo (FK a `EstadoOrden`) |
| `FechaHora` | Momento del cambio |
| `IdUsuario` | Quién lo registró (FK a `Usuario`) |

La migración inicial crea la tabla. Cada cambio de estado **inserta** una fila; no se sobrescribe la anterior.

**Nota (2026-12-15):** D27 sustituye `IdEstado` (FK a `EstadoOrden`) por el valor del `enum OrderStatus`.

## Por qué

Sin historial no se puede medir cuánto estuvo una orden En Máquina ni alertar a los 120 minutos, y el cierre operativo no puede reportar discrepancias de tiempo.

## Dónde impacta

- Entidades del sprint 1 (S1-06).
- S3-02 (cambio de estado con historial) y S3-05 (alerta de 120 min).
- S4-06 (cierre operativo y discrepancias de tiempo).
