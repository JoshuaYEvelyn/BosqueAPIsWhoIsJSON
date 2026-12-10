# Bosque Vivo — fase 3E

Visualizador didáctico 2D, C#/.NET 8 y Raylib-cs 8.0.0. API Node.js en el puerto 3000. Una sola interfaz, sin selección de modos.

## Ejecutar

Desde FinalProject, terminal 1: `cd Servidor`, `npm.cmd test`, `npm.cmd start`.
Terminal 2 (en FinalProject): `dotnet run --project Visor`.
Consola opcional: `dotnet run --project Consola`.

## Controles

- Sequedad: cambia el color de terreno y follaje.
- Temperatura: cambia el tono ambiental y el marco del mapa, de azul a naranja.
- Vegetación: escala los árboles; 0% oculta el follaje y 100% permite su tamaño máximo.
- Viento X/Y: orienta las flechas superpuestas al mapa y la brújula.
- Celdas de muestra: 1 a 20; al cambiar la cantidad, el visor vuelve al paso 1.
- Reiniciar (R), Anterior (izquierda), Siguiente (derecha o Enter), Reproducir/Pausar (espacio).

Se dibuja una vista local inmediata durante la edición. Al soltar el ratón, el visor solicita el cuadro correspondiente mediante POST; una respuesta válida sustituye la vista local. Si falla HTTP, el visor sigue funcionando con una secuencia sintética generada desde las dimensiones y condiciones iniciales del JSON guardado y reintenta la conexión automáticamente. El texto superior distingue API, vista local y respaldo. No hay peticiones en cada frame. Las fuentes Poppins de la fase 3D se conservan; no deben borrarse las fuentes descargadas.

## Contrato

GET /api/health, GET /api/escenario, POST /api/simular. El POST acepta `escenario`, `paso` entero de 0 a 10, `variables` y el nuevo campo opcional `cantidadMuestras` entero de 1 a 20. Si se omite, el servidor mantiene la secuencia original para compatibilidad con clientes anteriores. Los campos de respuesta no cambian. El visor siempre envía `cantidadMuestras`.

Rangos: sequedad y vegetación de 0 a 100; temperatura de -10 a 50 °C; viento x/y de -1 a 1, eje Y positivo hacia arriba; foco con fila/columna de 0 a 9 (se conserva por compatibilidad; la nueva muestra tiene distribución fija); recuperación 0 a 100. El modo de muestras es una secuencia gráfica fija independiente de las variables ambientales. No modela propagación física ni predice incendios. Los parámetros ambientales solo cambian la representación visual. La intensidad es un índice gráfico, no una medición real.

## Recursos del curso

Vectores, escalamiento respecto de la base e interpolación lineal de colores y recuperación. `Matematicas2D.cs` permanece sin cambios.

## Verificación

17 pruebas automatizadas del servidor. Compilación y comprobación visual del cliente pendientes en Windows.
