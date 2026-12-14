# Auditoría de Notarium 1.1.0

Fecha: 14 de diciembre de 2026. Rama de desarrollo: fix/editor-feedback.

## Evidencia
- Compilación 248: exitosa; 12 de 12 comprobaciones funcionales comunicadas por el usuario.
- Compilación 261: exitosa; 7 de 7 comprobaciones del cambio independiente de clave, incluido sonido, deshacer, reapertura y PDF.
- Compilación 276: exitosa; 10 de 12 pruebas correctas, una no probada y un cierre inesperado al abrir el selector de armadura.
- Compilación 277: exitosa; corrección del selector en 5f3cdf8. El usuario mostró aplicación de armadura y cambio de clave, y confirmó guardado y reapertura.
- El usuario informó rendimiento general correcto e importación de partituras extensas correcta. No se realizó un benchmark comparativo de interfaz.
- Las pruebas de núcleo se ejecutan como requisito previo a compilar y empaquetar.

## Criterios de publicación
Compilación de la revisión final, regresiones del núcleo, ejecutable Windows x64, manifiesto y SHA-256, arranque y cierre en CI. Conservar v1.0.0. No declarar publicada hasta verificar GitHub Releases y el artefacto.
La validación manual comunicada no equivale a una auditoría exhaustiva de cada función.

## Limitaciones conocidas
Armadura y tempo dinámicos por compás, MusicXML parcial, importaciones complejas sujetas a validación, PDF mediante impresión del sistema, grabado y articulaciones no exhaustivos. Compatibilidad con archivos antiguos respaldada por el formato aditivo y pruebas de núcleo; no se han probado todas las versiones históricas en Windows.

## Regresión final de edición
- Compilación 288 (b2c8546): exitosa. El usuario confirmó que el arrastre de barras y la creación de pentagramas con compases vacíos quedaron correctos. Las pruebas automáticas incluyen límites de barras y conservación de espacios vacíos.
- La publicación se realizará mediante el workflow de main, sujeto a compilación, empaquetado y prueba de arranque/cierre. La versión anterior se conserva.
