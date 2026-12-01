# Notarium
Editor de partituras para Windows, offline, uso personal.

## 0.3.0 — notación y edición
Motor WPF experimental: claves globales Sol/Fa/Do, armadura global, compás configurable, distribución secuencial de eventos por compás, advertencias de duración, silencios, puntillos, alteraciones, líneas adicionales, selección y movimiento vertical, edición y borrado, deshacer/rehacer, zoom, menús y atajos. Conserva archivos de 0.1/0.2. La inserción agrega al final; el modo selección permite modificar los elementos existentes. Las claves y silencios usan fuentes del sistema, las armaduras aún requieren ajuste según clave, y el espaciado es preliminar. No incluye audio, múltiples voces, exportación ni motor de grabado profesional. 

## Compilar
Windows y .NET 10 SDK: `dotnet run --project src/Notarium.App`. GitHub Actions publica una compilación autónoma win-x64.
