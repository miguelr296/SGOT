# Anexo A — Catálogo de reglas y controles de riesgo

[← Índice](../README.md)

Cada regla debe tener: categoría, condición, conclusión, origen, tipo de fuente, módulo, semana y prueba. **Cada regla tiene al menos una prueba.**

**Categorías:** `NEG` regla de negocio · `SEG` seguridad · `RIE` control de riesgo (con su código F1–X2) · `OPE` operativa o algoritmo.

**Tipo de fuente:** `INFORME` (lo declara `PROYECTO_SGOT.pdf`, con sección) · `SUPUESTO` (criterio del desarrollador, sin respaldo en el informe; debe justificarse en [decisiones](decisiones.md)).

**Estado:** `Pendiente` · `Implementada` · `Probada`.

## Plantilla (para reglas que necesiten más detalle)

```
### Rnn — [nombre corto]
- Categoría:
- SI / CUANDO:
- ENTONCES:
- Origen: [sección del informe] · Tipo: INFORME / SUPUESTO
- Módulo / semana:
- Justificación:
- Prueba:
```

## Catálogo inicial (extraído del informe)

| ID | Cat. | Regla | Origen | Tipo | Mód. | Sem. | Prueba | Estado |
|---|---|---|---|---|---|---|---|---|
| R01 | NEG | Saldo pendiente = total de la orden − adelantos acumulados, con total = Σ(cantidad × precio unitario) − descuento; se recalcula en cada pago | 3.2.2, 3.2.4, D21, D29 | INFORME | 2, 4 | 2 | OrderTests.CalculateBalance_WithPartialAdvance_ReturnsRemainingBalance | Probada |
| R02 | NEG | Una orden se cierra solo cuando está Entregada y su saldo es 0 | 3.2.4, D12 | INFORME | 4 | 4 | — | Pendiente |
| R03 | NEG | Todo pago registra su método (Efectivo, Transferencia/Yape) | 3.2.4, D16 | INFORME | 4 | 4 | — | Pendiente |
| R04 | NEG | El formulario de orden se opera solo con teclado y no tiene tope de campos; la toma real de pedido es de 3 a 5 min | D21, C005 | SUPUESTO | 2 | 2, 6 | — | Pendiente |
| R05 | OPE | Tiempo calculado (min) = puntadas de la línea ÷ puntadas por minuto de la bordadora | 3.2.2, D22 | INFORME | 3 | 3 | — | Pendiente |
| R06 | RIE X1 | Se suma un buffer de imprevistos parametrizable (15 %–20 %) al tiempo calculado de cada línea | 4.8 B, D22 | INFORME | 3 | 3 | — | Pendiente |
| R07 | NEG | Las órdenes activas se listan por fecha de compromiso (la más próxima primero) | 3.2.3 | INFORME | 3 | 3 | — | Pendiente |
| R08 | NEG | Estados en secuencia En Cola → En Máquina → Terminado → Entregado; cada cambio guarda fecha y hora en el historial | 3.2.3, D12, D13 | INFORME | 3 | 3 | — | Pendiente |
| R09 | RIE D2 | Se alerta visualmente toda orden con más de 120 min en "En Máquina" | 4.3.2 | INFORME | 3 | 3 | — | Pendiente |
| R10 | RIE D3 | La cantidad de puntadas de un diseño es obligatoria, entera y está entre 1 y 500 000 al cargar la matriz | 4.8 D, D18, D22 | INFORME | 2 | 2 | — | Pendiente |
| R11 | RIE D3 | Toda línea de bordado apunta a un diseño; el archivo de matriz (.DST/.EMB) es opcional y se carga cuando existe | 4.8 D, D18, D21 | INFORME | 2 | 2 | — | Pendiente |
| R12 | RIE X2 | Si "Materiales en stock = No", se bloquea una fecha de entrega cercana y se alerta | 4.4.2, D21 | INFORME | 2, 3 | 6 | — | Pendiente |
| R13 | RIE X1 | El reporte "Órdenes en alerta de retraso" muestra los teléfonos de los clientes afectados | 4.4.1 | INFORME | 3 | 6 | — | Pendiente |
| R14 | RIE D1 | Antes de guardar un pago se confirma, en texto grande, el método y el monto | 4.3.1 | INFORME | 4 | 4 | — | Pendiente |
| R15 | RIE F3 | Todo cobro se guarda en una transacción; si falla, se revierte completo | 4.8 A | INFORME | 4 | 4 | — | Pendiente |
| R16 | SEG | Las contraseñas se guardan con hash (BCrypt), nunca en texto plano | 5.3.4 (justificación), D11 | INFORME | 1 | 2 | — | Pendiente |
| R17 | SEG | Administrador: todo, incluidos reportes financieros, tarifas y corrección de caja. Operador: clientes, órdenes, estados y cobros; sin reportes de ganancias ni configuración | 3.2.1 | INFORME | 1 | 2 | — | Pendiente |
| R18 | SEG | La sesión se cierra sola por inactividad (tiempo por definir) | 3.2.1 | INFORME | 1 | 2 | — | Pendiente |
| R19 | RIE D4 | Se genera un respaldo `.bak` diario al corte de caja, con nombre cronológico | 4.8 E | INFORME | — | 5 | — | Pendiente |
| R20 | RIE D4 | Los respaldos se copian a una unidad externa (frecuencia: ver Q4) | 4.8 E, 6.2 | INFORME | — | 5 | — | Pendiente |
| R21 | RIE E2 | Un formulario en digitación no se pierde ante una microinterrupción de red | 4.8 C | INFORME | 2 | 5 | — | Pendiente |
| R22 | RIE F1 | El consumo de RAM y CPU en operación normal se mantiene ≤ 80 % | 4.9, D20 | INFORME | — | 5 | — | Pendiente |
| R23 | NEG | Cliente: tipo Persona (DNI de 8 dígitos opcional) o Empresa (RUC de 11 dígitos obligatorio); teléfono de 9 dígitos obligatorio | 3.2.2, D19 | INFORME | 2 | 2 | — | Pendiente |
| R24 | NEG | Cada orden tiene una sola cuenta por cobrar y un solo cierre operativo (1:1) | 3.2.4, D12, D24 | INFORME | 2, 4 | 1, 4 | ModelConstraintsTests.SaveChanges_WithDuplicateReceivableForOrder_ThrowsDbUpdateException; ModelConstraintsTests.SaveChanges_WithDuplicateOperationalClosureForOrder_ThrowsDbUpdateException | Probada |
| R25 | NEG | Todo ingreso se clasifica como adelanto o saldo en el flujo de caja diario | 3.2.4 | INFORME | 4 | 4 | — | Pendiente |
| R26 | NEG | El micro-reporte muestra los ingresos acumulados del mes frente a la meta de cobertura | 3.2.4, D23 | INFORME | 4 | 4 | — | Pendiente |
| R27 | OPE | El tiempo calculado (Σ líneas con matriz ÷ puntadas por minuto × (1 + buffer)) se compara con el estimado manual y nunca lo sobrescribe: aviso fuerte si lo supera, aviso suave si queda por debajo del 25 % del estimado | D22, D23 | SUPUESTO | 3 | 3 | — | Pendiente |
| R28 | OPE | Ningún parámetro de negocio está fijo en el código: se lee de `BusinessParameters` (D23); si el valor requerido es `NULL`, el cálculo no se ejecuta y se informa cuál falta | D23 | SUPUESTO | 1–4 | 1 | — | Pendiente |

Siguiente: **R29**.

## Parámetros de negocio (sin valor en el informe)

Estos valores los usan las reglas pero el informe no fija su valor. Viven en la tabla `BusinessParameters` (D23): una fila por parámetro, `Valor` nullable, editable solo por el Administrador. `NULL` significa sin calibrar y el cálculo que lo necesita se detiene (R28). La columna Tipo indica de dónde sale el valor, no dónde se guarda:

| Parámetro | Usada por | Valor | Tipo |
|---|---|---|---|
| Puntadas por minuto de la bordadora | R05 | por medir en el taller | SUPUESTO |
| Buffer de imprevistos | R06 | 15 %–20 % (informe) | INFORME |
| Umbral de alerta en máquina | R09 | 120 min (informe) | INFORME |
| Tiempo de inactividad para cerrar sesión | R18 | por definir | SUPUESTO |
| Tarifa base por millar de puntadas | R17 | por definir | SUPUESTO |
| Meta mensual de ingresos (alquiler + cuota) | módulo 4 | por definir | SUPUESTO |
| Umbral del aviso suave del contraste de tiempo estimado | R27 | 25 % (D22) | SUPUESTO |

## Validación contra el informe (S1-01)

R01–R28 revisadas contra `docs/referencia/PROYECTO_SGOT.txt` y las decisiones vigentes al 2026-12-14.

**Capítulo 5 desde 5.3.** Por D11 el esquema se define con Code First; 5.3.1–5.3.4 describen una base que ya no se implementa y quedan solo como referencia funcional. **Ninguna regla puede citar 5.3.1–5.3.4 como respaldo**: si una regla solo existía ahí, se reancla a la sección funcional o a la decisión que la sostiene. No se edita `docs/referencia/`; la corrección `Cnn` que formaliza esta obsolescencia la redacta el desarrollador más adelante. Las reglas que citaban 5.3.x se reanclaron así:

| Regla | Cita anterior | Cita actual | Por qué |
|---|---|---|---|
| R01 | 3.2.2, 5.3.1 | 3.2.2, 3.2.4 | 5.3.1 obsoleta como esquema; 3.2.4 también exige saldo 0 para cerrar |
| R03 | 3.2.4, 5.3.2 | 3.2.4, D16 | 5.3.2 obsoleta; la lista de métodos quedó en dos (D16) |
| R16 | 5.3.4 | 5.3.4 (justificación), D11 | la exigencia de BCrypt solo figura en la justificación de la tabla, no en el esquema |
| R23 | 5.3.4 | 3.2.2, D19 | "DNI/RUC" está en 3.2.2; longitudes y obligatoriedad en D19 |
| R24 | 5.3.1 | 3.2.4, D12, D24 | el 1:1 es criterio de modelado derivado de D12; la unicidad de `IdOrden` quedó en D24 |

**Resultado:** 18 reglas se sostienen tal cual; 6 tenían un hallazgo y quedaron cerradas con las decisiones D16–D22:

| Regla | Hallazgo | Resuelto en |
|---|---|---|
| R03 | 3.2.4 y las Exclusiones solo nombran "Efectivo" y "Transferencia/Yape"; Plin y Transferencia Bancaria aparecen únicamente en una tabla del capítulo 5 | D16: dos métodos; Plin se registra como Transferencia/Yape |
| R04, R12 | 4.2.3 limita el formulario a 5 campos con meta de 45 s; el pedido real del taller dura 3–5 min y puede tener varias prendas y bordados | D21 y C005: sin tope de campos; el checklist de materiales sigue en la pantalla |
| R11 | 4.3.3 pide un campo de texto con el nombre del archivo; 4.8 D exige vincular un archivo .DST/.EMB ya cargado; el módulo de diseño está fuera de alcance | D18 y D21: el archivo es opcional, por línea |
| R23 | 3.2.2 pide DNI/RUC; no había campo para RUC (11 dígitos) | D19: tipo de cliente Persona/Empresa define DNI u RUC |
| R22 | ≤ 80 % de RAM/CPU es un KPI operativo (4.9); no hay medición automática prevista | D20: medición manual en S5-07 |

**Cerrado también:** Q15 — la orden con diseño sin ponchar ya tiene tiempo estimado manual (D22) y el cálculo automático entra como contraste cuando llega la matriz. Ese contraste quedó como regla (R27) para poder probarlo; su parámetro del 25 % se configura en la tabla de D23.

R01 se probó en S1-05 con una orden de una línea y un pago; el flujo completo de cobros se prueba en S4.

**Aclaraciones sin pregunta:**

- R02 y R08: el cuarto estado "Entregado" y el cierre por entrega vienen de D12, no del informe (3.2.3 y 3.2.4 describen tres estados y cierre por saldo 0).
- R06: el informe pide un buffer parametrizable del 15 %–20 % (4.8 B); el valor vigente se edita en `BusinessParameters` (D23).
- R20: el informe se contradice (4.8 E semanal vs. 6.2 diario); ya está en Q4.

**Huecos cerrados:** 3.2.4 pedía dos reglas que no existían; se agregaron como R25 (flujo de caja diario con ingresos clasificados por adelanto o saldo) y R26 (avance del mes frente a la meta de cobertura, dependiente del parámetro `MetaMensualIngresos` de D23). D23 agregó R28 para que la ubicación de los parámetros sea verificable, no una convención verbal.
