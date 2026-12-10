// Separa Inti.png y Killa.png en cuerpo y pierna, con el mismo lienzo.
const fs=require('fs'),{execFileSync}=require('child_process');
const dir='C:/IntiYKilla/Assets/_Proyecto/03_Sprites/Personajes/';
const P={
 Inti:{w:227,h:541,ox:60,oy:460,falda:[[-480,0],[0,125],[105,158],[170,160],[430,197],[620,200],[680,212],[880,172],[1340,0]],
  pierna:[[95,120],[470,120],[462,230],[436,300],[434,405],[520,460],[590,515],[612,580],[590,625],[540,660],[130,660],[95,160]]},
 Killa:{w:234,h:517,ox:65,oy:440,falda:[[-520,-60],[0,90],[128,128],[190,130],[450,168],[630,170],[695,183],[880,145],[1350,-60]],
  pierna:[[125,90],[482,90],[480,200],[454,270],[452,380],[530,435],[600,480],[630,545],[600,590],[560,625],[140,625],[125,130]]}};
function y(c,x){for(let i=1;i<c.length;i++)if(x<=c[i][0]){const[a,b]=[c[i-1],c[i]];return b[1]===a[1]?a[1]:a[1]+(b[1]-a[1])*(x-a[0])/(b[0]-a[0]);}return c[c.length-1][1];}
function dentro(p,x,yy){let r=false;for(let i=0,j=p.length-1;i<p.length;j=i++){const[a,b]=p[i],[c,d]=p[j];if((b>yy)!==(d>yy)&&x<(c-a)*(yy-b)/(d-b)+a)r=!r;}return r;}
for(const n in P){const q=P[n];
 const o=execFileSync('ffmpeg',['-v','error','-i',dir+n+'.png','-f','rawvideo','-pix_fmt','rgba','-'],{maxBuffer:1e8});
 const cu=Buffer.from(o),pi=Buffer.alloc(o.length);
 for(let py=0;py<q.h;py++)for(let px=0;px<q.w;px++){const i=(py*q.w+px)*4,zx=(px-q.ox+.5)*8,zy=(py-q.oy+.5)*8;
  const abajo=zy>y(q.falda,zx)&&zx>80&&zx<860&&zy>60;
  if(abajo)cu[i+3]=0;
  if(abajo&&dentro(q.pierna,zx,zy))o.copy(pi,i,i,i+4);}
 // La pierna sigue hacia arriba, escondida bajo la falda, para que no se corte al girar.
 for(let px=0;px<q.w;px++){let t=-1;for(let py=0;py<q.h;py++)if(pi[(py*q.w+px)*4+3]>200){t=py;break;}
  if(t<0||t>q.oy+27)continue;const s=((t+3)*q.w+px)*4;for(let py=t+2;py>q.oy-25;py--)pi.copy(pi,(py*q.w+px)*4,s,s+4);}
 for(const[b,s]of[[cu,'_Cuerpo'],[pi,'_Pierna']])execFileSync('ffmpeg',['-v','error','-y','-f','rawvideo','-pix_fmt','rgba','-s',q.w+'x'+q.h,'-i','-','-frames:v','1',dir+n+s+'.png'],{input:b});
}
