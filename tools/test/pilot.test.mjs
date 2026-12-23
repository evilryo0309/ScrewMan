import assert from 'node:assert/strict';
import { test } from 'node:test';
import { decide } from '../pilot.mjs';

const at = (pose, things, tempo = 1) => ({ pose, tempo, things });
const snail = (begins) => ['Snail', begins, begins + 69.1, 0, 69.1];
const plant = (begins) => ['Plant', begins, begins + 69.1, 0, 137.2];
const plank = (begins) => ['Plank', begins, begins + 138.2, 95, 287.3];
const nothing = { jump: false, slide: false };

test('it runs on when the way is free', () => {
  assert.deepEqual(decide(at('Run', [])), nothing);
  assert.deepEqual(decide(at('Run', [snail(400), plant(900), plank(1300)])), nothing);
});

test('it hops over a lone snail from 115 before its middle, and lets go in the air', () => {
  assert.equal(decide(at('Run', [snail(81)])).jump, false);
  assert.equal(decide(at('Run', [snail(80)])).jump, true);
  assert.equal(decide(at('Jump', [snail(40)])).jump, false);
});

test('it jumps at a plant from 190 before its middle, and again in the air from 108', () => {
  assert.equal(decide(at('Run', [plant(156)])).jump, false);
  assert.equal(decide(at('Run', [plant(155)])).jump, true);
  assert.equal(decide(at('Jump', [plant(74)])).jump, false);
  assert.equal(decide(at('Jump', [plant(73)])).jump, true);
  assert.equal(decide(at('DoubleJump', [plant(20)])).jump, false);
});

test('it takes a snail, a plant and a snail that stand together as one high thing', () => {
  const together = (begins) => [snail(begins), plant(begins + 27), snail(begins + 67.5)];
  // Their middle is 68.3 behind where they begin.
  assert.equal(decide(at('Run', together(122))).jump, false);
  assert.equal(decide(at('Run', together(121))).jump, true);
  assert.equal(decide(at('Jump', together(39))).jump, true);
  assert.equal(decide(at('Jump', together(41))).jump, false);
});

test('it takes two snails with room between them one at a time', () => {
  assert.equal(decide(at('Run', [snail(100), snail(100 + 69.1 + 31)])).jump, false);
  assert.equal(decide(at('Run', [snail(100), snail(100 + 69.1 + 29)])).jump, true);
});

test('it looks past what is behind him', () => {
  assert.equal(decide(at('Run', [snail(-90), snail(100)])).jump, false);
  assert.equal(decide(at('Run', [snail(-90), plant(100)])).jump, true);
});

test('it lies low from 60 before a plank until 4 behind it', () => {
  assert.equal(decide(at('Run', [plank(81)])).slide, false);
  assert.equal(decide(at('Run', [plank(79)])).slide, true);
  assert.equal(decide(at('Low', [plank(-100)])).slide, true);
  assert.equal(decide(at('Low', [plank(-138.2 - 23)])).slide, true);
  assert.equal(decide(at('Low', [plank(-138.2 - 25)])).slide, false);
});

test('it holds low and presses the jump at once when a plant follows a plank', () => {
  assert.deepEqual(decide(at('Low', [plank(-130), plant(120)])), { jump: false, slide: true });
  assert.deepEqual(decide(at('Run', [plank(-150), plant(100)])), { jump: true, slide: true });
});

test('a slow hand does not make it stand up sooner, because standing up early costs a heart', () => {
  assert.equal(decide(at('Low', [plank(-138.2 - 23)]), { lag: 0.03 }).slide, true);
  assert.equal(decide(at('Low', [plank(-138.2 - 23)], 2), { lag: 0.03 }).slide, true);
  assert.equal(decide(at('Low', [plank(-138.2 - 25)], 2), { lag: 0.03 }).slide, false);
});

test('it acts earlier when the hand is slow, and twice as early at double tempo', () => {
  // 0.03 seconds are 7.26 of the track at normal speed and 14.52 at double speed.
  assert.equal(decide(at('Run', [snail(86)]), { lag: 0.03 }).jump, true);
  assert.equal(decide(at('Run', [snail(89)]), { lag: 0.03 }).jump, false);
  assert.equal(decide(at('Run', [snail(89)], 2), { lag: 0.03 }).jump, true);
  assert.equal(decide(at('Run', [plank(86)]), { lag: 0.03 }).slide, true);
  assert.equal(decide(at('Run', [plank(89)]), { lag: 0.03 }).slide, false);
});
