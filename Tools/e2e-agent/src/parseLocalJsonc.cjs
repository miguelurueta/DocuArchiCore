const fs=require('fs');
function parseJsonc(s){
 let out='',quoted=false,escaped=false;
 for(let i=0;i<s.length;i++){
  const c=s[i];
  if(quoted){out+=c;if(escaped)escaped=false;else if(c==='\\')escaped=true;else if(c==='"')quoted=false;continue;}
  if(c==='"'){quoted=true;out+=c;continue;}
  if(c==='/'&&s[i+1]==='/'){while(i<s.length&&s[i]!=='\n')i++;out+='\n';continue;}
  if(c==='/'&&s[i+1]==='*'){i+=2;while(i<s.length&&!(s[i]==='*'&&s[i+1]==='/'))i++;i++;out+=' ';continue;}
  out+=c;
 }
 let clean='';quoted=false;escaped=false;
 for(let i=0;i<out.length;i++){const c=out[i];if(quoted){clean+=c;if(escaped)escaped=false;else if(c==='\\')escaped=true;else if(c==='"')quoted=false;continue;}if(c==='"')quoted=true;if(c===','){let n=i+1;while(/\s/.test(out[n]||'')&&n<out.length)n++;if(out[n]==='}'||out[n]===']')continue;}clean+=c;}
 return JSON.parse(clean);
}
module.exports={parseJsonc};
