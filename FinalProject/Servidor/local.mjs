import {createServer} from 'node:http';
import {pathToFileURL} from 'node:url';
import {GET as health} from './api/health.mjs';
import {GET as escenario} from './api/escenario.mjs';
import {POST as simular} from './api/simular.mjs';
const rutas={'/api/health':['GET',health],'/api/escenario':['GET',escenario],'/api/simular':['POST',simular]};
export function crearServidor(){return createServer(async(req,res)=>{
  let respuesta;
  try{
    const ruta=rutas[new URL(req.url,'http://127.0.0.1').pathname];
    if(!Array.isArray(ruta)) respuesta=Response.json({error:'Ruta inexistente'},{status:404});
    else if(req.method!==ruta[0]) respuesta=Response.json({error:'Método incorrecto'},{status:405,headers:{Allow:ruta[0]}});
    else if(req.method==='POST'){
      const partes=[];let bytes=0;
      for await(const parte of req){bytes+=parte.length;if(bytes>16384){res.writeHead(413);res.end();return;}partes.push(parte);}
      respuesta=await ruta[1](new Request('http://127.0.0.1/api/simular',{method:'POST',body:Buffer.concat(partes)}));
    }else respuesta=await ruta[1]();
  }catch{respuesta=Response.json({error:'Error interno'},{status:500});}
  res.writeHead(respuesta.status,Object.fromEntries(respuesta.headers));res.end(await respuesta.text());
});}
if(process.argv[1]&&import.meta.url===pathToFileURL(process.argv[1]).href){
 const puerto=Number(process.env.PORT||3000);
 crearServidor().listen(puerto,'127.0.0.1',()=>console.log(`API local: http://127.0.0.1:${puerto}/api/health`));
}
