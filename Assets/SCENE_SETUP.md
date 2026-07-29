# Armado exacto de la escena en Unity

La guía usa una interfaz vertical de referencia de **1080 × 1920**, pero funciona también en la ventana Game del editor.

---

## 1. Crear la escena

1. Creá una escena nueva: `File > New Scene > Basic 2D`.
2. Guardala como `LearningCraftPrototype`.
3. Si no existe un Canvas, crealo con:
   - `GameObject > UI > Canvas`.
4. Unity también creará un `EventSystem`. Conservalo.

---

## 2. Configurar el Canvas

Seleccioná `Canvas` y configurá:

### Canvas

- Render Mode: `Screen Space - Overlay`.

### Canvas Scaler

- UI Scale Mode: `Scale With Screen Size`.
- Reference Resolution: `1080 x 1920`.
- Screen Match Mode: `Match Width Or Height`.
- Match: `0.5`.

Creá dentro del Canvas un objeto vacío UI llamado `Root`:

1. Click derecho sobre Canvas.
2. `UI > Empty Object`.
3. Renombralo `Root`.
4. RectTransform:
   - Anchor Min: `(0, 0)`.
   - Anchor Max: `(1, 1)`.
   - Left: `40`.
   - Right: `40`.
   - Top: `40`.
   - Bottom: `40`.

Agregale un componente `Vertical Layout Group`:

- Padding: `20` en todos los lados.
- Spacing: `20`.
- Child Alignment: `Upper Center`.
- Control Child Size Width: activado.
- Control Child Size Height: activado.
- Use Child Scale Width/Height: desactivado.
- Child Force Expand Width: activado.
- Child Force Expand Height: desactivado.

---

## 3. Crear el encabezado

Dentro de `Root`, creá un `UI > Image` llamado `Header`.

Agregale `Layout Element`:

- Preferred Height: `140`.

Dentro de `Header`, creá:

- `TitleText`: `UI > Text - TextMeshPro`.
- `ProgressText`: `UI > Text - TextMeshPro`.

Textos sugeridos:

- TitleText: `Learning Craft`.
- ProgressText: `Descubiertos: 0/0`.

Podés posicionar el título a la izquierda y el progreso a la derecha usando anchors.

---

## 4. Crear la zona de combinación

Dentro de `Root`, creá un `UI > Image` llamado `CombinationPanel`.

Agregale:

### Layout Element

- Preferred Height: `360`.

### Vertical Layout Group

- Padding: `30`.
- Spacing: `20`.
- Child Alignment: `Middle Center`.
- Control Child Size Width: activado.
- Control Child Size Height: activado.
- Child Force Expand Width: activado.
- Child Force Expand Height: desactivado.

### 4.1 SlotsRow

Dentro de `CombinationPanel`, creá un objeto UI vacío llamado `SlotsRow`.

Agregale:

- `Layout Element` con Preferred Height `130`.
- `Horizontal Layout Group`:
  - Spacing: `20`.
  - Child Alignment: `Middle Center`.
  - Control Child Size Width/Height: activado.
  - Child Force Expand Width: activado.
  - Child Force Expand Height: activado.

Dentro de `SlotsRow`, creá:

1. `SlotAButton`: `UI > Button - TextMeshPro`.
2. `PlusText`: `UI > Text - TextMeshPro`, texto `+`.
3. `SlotBButton`: `UI > Button - TextMeshPro`.

En `PlusText`, agregá `Layout Element`:

- Preferred Width: `60`.

Renombrá los textos TMP hijos de los botones:

- Texto de SlotAButton → `SlotAText`.
- Texto de SlotBButton → `SlotBText`.

Texto inicial de ambos: `Elegir concepto`.

Al tocar un slot ocupado, el script lo vaciará.

### 4.2 ActionsRow

Dentro de `CombinationPanel`, creá otro objeto UI vacío llamado `ActionsRow`.

Agregale:

- `Layout Element` con Preferred Height `100`.
- `Horizontal Layout Group`:
  - Spacing: `20`.
  - Child Alignment: `Middle Center`.
  - Control Child Size Width/Height: activado.
  - Child Force Expand Width/Height: activado.

Dentro de `ActionsRow`, creá:

- `CombineButton`: botón TMP con texto `COMBINAR`.
- `ClearButton`: botón TMP con texto `LIMPIAR`.

### 4.3 StatusText

Dentro de `CombinationPanel`, creá un TMP llamado `StatusText`.

Agregale `Layout Element`:

- Preferred Height: `60`.

Configuración sugerida:

- Alignment: Center.
- Word Wrapping: activado.
- Texto inicial: `Elegí dos conceptos para combinarlos.`

---

## 5. Crear el panel de resultado

Dentro de `Root`, creá un `UI > Image` llamado `ResultPanel`.

Agregale:

### Layout Element

- Preferred Height: `300`.

### Vertical Layout Group

- Padding: `25`.
- Spacing: `10`.
- Child Alignment: `Middle Center`.
- Control Child Size Width/Height: activado.
- Child Force Expand Width: activado.
- Child Force Expand Height: desactivado.

Dentro, creá tres textos TMP:

1. `ResultTitleText` — texto inicial: `¡Nuevo descubrimiento!`.
2. `ResultNameText` — texto inicial: `Cliente comprendido`.
3. `ResultExplanationText` — texto inicial provisional.

Alturas sugeridas mediante `Layout Element`:

- ResultTitleText: `55`.
- ResultNameText: `75`.
- ResultExplanationText: `120`.

El script ocultará este panel al comenzar y lo mostrará cuando exista una combinación válida.

---

## 6. Crear la biblioteca de conceptos

Dentro de `Root`, creá un `UI > Image` llamado `LibraryPanel`.

Agregale:

### Layout Element

- Flexible Height: `1`.

### Vertical Layout Group

- Padding: `25`.
- Spacing: `15`.
- Control Child Size Width/Height: activado.
- Child Force Expand Width: activado.
- Child Force Expand Height: desactivado.

Dentro de `LibraryPanel`, creá:

1. `LibraryTitle`: TMP con texto `Conceptos disponibles`.
   - Layout Element, Preferred Height: `60`.
2. `Scroll View`: `UI > Scroll View`.
   - Layout Element, Flexible Height: `1`.

En el `Scroll View`:

- Eliminá el scrollbar horizontal si no lo necesitás.
- En `Scroll Rect`, desactivá `Horizontal` y dejá `Vertical` activado.

Seleccioná:

`Scroll View > Viewport > Content`

Agregale o configurale:

### Grid Layout Group

- Cell Size: `290 x 115`.
- Spacing: `20 x 20`.
- Start Corner: `Upper Left`.
- Start Axis: `Horizontal`.
- Child Alignment: `Upper Center`.
- Constraint: `Fixed Column Count`.
- Constraint Count: `3`.

### Content Size Fitter

- Horizontal Fit: `Unconstrained`.
- Vertical Fit: `Preferred Size`.

RectTransform de Content:

- Anchor Min: `(0, 1)`.
- Anchor Max: `(1, 1)`.
- Pivot: `(0.5, 1)`.

---

## 7. Crear el prefab ConceptButton

1. Dentro del Canvas, creá temporalmente un `UI > Button - TextMeshPro`.
2. Renombralo `ConceptButton`.
3. Ajustá su RectTransform a `290 x 115`.
4. Dentro del botón, conservá o creá dos textos TMP:
   - `ConceptNameText`.
   - `CategoryText`.
5. Podés agregar un `Vertical Layout Group` al botón:
   - Padding: `12`.
   - Spacing: `4`.
   - Child Alignment: `Middle Center`.
   - Control Child Size Width/Height: activado.
   - Child Force Expand Width: activado.
   - Child Force Expand Height: desactivado.
6. Agregá el script `ConceptButton` al objeto raíz del botón.
7. Asigná en su Inspector:
   - Button → componente Button del mismo objeto.
   - Concept Name Text → `ConceptNameText`.
   - Category Text → `CategoryText`.
8. Arrastrá el objeto desde la Hierarchy a una carpeta de prefabs, por ejemplo:
   - `Assets/LearningCraft/Prefabs/ConceptButton.prefab`.
9. Eliminá el botón temporal de la escena.

Importante: desactivá `Raycast Target` en los textos TMP hijos para que no interfieran con el click del Button.

---

## 8. Crear los sistemas

En la raíz de la Hierarchy, fuera del Canvas, creá un GameObject vacío llamado `LearningCraftSystems`.

Dentro, creá tres GameObjects vacíos:

1. `Database`.
2. `GameManager`.
3. `UIManager`.

### Database

Agregá `LearningCraftDatabase`.

En `Learning Craft Csv`, arrastrá:

`Assets/LearningCraft/Data/LearningCraftData.csv`

### UIManager

Agregá `LearningCraftUI` y asigná:

#### Biblioteca

- Library Content → `Scroll View/Viewport/Content`.
- Concept Button Prefab → prefab `ConceptButton`.
- Progress Text → `ProgressText`.

#### Zona de combinación

- Slot A Button → `SlotAButton`.
- Slot A Text → `SlotAText`.
- Slot B Button → `SlotBButton`.
- Slot B Text → `SlotBText`.
- Combine Button → `CombineButton`.
- Clear Button → `ClearButton`.

#### Feedback

- Result Panel → `ResultPanel`.
- Result Title Text → `ResultTitleText`.
- Result Name Text → `ResultNameText`.
- Result Explanation Text → `ResultExplanationText`.
- Status Text → `StatusText`.

No hace falta configurar eventos OnClick manualmente. El script los registra al iniciar.

### GameManager

Agregá `LearningCraftGameManager` y asigná:

- Database → GameObject `Database`.
- UI → GameObject `UIManager`.
- Carry Result Forward → activado.

---

## 9. Ejecutar y probar

Presioná Play.

Al comenzar deberían aparecer ocho conceptos desbloqueados.

Prueba recomendada:

1. Tocá `Escucha activa`.
2. Tocá `Empatía`.
3. Presioná `COMBINAR`.
4. Debe aparecer `Cliente comprendido`.
5. `Cliente comprendido` se añade a la biblioteca y queda en el primer slot.
6. Tocá `Comunicación clara`.
7. Presioná `COMBINAR`.
8. Debe aparecer `Confianza`.

También podés invertir el orden de los conceptos: la combinación seguirá funcionando.

---

## 10. Cómo agregar contenido

Abrí `LearningCraftData.csv` con Google Sheets, Excel, LibreOffice o un editor de texto.

### Agregar un concepto

Duplicá una fila `concept` y completá:

- `id`: identificador único, sin espacios ni tildes.
- `name`: nombre visible.
- `description`: definición breve.
- `category`: agrupación visual.
- `unlockedAtStart`: `true` o `false`.

Ejemplo:

```csv
concept,tono_respetuoso,Tono respetuoso,"Forma de expresarse sin agresividad ni descalificación.",Habilidad,true,,,,
```

### Agregar una combinación

Todos los IDs usados deben existir como conceptos.

```csv
combination,,,,,,tono_respetuoso,empatia,confianza,"El respeto y la consideración por la perspectiva del cliente fortalecen la confianza."
```

No declares la misma pareja dos veces en distinto orden. El sistema ya trata `A + B` y `B + A` como la misma combinación.

---

## 11. Errores comunes

### No aparecen conceptos

- Revisá que el CSV esté asignado en `LearningCraftDatabase`.
- Revisá la Console por errores de IDs duplicados o columnas faltantes.

### NullReferenceException al iniciar

- Alguna referencia del `LearningCraftUI` o `LearningCraftGameManager` quedó vacía.
- Revisá especialmente el prefab, los botones y los textos TMP.

### Los botones aparecen superpuestos

- Revisá que Content tenga `Grid Layout Group` y `Content Size Fitter`.
- Revisá que el prefab tenga un tamaño aproximado de `290 x 115`.

### El texto no muestra tildes o ñ

- Usá una fuente TMP con esos caracteres.
- La fuente predeterminada de TMP suele incluirlos.

### El CSV se rompe al usar comas

- Colocá entre comillas cualquier descripción o explicación que contenga comas.
- El parser incluido soporta ese formato.
