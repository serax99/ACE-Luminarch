'use strict';
// Finds the best suits. Runs in a web worker, so that the page stays usable.
//
// It goes through the parts of the body one after another. Of all the ways to dress the parts so far, those that cover the same of the
// remaining parts, have the same spells and the same number of set pieces are equal for the rest of the way, so only the best one is kept.
// Ways that can't become better than the best suit known are dropped. If too many are left, only the most promising stay, and the result
// says that not everything was checked. The best suits are then improved: a few pieces are taken out, and the search fills the gaps again.

// the bits of Gear.Parts in the order of the search. The two wrists and the two fingers come last
const ORDER = [0x400, 0x800, 0x1000, 0x2000, 0x100, 0x200, 0x8000, 0x10000, 0x4000, 0x8, 0x10, 0x20, 0x40, 0x2, 0x4, 1 << 17, 1 << 22, 1 << 23, 1 << 18, 1 << 19, 1 << 20, 1 << 21];
const WRISTS = 3 << 18, FINGERS = 3 << 20;
const MAX_CANTRIPS = 24;                      // 4 bits each in 3 numbers
const LEVELS = [40, 60, 100, 150];            // what each further level of a cantrip is worth: minor 40, major 100, epic 200, legendary 350
const SET_PIECE = 2000;
const FOCUS = { spells: { spells: 1, armor: .1, ratings: 10 }, armor: { spells: .3, armor: 1, ratings: 10 }, ratings: { spells: .3, armor: .1, ratings: 120 } };

const toPositions = parts => ORDER.reduce((m, bit, i) => parts & bit ? m | 1 << i : m, 0);

/**
 * items: { id, parts, cuts: [[part, tool]], armor, set, cantrips: [[id, level]], ratings: [], bought, keep }
 * wish: { cantrips: [id], sets: [{ id, pieces }], focus, cut }
 * Returns { suits: [{ pieces: [{ id, tool }], score }], complete, problem }
 */
function findSuits(items, wish, progress = () => {}, { widths = [500, 1500], count = 5, time = 5000 } = {}) {
  const weights = FOCUS[wish.focus] || FOCUS.spells, wanted = wish.cantrips.slice(0, MAX_CANTRIPS), sets = wish.sets.filter(s => s.id && s.pieces > 0).slice(0, 2);
  const target = [sets[0]?.pieces || 0, sets[1]?.pieces || 0];
  let complete = true;

  const parts = m => { let n = 0; for (; m; m &= m - 1) n++; return n; };
  // the worth of the bits in one of the 3 numbers
  const worth = bits => { let w = 0; for (; bits; bits &= bits - 1) w += LEVELS[31 - Math.clz32(bits & -bits) & 3]; return w * weights.spells; };

  const option = (item, mask, tool) => {
    const cover = [0, 0, 0];
    for (const [id, level] of item.cantrips) {
      const i = wanted.indexOf(id);
      if (i >= 0) cover[i >> 3] |= (1 << level) - 1 << (i & 7) * 4;
    }
    const value = item.armor * parts(mask) * weights.armor + item.ratings.reduce((a, b) => a + b, 0) * weights.ratings - (item.bought ? 20 : 1);
    return { mask, a: cover[0], b: cover[1], c: cover[2], p: sets[0]?.id === item.set ? 1 : 0, q: sets[1]?.id === item.set ? 1 : 0, value, pieces: [{ id: item.id, tool }] };
  };
  const spells = o => worth(o.a) + worth(o.b) + worth(o.c);

  // what the player wants to keep is the start of every suit
  let start = { mask: 0, a: 0, b: 0, c: 0, p: 0, q: 0, value: 0, pieces: [] };
  for (const item of items.filter(i => i.keep)) {
    let mask = toPositions(item.parts);
    for (const pair of [WRISTS, FINGERS]) if (item.parts === pair) { const free = mask & ~start.mask; mask = free & -free || mask; }
    if (mask & start.mask) return { suits: [], complete, problem: 'Two of the pieces you want to keep can\'t be worn together.' };
    const o = option(item, mask);
    start = join(start, o);
  }

  function join(x, y) {
    return { mask: x.mask | y.mask, a: x.a | y.a, b: x.b | y.b, c: x.c | y.c, p: Math.min(target[0], x.p + y.p), q: Math.min(target[1], x.q + y.q), value: x.value + y.value, pieces: x.pieces.concat(y.pieces) };
  }

  // all that can start at each position
  const options = ORDER.map(() => []);
  let shared = false;
  const add = o => { if (!(o.mask & start.mask) && (o.value > 0 || o.a || o.b || o.c || o.p || o.q)) options[31 - Math.clz32(o.mask & -o.mask)].push(o); };
  const pairs = [];
  for (const item of items) {
    if (item.keep) continue;
    if (item.parts === WRISTS || item.parts === FINGERS) { pairs.push(item); continue; }
    const mask = toPositions(item.parts);
    if (!mask) continue;
    add(option(item, mask));
    if (wish.cut) for (const [part, tool] of item.cuts) { shared = true; add(option(item, toPositions(part), tool)); }
  }

  // drops what is worse than others in everything. With cuts, the better one may be in use somewhere else, so there have to be two
  const better = (x, y) => (x.mask & ~y.mask) === 0 && (y.a & ~x.a) === 0 && (y.b & ~x.b) === 0 && (y.c & ~x.c) === 0 && x.p >= y.p && x.q >= y.q && x.value >= y.value;
  const useful = (list, needed) => {
    list.sort((x, y) => y.value - x.value || spells(y) - spells(x));
    const kept = [];
    for (const o of list) { let n = 0; for (const k of kept) if (better(k, o) && ++n === needed) break; if (n < needed) kept.push(o); }
    return kept;
  };

  for (const pair of [WRISTS, FINGERS]) {
    const free = toPositions(pair) & ~start.mask;
    if (!free) continue;
    const one = free & -free, two = parts(free) === 2;
    let singles = useful(pairs.filter(i => i.parts === pair).map(i => option(i, one)).filter(o => o.value > 0 || o.a || o.b || o.c || o.p || o.q), two ? 2 : 1);
    if (singles.length > 150) { complete = false; singles = singles.sort((x, y) => spells(y) + y.value - spells(x) - x.value).slice(0, 150); }
    const best = new Map();
    const put = o => { const key = `${o.a},${o.b},${o.c},${o.p},${o.q}`, old = best.get(key); if (!old || old.value < o.value) best.set(key, o); };
    // both positions, as the second one can't be used later
    singles.forEach((x, i) => { put({ ...x, mask: free }); if (two) for (let j = i + 1; j < singles.length; j++) put({ ...join(x, singles[j]), mask: free }); });
    options[31 - Math.clz32(one)].push(...best.values());
  }
  options.forEach((list, i) => {
    options[i] = useful(list, shared ? 2 : 1);
    for (const o of options[i]) o.most = o.value + spells(o) + SET_PIECE * (o.p + o.q);
    options[i].sort((x, y) => y.most - x.most);   // so that the search can stop at the first one that is too little
  });

  // the most that each position can still add. What covers several positions is shared among them
  const most = ORDER.map(() => ({ value: 0, spells: 0, p: 0, q: 0 }));
  for (const o of options.flat()) {
    const n = parts(o.mask), v = Math.max(0, o.value) / n, s = spells(o) / n;
    for (let m = o.mask; m; m &= m - 1) {
      const x = most[31 - Math.clz32(m & -m)];
      x.value = Math.max(x.value, v); x.spells = Math.max(x.spells, s); x.p = Math.max(x.p, o.p / n); x.q = Math.max(x.q, o.q / n);
    }
  }
  const all = options.flat().reduce((x, o) => [x[0] | o.a, x[1] | o.b, x[2] | o.c], [start.a, start.b, start.c]), allWorth = worth(all[0]) + worth(all[1]) + worth(all[2]);
  const limit = (s, from) => {
    let value = 0, spell = 0, p = 0, q = 0;
    for (let i = from; i < ORDER.length; i++) if (!(s.mask & 1 << i)) { const x = most[i]; value += x.value; spell += x.spells; p += x.p; q += x.q; }
    return s.score + value + Math.min(spell, allWorth - s.spells) + SET_PIECE * (Math.min(target[0] - s.p, p) + Math.min(target[1] - s.q, q));
  };

  const state = (from, chosen) => {
    let s = { mask: from.mask, a: from.a, b: from.b, c: from.c, p: from.p, q: from.q, spells: spells(from), score: from.value + spells(from) + SET_PIECE * (from.p + from.q), before: null, option: null };
    for (const o of chosen) s = extend(s, o);
    return s;
  };
  const extend = (s, o) => {
    const a = s.a | o.a, b = s.b | o.b, c = s.c | o.c, p = Math.min(target[0], s.p + o.p), q = Math.min(target[1], s.q + o.q), sp = s.spells + worth(a & ~s.a) + worth(b & ~s.b) + worth(c & ~s.c);
    return { mask: s.mask | o.mask, a, b, c, p, q, spells: sp, score: s.score + o.value + sp - s.spells + SET_PIECE * (p - s.p + q - s.q), before: s, option: o };
  };
  // an item that can be cut may start at several positions. While it could be used again, it matters whether it is used already
  const last = new Map();
  if (shared) options.forEach((list, i) => { for (const o of list) for (const x of o.pieces) last.set(x.id, i); });
  const used = (s, i) => {
    let key = '';
    if (shared) for (let t = s; t; t = t.before) if (t.option) for (const x of t.option.pieces) if (last.get(x.id) > i) key += ',' + x.id;
    return key;
  };
  const chosen = s => { const list = []; for (let t = s; t; t = t.before) if (t.option) list.push(t.option); return list; };

  const search = (from, width, atLeast, step = () => {}) => {
    let whole = true;
    let states = [from];
    for (let i = 0; i < ORDER.length; i++) {
      const list = options[i];
      if (list.length) {
        const next = new Map();
        const put = (key, s) => { const old = next.get(key); if (!old || old.score < s.score) next.set(key, s); };
        const later = -1 << i + 1;
        for (const s of states) {
          put(`${s.mask & later},${s.a},${s.b},${s.c},${s.p},${s.q}${used(s, i)}`, s);
          if (s.mask & 1 << i) continue;
          const enough = atLeast - limit(s, i + 1);
          next: for (const o of list) {
            if (o.most < enough) break;
            if (s.mask & o.mask) continue;
            if (shared) for (let t = s; t; t = t.before) if (t.option && t.option.pieces.some(x => o.pieces.some(y => x.id === y.id))) continue next;
            const n = extend(s, o);
            put(`${n.mask & later},${n.a},${n.b},${n.c},${n.p},${n.q}${used(n, i)}`, n);
          }
        }
        states = [...next.values()];
        for (const s of states) s.limit = limit(s, i + 1);
        states = states.filter(s => s.limit >= atLeast);
        if (states.length > width) { whole = false; states.sort((x, y) => y.limit - x.limit); states.length = width; }
      }
      step((i + 1) / ORDER.length);
    }
    states.sort((x, y) => y.score - x.score);
    return { states, whole };
  };

  let result = { states: [], whole: false }, known = [];
  widths.forEach((width, n) => {
    if (result.whole) return;
    // a bit less than the best, to have something to choose from
    result = search(state(start, []), width, result.states.length ? result.states[0].score - 200 : -Infinity, x => progress((n + x) / widths.length * .5));
    known = known.concat(result.states.slice(0, 2000));
  });
  known.sort((x, y) => y.score - x.score);

  // others that are nearly the same aren't interesting
  const best = [];
  const differs = s => { const ids = new Set(best.flatMap((b, i) => b.pieces.map(p => i + ' ' + p.id))); return best.every((b, i) => s.pieces.filter(p => !ids.has(i + ' ' + p.id)).length >= 2); };
  const describe = s => ({ s, pieces: start.pieces.concat(chosen(s).flatMap(o => o.pieces)) });
  for (const s of known) {
    const suit = describe(s);
    if (suit.pieces.length && differs(suit)) best.push(suit);
    if (best.length === count) break;
  }

  if (!result.whole) {
    let seed = 1;
    const began = Date.now();
    const random = n => (seed = seed * 48271 % 2147483647) % n;   // the same every time
    best.forEach((suit, n) => {
      let s = suit.s;
      for (let failed = 0, i = 0; failed < 80 && Date.now() - began < time * (n + 1) / best.length; i++, failed++) {
        const rest = chosen(s);
        for (let out = 3 + random(6); out > 0 && rest.length; out--) rest.splice(random(rest.length), 1);
        const found = search(state(start, rest), 200, s.score + .01).states[0];
        if (found) { s = found; failed = -1; }
      }
      best[n] = describe(s);
      progress(.5 + .5 * (n + 1) / best.length);
    });
  }

  const suits = [];
  for (const suit of best.splice(0).sort((x, y) => y.s.score - x.s.score)) if (differs(suit)) best.push(suit);
  for (const suit of best) suits.push({ pieces: suit.pieces, score: suit.s.score });
  return { suits, complete: complete && result.whole && !shared, problem: null };
}

if (typeof WorkerGlobalScope !== 'undefined')
  onmessage = e => postMessage({ result: findSuits(e.data.items, e.data.wish, done => postMessage({ done })) });
else if (typeof module !== 'undefined')
  module.exports = { findSuits };
