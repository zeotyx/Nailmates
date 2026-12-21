(() => {
  const get = id => document.getElementById(id);
  const motion = matchMedia('(prefers-reduced-motion: reduce)');
  const poses = [['high-five','High five'],['dance','Dance'],['ride','Piggyback'],['hug','Hug'],['rest','Rest']];
  let index = 0, request = 0;
  const shape = get('shape'), arch = shape.getAttribute('d');
  const bud = get('bloom'), flower = bud.getAttribute('d');
  const heart = 'M0 22Q-8 15 -18 5Q-32 -9 -20 -19Q-10 -26 0 -12Q10 -26 20 -19Q32 -9 18 5Q12 11 8 15Q4 19 2 20Q6 17 4 19Q3 20 2 21Q1 22 0 22Z';
  // Each pair of paths uses the same quadratic segments.
  function between(a,b,t){
    const number=/-?\d+(?:\.\d+)?/g, end=b.match(number);
    let i=0;
    return a.replace(number, v=> +v+(+end[i++]-v)*t);
  }
  function play(el,ms,draw){
    cancelAnimationFrame(el.frame);
    const start=performance.now();
    function step(now){
      const t=motion.matches?1:Math.min(1,Math.max(0,(now-start)/ms));
      draw(t);
      if(t<1)el.frame=requestAnimationFrame(step);
    }
    step(start);
  }
  async function change(delta){
    index=(index+delta+poses.length)%poses.length;
    const [file,label]=poses[index], id=++request;
    const img=new Image();
    img.src='images/'+file+'.jpg';
    try{await img.decode()}catch{return}
    if(id!==request)return;
    const pose=get('pose');
    pose.setAttribute('href',img.src);
    get('poseName').textContent=label;
    get('poseTitle').textContent=label+' in the 0.26 playtest';
    play(shape,700,t=>{
      const k=Math.sin(Math.PI*t);
      shape.setAttribute('d',between(arch,'M240 4 Q470 170 462 215 Q450 290 240 425 Q30 290 18 215 Q10 170 240 4Z',k));
      pose.style.opacity=0.4+0.6*Math.min(1,t*3);
    });
  }
  get('next').onclick=()=>change(1);
  get('prev').onclick=()=>change(-1);
  function send(kiss){
    const from=bud.getAttribute('d'),goal=kiss?heart:flower;
    get('kiss').setAttribute('aria-pressed',String(kiss));
    get('flower').setAttribute('aria-pressed',String(!kiss));
    get('theatre').querySelector('svg').setAttribute('aria-label',kiss?'A kiss between two moths':'A flower between two moths');
    play(bud,1800,t=>{
      const m=Math.min(1,t*3),x=motion.matches?300:110+380*t;
      bud.setAttribute('d',between(from,goal,m));
      bud.setAttribute('fill',kiss?'#efafbd':'#e1efff');
      get('stem').style.opacity=kiss?0:m;
      get('gift').setAttribute('transform','translate('+x+' '+(motion.matches?55:96-50*Math.sin(Math.PI*t))+')');
    });
  }
  get('flower').onclick=()=>send(false);
  get('kiss').onclick=()=>send(true);
  document.querySelectorAll('.poses,.effects').forEach(el=>el.hidden=false);
})();
