(() => {
  const selector = document.querySelector('.platforms');
  const buttons = [...selector.querySelectorAll('button')];
  function choose(button) {
    for (const option of buttons) {
      const current = option === button;
      option.setAttribute('aria-pressed', String(current));
      document.getElementById(option.getAttribute('aria-controls')).hidden = !current;
    }
  }
  for (const option of buttons) option.addEventListener('click', () => choose(option));
  choose(buttons[/Mac/.test(navigator.platform) ? 1 : 0]);
  selector.hidden = false;

  const reduced = matchMedia('(prefers-reduced-motion: reduce)');
  const narrow = matchMedia('(max-width: 760px)');
  const stage = document.querySelector('.studio');
  const board = stage.querySelector('.keyboard');
  const mouse = stage.querySelector('.mouse');
  const dial = document.querySelector('.dial');
  const arc = dial.querySelector('.arc');
  const readout = dial.querySelector('.readout');
  const chapters = [...document.querySelectorAll('.chapters article')];
  const clamp = value => Math.max(0, Math.min(1, value));
  const parts = [
    ['Keyboard', '05:00:00', '#keys', '#2e2f34'],
    ['Mouse', '00:20:00', '#pointer', '#414249'],
    ['Timers idle', '00:00:00', '#rest', '#5b5c62']
  ];
  for (const surface of document.querySelectorAll('.pill, .nav-cta')) {
    surface.addEventListener('pointermove', event => {
      if (reduced.matches || event.pointerType !== 'mouse') return;
      const box = surface.getBoundingClientRect();
      surface.style.setProperty('--x', (event.clientX - box.left) + 'px');
      surface.style.setProperty('--y', (event.clientY - box.top) + 'px');
    });
  }
  let current = -1;
  let queued = false;
  function paint() {
    queued = false;
    if (reduced.matches) {
      board.style.transform = mouse.style.transform = '';
      return;
    }
    const mobile = narrow.matches;
    const rect = stage.getBoundingClientRect();
    const focus = mobile ? innerHeight * 0.73 : innerHeight/2 + 32;
    const steps = chapters.map(chapter => {
      const box = chapter.getBoundingClientRect();
      return (focus - box.top) / box.height;
    });
    if (rect.bottom > -150) {
      const pct = clamp(scrollY / Math.max(1, innerHeight));
      board.style.transform = 'translate3d(' + (-8*pct) + '%, ' + (18*pct) + '%, 0) rotateX(' + (7 - 12*pct) + 'deg) rotateZ(' + ((mobile ? -1 : -4) - 5*pct) + 'deg) scale(' + (1 + pct*.14) + ')';
      mouse.style.transform = 'translate3d(' + (30*pct) + '%, ' + ((mobile ? 23 : 5) - 35*pct) + '%, 0) rotateZ(' + ((mobile ? 17 : 9) + 10*pct) + 'deg) scale(' + (1 + pct*.22) + ')';
    }
    const index = steps[2] >= 0 ? 2 : steps[1] >= 0 ? 1 : 0;
    if (current !== index) {
      const [label, time, icon, color] = parts[index];
      dial.style.color = color;
      readout.querySelector('use').setAttribute('href', icon);
      readout.querySelector('strong').textContent = time;
      readout.querySelector('span').textContent = label;
      if (current !== -1 && readout.animate) readout.animate(
        [{opacity:0,transform:'translateY(8px)'}, {opacity:1,transform:'none'}],
        {duration:280,easing:'cubic-bezier(.2,0,0,1)'}
      );
      current = index;
    }
    const progress = clamp(steps[0]) * .36 + clamp(steps[1]) * .56 + clamp(steps[2]*4) * .08;
    arc.style.strokeDashoffset = String(2 + progress * 98);
    arc.style.opacity = String(clamp((1-progress)*16));
  }
  function queue() {
    if (!queued) {
      queued = true;
      requestAnimationFrame(paint);
    }
  }
  addEventListener('scroll', queue, {passive:true});
  addEventListener('resize', queue);
  reduced.addEventListener('change', queue);
  paint();

  if ('IntersectionObserver' in window && !reduced.matches) {
    const observer = new IntersectionObserver(entries => {
      for (const entry of entries) if (entry.isIntersecting) {
        entry.target.classList.add('seen');
        observer.unobserve(entry.target);
      }
    }, {rootMargin:'0px 0px -5% 0px'});
    document.querySelectorAll('article, .connections h2, .types div, .get h2, .screen, .faq h2').forEach(element => {
      if (element.getBoundingClientRect().top < innerHeight && element.offsetHeight) return;
      if (element.parentElement.classList.contains('types')) {
        element.style.transitionDelay = (Array.from(element.parentElement.children).indexOf(element) * 90) + 'ms';
      }
      element.classList.add('reveal');
      element.addEventListener('focusin', () => element.classList.add('seen'));
      observer.observe(element);
    });
  }
})();
