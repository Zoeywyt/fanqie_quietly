'use strict';

if (!globalThis.__fanqieQuietlyOverlay) {
  globalThis.__fanqieQuietlyOverlay = true;

  const host = document.createElement('div');
  host.id = 'fanqie-quietly-root';
  const shadow = host.attachShadow({ mode: 'closed' });
  const style = document.createElement('style');
  style.textContent = `
    :host { all: initial; }
    .window { position: fixed; z-index: 2147483647; box-sizing: border-box;
      width: 420px; height: 540px; min-width: 220px; min-height: 120px;
      display: flex; flex-direction: column; resize: both; overflow: hidden;
      border: 0; border-radius: 5px; background: transparent;
      color: var(--ink, #27323d); font: var(--size, 17px)/1.85 Georgia, 'Microsoft YaHei', sans-serif;
      box-shadow: none; }
    .window[hidden] { display: none; }
    .bar { flex: none; height: 27px; display: flex; align-items: center; gap: 3px;
      opacity: .16; background: transparent; border-radius: 5px; cursor: move;
      user-select: none; touch-action: none; font: 12px/1 system-ui, sans-serif; }
    .window:hover .bar, .bar:focus-within { opacity: 1; background: #f2f2f2f0; color: #27323d; }
    .handle { flex: 1; overflow: hidden; white-space: nowrap; text-overflow: ellipsis; padding-left: 7px; }
    button { border: 0; color: inherit; background: transparent; padding: 3px 5px;
      cursor: pointer; border-radius: 4px; font: inherit; }
    button:hover, button:focus-visible { background: #bbb8; }
    .text { flex: 1; overflow: auto; padding: 0 12px 8px; scrollbar-width: thin;
      white-space: normal; opacity: var(--alpha, .85); overscroll-behavior: contain; }
    .text p { margin: .3em 0 1em; text-indent: 2em; white-space: pre-wrap; }
    .window:not(:hover) .text { scrollbar-width: none; }
  `;
  const panel = document.createElement('section'); panel.className = 'window'; panel.hidden = true;
  const bar = document.createElement('div'); bar.className = 'bar';
  const handle = document.createElement('span'); handle.className = 'handle'; handle.textContent = '⋮⋮ 拖动 · 番茄静读';
  const text = document.createElement('div'); text.className = 'text';
  const buttons = [
    ['A−', '缩小字号', () => setFont(fontSize - 1)],
    ['A+', '放大字号', () => setFont(fontSize + 1)],
    ['◐', '调整文字透明度', () => setOpacity(opacity <= .3 ? 1 : opacity - .1)],
    ['☼', '切换文字颜色', () => { color = color === '#27323d' ? '#f0f0f0' : '#27323d'; apply(); save(); }],
    ['↻', '从番茄阅读页更新章节', () => chrome.runtime.sendMessage({ type: 'FQ_REFRESH_REQUEST' })],
    ['×', '隐藏（Ctrl+Shift+8 可恢复）', () => { panel.hidden = true; }]
  ];
  for (const [label, title, action] of buttons) {
    const button = document.createElement('button'); button.textContent = label; button.title = title;
    button.addEventListener('click', (event) => { event.stopPropagation(); action(); });
    bar.append(button);
  }
  bar.prepend(handle); panel.append(bar, text); shadow.append(style, panel);
  (document.documentElement || document.body).append(host);

  let fontSize = 17; let opacity = .85; let color = '#27323d'; let chapterUrl = '';
  function apply() {
    panel.style.setProperty('--size', `${fontSize}px`);
    panel.style.setProperty('--alpha', String(opacity));
    panel.style.setProperty('--ink', color);
  }
  function save() {
    void chrome.storage.local.set({ overlay: {
      x: parseInt(panel.style.left, 10) || 0, y: parseInt(panel.style.top, 10) || 0,
      width: panel.offsetWidth, height: panel.offsetHeight, fontSize, opacity, color
    } });
  }
  function setFont(value) { fontSize = Math.max(11, Math.min(32, value)); apply(); save(); }
  function setOpacity(value) { opacity = Math.round(Math.max(.2, Math.min(1, value)) * 10) / 10; apply(); save(); }
  function setChapter(chapter) {
    if (!chapter || !Array.isArray(chapter.paragraphs)) return;
    if (chapter.url === chapterUrl && text.childElementCount) return;
    chapterUrl = chapter.url; text.replaceChildren();
    handle.textContent = `⋮⋮ ${chapter.title || '番茄静读'}`;
    for (const paragraph of chapter.paragraphs) {
      const p = document.createElement('p'); p.textContent = paragraph; text.append(p);
    }
    text.scrollTop = 0;
  }

  void chrome.storage.local.get('overlay').then(({ overlay = {} }) => {
    fontSize = Number.isFinite(overlay.fontSize) ? Math.max(11, Math.min(32, overlay.fontSize)) : 17;
    opacity = Number.isFinite(overlay.opacity) ? Math.max(.2, Math.min(1, overlay.opacity)) : .85;
    color = ['#27323d', '#f0f0f0'].includes(overlay.color) ? overlay.color : '#27323d';
    panel.style.left = `${Math.max(0, Math.min(innerWidth - 100, overlay.x ?? innerWidth - 460))}px`;
    panel.style.top = `${Math.max(0, Math.min(innerHeight - 40, overlay.y ?? 80))}px`;
    panel.style.width = `${Math.max(220, Math.min(innerWidth, overlay.width || 420))}px`;
    panel.style.height = `${Math.max(120, Math.min(innerHeight, overlay.height || 540))}px`;
    apply();
  });

  let drag;
  bar.addEventListener('pointerdown', (event) => {
    if (event.target.closest('button')) return;
    drag = { x: event.clientX - panel.offsetLeft, y: event.clientY - panel.offsetTop };
    bar.setPointerCapture(event.pointerId);
  });
  bar.addEventListener('pointermove', (event) => {
    if (!drag) return;
    panel.style.left = `${Math.max(0, Math.min(innerWidth - 50, event.clientX - drag.x))}px`;
    panel.style.top = `${Math.max(0, Math.min(innerHeight - 30, event.clientY - drag.y))}px`;
  });
  bar.addEventListener('pointerup', () => { drag = null; save(); });
  panel.addEventListener('pointerup', () => save());
  chrome.runtime.onMessage.addListener((message) => {
    if (!['FQ_TOGGLE', 'FQ_REFRESH'].includes(message?.type)) return;
    setChapter(message.chapter);
    panel.hidden = message.type === 'FQ_TOGGLE' ? !panel.hidden : false;
  });
}
