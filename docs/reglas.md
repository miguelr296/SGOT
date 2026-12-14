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
| R01 | NEG | Saldo pendiente = precio de la orden − adelantos acumulados; se recalcula en cada pago | 3.2.2, 5.3.1 | INFORME | 2, 4 | 2 | — | Pendiente |
| R02 | NEG | Una orden se cierra solo cuando está Entregada y su saldo es 0 | 3.2.4, D12 | INFORME | 4 | 4 | — | Pendiente |
| R03 | NEG | Todo pago registra su método (Efectivo, Yape, Plin, Transferencia) | 3.2.4, 5.3.2 | INFORME | 4 | 4 | — | Pendiente |
| R04 | NEG | El formulario de orden tiene máximo 5 campos y se registra en menos de 45 s | 4.2.3 | INFORME | 2 | 2, 6 | — | Pendiente |
| R05 | OPE | Tiempo estimado (min) = puntadas del diseño ÷ puntadas por minuto de la bordadora | 3.2.2 | INFORME | 3 | 3 | — | Pendiente |
| R06 | RIE X1 | Se suma un buffer de imprevistos parametrizable (15 %–20 %) al tiempo de cada orden | 4.8 B | INFORME | 3 | 3 | — | Pendiente |
| R07 | NEG | Las órdenes activas se listan por fecha de compromiso (la más próxima primero) | 3.2.3 | INFORME | 3 | 3 | — | Pendiente |
| R08 | NEG | Estados en secuencia En Cola → En Máquina → Terminado → Entregado; cada cambio guarda fecha y hora en el historial | 3.2.3, D12, D13 | INFORME | 3 | 3 | — | Pendiente |
| R09 | RIE D2 | Se alerta visualmente toda orden con más de 120 min en "En Máquina" | 4.3.2 | INFORME | 3 | 3 | — | Pendiente |
| R10 | RIE D3 | La cantidad de puntadas es obligatoria, entera y está entre 1 y 500 000 | 4.8 D | INFORME | 2 | 2 | — | Pendiente |
| R11 | RIE D3 | Toda orden exige un diseño con archivo de matriz (.DST/.EMB) asociado | 4.8 D | INFORME | 2 | 2 | — | Pendiente |
| R12 | RIE X2 | Si "Materiales en stock = No", se bloquea una fecha de entrega cercana y se alerta | 4.4.2 | INFORME | 2, 3 | 6 | — | Pendiente |
| R13 | RIE X1 | El reporte "Órdenes en alerta de retraso" muestra los teléfonos de los clientes afectados | 4.4.1 | INFORME | 3 | 6 | — | Pendiente |
| R14 | RIE D1 | Antes de guardar un pago se confirma, en texto grande, el método y el monto | 4.3.1 | INFORME | 4 | 4 | — | Pendiente |
| R15 | RIE F3 | Todo cobro se guarda en una transacción; si falla, se revierte completo | 4.8 A | INFORME | 4 | 4 | — | Pendiente |
| R16 | SEG | Las contraseñas se guardan con hash (BCrypt), nunca en texto plano | 5.3.4 | INFORME | 1 | 2 | — | Pendiente |
| R17 | SEG | Administrador: todo, incluidos reportes financieros, tarifas y corrección de caja. Operador: clientes, órdenes, estados y cobros; sin reportes de ganancias ni configuración | 3.2.1 | INFORME | 1 | 2 | — | Pendiente |
| R18 | SEG | La sesión se cierra sola por inactividad (tiempo por definir) | 3.2.1 | INFORME | 1 | 2 | — | Pendiente |
| R19 | RIE D4 | Se genera un respaldo `.bak` diario al corte de caja, con nombre cronológico | 4.8 E | INFORME | — | 5 | — | Pendiente |
| R20 | RIE D4 | Los respaldos se copian a una unidad externa (frecuencia: ver Q4) | 4.8 E, 6.2 | INFORME | — | 5 | — | Pendiente |
| R21 | RIE E2 | Un formulario en digitación no se pierde ante una microinterrupción de red | 4.8 C | INFORME | 2 | 5 | — | Pendiente |
| R22 | RIE F1 | El consumo de RAM y CPU en operación normal se mantiene ≤ 80 % | 4.9 | INFORME | — | 5 | — | Pendiente |
| R23 | NEG | Cliente: teléfono de 9 dígitos obligatorio; DNI de 8 dígitos opcional | 5.3.4 | INFORME | 2 | 2 | — | Pendiente |
| R24 | NEG | Cada orden tiene una sola cuenta por cobrar y un solo cierre operativo (1:1) | 5.3.1 | INFORME | 2, 4 | 1, 4 | — | Pendiente |

Siguiente: **R25**.

## Parámetros de negocio (sin valor en el informe)

Estos valores los usan las reglas pero el informe no los fija. Se definen en la semana 1 (ver Q3):

| Parámetro | Usada por | Valor | Tipo |
|---|---|---|---|
| Puntadas por minuto de la bordadora | R05 | por medir en el taller | SUPUESTO |
| Buffer de imprevistos | R06 | 15 %–20 % (informe) | INFORME |
| Umbral de alerta en máquina | R09 | 120 min (informe) | INFORME |
| Tiempo de inactividad para cerrar sesión | R18 | por definir | SUPUESTO |
| Tarifa base por millar de puntadas | R17 | por definir | SUPUESTO |
| Meta mensual de ingresos (alquiler + cuota) | módulo 4 | por definir | SUPUESTO |
