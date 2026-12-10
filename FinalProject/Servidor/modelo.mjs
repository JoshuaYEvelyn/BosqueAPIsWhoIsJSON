// Modelo de animación didáctico: no predice incendios reales.
export const filas = 10;
export const columnas = 10;
export const ultimoPaso = 10;
export const variablesIniciales = {
  sequedad: 30,
  temperatura: 25,
  vegetacion: 80,
  viento: { x: 0, y: 0 },
  foco: { fila: 4, columna: 4 }
};

function enRango(numero, minimo, maximo) {
  return typeof numero === 'number' && Number.isFinite(numero)
    && numero >= minimo && numero <= maximo;
}

export function validar(peticion) {
  if (!peticion || peticion.escenario !== 'bosque') return false;
  if (!Number.isInteger(peticion.paso) || !enRango(peticion.paso, 0, ultimoPaso)) return false;
  const cantidad = peticion.cantidadMuestras;
  if (cantidad != null && (!Number.isInteger(cantidad) || !enRango(cantidad, 1, 20))) return false;
  const v = peticion.variables;
  if (!v || !v.viento || !v.foco) return false;
  return enRango(v.sequedad, 0, 100)
    && enRango(v.temperatura, -10, 50)
    && enRango(v.vegetacion, 0, 100)
    && enRango(v.viento.x, -1, 1) && enRango(v.viento.y, -1, 1)
    && Number.isInteger(v.foco.fila) && enRango(v.foco.fila, 0, filas - 1)
    && Number.isInteger(v.foco.columna) && enRango(v.foco.columna, 0, columnas - 1);
}

// Coreografía fija de la animación, relativa al marcador seleccionado.
// No hay cálculo de propagación física ni de probabilidades de ignición.
function inicioAnimacion(fila, columna, foco) {
  const df = fila - foco.fila;
  const dc = columna - foco.columna;
  if (df === 0 && dc === 0) return 1;
  if (df === 0 && dc === 1) return 2;
  if (df === 1 && dc === 0) return 3;
  if (df === 1 && dc === 1) return 4;
  return null;
}

function crearCelda(fila, columna, paso, foco) {
  let estado = 'sana';
  let recuperacion = 100;
  const inicio = inicioAnimacion(fila, columna, foco);

  if (inicio !== null && paso >= inicio) {
    const edad = paso - inicio;
    if (edad === 0) {
      estado = 'fuego';
      recuperacion = 0;
    } else if (edad === 1) {
      estado = 'quemada';
      recuperacion = 0;
    } else {
      recuperacion = Math.min(100, (edad - 1) * 20);
      if (recuperacion < 100) estado = 'recuperando';
    }
  }
  return { fila, columna, estado, recuperacion };
}

// Índice de interfaz arbitrario: no representa riesgo meteorológico real.
// Los tres controles modifican sus respectivos indicadores de pantalla.
function indiceVisual(variables) {
  const temperatura = (variables.temperatura + 10) / 60 * 100;
  const viento = Math.min(1, Math.hypot(variables.viento.x, variables.viento.y)) * 100;
  return Math.round((variables.sequedad + temperatura + variables.vegetacion + viento) / 4);
}

// Muestras gráficas simultáneas: selección fija independiente del ambiente.
function celdaMuestra(fila, columna, paso, cantidad) {
  const muestra = ((fila * columnas + columna) * 37) % 100 < cantidad;
  let estado = 'sana', recuperacion = 100;
  if (muestra && paso >= 1 && paso <= 3) { estado = 'fuego'; recuperacion = 0; }
  else if (muestra && paso === 4) { estado = 'quemada'; recuperacion = 0; }
  else if (muestra && paso >= 5 && paso <= 8) { estado = 'recuperando'; recuperacion = (paso - 4) * 20; }
  return { fila, columna, estado, recuperacion };
}

export function cuadro(paso, variables = variablesIniciales, cantidadMuestras = null) {
  const celdas = [];
  let activas = 0;
  for (let fila = 0; fila < filas; fila++) {
    for (let columna = 0; columna < columnas; columna++) {
      const celda = cantidadMuestras == null
        ? crearCelda(fila, columna, paso, variables.foco)
        : celdaMuestra(fila, columna, paso, cantidadMuestras);
      celdas.push(celda);
      if (celda.estado === 'fuego') activas++;
    }
  }
  const riesgo = indiceVisual(variables);
  // Intensidad es un efecto gráfico, no una medición física.
  const intensidad = activas > 0 ? (cantidadMuestras == null ? riesgo : 50) : 0;
  return {
    estado: 'ok', modo: 'demo', escenario: 'bosque', paso, filas, columnas, variables,
    resultado: { riesgo, celdas },
    visual: { intensidad, direccion: variables.viento }
  };
}
