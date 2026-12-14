// Снимает страницы прототипа для плагина Figma: шапка, тело, нижняя панель, кликабельные зоны.
const {chromium, devices}=require('/opt/npm-tools/node_modules/playwright');
const fs=require('fs');
const base='file:///mnt/user-data/outputs/akari-net/design/prototype/'; const out=process.argv[2];
const pages=fs.readdirSync('/mnt/user-data/outputs/akari-net/design/prototype').filter(f=>f.endsWith('.html')).map(f=>f.slice(0,-5));
(async()=>{
 const b=await chromium.launch(); const meta={pages, screens:[]};
 const d13={...devices['iPhone 13']}; delete d13.defaultBrowserType;
 const devs=[['d',{viewport:{width:1440,height:900},deviceScaleFactor:1,reducedMotion:'reduce'},'.taskbar'],
             ['m',{...d13,deviceScaleFactor:2,reducedMotion:'reduce'},'.tabbar']];
 for (const [dk,opts,bottomSel] of devs) {
  const ctx=await b.newContext(opts);
  for (const name of [...pages, ...(dk==='m'?['more']:[])]) {
   const p=await ctx.newPage(); const file=name==='more'?'index':name;
   await p.route(/fonts\.(googleapis|gstatic)\.com/, r=>r.abort());
   await p.goto(base+file+'.html'); await p.waitForTimeout(500);
   await p.addStyleTag({content:"@font-face{font-family:'Pixelify Sans';src:url('file:///mnt/skills/examples/canvas-design/canvas-fonts/PixelifySans-Medium.ttf');font-weight:100 900} *{animation:none!important;transition:none!important} .reveal{opacity:1!important;transform:none!important} .toast{display:none!important}"}); await p.evaluate(()=>document.fonts.ready);
   const vw=opts.viewport.width, vh=opts.viewport.height;
   if (name==='more') {
     await p.click('[data-open-modal="more-sheet"]'); await p.waitForTimeout(300);
     const hs=await p.evaluate(()=>[...document.querySelectorAll('#more-sheet a[href], #more-sheet button, .tabbar a[href]')].filter(e=>e.offsetParent).map(e=>{const r=e.getBoundingClientRect();return {x:r.x,y:r.y,w:r.width,h:r.height,href:e.getAttribute('href')||'',close:e.matches('[data-close], .sheet__close, button:not([type=submit])')}}));
     await p.screenshot({path:`${out}/${dk}-${name}-full.png`});
     meta.screens.push({dev:dk,name,title:'Меню «Ещё»',vw,vh,overlay:true,hs});
     await p.close(); continue;
   }
   const title=(await p.title()).replace(' · AKARI','');
   // кликабельные зоны: ссылки на страницы прототипа и кнопки, открывающие окна
   const collect=()=>[...document.querySelectorAll('a[href], [data-open-modal], button.cact, .js-act button')].filter(e=>{const r=e.getBoundingClientRect();return r.width>6&&r.height>6&&getComputedStyle(e).visibility!=='hidden'&&e.offsetParent!==null&&!e.closest('.modal')}).map(e=>{const r=e.getBoundingClientRect();return {x:r.x+scrollX,y:r.y+scrollY,w:r.width,h:r.height,href:e.getAttribute('href')||'',modal:e.getAttribute('data-open-modal')||'',zone:e.closest('.topbar')?'top':e.closest('.taskbar,.tabbar')?'bottom':'body'}});
   const fixedHs=(await p.evaluate(collect)).filter(h=>h.zone!=='body');
   const top=await p.$('.topbar'), bot=await p.$(bottomSel);
   const topBox=top?await top.boundingBox():null, botBox=bot&&await bot.isVisible()?await bot.boundingBox():null;
   if (topBox) await top.screenshot({path:`${out}/${dk}-${name}-top.png`});
   if (botBox) await p.screenshot({path:`${out}/${dk}-${name}-bottom.png`, clip:{x:0,y:botBox.y,width:vw,height:vh-botBox.y}});
   // тело страницы без шапки и нижней панели
   await p.addStyleTag({content:`.topbar,${bottomSel},.skip{display:none!important} body{padding-bottom:0!important}`});
   await p.waitForTimeout(150);
   const bodyHs=(await p.evaluate(collect)).filter(h=>h.zone==='body');
   const bodyH=await p.evaluate(()=>document.documentElement.scrollHeight);
   await p.screenshot({path:`${out}/${dk}-${name}-body.png`, fullPage:true});
   meta.screens.push({dev:dk,name,title,vw,vh,topH:topBox?topBox.height:0,botH:botBox?vh-botBox.y:0,bodyH,
     hs:[...fixedHs.map(h=>({...h,y:h.zone==='bottom'?h.y-botBox.y:h.y})),...bodyHs]});
   await p.close();
  }
  await ctx.close();
 }
 fs.writeFileSync(out+'/meta.json', JSON.stringify(meta));
 console.log(meta.screens.length,'screens');
 await b.close();
})();
