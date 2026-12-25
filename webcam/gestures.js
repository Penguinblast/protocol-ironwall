/* Screen-space geometry. Points are in mirrored image pixels. */
function classify(points, previousPinch=false, threshold=.34) {
  const distance = (a,b) => Math.hypot(points[a].x-points[b].x, points[a].y-points[b].y);
  const scale = Math.max(1, (distance(5,17)+distance(0,9))/2);
  const folded = [8,12,16,20].filter(tip => distance(tip,0) < distance(tip-2,0)*1.08).length;
  const ratio = distance(4,8)/scale;
  const raised = tip => distance(tip,0)>distance(tip-2,0)*1.09 &&
    distance(tip,tip-3)>distance(tip-2,tip-3)*1.24;
  const victory=raised(8) && raised(12) && !raised(16) && !raised(20) &&
    distance(8,12)>scale*.25 && distance(8,12)>distance(6,10)*1.06;
  const fist = !victory && folded >= 3 && distance(8,0) < distance(6,0)*1.12;
  const pinch = !fist && ratio < threshold + (previousPinch ? .10 : 0);
  return {fist,pinch,victory,ratio,tip:points[8]};
}

class GestureState {
  constructor() {
    this.pilot=false;
    this.lock=false;
    this.fistSince=null;
    this.releaseSince=null;
    this.pinchSince=null;
    this.active=false;
    this.blocked=false;
    this.last=null;
  }
  step(hands, now) {
    const pair=hands.length===2 && hands.every(h=>h.fist);
    const pinching=hands.some(h=>h.pinch);
    if(this.last!==null && now-this.last>350) {
      this.fistSince=this.releaseSince=this.pinchSince=null;
      this.active=false;
    }
    this.last=now;
    let action='';
    if(pair) {
      this.fistSince ??= now;
      if(!this.lock && now-this.fistSince>=280) {
        this.lock=true;
        this.pilot=!this.pilot;
        action=this.pilot?'进入驾驶舱':'返回指挥模式';
      }
    } else this.fistSince=null;
    if(hands.length===2 && hands.every(h=>!h.fist && !h.pinch)){
      this.releaseSince ??= now;
      if(now-this.releaseSince>=150)this.lock=false;
    } else this.releaseSince=null;

    // Require a visible release to re-arm after occlusion or fist recognition.
    if(hands.some(h=>h.fist) || (this.lock && hands.length===2)) this.blocked=true;
    if(!hands.length && this.active) this.blocked=true;
    if(hands.length && hands.every(h=>!h.pinch && !h.fist) && (!this.lock || hands.length===1))this.blocked=false;
    if(!this.blocked && pinching) {
      this.pinchSince ??= now;
      if(!this.active && now-this.pinchSince>=90) {
        action=this.pilot?'发射导弹':'放置防御塔';
        this.active=true;
      }
    } else {
      this.pinchSince=null;
      this.active=false;
    }
    return action;
  }
}
// Model inference uses the original camera frame. Only projected coordinates
// are mirrored. Prefer the anatomical right hand even when wrists cross.
function primaryFirst(hands, previous, preferred='Right') {
  if(hands.length<2)return hands;
  const score=h=>(h.side===preferred?1:-1)*Math.max(0,(h.confidence||0)-.5);
  const diff=score(hands[0])-score(hands[1]);
  if(Math.abs(diff)>.24)return diff>0?hands:hands.reverse();
  if(previous){
    const dist=h=>Math.hypot(h.wrist.x-previous.wrist.x,h.wrist.y-previous.wrist.y);
    return dist(hands[0])<=dist(hands[1])?hands:hands.reverse();
  }
  return hands.sort((a,b)=>(preferred==='Right'?1:-1)*(b.wrist.x-a.wrist.x));
}

class Controls {
  constructor(){
    this.history=[];
    this.pos=null;
    this.anchor=null;
    this.lastV=this.sinceV=null;
    this.pulsed=false;
  }
  step(hands,now,w,h,pilot,threshold=.34){
    const main=hands[0], hasV=pilot && hands.some(g=>g.victory);
    if(this.pilot!==pilot || now-this.last>300 || !pilot ||
        (now-this.lastV>140 && !(hasV && this.lastV===this.last))){
      this.sinceV=null;
      this.pulsed=false;
    }
    if(this.pilot!==pilot || now-this.last>300 || !main || main.fist ||
       (this.side!==main.side && this.wrist && Math.hypot(main.wrist.x-this.wrist.x,main.wrist.y-this.wrist.y)>w*.18)){
      this.pos=this.anchor=null;
      this.history=[];
    }
    this.last=now;this.pilot=pilot;this.side=main?.side;this.wrist=main?.wrist;
    let pulse=false;
    if(hasV){
      this.lastV=now;
      this.sinceV??=now;
      if(!this.pulsed && now-this.sinceV>=200){pulse=this.pulsed=true}
    }
    const vActive=this.sinceV!==null && !hands.every(g=>g.fist);
    const progress=vActive?this.pulsed?100:Math.min(99,1+Math.floor((now-this.sinceV)/2)):0;
    const usable=!!main && (!main.fist || hasV);
    const flame=pilot && !vActive && hands.length===2 && hands.every(g=>g.pinch);
    if(!usable || vActive || flame){
      this.pos=null;
      return {usable,progress,pulse,flame,x:.5,y:.5};
    }
    const x=main.tip.x/w, y=main.tip.y/h;
    const next={x,y};
    if(pilot){
      // Give the right hand a neutral resting position with both hands raised.
      // A pinch can fire a missile while steering remains live.
      if(hands.length===2){
        const center=main.primarySide==='Left' ? .36 : .64;
        next.x=.5+(x-center)*1.22;
      }
    }else{
      const closing=hands.some(g=>g.pinch);
      this.history=this.history.filter(p=>now-p.time<=155);
      if(!closing)this.anchor=null;
      if(closing && !this.anchor){
        // Use an open-hand sample from before the fingers moved together.
        const recent=this.history.filter(p=>Math.hypot(p.x-x,(p.y-y)*h/w)<.115);
        this.anchor=recent.find(p=>now-p.time<=110 && p.ratio>threshold+.15) || recent[0] || next;
        this.history=[];
      }
      if(this.anchor){
        this.pos=this.anchor;
        return {usable,progress,pulse,flame,x:this.pos.x,y:this.pos.y};
      }
    }
    const prev=this.pos||next;
    const a=Math.min(1,.42+Math.hypot(next.x-prev.x,next.y-prev.y)*6);
    this.pos={x:prev.x+(next.x-prev.x)*a,y:prev.y+(next.y-prev.y)*a};
    if(!pilot)this.history.push({...this.pos,time:now,ratio:main.ratio});
    return {usable,progress,pulse,flame,...this.pos};
  }
}
// The desktop player maps the inner 80% of the input to its full viewport.
function pointerCoord(value,gain,pilot){
  const mapped=pilot?value:.5+(value-.5)*gain;
  return Math.round(Math.min(1,Math.max(0,mapped))*10000);
}
if(typeof module!=='undefined')module.exports={classify,GestureState,Controls,primaryFirst,pointerCoord};
