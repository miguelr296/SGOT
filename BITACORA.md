# Bitácora de sesiones

[← Índice](README.md)

Una entrada por sesión, la más reciente arriba. Tres líneas bastan.

## Plantilla

```
### AAAA-MM-DD · [ID tarjeta]: [título] · [horas] h
- Hice:
- Falló / dudas:
- Siguiente paso exacto:
```

## Control semanal

| Sem. | Entregable (Sí/Parcial/No) | HH plan | HH reales | ¿Qué se recorta? |
|---|---|---|---|---|
| 1 | | 20 | | |
| 2 | | 20 | | |
| 3 | | 20 | | |
| 4 ⚑ | | 20 | | |
| 5 | | 20 | | |
| 6 ⚑ | | 20 | | |

⚑ = punto de decisión (ver [alcance](docs/plan/alcance.md))

## Sesiones

### 2026-12-14 · S1-02: corregir relaciones de dependencia del tablero · ~1 h
- Hice: cambié la creación de relaciones `blocked by` a GraphQL y añadí comprobación para omitir las existentes; corregí la resolución de IDs GraphQL desde los Issues. Sintaxis, expansión de argumentos y `-DryRun` verificados.
- Falló / dudas: el POST REST devolvió `Invalid request`; el primer intento GraphQL pasó una clave de hashtable en lugar del ID. Confirmé que #3 está bloqueada por #1; las otras seis relaciones siguen pendientes.
- Siguiente paso exacto: ejecutar `.\scripts\configurar-tablero-s1.ps1` otra vez; debe omitir #3←#1 y crear las otras seis. Luego terminar en la interfaz los nombres de columnas y límites WIP.

### 2026-12-13 · Configuración: decisiones D11–D13 y mecanismo de correcciones · ~1 h
- Hice: registré D11 (Code First), D12 (cuatro estados y `EstadoPago`) y D13 (historial de estados); creé `correcciones/` con C001–C003 y actualicé plan, reglas, glosario, README, AGENTS.md y contexto.
- Falló / dudas: Q3, Q8 y Q9 se dejan para otra sesión (S1-03). Sin repositorio Git aún, la regla de no tocar `docs/referencia/` no se verifica automáticamente.
- Siguiente paso exacto: resolver Q3, Q8 y Q9 en `docs/decisiones.md` y registrarlas como D14, D15 y D16.
