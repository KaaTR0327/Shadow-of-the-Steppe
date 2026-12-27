// Read-only checks for a checkout that has not yet been opened by Unity.
const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');
const read = file => fs.readFileSync(file,'utf8');
const guid = file => read(file+'.meta').match(/^guid: (\w+)/m)[1];
const ref = (yaml,file) => assert(yaml.includes('guid: '+guid(file)),file);
const script = (yaml,name) => ref(yaml,'Assets/Scripts/'+name+'.cs');
const res = 'Assets/Resources/';
const build = read('ProjectSettings/EditorBuildSettings.asset').replaceAll('\r','');
const scenes = ['Bootstrap','MainMenu','CharacterSelection','ArenaSelection','Battle','Training','Story','Shop'];
for (const name of scenes) {
  const file='Assets/Scenes/'+name+'.unity';
  assert(build.includes('enabled: 1\n    path: '+file+'\n    guid: '+guid(file)),file);
  script(read(file),'Core/Unity/GameManager');
  assert(read(file).includes('BoxCollider2D:'),file);
}
assert(build.indexOf('path: Assets/Scenes/Bootstrap.unity')===build.indexOf('path: '));
console.log('PASS  8 enabled scenes with GameManager, ground and matching GUIDs');
const manifest=JSON.parse(read('Packages/manifest.json')).dependencies;
for (const name of ['inputsystem','ugui','test-framework','modules.physics2d','modules.audio','modules.jsonserialize'])
  assert(manifest['com.unity.'+name],name);
script(read(res+'Combat.asset'),'Combat/Unity/CombatConfig');
assert(fs.statSync(res+'Fonts/Steppe.ttf').size>0);
assert(fs.statSync(res+'Fonts/LICENSE.txt').size>0);
console.log('PASS  packages, combat configuration and font');
function image(name,w,h) {
  const data=fs.readFileSync(res+'Art/'+name+'.png');
  assert.equal(data.readUInt32BE(0),0x89504e47,name);
  assert.equal(data.readUInt32BE(16),w,name);
  assert.equal(data.readUInt32BE(20),h,name);
}
for(let i=0;i<5;i++) for (const layer of ['Ground','Sky']) image(layer+i,1920,1080);
for(let i=0;i<5;i++) image('Arena'+i,1672,941);
image('Arc',512,256); image('Glow',512,512); image('Khee',640,32);
for(const id of ['Temur','Boroo','Khangai','Suld','Gal','Tsas','KharSuld']) {
  const file='Assets/ScriptableObjects/Characters/'+id+'.asset';
  const data=read(file);
  const actor=read(res+'Actors/'+id+'.prefab');
  script(data,'Characters/Unity/CharacterData');
  script(actor,'Characters/Unity/FighterBody');
  ref(actor,file);
  assert(data.includes('id: '+id),id);
  for(const stat of ['health','attack','speed','reach'])
    assert(Number(data.match(new RegExp(stat+': ([0-9.]+)'))[1])>0,id+' '+stat);
  assert(actor.includes('Rigidbody2D:') && actor.includes('m_BodyType: 1'),id);
  for(const box of ['hurtbox','hitbox']) {
    const key=actor.match(new RegExp(box+': \\{fileID: ([0-9]+)'))[1];
    assert(actor.includes('!u!61 &'+key),id+' '+box);
  }
  image(id,2048,1344);
  image('Cast'+id,2048,1536);
  image('Ultimate'+id,2048,1536);
  if(id!=='KharSuld') image('Hero'+id,1254,1254);
  if(id!=='KharSuld') for (const layer of ['Armor','Weapon']) image(layer+id,2048,1344);
}
console.log('PASS  7 fighters, 6 painted sheets, 7 specials, 7 ultimates, 12 equipment sheets, 5 arenas and effects');
const guids=new Set();
function validate(dir) {
  for(const entry of fs.readdirSync(dir,{withFileTypes:true})) {
    const file=path.join(dir,entry.name);
    if(entry.isDirectory()) validate(file);
    else if (file.endsWith('.meta')) {
      const source=file.slice(0,-5);
      assert(fs.existsSync(source),file);
      assert(!guids.has(guid(source)),file);
      guids.add(guid(source));
    } else if(file.endsWith('.asmdef')) JSON.parse(read(file));
  }
}
validate('Assets');
console.log('PASS  '+guids.size+' unique asset identifiers');
