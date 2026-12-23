// Decides which controls to hold, from the state the game shares under ?probe. It looks only at what stands ahead, as
// a player does. Lengths are in units of the track, and the runner covers 242 of them a second at normal speed.
//
// Each thing is [kind, where it begins, where it ends, the room under it, its top], counted from the runner's middle.
const RUNNER_HALF = 20;
const SPEED = 242;
/** How far before the middle of a lone snail to jump. */
const HOP_BEFORE = 115;
/** How far before the middle of anything higher or wider to jump, and then to jump again in the air. */
const FIRST_BEFORE = 190;
const SECOND_BEFORE = 108;
/** Obstacles closer together than this are jumped as one. */
const TOGETHER = 30;
const LOW_BEFORE = 60;
const LOW_AFTER = 4;

/** The next snails and plants that stand together, or nothing when the way is clear. */
function nextOnTheGround(things) {
  let group = [];
  for (const thing of things.filter(([kind]) => kind === 'Snail' || kind === 'Plant')) {
    if (group.length && thing[1] - group.at(-1)[2] > TOGETHER) {
      if (group.at(-1)[2] >= -RUNNER_HALF) break;
      group = [];
    }
    group.push(thing);
  }
  return group.length && group.at(-1)[2] >= -RUNNER_HALF ? group : [];
}

/**
 * `lag` is the time in seconds between looking at the game and the game feeling the hand. The pilot presses that much
 * earlier, and twice as far ahead while the tempo is doubled. It never lets go of the slide earlier: a hand that is
 * faster than `lag` says would stand him up under the plank.
 */
export function decide({ pose, tempo = 1, things }, { lag = 0 } = {}) {
  const lead = lag * SPEED * tempo;
  const slide = things.some(([kind, begins, ends]) => kind === 'Plank' && begins - RUNNER_HALF - LOW_BEFORE < lead && ends + RUNNER_HALF + LOW_AFTER > 0);
  const group = nextOnTheGround(things);
  if (!group.length) return { jump: false, slide };
  const ahead = (group[0][1] + group.at(-1)[2]) / 2 - lead;
  const lone = group.length === 1 && group[0][0] === 'Snail';
  const jump = lone
    ? pose === 'Run' && ahead <= HOP_BEFORE
    : (pose === 'Run' && ahead <= FIRST_BEFORE) || (pose === 'Jump' && ahead <= SECOND_BEFORE);
  return { jump, slide };
}
