import fs from 'node:fs';
import path from 'node:path';
const audit=path.dirname(new URL(import.meta.url).pathname.replace(/^\/([A-Za-z]:)/,'$1'));
const build=process.argv[2] || path.join(audit,'build');
const rows=[];
function decode(s){return s.replace(/&#x([0-9a-f]+);/gi,(_,n)=>String.fromCodePoint(parseInt(n,16))).replace(/&#([0-9]+);/g,(_,n)=>String.fromCodePoint(parseInt(n,10))).replace(/&quot;/g,'"').replace(/&#39;|&apos;/g,"'").replace(/&lt;/g,'<').replace(/&gt;/g,'>').replace(/&amp;/g,'&');}
for(const name of ['view-EmployerRequest.html','view-JobReport.html','view-special-company.html','view-special-job.html']){
 const html=fs.readFileSync(path.join(build,name),'utf8');
 let checked=0;let invalid=0;
 for(const m of html.matchAll(/@click(?:\.[a-z]+)*="([^"]*)"/g)){
  const handler=decode(m[1]);if(!handler.includes('openRejectModal')&&!handler.includes('openBlockModal'))continue;
  checked++;
  try{new Function(handler);}catch(e){invalid++;}
 }
 rows.push({file:name,checked,invalid,status:invalid?'FAIL':'PASS'});
}
fs.writeFileSync(path.join(build,'handler-results.json'),JSON.stringify(rows,null,2));
for(const row of rows)console.log(JSON.stringify(row));
