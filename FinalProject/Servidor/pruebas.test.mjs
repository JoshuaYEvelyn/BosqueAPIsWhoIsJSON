import {test, before, after} from 'node:test';
import assert from 'node:assert/strict';
import {crearServidor} from './local.mjs';
import {variablesIniciales, ultimoPaso} from './modelo.mjs';
let servidor, base;
before(async () => {
  servidor = crearServidor();
  await new Promise(resolve => servidor.listen(0, '127.0.0.1', resolve));
  base = `http://127.0.0.1:${servidor.address().port}`;
});
after(async () => { await new Promise(resolve => servidor.close(resolve)); });
const peticion = { escenario: 'bosque', paso: 1, variables: variablesIniciales };
const post = body => fetch(base + '/api/simular', {
  method: 'POST', headers: {'Content-Type': 'application/json'}, body: JSON.stringify(body)
});
async function obtener(p = peticion) { const r = await post(p); assert.equal(r.status, 200); return r.json(); }
function celda(j, fila = 4, columna = 4) { return j.resultado.celdas.find(c => c.fila === fila && c.columna === columna); }

test('health', async () => { const r = await fetch(base + '/api/health'); assert.equal(r.status, 200); assert.equal((await r.json()).status, 'ok'); });
test('escenario inicial de 100 celdas sanas', async () => {
  const r = await fetch(base + '/api/escenario'); const j = await r.json();
  assert.equal(r.status, 200); assert.equal(j.paso, 0); assert.equal(j.filas, 10); assert.equal(j.columnas, 10);
  assert.equal(j.resultado.celdas.length, 100); assert.ok(j.resultado.celdas.every(c => c.estado === 'sana'));
});
test('primer cuadro y contrato', async () => { const j = await obtener(); assert.equal(j.modo, 'demo'); assert.equal(j.paso, 1); assert.equal(celda(j).estado, 'fuego'); });
test('recuperación progresiva', async () => {
  const esperados = [[2,'quemada',0],[3,'recuperando',20],[4,'recuperando',40],[5,'recuperando',60],[6,'recuperando',80],[7,'sana',100]];
  for (const [paso, estado, recuperacion] of esperados) {
    const c = celda(await obtener({...peticion, paso})); assert.equal(c.estado, estado); assert.equal(c.recuperacion, recuperacion);
  }
});
test('último cuadro completamente recuperado', async () => { const j = await obtener({...peticion,paso:ultimoPaso}); assert.ok(j.resultado.celdas.every(c => c.estado === 'sana' && c.recuperacion === 100)); });
test('controles cambian indicadores, no la coreografía', async () => {
  const original = await obtener();
  const modificaciones = [{sequedad:60},{temperatura:40},{vegetacion:20},{viento:{x:1,y:0}}];
  for (const cambio of modificaciones) {
    const j = await obtener({...peticion,variables:{...variablesIniciales,...cambio}});
    assert.notEqual(j.resultado.riesgo,original.resultado.riesgo);
    assert.deepEqual(j.resultado.celdas, original.resultado.celdas);
  }
  const j = await obtener({...peticion,variables:{...variablesIniciales,viento:{x:1,y:0}}});
  assert.deepEqual(j.visual.direccion,{x:1,y:0});
});
test('marcador en borde sin celdas fuera de la cuadrícula', async () => {
  const j = await obtener({...peticion,variables:{...variablesIniciales,foco:{fila:9,columna:9}}});
  assert.equal(celda(j,9,9).estado,'fuego'); assert.equal(celda(j).estado,'sana');
  assert.equal(j.resultado.celdas.length,100); assert.ok(j.resultado.celdas.every(c => c.fila >= 0 && c.fila < 10 && c.columna >= 0 && c.columna < 10));
});
test('repetir solicitud conserva resultado', async () => { assert.deepEqual(await obtener(), await obtener()); });
test('datos inválidos', async () => { assert.equal((await post({...peticion,variables:{...variablesIniciales,sequedad:101}})).status,400); });
test('foco inválido', async () => { assert.equal((await post({...peticion,variables:{...variablesIniciales,foco:{fila:10,columna:0}}})).status,400); });
test('paso fuera de rango', async () => { assert.equal((await post({...peticion,paso:ultimoPaso+1})).status,400); });
test('ruta inexistente', async () => { assert.equal((await fetch(base+'/no')).status,404); });
test('método incorrecto', async () => { assert.equal((await fetch(base+'/api/simular')).status,405); });
