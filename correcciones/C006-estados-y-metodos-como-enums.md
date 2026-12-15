# C006 — Estados y métodos de pago como enums

- **Fecha:** 2026-12-15
- **Decisión:** [D27](../docs/decisiones.md)
- **Estado:** Aprobada

## Qué dice el informe

El modelo lógico 5.3.2 y el diccionario 5.3.4 (obsoletos como esquema por D11) definen `EstadoOrden` y `MetodoPago` como tablas catálogo con FK desde la orden y el historial; 5.3.4 llega a listar cuatro métodos (Efectivo, Yape, Plin, Transferencia Bancaria).

## Qué se decide

Ambos pasan a enums de C# (D27): `OrderStatus` con cuatro valores y `PaymentMethod` con dos. No hay tablas catálogo, no hay FK hacia ellas y el historial de estados guarda el valor del enum. Se guardan como texto en SQL Server.

## Por qué

Las listas están cerradas por las reglas (D12, D16) y el taller no las edita desde la aplicación; una tabla solo agrega FK y joins. El compilador impide valores inválidos.

## Dónde impacta

- `docs/decisiones.md` D12, D13, D15 y D16 (notas de sustitución).
- `correcciones/C001` (la frase "estados y métodos de pago como catálogos" deja de valer) y `C002` y `C003` (actualizadas por D27).
- `AGENTS.md` (restricciones de diseño) y la tarjeta S1-04 del tablero.
- `docs/glosario.md` (estado de la orden y método de pago).
