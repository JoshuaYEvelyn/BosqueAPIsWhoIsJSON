import {cuadro,validar} from '../modelo.mjs';
export async function POST(request){
  let p; try{p=await request.json();}catch{return Response.json({error:'JSON inválido'},{status:400});}
  if(!validar(p))return Response.json({error:'Solicitud fuera del contrato'},{status:400});
  return Response.json(cuadro(p.paso,p.variables,p.cantidadMuestras));
}
