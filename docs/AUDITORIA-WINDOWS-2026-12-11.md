# Auditoría de Notarium para Windows — 11 de diciembre de 2026

Se probó el ZIP win-x64 de RC2 en Windows. El SHA-256 local fue `f60c39981cf049926b864907dcec077820d894a6c4f361857ef265877f0c8bcc`, idéntico al publicado para el commit `6a06e0c`. Se trabajó con partituras sintéticas. Las comprobaciones siguientes distinguen el ejecutable original, el código corregido y la compilación en CI.

| Prueba | Resultado observado |
|---|---|
| Arranque y cierre | RC2 abrió una ventana que respondía. Una instalación en un perfil de pruebas se cerró normalmente. |
| Entrada y unión | En 4/4, dos corcheas escritas con el mouse y otras dos desde el piano aparecieron en dos grupos de dos. La batería del núcleo verificó también semicorcheas, fusas, semifusas, 6/8, grupos mixtos y anacrusa. |
| Arrastre | Clic derecho sobre la cuarta corchea, seguido de arrastre izquierdo de x=441 a x=478. Conservó la altura y la figura. Deshacer y Rehacer restauraron ambas posiciones. Guardar y volver a abrir conservó el desplazamiento. |
| Polifonía | Cuatro corcheas en la voz 1 y una blanca en la voz 2. El MIDI contiene ataques simultáneos al inicio, dos canales y apagados separados. El núcleo verificó inicios compartidos, capacidad por voz y pentagramas independientes. |
| Guardado e intercambio | Guardado y reapertura de cinco elementos. PNG legible de 1600 × 540 sin píxeles marcadamente azules o rojos en el ejemplo. MIDI tipo 0, cabecera MThd y final de pista. Exportación, importación y nuevo guardado MusicXML de cinco notas. La comparación conservó altura, figura, puntillo, silencio y voz. |
| Compatibilidad | Se generó una muestra con las clases originales de 0.6.2. El núcleo de RC2 la leyó, validó y volvió a serializar con las dos notas y el silencio en la voz 1. |
| Sonido | Se ejercitaron Reproducir, Pausa y Detener. Windows enumeró un dispositivo MIDI y abrió el sintetizador. El reproductor de Notarium ejecutó programa, volumen, cuatro pares de encendido/apagado y silencio. La salida acústica, los timbres de TAB/batería y la ausencia perceptible de notas sostenidas siguen sin confirmación. |
| Instalación y desinstalación | Se instaló el paquete de prueba en un perfil aislado, se inició y cerró la aplicación y se desinstaló. El ejecutable se eliminó, una partitura dentro del directorio conservó su SHA-256 y un archivo de distribución modificado se conservó. El instalador omitió un archivo ajeno agregado a la carpeta de origen. |
| Recuperación entre ventanas | Se ejercitó el código corregido con dos sesiones. Un cierre ajeno conservó la copia activa, un respaldo abandonado siguió accesible y un respaldo de RC2 se pudo leer. Se simuló la liberación del bloqueo del proceso. Falta la prueba de caída y recuperación desde el menú del ejecutable corregido. |
| MusicXML con voces no consecutivas | Se verificaron voces 3 y 1, numeración 8, 5 y 7 en el pentagrama inferior de piano y convivencia de voces numeradas con etiquetas externas. Falta la ida y vuelta visual de piano y orquesta en el ejecutable corregido. |

## Cambios publicados

- `81e162e` instala por manifiesto, verifica hashes y limita la desinstalación a los archivos de distribución identificados. La ayuda en pantalla ahora explica el arrastre horizontal.
- `640a703` asigna una copia de recuperación por sesión y conserva la lectura de la copia anterior. La recuperación elige la copia disponible más reciente. Las copias abandonadas se conservan.
- `7d3bcd0` preserva los números de voz al importar piano y partes múltiples. Antes, una voz 3 podía volver como voz 2.

La batería inicial devolvió **33 comprobaciones correctas** sobre la DLL de RC2 en la PC. Las seis nuevas comprobaciones de recuperación y voces también se ejecutaron en la PC. GitHub Actions ejecutó la batería combinada y compiló el paquete autónomo corregido.

[Compilación original](https://github.com/claudarpino/Notarium/actions/runs/48648500323) · [Instalador y ayuda](https://github.com/claudarpino/Notarium/actions/runs/48788140498) · [Recuperación](https://github.com/claudarpino/Notarium/actions/runs/48788676158) · [Paquete corregido](https://github.com/claudarpino/Notarium/actions/runs/48789824848)

## Verificación con los paquetes corregidos

La compilación 28 pasó en Windows las 33 pruebas originales, la verificación del manifiesto y la apertura y cierre del editor. El desinstalador distribuido conservó la partitura de prueba. Se terminó por la fuerza un proceso auxiliar que tenía abierto el respaldo. Otra instancia del componente recuperó el contenido íntegro después de la terminación.

El ZIP de la compilación 29 coincidió con el SHA-256 de GitHub. Sus 39 comprobaciones pasaron en la PC. Desde el editor se exportaron, importaron y guardaron dos partituras de cinco notas, para piano y orquesta. La comparación conservó pentagrama, voz 1 o 3, altura diatónica, duración, compás y programas MIDI. Se detectaron becuadros innecesarios en notas naturales. El commit `0e15704` corrige la importación de alteraciones implícitas e incorpora tres pruebas. La batería completa suma 42 comprobaciones.

El diálogo de impresión se abrió en Windows. La impresión PDF de varias páginas, la escucha por parlantes y la comparación MusicXML con un editor externo siguen pendientes. El ensayo de terminación forzada ejercitó el componente de recuperación, separado del menú de restauración. Los límites funcionales incluyen intercambio MusicXML de tablatura y percusión, reproducción de ornamentos y cambios internos de compás, clave y armadura.
