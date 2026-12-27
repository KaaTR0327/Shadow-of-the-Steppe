// Offline equivalent of the Setup Game command. Only generates missing files.
const fs=require('fs'), path=require('path'), crypto=require('crypto');
const write=(file,body)=>{
 fs.mkdirSync(path.dirname(file),{recursive:true});
 if(!fs.existsSync(file)) fs.writeFileSync(file,body.trim()+'\n');
};
const guid=p=>{
 const name='Assets/'+p;
 const value=crypto.createHash('md5').update('Steppe/'+p).digest('hex');
 const type=p.endsWith('.cs')?'MonoImporter':p.endsWith('.prefab')?'PrefabImporter':p.endsWith('.asset')?'NativeFormatImporter':'DefaultImporter';
 write(name+'.meta', `fileFormatVersion: 2
guid: ${value}
${type}:
  externalObjects: {}
  userData:
  assetBundleName:
  assetBundleVariant:`);
 return fs.readFileSync(name+'.meta','utf8').match(/guid: (\w+)/)[1];
};
const head='%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n';
const script=(name,fields,file=114,owner=1)=>`--- !u!114 &${file}
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_GameObject: {fileID: ${owner}}
  m_Enabled: 1
  m_Script: {fileID: 11500000, guid: ${guid('Scripts/'+name+'.cs')}, type: 3}
  m_Name: ${owner?'':fields.name}
  m_EditorClassIdentifier:
${fields.body}
`;
const obj=(name,components)=>`--- !u!1 &1
GameObject:
  m_ObjectHideFlags: 0
  serializedVersion: 6
  m_Component:
${[4,114,...components].map(id=>'  - component: {fileID: '+id+'}').join('\n')}
  m_Layer: 0
  m_Name: ${name}
  m_TagString: Untagged
  m_IsActive: 1
--- !u!4 &4
Transform:
  m_ObjectHideFlags: 0
  m_GameObject: {fileID: 1}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_Children: []
  m_Father: {fileID: 0}
`;
const collider=(id,x,y,w,h)=>`--- !u!61 &${id}
BoxCollider2D:
  m_ObjectHideFlags: 0
  m_GameObject: {fileID: 1}
  m_Enabled: ${id===62?0:1}
  m_Density: 1
  m_IsTrigger: ${id===62?1:0}
  m_Offset: {x: ${x}, y: ${y}}
  serializedVersion: 2
  m_Size: {x: ${w}, y: ${h}}
  m_EdgeRadius: 0
`;
const roster = [
 ['Temur','Төмөр',100,7,8,1],['Boroo','Бороо',90,10,7,.91],
 ['Khangai','Хангай',140,4,10,.94],['Suld','Сүлд',110,6,8,1.26],['Gal','Гал',100,8,9,1],
 ['Tsas','Цас',95,8,7,.92],['KharSuld','Хар Сүлд',145,7,10,1.1]
];
for(const [id,mongolian,hp,speed,attack,reach] of roster){
 const data='ScriptableObjects/Characters/'+id+'.asset';
 write('Assets/'+data,head+script('Characters/Unity/CharacterData',{name:id,body:`  stats:
    id: ${id}
    mongolian: ${mongolian}
    health: ${hp}
    speed: ${speed}
    attack: ${attack}
    reach: ${reach}`},11400000,0));
 const prefab='Resources/Actors/'+id+'.prefab';
 write('Assets/'+prefab,head+obj(id,[50,61,62])+script('Characters/Unity/FighterBody',{body:`  character: {fileID: 11400000, guid: ${guid(data)}, type: 2}
  hurtbox: {fileID: 61}
  hitbox: {fileID: 62}`})+`--- !u!50 &50
Rigidbody2D:
  serializedVersion: 4
  m_ObjectHideFlags: 0
  m_GameObject: {fileID: 1}
  m_BodyType: 1
  m_Simulated: 1
  m_UseFullKinematicContacts: 1
  m_Mass: 1
  m_GravityScale: 0
  m_Constraints: 4
`+collider(61,0,98,72,196)+collider(62,80,115,160,80));
 guid(prefab);
}
write('Assets/Resources/Combat.asset',head+script('Combat/Unity/CombatConfig',{name:'Combat',body:`  rules:
    damageReduction: 0.8
    maxEnergy: 100
    regeneration: 6
    perfectFrames: 6
    specialCost: 30
    dashCost: 10
    special: {damage: 25, start: 12, active: 9, recovery: 23, reach: 278, bottom: 12, top: 212}
    ultimate: {damage: 40, start: 20, active: 12, recovery: 31, reach: 392, bottom: 0, top: 260}
    light: {damage: 8, start: 5, active: 5, recovery: 11, reach: 163, bottom: 79, top: 156}
    heavy: {damage: 15, start: 13, active: 6, recovery: 18, reach: 184, bottom: 42, top: 186}
    kick: {damage: 12, start: 7, active: 6, recovery: 14, reach: 137, bottom: 8, top: 60}`},11400000,0));
guid('Resources/Combat.asset');
const scenes=['Bootstrap','MainMenu','CharacterSelection','ArenaSelection','Battle','Training','Story','Shop'];
let settings=head+`--- !u!1045 &1
EditorBuildSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 2
  m_Scenes:
`;
for(const name of scenes){
 const scene='Scenes/'+name+'.unity';
 write('Assets/'+scene,head+obj('Steppe',[61])+script('Core/Unity/GameManager',{body:'  view: {fileID: 0}'})+collider(61,640,-20,1280,40)+`--- !u!1660057539 &9223372036854775807
SceneRoots:
  m_ObjectHideFlags: 0
  m_Roots:
  - {fileID: 4}`);
 settings+='  - enabled: 1\n    path: Assets/'+scene+'\n    guid: '+guid(scene)+'\n';
}
write('ProjectSettings/EditorBuildSettings.asset',settings+'  m_configObjects: {}');
if(process.argv.includes('--print')) fs.writeFileSync('.cli/BuildList',settings+'  m_configObjects: {}\n');
console.log(scenes.length,'scenes,',roster.length,'fighters');
