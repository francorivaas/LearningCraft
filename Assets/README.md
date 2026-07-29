# Learning Craft – Prototipo Unity

Prototipo educativo inspirado en la mecánica de combinar conceptos. Incluye:

- 7 scripts C#.
- Un único CSV maestro.
- 26 conceptos.
- 32 combinaciones pedagógicas.
- Desbloqueo progresivo de conceptos.
- Combinaciones independientes del orden de selección.
- Resultado reutilizable automáticamente en una nueva combinación.

## Instalación rápida

1. Abrí o creá un proyecto **Unity 2D**.
2. Copiá la carpeta `Assets/LearningCraft` dentro de la carpeta `Assets` de tu proyecto.
3. Esperá a que Unity compile.
4. Importá los recursos esenciales de TextMesh Pro si Unity lo solicita:
   - `Window > TextMeshPro > Import TMP Essential Resources`.
5. Seguí el documento `SCENE_SETUP.md` para crear la escena y asignar referencias.

## Archivos incluidos

### Scripts

- `ConceptData.cs`: modelo de datos de un concepto.
- `CombinationData.cs`: modelo de una combinación.
- `CsvParser.cs`: lector de CSV con soporte para campos entre comillas.
- `LearningCraftDatabase.cs`: importa y valida el CSV.
- `ConceptButton.cs`: comportamiento de cada botón de concepto.
- `LearningCraftUI.cs`: actualiza la biblioteca, slots y feedback.
- `LearningCraftGameManager.cs`: controla selección, combinación y desbloqueos.

### Datos

- `LearningCraftData.csv`: conceptos y combinaciones en un único archivo.

## Regla del CSV

La columna `rowType` define qué representa cada fila:

- `concept`: declara un concepto.
- `combination`: declara una receta.

Todos los conceptos usados por una combinación deben existir previamente como filas `concept`.

El orden de los componentes no importa. Por ejemplo:

- `escucha_activa + empatia`
- `empatia + escucha_activa`

producen el mismo resultado.

## Prueba mínima

Al ejecutar la escena, probá esta cadena:

1. `Escucha activa + Empatía` → `Cliente comprendido`.
2. El resultado queda colocado automáticamente en el primer slot.
3. Elegí `Comunicación clara` → `Confianza`.
4. Elegí `Acuerdo` → `Relación fortalecida`.
