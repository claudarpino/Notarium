# Historial de cambios

## 1.1.0 — candidata a distribución

### Nuevas funciones
- Importación MusicXML y MXL multiparte, con cambios de compás, claves y atributos compatibles.
- Maquetación adaptativa, cuatro compases por sistema por defecto, cantidad independiente por línea, numeración de compases vacíos y eliminación de compases.
- Saltos manuales de sistema y página.
- Catálogo de 18 claves; edición contextual por línea, desde un compás o por instrumento.
- Cambios de armadura y tempo por compás.
- Metrónomo con pulso simple y compuesto, mapa de tempos para reproducción, pausa y MIDI.
- Instrumento MIDI independiente de la clave.

### Correcciones
- Arrastre de barras en distribución fija y automática, con protección del margen final.
- Creación de nuevas líneas con compases vacíos persistentes y numeración.
- Conservación de altura al cambiar clave; selector de armaduras compatible con identificadores de claves.
- Líneas adicionales de notas y vista previa, conservación de compases y cambios al editar.
- Caché por compás y de alturas durante reproducción.

### Límites
- Cambios de armadura y tempo únicamente en límites de compás.
- MusicXML no admite todos los elementos de la especificación; tablatura y percusión no se exportan en MusicXML.
- Impresión PDF mediante controlador de Windows; maquetación no equivalente a un motor de grabado profesional completo.
- No se acredita compatibilidad exhaustiva con todo archivo antiguo ni precisión sonora de toda combinación de recursos.
