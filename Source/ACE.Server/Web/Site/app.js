'use strict';
const $ = s => document.querySelector(s);
const number = n => Number(n).toLocaleString('en-US');
let me = null, page = 1, view = 'market', turn = 0;

// text always goes in as text, never as HTML, as players choose some of it
function el(tag, props = {}, ...children) {
  const e = Object.assign(document.createElement(tag), props);
  e.append(...children.filter(c => c != null));
  return e;
}

async function call(path, body) {
  const r = await fetch('api/' + path, body ? { method: 'POST', headers: { 'Content-Type': 'application/json', 'X-Luminarch': '1' }, body: JSON.stringify(body) } : {});
  if (r.status === 401) { me = null; showUser(); throw new Error('Sign in first.'); }
  if (r.status === 429) throw new Error('Too many requests. Wait a few seconds.');
  if (!r.ok) throw new Error('The server could not do that. Try again later.');
  return r.json();
}

let toastTimer;
function toast(text) {
  $('#toast').textContent = text;
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => $('#toast').textContent = '', 6000);
}

// 10k, 1.5m, 2b or 1,000, as in the game
function parseAmount(text) {
  const m = /^([\d,]+(?:\.\d+)?)\s*([kmbt]?)$/i.exec(text.trim());
  if (!m) return null;
  const exact = Number(m[1].replaceAll(',', '')) * { '': 1, k: 1e3, m: 1e6, b: 1e9, t: 1e12 }[m[2].toLowerCase()], n = Math.round(exact);
  return n >= 1 && n <= 1e15 && Math.abs(exact - n) < 1e-6 * exact ? n : null;   // 1.1 * 1000 isn't exactly 1100
}

// action returns { ok, text }. The dialog stays open with the text if it wasn't ok
function ask(title, content, button, action) {
  const d = $('#dialog'), ok = d.querySelector('[value=ok]'), error = d.querySelector('.error');
  d.querySelector('h2').textContent = title;
  d.querySelector('div').replaceChildren(content);
  error.textContent = '';
  ok.textContent = button;
  ok.disabled = false;
  d.oninput = () => error.textContent = '';
  d.querySelector('[value=cancel]').onclick = () => d.close();
  d.querySelector('form').onsubmit = async e => {
    e.preventDefault();
    ok.disabled = true;
    try {
      const r = await action();
      if (r.ok) { d.close(); toast(r.text); await refresh(); } else error.textContent = r.text;
    } catch (x) { error.textContent = x.message; }
    ok.disabled = false;
  };
  d.showModal();
}

function signIn() {
  const code = el('input', { autocomplete: 'off', required: true, maxLength: 20 });
  ask('Sign in', el('div', {}, el('p', { textContent: 'Type /weblogin in the game. You get a code that works for 5 minutes. Your password is never needed here.' }), el('label', { textContent: 'Code' }, code)), 'Sign in', () => call('signin', { code: code.value }));
  code.focus();
}

function itemRow(item, extra, ...actions) {
  const facts = el('ul', { className: 'facts' }, ...item.details.map(d => el('li', { textContent: d })), ...item.spells.map(s => el('li', { className: 'spells', textContent: s })));
  return el('li', {}, el('details', {}, el('summary', { textContent: item.name }, el('small', { textContent: extra })), item.text ? el('p', { textContent: item.text }) : null, facts), ...actions);
}

const price = p => el('span', { className: 'price', textContent: number(p) + ' pyreals' });
const button = (text, onclick, className = '') => el('button', { type: 'button', textContent: text, onclick, className });

function buy(l) {
  if (!me) return signIn();
  ask('Buy ' + l.item.name + '?', el('p', { textContent: `It costs ${number(l.price)} pyreals. You have ${number(me.pyreals)} in the bank. The item goes to your vault.` }), 'Buy', () => call('buy', { id: l.id, price: l.price }));
}

function sell(i) {
  const input = el('input', { required: true, autocomplete: 'off', placeholder: 'Such as 500k or 1.5m' }), hint = el('p');
  const update = () => {
    const p = parseAmount(input.value);
    hint.textContent = p ? `That is ${number(p)} pyreals.` + (me.fee > 0 ? ` You get ${number(p - Math.floor(p * me.fee))}, after a fee of ${+(me.fee * 100).toFixed(2)}%.` : '') : 'For everything in the stack, in pyreals.';
  };
  input.oninput = update;
  update();
  ask('Sell ' + i.item.name, el('div', {}, el('label', { textContent: 'Price' }, input), hint), 'Put up for sale', async () => {
    const p = parseAmount(input.value);
    return p ? call('sell', { item: i.guid, price: p }) : { ok: false, text: 'That is not a valid price. Use for example 5000, 10k or 1.5m.' };
  });
  input.focus();
}

const cancel = (id, name) => ask('Take off the market?', el('p', { textContent: `${name} stays in your vault.` }), 'Take off', () => call('cancel', { id }));

const views = {
  async market() {
    const f = new FormData($('#filter')), max = f.get('max').trim(), limit = max ? parseAmount(max) : null;
    $('#filter [name=max]').setCustomValidity(max && !limit ? 'Use for example 5000, 10k or 1.5m.' : '');
    const q = new URLSearchParams({ q: f.get('q'), category: f.get('category'), order: f.get('order'), page });
    if (limit) q.set('max', limit);
    const r = await call('market?' + q);
    return () => {
      const c = $('#filter [name=category]');
      if (c.length === 1) c.append(...r.categories.map(x => el('option', { textContent: x })));
      page = r.page;
      $('#count').textContent = !r.open ? 'The market is closed at the moment.' : max && !limit ? 'The highest price is not valid. Use for example 5000, 10k or 1.5m.' : r.total === 1 ? '1 item for sale' : `${number(r.total)} items for sale`;
      $('#listings').replaceChildren(...r.listings.map(l => itemRow(l.item, `${l.item.category}, from ${l.seller}`, price(l.price), button('Buy', () => buy(l), 'main'))));
      const last = Math.max(1, Math.ceil(r.total / r.pageSize)), go = d => () => { page += d; refresh(); scrollTo(0, 0); };
      $('#pages').replaceChildren(...(last > 1 ? [el('button', { textContent: 'Previous', disabled: page <= 1, onclick: go(-1) }), `Page ${page} of ${last}`, el('button', { textContent: 'Next', disabled: page >= last, onclick: go(1) })] : []));
    };
  },
  async vault() {
    const r = await call('vault?' + new URLSearchParams(new FormData($('#vaultfilter'))));
    return () => {
      $('#vaultcount').textContent = r.items.length || $('#vaultfilter [name=q]').value ? `${number(r.items.length)} items shown. The vault has ${number(me.items)} and room for ${number(me.slots)}.` : 'Your vault is empty. Type /vault in the game to store items.';
      $('#vaultitems').replaceChildren(...r.items.map(i => itemRow(i.item, i.item.category, i.price ? price(i.price) : null,
        i.listing ? button('Take off market', () => cancel(i.listing, i.item.name)) : i.sellable ? button('Sell', () => sell(i)) : el('span', { textContent: 'Attuned' }))));
    };
  },
  async mine() {
    const r = await call('mine');
    return () => {
      $('#active').replaceChildren(...(r.active.length ? r.active.map(l => itemRow(l.item, `since ${new Date(l.created).toLocaleDateString()}`, price(l.price), button('Take off market', () => cancel(l.id, l.item.name)))) : [el('li', { textContent: 'You have nothing for sale. Choose something in your vault.' })]));
      const kinds = { sold: 'Sold', bought: 'Bought', cancelled: 'Taken off', invalid: 'Closed' };
      $('#history').replaceChildren(...r.history.map(h => el('tr', {}, el('td', { textContent: new Date(h.time).toLocaleString() }), el('td', { textContent: kinds[h.kind] }), el('td', { textContent: h.name }), el('td', { textContent: h.other || '' }),
        el('td', { className: 'number', textContent: h.kind === 'sold' ? '+' + number(h.price - h.fee) : h.kind === 'bought' ? '-' + number(h.price) : '' }))));
    };
  },
};

function showUser() {
  if (!me && typeof forgetSuits === 'function') forgetSuits();
  $('#user').replaceChildren(...(me ? [`${me.character}: ${number(me.pyreals)} pyreals`, button('Sign out', async () => { try { toast((await call('signout', {})).text); } catch (x) { toast(x.message); } me = null; show('market'); })] : [button('Sign in', signIn, 'main')]));
}

async function refresh() {
  const mine = ++turn;
  try {
    const r = await fetch('api/me');
    if (mine !== turn) return;
    me = r.ok ? await r.json() : null;
    showUser();
    if (!me && view !== 'market') return show('market');
    const draw = await views[view]();
    if (mine === turn) draw();   // an older answer must not replace a newer one
  } catch (x) { if (mine === turn) toast(x instanceof TypeError ? 'The server does not answer.' : x.message); }
}

function show(name) {
  if (name !== 'market' && !me) { signIn(); return; }
  view = name;
  for (const s of document.querySelectorAll('main > section')) s.hidden = s.id !== name;
  for (const b of document.querySelectorAll('nav button')) b.dataset.view === name ? b.setAttribute('aria-current', 'page') : b.removeAttribute('aria-current');
  return refresh();
}

for (const b of document.querySelectorAll('nav button')) b.onclick = () => show(b.dataset.view);
for (const f of ['#filter', '#vaultfilter']) {
  let timer;
  $(f).onsubmit = e => { e.preventDefault(); refresh(); };
  $(f).oninput = () => { clearTimeout(timer); timer = setTimeout(() => { page = 1; refresh(); }, 300); };
}
show('market');
