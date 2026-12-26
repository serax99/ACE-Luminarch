'use strict';
const PARTS = [[0x4000, 'Head'], [0x400, 'Chest'], [0x800, 'Abdomen'], [0x1000, 'Upper arms'], [0x2000, 'Lower arms'], [0x8000, 'Hands'], [0x100, 'Upper legs'], [0x200, 'Lower legs'], [0x10000, 'Feet'],
  [0x8 | 0x20 | 0x40, 'Shirt'], [0x2 | 0x4 | 0x10, 'Pants'], [1 << 17, 'Neck'], [3 << 18, 'Wrist'], [3 << 20, 'Finger'], [1 << 22, 'Trinket'], [1 << 23, 'Cloak']];
const BODY = 0x1FF00, LEVEL = ['', 'Minor', 'Major', 'Epic', 'Legendary'];
const PRESETS = {
  Attributes: ['Strength', 'Endurance', 'Coordination', 'Quickness', 'Focus', 'Willpower'],
  Defense: ['Invulnerability', 'Impregnability', 'Magic Resistance', 'Armor'],
  Protections: ['Slashing Ward', 'Piercing Ward', 'Bludgeoning Ward', 'Flame Ward', 'Frost Ward', 'Acid Ward', 'Storm Ward'],
};
const wishForm = $('#wish');
let pool = null, poolFor = '', found = null, worker = null, marks = {};   // marks: guid -> keep or avoid

try { marks = JSON.parse(localStorage.suitMarks || '{}'); } catch { }
const mark = (id, how) => { if (marks[id] === how) delete marks[id]; else marks[id] = how; save(); drawPool(); drawSuits(); };
function save() {
  const f = new FormData(wishForm);
  try { localStorage.suitWish = JSON.stringify({ ...Object.fromEntries(f), cantrips: f.getAll('cantrip').map(Number), wearable: wishForm.wearable.checked, cut: wishForm.cut.checked, market: wishForm.market.checked }); localStorage.suitMarks = JSON.stringify(marks); } catch { }
}

const partsText = parts => PARTS.filter(p => parts & p[0]).map(p => p[1]).join(', ');
const setName = id => pool.sets.find(s => s.id === id)?.name || '';
const markButton = (id, how, text) => { const b = button(text, () => mark(id, how)); b.setAttribute('aria-pressed', marks[id] === how); if (marks[id] === how) b.className = 'main'; return b; };

function drawForm() {
  let old = {};
  try { old = JSON.parse(localStorage.suitWish || '{}'); } catch { }
  const first = !$('#cantrips').children.length;
  wishForm.character.replaceChildren(...pool.characters.map(c => el('option', { value: c.id, textContent: `${c.name} (level ${c.level || 1})`, selected: c.id === pool.character })));
  for (const n of ['set1', 'set2']) {
    const chosen = first ? Number(old[n]) : Number(wishForm[n].value);
    wishForm[n].replaceChildren(el('option', { value: 0, textContent: 'None' }), ...pool.sets.map(s => el('option', { value: s.id, textContent: `${s.name} (${pool.items.filter(i => i.set === s.id).length})`, selected: s.id === chosen })));
  }
  if (!first) return;
  $('#cantrips').replaceChildren(...pool.cantrips.map(c => el('label', { className: 'check' }, el('input', { type: 'checkbox', name: 'cantrip', value: c.id, checked: !!old.cantrips?.includes(c.id) }), c.name)));
  const set = names => { for (const c of wishForm.querySelectorAll('[name=cantrip]')) c.checked = names ? c.checked || names.includes(c.parentElement.textContent) : false; changed(); };
  $('#presets').replaceChildren(...Object.entries(PRESETS).map(([name, spells]) => button(name, () => set(spells))), button('Clear', () => set(null)));
  for (const n of ['pieces1', 'pieces2', 'focus', 'max']) if (old[n]) wishForm[n].value = old[n];
  for (const n of ['wearable', 'cut']) if (n in old) wishForm[n].checked = old[n];
  changed();
}

function changed() {
  const n = wishForm.querySelectorAll('[name=cantrip]:checked').length;
  $('#wanted').textContent = n;
  for (const c of wishForm.querySelectorAll('[name=cantrip]')) c.disabled = n >= 24 && !c.checked;
  save();
}

function drawPool() {
  const count = how => pool.items.filter(i => marks[i.id] === how).length, words = wishForm.q.value.toLowerCase().split(/\s+/).filter(Boolean);
  $('#chosen').textContent = `Keep or avoid pieces (${count('keep')} to keep, ${count('avoid')} to avoid)`;
  const text = i => [i.item.name, setName(i.set), i.where, partsText(i.parts), ...i.item.spells].join(' ').toLowerCase();
  const list = pool.items.filter(i => words.length ? words.every(w => text(i).includes(w)) : marks[i.id]).slice(0, 50);
  $('#pool').replaceChildren(...(list.length ? list.map(i => itemRow(i.item, `${partsText(i.parts)}, ${i.where}${i.problem ? '. ' + i.problem : ''}`, markButton(i.id, 'keep', 'Keep'), markButton(i.id, 'avoid', 'Avoid'))) : [el('li', { textContent: words.length ? 'Nothing matches that.' : 'Search for an item to keep it in the suit, or to leave it out.' })]));
}

function find() {
  const f = new FormData(wishForm), max = f.get('max').trim(), limit = max ? parseAmount(max) : Infinity;
  const problem = wishForm.market.checked && !limit ? 'That is not a valid price. Use for example 5000, 10k or 1.5m.' : Number(f.get('set1')) && f.get('set1') === f.get('set2') ? 'Choose two different sets.' : '';
  if (problem) { $('#suitstate').textContent = problem; return; }
  const wish = { cantrips: f.getAll('cantrip').map(Number), sets: [1, 2].map(n => ({ id: Number(f.get('set' + n)), pieces: Math.min(9, Number(f.get('pieces' + n)) || 0) })), focus: f.get('focus'), cut: wishForm.cut.checked };
  const items = pool.items.filter(i => marks[i.id] === 'keep' || marks[i.id] !== 'avoid' && (!i.problem || !wishForm.wearable.checked) && (i.price == null || i.price <= limit))
    .map(i => ({ id: i.id, parts: i.parts, cuts: i.cuts, armor: i.armor, set: i.set, cantrips: i.cantrips, ratings: i.ratings, bought: i.price != null, keep: marks[i.id] === 'keep' }));
  worker?.terminate();
  worker = new Worker('suitsearch.js');
  $('#progress').hidden = false;
  $('#progress').value = 0;
  $('#suitstate').textContent = `Searching ${number(items.length)} items…`;
  const end = text => { worker.terminate(); worker = null; $('#progress').hidden = true; $('#suitstate').textContent = text; };
  worker.onerror = () => end('The search has failed. Try fewer spells or fewer items.');
  worker.onmessage = e => {
    if (e.data.done != null) { $('#progress').value = e.data.done; return; }
    const r = e.data.result;
    found = { suits: r.suits, wish };
    end(r.problem || (!r.suits.length ? 'Nothing fits. Choose some spells or a set, or allow more items.' : r.complete ? 'The first suit is the best one possible. Every combination was considered.' : 'There are too many combinations to try them all, so a slightly better suit may exist.'));
    drawSuits();
  };
  worker.postMessage({ items, wish });
}

function drawSuits() {
  if (!found) return;
  const byId = new Map(pool.items.map(i => [i.id, i])), name = new Map(pool.cantrips.map(c => [c.id, c.name]));
  $('#suits').replaceChildren(...found.suits.map((suit, n) => {
    const pieces = suit.pieces.map(p => ({ ...p, i: byId.get(p.id) })), there = pieces.filter(p => p.i);
    for (const p of there) p.parts = p.tool == null ? p.i.parts : p.i.cuts.find(c => c[1] === p.tool)[0];
    there.sort((x, y) => PARTS.findIndex(p => p[0] & x.parts) - PARTS.findIndex(p => p[0] & y.parts));
    const facts = [], sum = (list, f) => list.reduce((a, x) => a + f(x), 0), bits = m => sum(PARTS, p => p[0] & BODY & m ? 1 : 0);
    const level = {};
    for (const p of there) for (const [id, l] of p.i.cantrips) level[id] = Math.max(level[id] || 0, l);
    const spells = found.wish.cantrips.map(id => [level[id] || 0, name.get(id)]).sort((x, y) => y[0] - x[0]);
    const got = LEVEL.map((l, k) => [l, spells.filter(s => s[0] === k).map(s => s[1])]).filter(x => x[1].length);
    for (const [l, list] of got.filter(x => x[0]).reverse()) facts.push(el('li', { textContent: `${l}: ${list.join(', ')}` }));
    for (const [l, list] of got.filter(x => !x[0])) facts.push(el('li', { className: 'missing', textContent: `Not found: ${list.join(', ')}` }));
    for (const s of pool.sets) {
      const count = there.filter(p => p.i.set === s.id).length, bonus = s.bonus.filter(b => b.pieces <= count).pop();
      if (count > 1 || count && found.wish.sets.some(x => x.id === s.id)) facts.push(el('li', { textContent: `${s.name}: ${count} ${count === 1 ? 'piece' : 'pieces'}${bonus ? ', which give ' + bonus.spells.join(', ') : ''}` }));
    }
    facts.push(el('li', { textContent: `Armor level: ${Math.round(sum(there, p => p.i.armor * bits(p.parts)) / 9)} on average, with ${sum(there, p => p.i.armor ? bits(p.parts) : 0)} of 9 parts covered` }));
    const ratings = pool.ratings.map((r, k) => [r, sum(there, p => p.i.ratings[k])]).filter(r => r[1]);
    if (ratings.length) facts.push(el('li', { textContent: 'Ratings: ' + ratings.map(r => `${r[0].toLowerCase()} ${r[1]}`).join(', ') }));
    const cost = sum(there, p => p.i.price || 0);
    if (cost) facts.push(el('li', { textContent: `To buy: ${number(cost)} pyreals. You have ${number(me.pyreals)} in the bank.` }));
    if (there.length < pieces.length) facts.push(el('li', { className: 'missing', textContent: `${pieces.length - there.length} of its pieces are gone. Search again.` }));
    const send = button('Send to the game', async () => { try { toast((await call('suit', { character: pool.character, items: there.map(p => ({ id: p.id, tool: p.tool ?? null })) })).text); } catch (x) { toast(x.message); } });
    return el('section', { className: 'suit' }, el('h2', { textContent: `Suit ${n + 1}` }), el('ul', {}, ...facts), el('ul', { className: 'items' }, ...there.map(p => itemRow(p.i.item,
      `${partsText(p.parts)}, ${p.i.worn ? 'you wear it' : p.i.where}${p.tool == null ? '' : `. Use the ${pool.tools[p.tool]} on it`}${p.i.problem ? '. ' + p.i.problem : ''}`,
      p.i.price == null ? null : button('Buy', () => buy({ id: p.i.listing, price: p.i.price, item: p.i.item }), 'main'), markButton(p.id, 'keep', 'Keep'), markButton(p.id, 'avoid', 'Avoid')))), el('p', {}, send));
  }));
}

views.suit = async () => {
  if (!$('#cantrips').children.length) try { wishForm.market.checked = !!JSON.parse(localStorage.suitWish || '{}').market; } catch { }
  const q = new URLSearchParams({ market: wishForm.market.checked });
  if (wishForm.character.value) q.set('character', wishForm.character.value);
  if (!pool) $('#suitstate').textContent = 'Loading your items…';
  const r = await call('suit?' + q);
  if (!r.ok) return () => { wishForm.hidden = true; $('#suitstate').textContent = r.text; };
  return () => {
    wishForm.hidden = false;
    const before = pool;
    pool = r;
    if (before?.character !== r.character) { found = null; $('#suits').replaceChildren(); }
    drawForm();
    drawPool();
    drawSuits();
    if (!worker && !found) $('#suitstate').textContent = `${number(pool.items.length)} items to choose from.`
      + (pool.skillsKnown ? '' : ' This character is offline, so only its level and heritage are checked, not its skills.')
      + (pool.missing.length ? ` The items of ${pool.missing.join(', ')} could not be read. Try again in a minute.` : '');
  };
};

// the next player on this computer may be another one
function forgetSuits() {
  worker?.terminate();
  worker = pool = found = null;
  $('#progress').hidden = true;
  wishForm.character.replaceChildren();
  $('#suits').replaceChildren();
  $('#pool').replaceChildren();
}

wishForm.onsubmit = e => { e.preventDefault(); if (pool) find(); };
wishForm.onchange = e => { if (!pool) return; changed(); if (['character', 'market'].includes(e.target.name)) refresh(); };
wishForm.q.oninput = () => { if (pool) drawPool(); };
