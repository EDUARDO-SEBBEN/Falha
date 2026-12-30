using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
partial class Falha {
 void CheckVisual(){
  File.WriteAllText("render16.txt","Grade "+gradeProgram+"  PBR "+material16+"  SSAO "+occlusion16);
  Assert(light16.Length==768*768&&lodNames.All(k=>lists.ContainsKey(k+"/Far")),"dados 16");
  Assert(items.All(i=>meshes.ContainsKey(i+"/Base"))&&meshes.ContainsKey("c4/Base"),"arsenal Blender");
  StartGame(0);shop=false;var start=me.y;keys.Add(Keys.W);
  for(int i=0;i<1499;i++)TickGame(.01);
  Assert(me.y==start&&clock==130&&elapsed<15,"base 15s");
  TickGame(.02);TickGame(.01);keys.Clear();Assert(me.y<start&&clock<130&&clock>129.95,"saida");
  me.x=5.5;me.y=12.74;me.a=Math.PI/2;me.pitch=.181;
  for(int g=0;g<8;g++){
   me.gun=g;me.swap=0;me.zoom=0;Render("vista-"+items[g]+".png");
   if(g<6){me.zoom=1;Render("mira-"+items[g]+".png");}
  }
  me.gun=3;me.x=27.5;me.y=12.65;Render("area-b.png");me.y=10.5;Use(me,5,true);
  Assert(fuse==45&&site==1,"B 45s");me.y=9.32;me.pitch=-.36;Render("c4.png");
  StartGame(1);shop=false;elapsed=21;me.gun=2;me.x=5.5;me.y=12.4;me.a=-Math.PI/2;
  all[0].x=5.5;all[0].y=11.28;all[0].a=Math.PI/2;all[0].gun=3;
  Render("uniforme.png");Damage(all[0],me,31,true);Assert(hit>0&&hitAmount>0&&hitHead,"confirmacao");Render("dano.png");
  hit=0;hurt=0;foreach(Face f in walls)if(WallId(f)==2&&f.x<2&&f.dy>0){
   me.x=f.x+f.dy*1.07;me.y=f.y+f.dy*.5;me.a=Math.PI;me.pitch=.158;if(me.x>1&&Free(me.x,me.y)){Render("reboco.png");break;}
  }
  me.gun=3;me.a=-Math.PI/2;me.pitch=.02;me.x=5.58;me.y=13.65;Render("patio.png");
  me.x=5.52;me.y=7.46;me.a=Math.PI/2;me.pitch=.04;Render("portico.png");
  File.AppendAllText("render16.txt"," final SSAO "+occlusion16+" smoke program "+fogShader+" frames "+fogFrames);Assert(glGetError()==0,"OpenGL visual");
 }
}

