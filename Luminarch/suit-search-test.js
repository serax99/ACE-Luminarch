// Compares the search of the suit builder with trying every combination, for random small collections. See SUIT-BUILDER.md
// Usage: node Luminarch/suit-search-test.js [seed] [seconds]
const { findSuits } = require('../Source/ACE.Server/Web/Site/suitsearch.js');

let seed = Number(process.argv[2]) || 1;
const seconds = Number(process.argv[3]) || 20;
const random = n => { seed = seed + 0x6D2B79F5 | 0; let t = Math.imul(seed ^ seed >>> 15, 1 | seed); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return Math.floor(((t ^ t >>> 14) >>> 0) / 4294967296 * n); };
const pick = a => a[random(a.length)], parts = m => m.toString(2).replace(/0/g, '').length;

const WRISTS = 3 << 18, FINGERS = 3 << 20, isPair = i => i.parts === WRISTS || i.parts === FINGERS;
// parts, and what tailoring can reduce them to
const SHAPES = [[0x400, []], [0xC00, [[0x400, 0]]], [0x3C00, [[0x400, 0]]], [0x3000, [[0x1000, 0], [0x2000, 1]]], [0x800, []], [0x1000, []], [0x2000, []], [0x300, [[0x200, 1], [0x100, 2]]],
  [0xB00, [[0x800, 0], [0x200, 1], [0x100, 2]]], [0x8000, []], [0x10000, []], [0x10200, [[0x10000, 1]]], [0x4000, []], [0x68, []], [0x6, []], [0x16, []], [1 << 17, []], [1 << 22, []], [1 << 23, []], [WRISTS, []], [WRISTS, []], [FINGERS, []], [FINGERS, []]];

function createItems(count) {
  return Array.from({ length: count }, (_, i) => {
    const [mask, cuts] = pick(SHAPES), isArmor = mask >= 0x100 && mask < 1 << 17, cantrips = {};
    for (let k = random(5); k > 0; k--) cantrips[random(6) + 1] = 1 + random(4);
    return { id: i + 1, parts: mask, cuts, armor: isArmor ? 200 + random(300) : 0, set: isArmor ? pick([0, 13, 14, 15]) : 0, cantrips: Object.entries(cantrips).map(([id, level]) => [Number(id), level]), ratings: [random(3), random(3)], bought: random(5) === 0, keep: false };
  });
}

// written apart from the search on purpose. pieces: [item, the parts it covers]
const LEVELS = [0, 40, 100, 200, 350], WEIGHTS = { spells: [1, .1, 10], armor: [.3, 1, 10], ratings: [.3, .1, 120] };
function getScore(pieces, wish) {
  const [spell, armor, rating] = WEIGHTS[wish.focus], levels = {}, sets = {};
  let score = 0;
  for (const [item, mask] of pieces) {
    score += item.armor * parts(mask) * armor + (item.ratings[0] + item.ratings[1]) * rating - (item.bought ? 20 : 1);
    for (const [id, level] of item.cantrips) if (wish.cantrips.includes(id)) levels[id] = Math.max(levels[id] || 0, level);
    sets[item.set] = (sets[item.set] || 0) + 1;
  }
  for (const id in levels) score += LEVELS[levels[id]] * spell;
  for (const s of wish.sets) score += 2000 * Math.min(s.pieces, sets[s.id] || 0);
  return score;
}

const fits = (items, wish) => item => isPair(item) ? [item.parts] : [item.parts, ...(wish.cut && !item.keep ? item.cuts.map(c => c[0]) : [])];
function tryAll(items, wish) {
  const masks = fits(items, wish), order = items.filter(i => i.keep).concat(items.filter(i => !i.keep));
  let best = -Infinity;
  const next = (n, taken, wrists, fingers, pieces) => {
    if (n === order.length) { best = Math.max(best, getScore(pieces, wish)); return; }
    const item = order[n];
    if (!item.keep) next(n + 1, taken, wrists, fingers, pieces);
    for (const mask of masks(item)) {
      if (item.parts === WRISTS) { if (wrists < 2) next(n + 1, taken, wrists + 1, fingers, [...pieces, [item, mask]]); }
      else if (item.parts === FINGERS) { if (fingers < 2) next(n + 1, taken, wrists, fingers + 1, [...pieces, [item, mask]]); }
      else if (!(taken & mask)) next(n + 1, taken | mask, wrists, fingers, [...pieces, [item, mask]]);
    }
  };
  next(0, 0, 0, 0, []);
  return best;
}

function isPossible(pieces) {
  let taken = 0;
  for (const [item, mask] of pieces) if (!isPair(item)) { if (taken & mask) return false; taken |= mask; }
  return new Set(pieces.map(p => p[0].id)).size === pieces.length && [WRISTS, FINGERS].every(p => pieces.filter(x => x[0].parts === p).length <= 2);
}

let cases = 0, wrong = 0, below = 0;
for (const end = Date.now() + seconds * 1000; Date.now() < end; cases++) {
  const items = createItems(12 + random(6));
  items[0].keep = random(3) === 0;
  items[1].keep = random(6) === 0;
  const wish = { cantrips: [1, 2, 3, 4, 5].slice(0, 1 + random(5)), sets: [{ id: 13, pieces: random(6) }, { id: 14, pieces: random(5) }], focus: pick(['spells', 'armor', 'ratings']), cut: random(2) === 1 };
  const result = findSuits(items, wish), best = tryAll(items, wish), suit = result.suits[0];
  if (!suit) { if (result.problem ? best > -Infinity : best > 0) { wrong++; console.log('nothing found, but there is', best); } continue; }
  const pieces = suit.pieces.map(p => { const item = items.find(i => i.id === p.id); return [item, p.tool === undefined ? item.parts : item.cuts.find(c => c[1] === p.tool)[0]]; }), score = getScore(pieces, wish);
  if (!isPossible(pieces) || Math.abs(score - suit.score) > .01) { wrong++; console.log('impossible suit, or a wrong score', score, suit.score); }
  else if (best - score > .01) { if (result.complete) wrong++; else below++; console.log(result.complete ? 'said to be the best, but is not' : 'a bit below the best', score, best); }
}
console.log(`${cases} collections: ${wrong} wrong, ${below} a bit below the best where the search says that this can happen`);
process.exitCode = wrong ? 1 : 0;
