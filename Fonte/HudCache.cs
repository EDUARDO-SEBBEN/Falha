using System;
using System.Windows.Forms;
partial class Falha{
 // Only reuse a clean live HUD. Damage, actions, objectives, panels and transitions redraw it.
 readonly double[] oldHud17=new double[80];
 int slotHud17;bool clean17,changed17;
 void Field17(double v){if(oldHud17[slotHud17]!=v)changed17=true;oldHud17[slotHud17++]=v;}
 bool radarOnly19;
 bool SameHud17(Unit eye){
 radarOnly19=false;bool previous=clean17;clean17=false;
 if(menu||paused||shop||confirm17||training||eye!=me||me.hp<=0||bomb!=null||elapsed<BuySeconds+3||finish>0||looseC4!=null||loot.Count!=0||
 hurt>0||hit>0||feedTime>0||Key(Keys.Tab)||me.throwTime>0||me.inspect>0||me.swap>0||me.reload>0||me.bolt>0||me.use>0||me.zoom>0||Now17-closeAt<.16)return false;
 slotHud17=0;changed17=false;
 Field17(carrier==null?-1:Slot(carrier));Field17(round);Field17(team);Field17(Lan?1:0);Field17(score[0]);Field17(score[1]);Field17(Math.Ceiling(clock));Field17(map[5,15]);Field17(map[27,15]);
 Field17(debug?fps:-1);Field17(debug?frameMs:-1);
 Field17(Door(me));Field17(CanUse(me)?1:0);Field17(me.hp);Field17(me.vest);Field17(me.gun);Field17(me.ammo[me.gun]);Field17(me.reserve[me.gun]);
 Field17(money);Field17(me.kit?1:0);Field17(me.smoke?1:0);Field17(me.he?1:0);
 Field17((int)Clamp((Spread(me)-disp[me.gun]*.52)*550,0,44));
 foreach(Unit u in all)Field17(Lan&&roster[Slot(u)]==null?-1:u.hp);
 bool top=previous&&!changed17;
 Field17(me.x);Field17(me.y);Field17(me.a);
 foreach(Unit u in all){Field17(u.side==team?(int)(u.x*5):0);Field17(u.side==team?(int)(u.y*5):0);}
 radarOnly19=top&&changed17;clean17=true;return previous&&!changed17;
 }
}
