using System;
using System.Linq;
using System.IO;
partial class Falha {
 void CheckNine(){
  StartGame(1);shop=false;elapsed=23;me.gun=me.primary=6;
  me.x=2.6;me.y=12.5;me.a=PI;
  Shoot(me);StepChips(.116);AdvanceFx(.116);
  Assert(debris.Any(c=>c.kind==0&&c.time>0)&&debris.Any(c=>c.kind==1),"cal");Render("impacto-cal.png");
  for(int i=0;i<120;i++)StepChips(.01);
  Assert(bounces>0&&!debris.Any(c=>c.kind==0&&c.time>0),"quique e poeira");
  me.x=4.5;me.y=11.7;me.a=-PI/2;Trace(me,0,-1,0,1.7);StepChips(.095);
  Assert(debris.Any(c=>c.kind==3&&c.time>0),"madeira");Render("impacto-madeira.png");
  me.x=5.5;me.y=13.5;me.a=PI/2;map[5,15]=4;
  Trace(me,0,1,0,1.5);StepChips(.064);
  Assert(debris.Any(c=>c.kind==2&&c.time>0),"metal");Render("impacto-metal.png");
  var pool=debris;
  for(int i=0;i<100;i++)Trace(me,0,1,0,1.5);
  Assert(debris==pool&&cursorFx>512&&marks.Count==60,"reuso");
  StartGame(1);shop=false;elapsed=24;me.gun=me.primary=6;me.x=5.5;me.y=12.1;me.a=PI/2;
  Unit bot=all[0];bot.x=5.5;bot.y=17.7;bot.a=-PI/2;map[5,15]=0;
  Assert(Clear(bot,me),"vão livre");
  BotTrajectory(bot,me,false);Assert(cursorFx>0,"impacto de bot");StepChips(2);
  gradeOn=false;Render("original.png");
  using(var hud=(System.Drawing.Bitmap)ui.Clone()){
   gradeOn=true;Render("cor.png");
   foreach(var box in new[]{new System.Drawing.Rectangle(455,16,370,71),new System.Drawing.Rectangle(18,593,353,109),new System.Drawing.Rectangle(929,593,330,109)})
    for(int y=box.Top;y<box.Bottom;y++)for(int x=box.Left;x<box.Right;x++)
     Assert(hud.GetPixel(x,y)==ui.GetPixel(x,y),"HUD alterada");
  }
  using(var raw=new System.Drawing.Bitmap("original.png"))
  using(var graded=new System.Drawing.Bitmap("cor.png")){
   int changed=0;
   for(int x=0;x<raw.Width;x+=4)for(int y=0;y<raw.Height;y+=4){
    if(raw.GetPixel(x,y)!=graded.GetPixel(x,y))changed++;
    
   }
   Assert(changed>15000,"transformacao de cor "+changed);
  }
  Effect e=new Effect{x=5.5,y=15.35};effects.Add(e);Bloom(e);
  Assert(Clear(bot,me)&&e.life==15,"inicio");
  e.life=14.22;Render("expansao.png");
  e.life=13;Assert(!Clear(bot,me)&&!Clear(me,bot),"bloqueio");
  Render("cortina.png");
  var sw=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<10;i++){e.life-=.01;Render();}sw.Stop();
  File.WriteAllText("volume.txt",(gradeProgram==0?"CPU ":"GLSL ")+sw.Elapsed.TotalMilliseconds/10+" ms por quadro com smoke");
  Shoot(me);Assert(Clear(bot,me)&&e.cloud.index==1,"abertura");
  e.life-=.15;AdvanceFx(.15);Render("passagem.png");
  e.life-=.45;Assert(!Clear(bot,me),"fecha");
  BotTrajectory(bot,me,true);Assert(Clear(bot,me),"abertura bot");
  e.life-=.62;Assert(!Clear(me,bot),"fechamento bot");
  detail=false;int before19=fogFrames;Render("smoke-baixo.png");Assert(fogFrames>before19?gpuW==144&&gpuH==81:fogBuffer.Length==144*81*4,"resolucao baixa");detail=true;
  map[5,15]=4;e.y=14.84;e.cloud.doors=-1;e.life-=.1;double g;
  Assert(Density(Prepare(e),new Vec(5.5,16.1,.6),out g)==0,"parede");
  map[5,15]=0;e.life=.2;Assert(Clear(bot,me),"dissipacao");
  Practice();me.smoke=true;Throw(true);Render("granada.png");
  for(int i=0;i<140;i++)TickGame(.01);
  Assert(effects.Count==1&&effects[0].kind==2,"queda");
  for(int i=0;i<1500;i++)TickGame(.01);
  Assert(effects.Count==0,"fim");
  for(int i=0;i<19;i++){AdvanceFx(.67);Throw(true);}Assert(effects.Count==16,"limite treino");
  Assert(glGetError()==0,"OpenGL");
 }
}
