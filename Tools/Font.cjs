// Extract the redistribution notice embedded in the unmodified font.
const fs=require('fs'), data=fs.readFileSync(process.argv[2]), dir='Assets/Resources/Fonts/';
const u=i=>data.readUInt16BE(i);
let names;
for(let j=12;j<12+16*u(4);j+=16){
 if(data.toString('ascii',j,j+4)==='name') names=data.readUInt32BE(j+8);
}
const texts={};
for(let i=names+6;i<names+6+12*u(names+2);i+=12){
 if(u(i)!==3 || u(i+4)!==1033) continue;
 let off=names+u(names+4)+u(i+10);
 texts[u(i+6)]=Buffer.from(data.subarray(off,off+u(i+8))).swap16().toString('utf16le');
}
console.log(texts[1],texts[0],texts[13]?.slice(0,200));
if(!texts[13]?.includes('Bitstream')) throw new Error('License not found');
fs.mkdirSync(dir,{recursive:true});
fs.writeFileSync(dir+'LICENSE.txt',texts[0]+'\n'+texts[13]);
fs.writeFileSync(dir+'Steppe.ttf',data);
