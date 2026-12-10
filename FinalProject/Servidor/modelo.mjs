// Secuencia de prueba fija para verificar el contrato y el visor.
// No calcula ni predice propagación real.
export const filas = 4, columnas = 4;
const estados = [
  {},
  {'1,1':['fuego',0]},
  {'1,1':['quemada',0],'1,2':['fuego',0]},
  {'1,1':['recuperando',40],'1,2':['quemada',0]},
  {'1,1':['sana',100],'1,2':['recuperando',70]}
];
export const variablesIniciales = {sequedad:30,temperatura:25,vegetacion:80,viento:{x:0,y:0},foco:{fila:1,columna:1}};
export function validar(p){
  const v=p?.variables;
  const rango=(n,a,b)=>typeof n==='number'&&Number.isFinite(n)&&n>=a&&n<=b;
  return p?.escenario==='bosque' && Number.isInteger(p.paso) && p.paso>=0 && p.paso<estados.length &&
  rango(v?.sequedad,0,100)&&rango(v?.temperatura,-10,50)&&rango(v?.vegetacion,0,100)&&
  rango(v?.viento?.x,-1,1)&&rango(v?.viento?.y,-1,1)&&
  Number.isInteger(v?.foco?.fila)&&rango(v.foco.fila,0,filas-1)&&Number.isInteger(v?.foco?.columna)&&rango(v.foco.columna,0,columnas-1);
}
export function cuadro(paso, variables=variablesIniciales){
  const celdas=[];
  for(let fila=0;fila<filas;fila++) for(let columna=0;columna<columnas;columna++){
    const [estado,recuperacion]=estados[paso][`${fila},${columna}`]??['sana',100];
    celdas.push({fila,columna,estado,recuperacion});
  }
  return {estado:'ok',modo:'demo',escenario:'bosque',paso,filas,columnas,variables,
    resultado:{riesgo:[10,30,40,15,5][paso],celdas},
    visual:{intensidad:[0,40,60,20,0][paso],direccion:variables.viento}};
}
