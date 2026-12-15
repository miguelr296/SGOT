# Correcciones al informe de referencia

[← Índice](../README.md)

`docs/referencia/` guarda el informe de origen (PDF y texto) y **no se edita**. Cuando una decisión del desarrollo contradice o reemplaza algo que dice el informe, se documenta aquí.

## Regla

- Un archivo `Cnn-titulo-corto.md` por cada cambio que entre en conflicto con `docs/referencia/`.
- `nn` es correlativo: C001, C002, …
- El informe sigue siendo la fuente histórica; la corrección explica qué se cambia y por qué.
- La decisión asociada se registra en [decisiones](../docs/decisiones.md) (`Dnn`). Si el cambio resuelve una pregunta abierta, se marca la `Qn`.
- Si el cambio afecta una regla, se actualiza [reglas](../docs/reglas.md) y se enlaza la corrección.

## Plantilla

```
# Cnn — Título corto

- **Fecha:** AAAA-MM-DD
- **Decisión:** Dnn
- **Estado:** Aprobada

## Qué dice el informe
Sección y resumen de lo que el informe establece.

## Qué se decide
El cambio concreto.

## Por qué
Una o dos frases con el criterio.

## Dónde impacta
Documentos, reglas y tareas del plan que se ajustaron.
```

## Índice

| ID | Cambio | Decisión | Fecha |
|---|---|---|---|
| [C001](C001-modelo-code-first.md) | El esquema se define en C# con EF Core Code First; se descarta el modelo físico del informe como implementación | D11 | 2026-12-13 |
| [C002](C002-cuatro-estados.md) | Cuatro estados de orden y estado de pago separado (`EstadoPago` pasó a `enum` con D15) | D12, D15 | 2026-12-13 |
| [C003](C003-historial-de-estados.md) | Historial de estados como entidad (el estado pasa a `enum` con D27) | D13, D27 | 2026-12-13 |
| [C004](C004-columnas-en-ingles.md) | Las columnas del tablero usan los nombres de GitHub en inglés; se elimina Ready | D14 | 2026-12-14 |
| [C005](C005-formulario-sin-tope.md) | El formulario de orden no tiene tope de cinco campos ni meta de 45 s; encabezado con líneas, precio unitario y descuento | D21, D22 | 2026-12-14 |
| [C006](C006-estados-y-metodos-como-enums.md) | Estados de la orden y métodos de pago como `enum`, no tablas catálogo | D27 | 2026-12-15 |
