// Dibuja Compuerta.png (reja de madera con herrajes) y Palanca.png (mango),
// con contorno morado oscuro como el resto del arte. Suavizado 4x4.
const {execFileSync}=require('child_process');
const dir='C:/IntiYKilla/Assets/_Proyecto/03_Sprites/Niveles/';
const C=[43,20,56];
function rr(x,y,x0,y0,x1,y1,r){const dx=Math.max(x0+r-x,0,x-(x1-r)),dy=Math.max(y0+r-y,0,y-(y1-r));return x>=x0&&x<=x1&&y>=y0&&y<=y1&&dx*dx+dy*dy<=r*r;}
function render(n,w,h,f){const b=Buffer.alloc(w*h*4);for(let y=0;y<h;y++)for(let x=0;x<w;x++){let R=0,G=0,B=0,A=0;for(let i=0;i<16;i++){const c=f(x+(i%4+.5)/4,y+((i>>2)+.5)/4);if(c){R+=c[0];G+=c[1];B+=c[2];A++;}}const k=(y*w+x)*4;if(A){b[k]=R/A;b[k+1]=G/A;b[k+2]=B/A;b[k+3]=A*255/16;}}
 execFileSync('ffmpeg',['-v','error','-y','-f','rawvideo','-pix_fmt','rgba','-s',w+'x'+h,'-i','-','-frames:v','1',dir+n],{input:b});}
// Compuerta 112 x 720: dos tablones, vetas, tres herrajes con remaches.
render('Compuerta.png',112,720,(x,y)=>{
 if(!rr(x,y,1,1,111,719,14))return null; if(!rr(x,y,8,8,104,712,9))return C;
 for(const hy of[70,360,650]){if(y>hy-30&&y<hy+30){if(y<hy-24||y>hy+24)return C;
   for(const rx of[30,82]){const d=Math.hypot(x-rx,y-hy);if(d<9)return d>6?C:[255,236,170];}
   return y<hy-8?[214,168,92]:[178,128,66];}}
 if(Math.abs(x-56)<3)return C;
 const lado=x<56?0:1,v=Math.sin(y*.021+lado*2)*5,u=x-(lado?80:32)-v;
 if(Math.abs(u)<1.3||Math.abs(u-13)<1||Math.abs(u+12)<1)return[118,70,48];
 const borde=lado?x<64:x<15;return borde?[190,124,80]:(lado?[150,92,60]:[162,101,66]);});
// Palanca 72 x 180: blanca y gris, porque el juego la tiñe de rojo o verde.
render('Palanca.png',72,180,(x,y)=>{
 const d=Math.hypot(x-36,y-36);if(d<34){if(d>27)return C;return Math.hypot(x-27,y-26)<8?[255,255,255]:[232,232,232];}
 if(x>22&&x<50&&y>=36&&y<179){if(x<28||x>44||y>173)return C;return x<34?[215,215,215]:[175,175,175];}return null;});
