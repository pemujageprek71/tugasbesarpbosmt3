// JELAJAH GUNUNG JABAR - site.js
(function () {
  const $ = (s, r = document) => r.querySelector(s);
  const $$ = (s, r = document) => [...r.querySelectorAll(s)];
  const reduce = matchMedia('(prefers-reduced-motion: reduce)').matches;

  // Smooth scroll (Lenis), fallback ke scroll bawaan
  let lenis = null;
  if (window.Lenis && !reduce && !document.body.classList.contains('admin-body')) {
    lenis = new Lenis({ duration: 1.15, easing: t => Math.min(1, 1.001 - Math.pow(2, -10 * t)) });
    const raf = t => { lenis.raf(t); requestAnimationFrame(raf); };
    requestAnimationFrame(raf);
  }

  // Link anchor di halaman yang sama ikut smooth
  document.addEventListener('click', e => {
    const a = e.target.closest('a[href*="#"]');
    if (!a) return;
    const url = new URL(a.href, location.href);
    if (url.pathname !== location.pathname || !url.hash) return;
    const target = document.getElementById(decodeURIComponent(url.hash.slice(1)));
    if (!target) return;
    e.preventDefault();
    if (lenis) lenis.scrollTo(target, { offset: -80 });
    else target.scrollIntoView({ behavior: reduce ? 'auto' : 'smooth' });
    history.replaceState(null, '', url.hash);
  });

  // Header + parallax hero
  const header = $('.site-header');
  const heroBg = $('[data-parallax]'), hero = $('[data-hero]');
  const limit = hero ? 40 : 8;
  let ticking = false;
  const onScroll = () => {
    const y = window.scrollY;
    if (header) header.classList.toggle('scrolled', y > limit);
    if (heroBg && !reduce && y < hero.offsetHeight) heroBg.style.setProperty('--py', (y * 0.3).toFixed(1) + 'px');
    ticking = false;
  };
  onScroll();
  addEventListener('scroll', () => { if (!ticking) { ticking = true; requestAnimationFrame(onScroll); } }, { passive: true });

  // Menu mobile
  const toggle = $('.nav-toggle'), nav = $('#main-nav');
  if (toggle && nav) {
    const setOpen = o => { nav.classList.toggle('open', o); toggle.setAttribute('aria-expanded', String(o)); };
    toggle.addEventListener('click', () => setOpen(!nav.classList.contains('open')));
    $$('a', nav).forEach(a => a.addEventListener('click', () => setOpen(false)));
  }

  // Animasi muncul saat discroll
  const reveals = $$('[data-reveal]');
  if (reduce || !('IntersectionObserver' in window)) {
    reveals.forEach(el => el.classList.add('is-visible'));
  } else {
    const io = new IntersectionObserver(entries => entries.forEach(en => {
      if (!en.isIntersecting) return;
      en.target.classList.add('is-visible');
      io.unobserve(en.target);
    }), { threshold: 0.15, rootMargin: '0px 0px -8% 0px' });
    reveals.forEach(el => io.observe(el));
  }

  // Carousel coverflow destinasi
  const cf = $('[data-coverflow]');
  if (cf) {
    const cards = $$('.cf-card', cf), n = cards.length;
    let cur = Math.floor(n / 2), startX = null, moved = false;

    const visible = () => (innerWidth < 760 ? 1 : 2);
    const loops = () => n >= visible() * 2 + 2;
    const offset = i => {
      let o = i - cur;
      if (loops()) { if (o > n / 2) o -= n; if (o < -n / 2) o += n; }
      return o;
    };

    const render = () => {
      const vis = visible();
      cards.forEach((c, i) => {
        const o = offset(i), a = Math.abs(o), hidden = a > vis;
        c.style.setProperty('--o', o);
        c.style.setProperty('--a', Math.min(a, vis + 1));
        c.style.zIndex = String(20 - a);
        c.style.opacity = hidden ? '0' : '1';
        c.style.pointerEvents = hidden ? 'none' : '';
        c.classList.toggle('is-active', o === 0);
        c.setAttribute('aria-hidden', String(o !== 0));
        $$('a', c).forEach(l => { l.tabIndex = o === 0 ? 0 : -1; });
      });
    };

    const go = i => { cur = (i + n) % n; render(); };
    const next = () => go(cur + 1);
    const prev = () => go(cur - 1);


    $('[data-cf-next]')?.addEventListener('click', next);
    $('[data-cf-prev]')?.addEventListener('click', prev);

    // Klik kartu samping = pindah ke kartu itu
    cards.forEach((c, i) => c.addEventListener('click', e => {
      if (moved || !c.classList.contains('is-active')) {
        e.preventDefault();
        if (!moved) go(i);
      }
    }));

    // Geser (mouse / sentuh)
    cf.addEventListener('pointerdown', e => { startX = e.clientX; moved = false; });
    addEventListener('pointermove', e => {
      if (startX === null) return;
      if (Math.abs(e.clientX - startX) > 8) { moved = true; cf.classList.add('dragging'); }
    });
    addEventListener('pointerup', e => {
      if (startX === null) return;
      const dx = e.clientX - startX;
      startX = null;
      cf.classList.remove('dragging');
      if (Math.abs(dx) > 50) dx < 0 ? next() : prev();
      setTimeout(() => { moved = false; }, 0);
    });

    // Keyboard
    cf.tabIndex = 0;
    cf.addEventListener('keydown', e => {
      if (e.key === 'ArrowRight') next();
      if (e.key === 'ArrowLeft') prev();
    });

    addEventListener('resize', render);

    render();
  }

  // Toast notifikasi
  const toast = $('[data-toast]');
  if (toast) {
    const hide = () => { toast.classList.add('hide'); setTimeout(() => toast.remove(), 400); };
    $('button', toast).addEventListener('click', hide);
    setTimeout(hide, 5000);
  }

  // Lightbox foto ulasan
  const shots = $$('[data-lightbox]');
  if (shots.length) {
    const lb = document.createElement('div');
    lb.className = 'lightbox';
    lb.hidden = true;
    lb.innerHTML = '<figure><button type="button" class="modal-x" aria-label="Tutup">&times;</button><img alt=""><figcaption></figcaption></figure>';
    document.body.appendChild(lb);
    const img = $('img', lb), cap = $('figcaption', lb);
    const close = () => { lb.hidden = true; img.src = ''; };
    shots.forEach(a => a.addEventListener('click', e => {
      e.preventDefault();
      img.src = a.getAttribute('href');
      cap.textContent = a.dataset.caption || '';
      lb.hidden = false;
    }));
    lb.addEventListener('click', e => { if (e.target === lb || e.target.closest('.modal-x')) close(); });
    addEventListener('keydown', e => { if (e.key === 'Escape' && !lb.hidden) close(); });
  }

  // Nama file foto yang dipilih
  $$('[data-file-input]').forEach(inp => inp.addEventListener('change', () => {
    const label = inp.closest('label')?.querySelector('[data-file-label]');
    const f = inp.files[0];
    if (!label || !f) return;
    const ok = ['image/jpeg', 'image/png', 'image/webp'].includes(f.type) && f.size <= 5 * 1024 * 1024;
    if (!ok) { inp.value = ''; label.textContent = 'Foto harus JPG/PNG/WebP, maks 5 MB'; return; }
    label.textContent = f.name;
  }));

  // Sidebar admin (mobile)
  const sb = $('[data-sidebar-toggle]');
  if (sb) sb.addEventListener('click', () => document.body.classList.toggle('sidebar-open'));

  // Submit otomatis saat filter berubah
  $$('[data-autosubmit]').forEach(el => el.addEventListener('change', () => el.form && el.form.submit()));

  // Pop-up konfirmasi in-app (pengganti confirm bawaan browser)
  const confirmForms = $$('form[data-confirm]');
  if (confirmForms.length) {
    const box = document.createElement('div');
    box.className = 'modal';
    box.hidden = true;
    box.innerHTML =
      '<div class="modal-box" role="dialog" aria-modal="true" aria-labelledby="modal-title">' +
      '<button type="button" class="modal-x" aria-label="Tutup">&times;</button>' +
      '<h3 id="modal-title"></h3><p class="modal-msg"></p>' +
      '<div class="modal-actions"><button type="button" class="btn btn-light btn-sm" data-cancel>Batal</button>' +
      '<button type="button" class="btn btn-sm" data-ok></button></div></div>';
    document.body.appendChild(box);

    const okBtn = $('[data-ok]', box);
    let pending = null;
    const close = () => { box.hidden = true; pending = null; };

    box.addEventListener('click', e => {
      if (e.target === box || e.target.closest('.modal-x, [data-cancel]')) close();
    });
    okBtn.addEventListener('click', () => { const f = pending; close(); if (f) f.submit(); });
    addEventListener('keydown', e => { if (e.key === 'Escape' && !box.hidden) close(); });

    confirmForms.forEach(f => f.addEventListener('submit', e => {
      e.preventDefault();
      $('#modal-title', box).textContent = f.dataset.confirmTitle || 'Konfirmasi';
      $('.modal-msg', box).textContent = f.dataset.confirm;
      okBtn.textContent = f.dataset.confirmOk || 'Ya, lanjutkan';
      okBtn.className = 'btn btn-sm ' + ('danger' in f.dataset ? 'btn-danger-solid' : 'btn-green');
      pending = f;
      box.hidden = false;
      okBtn.focus();
    }));
  }

  // Filter cepat tabel admin
  const tf = $('[data-table-filter]');
  if (tf) {
    const rows = $$(tf.dataset.tableFilter + ' tbody tr'), empty = $('[data-table-empty]');
    tf.addEventListener('input', () => {
      const q = tf.value.trim().toLowerCase(); let n = 0;
      rows.forEach(r => { const m = r.textContent.toLowerCase().includes(q); r.hidden = !m; if (m) n++; });
      if (empty) empty.hidden = n > 0;
    });
  }

  // Preview + validasi gambar (JPG/PNG/WebP, maks 5 MB)
  const file = $('[data-image-input]'), prevImg = $('[data-image-preview]'), err = $('[data-image-error]');
  if (file && prevImg) {
    file.addEventListener('change', () => {
      const f = file.files[0]; if (err) err.textContent = ''; if (!f) return;
      const okType = ['image/jpeg', 'image/png', 'image/webp'].includes(f.type);
      if (!okType || f.size > 5 * 1024 * 1024) {
        file.value = '';
        if (err) err.textContent = !okType ? 'Format harus JPG, PNG, atau WebP.' : 'Ukuran maksimal 5 MB.';
        return;
      }
      prevImg.src = URL.createObjectURL(f); prevImg.hidden = false;
    });
  }

  // Penghitung karakter
  $$('[data-counter]').forEach(t => {
    const out = $(t.dataset.counter); if (!out) return;
    const up = () => { out.textContent = t.value.length + ' / ' + t.maxLength; };
    t.addEventListener('input', up); up();
  });
})();
