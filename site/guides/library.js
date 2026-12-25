(() => {
  const $ = (s, root = document) => root.querySelector(s);
  const all = (s, root = document) => [...root.querySelectorAll(s)];
  const symptom = $('#symptom');
  if (symptom) {
    const choose = () => all('.answer').forEach((a, i) => { a.hidden = symptom.value !== String(i); });
    symptom.addEventListener('change', choose);
    choose();
    const search = $('#search');
    const filter = () => {
      const terms = search.value.toLowerCase().trim().split(/\s+/);
      let count = 0;
      all('.collection').forEach(section => {
        let any = false;
        all('.topic', section).forEach(topic => {
          const label = [topic.href, $('b', topic).textContent, $('span', topic).textContent, $('h2', section).textContent].join(' ').toLowerCase();
          topic.hidden = !terms.every(w => label.includes(w));
          if (!topic.hidden) { count++; any = true; }
        });
        section.hidden = !any;
      });
      $('#count').textContent = search.value.trim() ? count ? count+' matching guide'+(count===1?'':'s') : 'No matches. Try a shorter search or the device directory.' : '';
    };
    search.addEventListener('input', filter);
    all('.filters a').forEach(a => a.addEventListener('click', () => {search.value='';filter();}));
    filter();
  }
  const models = $('#models');
  if (models) {
    const norm = s => s.toLowerCase().replace(/[^a-z0-9]/g, '');
    const filter = () => {
      const terms = models.value.trim().split(/\s+/).map(norm);
      let count=0;
      all('table.models').forEach(table => {
        let any=false;
        all('tbody tr',table).forEach(row => {
          const words = norm(row.textContent);
          row.hidden = !terms.every(t=>words.includes(t));
          if(!row.hidden){any=true;count++;}
        });
        const container=table.closest('.table-scroll');
        container.hidden=!any;
        const heading=container.previousElementSibling;
        if(heading && heading.tagName==='H3')heading.hidden=!any;
      });
      const tested = models.value.trim() && terms.every(t => 'freewolft96bt2t96mouse1keyboardbluetoothle'.includes(t));
      $('#t96').hidden = !tested;
      $('#matches').textContent = !count && tested ? 'Tested set found' : count ? count+' matching model group'+(count===1?'':'s') : 'No model groups found. Try the brand alone. An unlisted device can still work.';
    };
    models.addEventListener('input',filter);
    filter();
  }
  const calc=$('#calc');
  if(calc){
    const inputs=all('input',calc);
    const clock=s=>[Math.floor(s/3600),Math.floor(s/60)%60,s%60].map(n=>String(n).padStart(2,'0')).join(':');
    const refresh=()=>{
      const values=inputs.map(field=>{
        const ok=/^\d{1,2}:[0-5]\d:[0-5]\d$/.test(field.value);
        field.setAttribute('aria-invalid',String(!ok));
        return ok ? field.value.split(':').reduce((n,t)=>n*60+Number(t),0) : NaN;
      });
      const remaining=Math.max(0,values[0]-values[1],values[2]-values[3]);
      $('output',calc).textContent=Number.isNaN(remaining)?'Use HH:MM:SS, for example 01:30:00.':remaining?clock(remaining)+' until the sleep request ends':'Both timers are idle.';
    };
    calc.addEventListener('input',refresh);
    calc.addEventListener('reset',()=>setTimeout(refresh,0));
    calc.addEventListener('submit',e=>e.preventDefault());
    refresh();
  }
})();
