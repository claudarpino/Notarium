# Calderón Studio (antes Notarium)

## 1.1.1 — cabecera editorial e instalador

La próxima distribución incluye `Calderon-Studio-1.1.1-Setup-win-x64.exe` (asistente en español por usuario, accesos directos y registro opcional de archivos `.notarium`) y el ZIP portátil. No requiere instalar .NET por separado. Las instalaciones antiguas hechas con PowerShell se conservan separadas; el nuevo instalador utiliza su propia carpeta por defecto. El registro de extensión no reemplaza preferencias de aplicaciones predeterminadas de Windows. El instalador no está firmado con certificado Authenticode. Validación de distribución pendiente.

## Versión 1.1.0 — preparación de distribución

Editor de partituras offline para Windows x64. Nuevas funciones: distribución adaptable y compases independientes por sistema, saltos de sistema y página, 18 claves con cambios por compás o línea, armaduras y tempos dinámicos, metrónomo y reproducción con mapa de tempos, importación MXL y MusicXML ampliada. Consultá [CHANGELOG](CHANGELOG.md) y el [informe de auditoría](docs/AUDITORIA-1.1.0.md). La publicación definitiva está condicionada a las pruebas de compilación y arranque. La versión 1.0.0 permanece disponible como respaldo.

## Versión 1.0.0 para Windows x64

[Descargar el paquete para Windows](https://github.com/claudarpino/Notarium/releases/tag/v1.0.0). Extraé el ZIP y ejecutá `Notarium.App.exe`. El instalador por usuario es opcional. Esta versión conserva el formato de las partituras anteriores e incorpora recuperación por sesión, desinstalación por manifiesto y preservación de las voces y alteraciones en MusicXML. Consultá el [informe de pruebas y limitaciones](docs/AUDITORIA-WINDOWS-2026-12-11.md).
Editor de partituras para Windows, offline, uso personal.

## 0.9.3 — pentagramas múltiples experimentales
Hasta 15 pentagramas con clave e instrumento MIDI individuales, selección de pentagrama, plantilla de piano Sol/Fa, cuatro voces por pentagrama y reproducción conjunta. En modo multipentagrama las voces de un instrumento comparten canal MIDI. MusicXML multipentagrama se bloquea explícitamente para evitar exportaciones incorrectas. Pendientes grabado profesional, tablatura, percusión y auditoría visual.

## 0.9.0 — anotaciones y distribución
Letra por nota, cifrado textual, calderón, ornamentos gráficos, casillas de un compás y número de repeticiones configurable. Motor de repeticiones simple compartido por audio y MIDI. Exportación parcial de anotaciones a MusicXML. Instalador local por PowerShell incluido en artefacto. No hay repeticiones anidadas ni interpretación sonora de ornamentos, doble pentagrama, tablatura o percusión. No es 1.0 estable.

## 0.8.5 — bloque de edición y recuperación
Plantillas monoinstrumentales, transposición diatónica, mezclador por voz (programa y volumen), guardado atómico y recuperación local periódica, importación MusicXML básica de hasta cuatro voces en una parte. No incluye piano de doble pentagrama, tablatura ni orquestación completa; no es una versión estable. La importación no admite huecos forward ni cambios internos de configuración.

## 0.7.0 — primera implementación polifónica
Cuatro voces en un pentagrama, compases explícitos, duración independiente por voz, alineación por inicio rítmico, barras por voz, audio MIDI simultáneo y exportación MIDI/MusicXML polifónica básica. Metadatos de compositor y subtítulo. Importación MusicXML polifónica, múltiples instrumentos, grabado de colisiones, ligaduras sonoras polifónicas y pausa/reanudación exacta pendientes. No es 1.0 estable.

## 0.6.5 — corrección de espaciado y anacrusa
El espaciado común de notas conserva orden y separación mínima incluso con posiciones manuales, evitando barras de unión degeneradas. Anacrusa configurable en negras, cálculo de pulso desde el final del compás y numeración desde cero en MusicXML. Pruebas de regresión del núcleo en CI. Casillas de primera y segunda vez pendientes.

## 0.6.4 — precisión tonal y barras manuales
Alteraciones por altura y octava dentro del compás, continuidad de ligaduras, dobles alteraciones, armaduras por clave, unión manual de selección y separación. MusicXML exporta alturas efectivas. La edición de alteraciones individuales dentro de acordes y las ligaduras parciales de acordes siguen pendientes.

## 0.6.3 — agrupación rítmica y repeticiones
Unión automática de 1–4 barras, grupos mixtos y barras parciales, pulsos configurables, silencios separan grupos. Repetición simple dos veces en reproducción y MIDI, exportación de barras y repeticiones MusicXML. Selección Ctrl+clic, Ctrl+A, copiar/pegar básico (sin grupos irregulares) y borrado. No admite repeticiones anidadas, casillas ni grabado avanzado; requiere pruebas Windows.

## 0.6.2 — posición y grupos irregulares
Posición horizontal relativa al compás persistente, arrastre dentro del compás con Mayús para conservar altura, selección de grupos de figuras iguales mediante primer y último elemento, proporciones 2:3 a 9:8 y personalizadas, duración decimal y exportación MIDI aproximada y MusicXML. El modelo sigue redistribuyendo compases por duración; no hay voces independientes ni repetición sonora. Importación de grupos irregulares simple. Requiere pruebas.

## 0.6.1 — globos flotantes y apariencia clásica
Cinco globos pequeños de colores pastel por categoría, acciones directas, submenús para herramientas complejas, cierre al salir del área flotante (550 ms), menú reducido para silencios. Tema claro clásico por defecto, barra superior compacta y paleta lateral más estrecha. Conserva las funciones anteriores. El ajuste en bordes depende de la colocación de Popup de WPF; requiere verificación visual en Windows.

## 0.6.0 — edición espacial, primera etapa
Un sistema inicial, ampliación explícita con validación de tres compases completos, inserción en zona musical con vista previa y orden horizontal dentro del compás, barras interiores arrastrables y estilos de barra persistentes. Se conserva el modelo secuencial: el espaciado se recalcula y no se preservan posiciones horizontales absolutas. Las repeticiones son gráficas por ahora. Valores irregulares pendientes.

## 0.5.1 — menú radial contextual
Clic derecho sobre nota o silencio; menú circular con submenús en el mismo globo, colores por tipo, cierre al salir, doble puntillo con resolución interna de 64 ticks por negra, plica manual, edición y copia de elementos. La audición usa MIDI local. Compatible con documentos anteriores; no abrir documentos nuevos en versiones anteriores si contienen doble puntillo.

## 0.5.0 — intercambio e impresión
Exportación PNG a 192 dpi, MIDI tipo 0 y MusicXML de una parte; importación MusicXML básica monofónica con acordes, y diálogo de impresión (PDF mediante Microsoft Print to PDF). Impresión paginada por sistemas; el formato depende de la impresora. No importa MIDI ni MusicXML multipista, comprimido o con voces múltiples. No exporta PDF directamente.

## 0.4.1 — paleta gráfica
Dos columnas de figuras y silencios equivalentes, iconos vectoriales WPF sin dependencia de fuentes musicales, selección activa y nombres solo en tooltip/accesibilidad. Se elimina el interruptor de silencio. También se limpia el resaltado al detener la reproducción.

## 0.4.0 — audio y composición experimental
Reproducción MIDI local mediante WinMM, pausa y parada, resaltado de evento, instrumentos General MIDI, acordes diatónicos, dinámicas, articulaciones, ligaduras simples, inserción antes de selección, teclado diatónico y paneles plegables. Metrónomo preliminar: pulsa únicamente cuando un evento comienza sobre una negra. Ligaduras visuales entre eventos de una misma línea, unión sonora solo entre alturas idénticas; expresión visual. No es aún un motor multipista ni de grabado profesional. Requiere sintetizador MIDI disponible en Windows.

## 0.3.0 — notación y edición
Motor WPF experimental: claves globales Sol/Fa/Do, armadura global, compás configurable, distribución secuencial de eventos por compás, advertencias de duración, silencios, puntillos, alteraciones, líneas adicionales, selección y movimiento vertical, edición y borrado, deshacer/rehacer, zoom, menús y atajos. Conserva archivos de 0.1/0.2. La inserción agrega al final; el modo selección permite modificar los elementos existentes. Las claves y silencios usan fuentes del sistema, las armaduras aún requieren ajuste según clave, y el espaciado es preliminar. No incluye audio, múltiples voces, exportación ni motor de grabado profesional. 

## Compilar
Windows y .NET 10 SDK: `dotnet run --project src/Notarium.App`. GitHub Actions publica una compilación autónoma win-x64.

## 0.9.4 — intercambio multipentagrama
Exportación MusicXML de orquesta en partes independientes y piano en una parte con dos pentagramas, numeración de voces por pentagrama y compensación de compases incompletos. Teclado inferior adaptado a clave y canal activo. Importación multiparte y tablatura/percusión siguen pendientes. Validación con editores externos pendiente.

## 0.9.5 — tablatura y batería experimental
Tablaturas de guitarra de seis cuerdas y bajo de cuatro, afinación estándar, trastes 0–24, entrada de batería con mapa MIDI General MIDI y canal 10. Renderizado básico y audio/MIDI; no hay acordes de tablatura, técnicas extendidas ni MusicXML de estos instrumentos. Auditoría y pruebas visuales pendientes.

## 0.9.6 — compatibilidad
Importación básica MusicXML multiparte y piano, voces por pentagrama, control de huecos internos, pegado con control de capacidad y validación de datos de instrumentos. Los formatos no representables se rechazan en lugar de alterar silenciosamente el ritmo. Pendientes importación de tablatura y percusión, cambios internos y pruebas de ida y vuelta con editores externos.

## 0.9.7 — optimización y grabado
Caché de eventos rítmicos por redibujado, columnas compartidas entre pentagramas, separación básica de cabezas simultáneas, índice de posiciones para barras, impresión en negro sin avisos de compás, compositor/subtítulo y numeración de páginas. La maquetación sigue usando tres compases por sistema y rasterización para imprimir. No es un motor de grabado profesional completo. Pruebas visuales pendientes.

## 0.9.8 — auditoría parcial de integridad
Validador central para apertura y recuperación; control de capacidad al modificar figuras y grupos irregulares; fijación de compases antes de modificar duraciones; corrección de vista previa por canal e instrumento; pruebas de deserialización y rechazo de datos inválidos. Auditoría no exhaustiva: quedan pruebas de interfaz Windows, exportación externa, recuperación real y reproducción con voces que comparten canal. No es una versión estable.

## 0.9.9 RC1
Candidata de distribución: control de notas MIDI compartidas, reanudación por evento en reproducción polifónica, validación antes de guardar, conservación del tipo de instrumento al editarlo, desinstalador y comprobación de empaquetado. Checklist en docs/RC1-TESTS.md. No es 1.0 estable; requiere validación real en Windows.

## 0.9.9 RC2
Arrastre con botón izquierdo sobre la nota seleccionada mediante botón derecho, incluso fuera del modo selección; Shift conserva altura. Las posiciones horizontales manuales se respetan también en polifonía. El desplazamiento conserva compás y duración, y no atraviesa notas vecinas de la misma voz. Validación visual pendiente.
