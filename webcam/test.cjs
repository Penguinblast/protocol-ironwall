const {classify,GestureState}=require('./gestures.js');
const assert=require('node:assert/strict');
const open={fist:false,pinch:false}, fist={fist:true,pinch:false}, pinch={pinch:true,fist:false};
const game=new GestureState();
function run(ms,hands,expected=''){assert.equal(game.step(hands,ms),expected)}
run(0,[pinch]);run(60,[pinch]);run(100,[pinch],'放置防御塔');run(220,[pinch]);
run(250,[]);run(380,[pinch]);run(490,[pinch]);run(510,[open]);
run(600,[fist,pinch]);run(750,[fist,pinch]);
run(800,[fist,fist]);run(1000,[fist,fist]);run(1100,[fist,fist],'进入驾驶舱');
run(1500,[]);run(1700,[fist,fist]);run(2000,[fist,fist]);run(2100,[open,open]);run(2290,[open,open]);
run(2320,[pinch]);run(2450,[pinch],'发射导弹');run(2550,[open,open]);
run(2700,[fist,fist]);run(3000,[fist,fist],'返回指挥模式');
const pts=Array.from({length:21},()=>({x:0,y:0}));
pts[5].x=-50;pts[17].x=50;pts[9].y=100;
for(const tip of [8,12,16,20]){pts[tip].y=150;pts[tip-2].y=105}
pts[4].y=125;assert.ok(classify(pts).pinch);
pts[4].y=110;assert.ok(!classify(pts).pinch && classify(pts,true).pinch);
for(const tip of [8,12,16,20])pts[tip].y=88;
pts[4].y=88;assert.ok(classify(pts).fist && !classify(pts).pinch);
console.log('Gesture timeline and geometry passed');

const {Controls,primaryFirst}=require('./gestures.js');
function hand(x,side='Right',pose={}){
  return {side,confidence:.93,tip:{x,y:300},wrist:{x,y:400},ratio:.9,...open,...pose};
}
const right=hand(220),left=hand(700,'Left');
assert.equal(primaryFirst([left,right])[0],right);
assert.equal(primaryFirst([right,left],null,'Left')[0],left);
assert.equal(primaryFirst([left])[0],left);
assert.equal(primaryFirst([hand(740,'Left'),hand(240,'Left')],right)[0].tip.x,240);
const c=new Controls();
const step=(t,hands,pilot=false)=>c.step(hands,t,1000,600,pilot);
step(0,[hand(440)]);
step(50,[hand(440)]);
step(100,[hand(466,'Right',{ratio:.42})]);
assert.equal(step(150,[hand(505,'Right',pinch)]).x,.44);
assert.equal(step(260,[hand(517,'Right',pinch)]).x,.44);
assert.ok(step(320,[hand(740)]).x>.7);
assert.equal(step(350,[hand(740),hand(450,'Left',pinch)]).x,.74);

const drive=(t,x,pose=open)=>step(t,[hand(x,'Right',pose),left],true).x;
assert.equal(drive(400,640),.5);
assert.ok(drive(470,410)<.35);
assert.ok(drive(540,840,pinch)>.65);
assert.ok(step(600,[hand(210)],true).x<.3);
assert.ok(step(660,[hand(790)],true).x>.7);
assert.ok(step(720,[hand(790,'Right',pinch),hand(300,'Left',pinch)],true).flame);
assert.ok(!step(760,[],true).usable);

const vPoints=pts.map(p=>({...p}));
Object.assign(vPoints[5],{x:-22,y:82});Object.assign(vPoints[17],{x:45,y:73});
Object.assign(vPoints[8],{x:-18,y:134});Object.assign(vPoints[12],{x:18,y:135});
Object.assign(vPoints[6],{x:-11,y:113});Object.assign(vPoints[10],{x:11,y:113});
vPoints[16].y=109;vPoints[20].y=98;
const victory=classify(vPoints);
assert.ok(victory.victory && !victory.fist);
assert.ok(!classify(pts).victory);
const v=hand(340,'Left',victory);
assert.equal(step(850,[right,v],true).x,.5);
assert.ok(!step(915,[right,v],true).pulse);
assert.ok(!step(960,[right,left],true).pulse);
assert.ok(!step(1000,[right,v],true).pulse);
const cast=step(1060,[hand(700,'Right',fist),v],true);
assert.ok(cast.pulse && cast.usable && cast.progress===100);
assert.ok(!step(1240,[right,v],true).pulse);
assert.equal(step(1400,[right,left],true).progress,0);
step(1500,[v],true);
assert.ok(step(1720,[v],true).pulse);
assert.ok(!step(1910,[v]).pulse);
console.log('Primary hand, pinch lock, steering and V tests passed');
const {pointerCoord}=require('./gestures.js');
for(const gain of [1,1.5,2,3]){
  assert.equal(pointerCoord(.5-.4/gain,gain,false),1000);
  assert.equal(pointerCoord(.5+.4/gain,gain,false),9000);
  assert.equal(pointerCoord(.5,gain,false),5000);
  assert.equal(pointerCoord(.31,gain,true),3100);
}
