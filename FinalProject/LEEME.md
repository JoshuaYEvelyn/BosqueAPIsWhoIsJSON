# BosqueVivo — fase 3A

Proyecto didáctico inspirado en CampusSolar. Servidor Node.js 22 o superior, sin dependencias externas; cliente C# .NET 8 de la fase 2.

## Ejecutar desde FinalProject

Terminal 1: `cd Servidor`, `npm.cmd test`, `npm.cmd start`.
Terminal 2: `dotnet run --project Consola` o `dotnet run --project Consola -- --mock`.
Postman: importar la colección actualizada. También se puede probar desde FinalProject:
`Invoke-RestMethod -Method Post -Uri http://127.0.0.1:3000/api/simular -ContentType 'application/json' -InFile .\Datos\peticion.json`

## Contrato

- GET /api/health: confirma servicio.
- GET /api/escenario: devuelve paso 0, cuadrícula 10 x 10.
- POST /api/simular: recibe escenario, paso entero de 0 a 10 y variables; devuelve un cuadro completo.
- Coordenadas desde cero: filas y columnas 0 a 9. Fila aumenta hacia abajo; columna hacia la derecha.
- Viento: x a la derecha, y hacia arriba; componentes adimensionales de -1 a 1.
- Sequedad y vegetación: 0 a 100; temperatura: -10 a 50 °C (rangos de interfaz); recuperación: 0 a 100.
- Riesgo e intensidad: índices gráficos arbitrarios, no mediciones ni pronósticos reales.
- HTTP 400 datos inválidos, 404 ruta desconocida, 405 método incorrecto.

## Comportamiento

La escena contiene una coreografía fija relativa al marcador, generada a partir del número de paso. La recuperación se calcula en incrementos de 20 puntos por cuadro de recuperación. Las variables ambientales modifican indicadores visuales; no modifican la coreografía de celdas. No hay un modelo físico, probabilístico ni de propagación de incendios. El paso es explícito y no hay estado de sesión: repetir la petición repite el cuadro. El paso 0 restablece la animación. El modo demo identifica su alcance didáctico; el cliente deberá distinguir el origen HTTP del respaldo local.

Los archivos Datos contienen capturas de ejemplo generadas con el mismo modelo. El visor definitivo está pendiente.
