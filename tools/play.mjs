// Plays the web build in headless Chrome with real touches on a 390 px phone, or as a computer player with --keys or
// --mouse. It checks that the title explains those controls, runs until it has gone far enough and has jumped, jumped
// twice, slid and felt the tempo double, then does nothing until the game is over, and starts once more. It fails on
// any console error.
//
//   node tools/play.mjs <buildDir> [--keys | --mouse] [--metres 100] [--lang en] [--size 390x844] [--scale 1] [--calm]
//                       [--pictures <dir>] [--record <dir>]
//
// --record saves every frame with its time. ffmpeg turns that into a film:
//   ffmpeg -f concat -i <dir>/frames.txt -vf fps=20 play.gif
import { mkdirSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { parseArgs } from 'node:util';
import { filmList } from './film.mjs';
import { decide } from './pilot.mjs';
import { openPage, sleep } from './web-smoke.mjs';

const LOOK_EVERY_MS = 8;
/** Seconds from a look at the game until the game feels the hand. */
const LAG = 0.03;
const TRIES = 6;
const KEYS = { Space: [' ', 32], ArrowDown: ['ArrowDown', 40] };

const { positionals: [buildDir], values: options } = parseArgs({
  allowPositionals: true,
  options: {
    keys: { type: 'boolean', default: false },
    mouse: { type: 'boolean', default: false },
    metres: { type: 'string', default: '100' },
    lang: { type: 'string', default: 'zh' },
    size: { type: 'string' },
    scale: { type: 'string', default: '1' },
    calm: { type: 'boolean', default: false },
    pictures: { type: 'string' },
    record: { type: 'string' },
  },
});
if (!buildDir) {
  console.error('usage: node tools/play.mjs <buildDir> [--keys | --mouse] [--metres 100] [--pictures <dir>] [--record <dir>]');
  process.exit(2);
}

const desk = options.keys || options.mouse;
const [width, height] = (options.size ?? (desk ? '1440x900' : '390x844')).split('x').map(Number);
const screen = { width, height, deviceScaleFactor: Number(options.scale), mobile: !desk };
const page = await openPage(buildDir, { readyText: '[unity-web] ready', query: `?probe&lang=${options.lang}`, screen });

const state = async () => JSON.parse((await page.evaluate('window.gameState')) ?? 'null');
const say = (text) => console.log(text);

async function until(what, test, timeoutMs) {
  const deadline = Date.now() + timeoutMs;
  for (;;) {
    const now = await state();
    if (now && test(now)) return now;
    if (Date.now() > deadline) throw new Error(`Waited ${timeoutMs / 1000} s for ${what}. The game says ${JSON.stringify(now)}`);
    await sleep(LOOK_EVERY_MS);
  }
}

const THUMBS_Y = height * 0.86;
const THUMBS = { jump: { x: width * 0.2, y: THUMBS_Y, id: 1 }, slide: { x: width * 0.8, y: THUMBS_Y, id: 2 } };
/** Both thumbs can be down at once, as on a real phone. */
const thumbs = {
  name: 'touch',
  explained: /Tap the left side to jump.*Hold the right side to slide|點左邊跳.*按住右邊滑壘/,
  set: (control, down) => page.send('Input.dispatchTouchEvent', {
    type: down ? 'touchStart' : 'touchEnd',
    touchPoints: Object.keys(THUMBS).filter((name) => (name === control ? down : held[name])).map((name) => THUMBS[name]),
  }),
};

/** A finger that lands and lifts before the next frame. Unity then runs a frame inside its touch handler. */
const quickTap = () => page.evaluate(`(() => {
  const canvas = document.querySelector('canvas')
  const finger = new Touch({ identifier: 9, target: canvas, clientX: ${width * 0.2}, clientY: ${THUMBS_Y} })
  const send = (type, touches) => canvas.dispatchEvent(new TouchEvent(type, { touches, targetTouches: touches, changedTouches: [finger], bubbles: true, cancelable: true }))
  send('touchstart', [finger])
  send('touchend', [])
})()`);

const key = (type, code) => page.send('Input.dispatchKeyEvent', { type, code, key: KEYS[code][0], windowsVirtualKeyCode: KEYS[code][1] });
const BY_DESK = /Space or left click to jump.*Hold ↓ or right click to slide|空白鍵或滑鼠左鍵跳.*按住 ↓ 或滑鼠右鍵滑壘/;
const keyboard = {
  name: 'the keys',
  explained: BY_DESK,
  set: (control, down) => key(down ? 'keyDown' : 'keyUp', control === 'jump' ? 'Space' : 'ArrowDown'),
};

const BUTTONS = { jump: ['left', 1], slide: ['right', 2] };
/** The left button jumps and the right one slides, as in 2015. Both can be down at once. */
const mouse = {
  name: 'the mouse',
  explained: BY_DESK,
  set: (control, down) => page.send('Input.dispatchMouseEvent', {
    type: down ? 'mousePressed' : 'mouseReleased',
    x: width / 2,
    y: height / 2,
    button: BUTTONS[control][0],
    buttons: Object.keys(BUTTONS).filter((name) => (name === control ? down : held[name])).reduce((sum, name) => sum + BUTTONS[name][1], 0),
    clickCount: 1,
  }),
};
const hands = options.keys ? keyboard : options.mouse ? mouse : thumbs;

const held = { jump: false, slide: false };
async function hold(controls) {
  for (const control of Object.keys(held)) {
    if (controls[control] === held[control]) continue;
    await hands.set(control, controls[control]);
    held[control] = controls[control];
  }
}
const letGo = () => hold({ jump: false, slide: false });

async function tap() {
  await hold({ jump: true, slide: false });
  await sleep(80);
  await letGo();
}

async function picture(name) {
  if (options.pictures) await page.screenshot(join(options.pictures, `${name}.png`));
}

/** What the runner has done so far, over every try. */
const seen = { poses: new Set(), fast: false, pictures: new Set() };
const DONE = ['Jump', 'DoubleJump', 'Low'];
const doneAll = () => seen.fast && DONE.every((pose) => seen.poses.has(pose));

/** A picture stops the pilot for a moment, so it is taken only while nothing stands near. */
async function pictureWhenFree(now) {
  const name = now.tempo === 2 ? 'fast' : now.tempo === 1 && now.metres >= 6 ? 'playing' : null;
  if (!options.pictures || !name || seen.pictures.has(name) || now.things.some(([, begins, ends]) => ends > -60 && begins < 260)) return;
  seen.pictures.add(name);
  await picture(name);
}

/** Runs that far and until he has done everything once, or into three things, and gives the last state. */
async function run(metres) {
  let now = await state();
  while (now.step === 'Playing' && !(now.metres >= metres && doneAll())) {
    await hold(decide(now, { lag: LAG }));
    seen.poses.add(now.pose);
    seen.fast ||= now.tempo === 2;
    await pictureWhenFree(now);
    await sleep(LOOK_EVERY_MS);
    now = await state();
  }
  await letGo();
  return now;
}

async function runAsFarAs(metres) {
  for (let attempt = 1; attempt <= TRIES; attempt++) {
    const end = await run(metres);
    if (end.step === 'Playing') return end;
    say(`try ${attempt} ended after ${end.metres} m with ${end.score} points, running again`);
    await sleep(1500);
    await tap();
    await until('a new run', (now) => now.step === 'Playing', 3000);
  }
  throw new Error(`No run came as far as ${metres} m in ${TRIES} tries`);
}

async function record(dir) {
  mkdirSync(dir, { recursive: true });
  const frames = [];
  page.listen((method, { data, metadata, sessionId }) => {
    if (method !== 'Page.screencastFrame') return;
    const file = `${String(frames.length).padStart(5, '0')}.png`;
    writeFileSync(join(dir, file), Buffer.from(data, 'base64'));
    frames.push({ file, at: metadata.timestamp });
    // The last frames can arrive after the page has closed.
    page.send('Page.screencastFrameAck', { sessionId }).catch(() => {});
  });
  await page.send('Page.startScreencast', { format: 'png' });
  return async () => {
    await page.send('Page.stopScreencast');
    writeFileSync(join(dir, 'frames.txt'), filmList(frames));
    say(`${frames.length} frames in ${dir}`);
  };
}

try {
  if (options.pictures) mkdirSync(options.pictures, { recursive: true });
  if (options.calm) await page.send('Emulation.setEmulatedMedia', { features: [{ name: 'prefers-reduced-motion', value: 'reduce' }] });
  if (!(await page.waitUntilReady(60_000))) throw new Error('The page never became ready');
  // The right mouse button slides, so the menu of the browser must stay shut.
  await page.evaluate(`window.menus = { asked: 0, opened: 0 }; window.addEventListener('contextmenu', (event) => { window.menus.asked++; if (!event.defaultPrevented) window.menus.opened++ })`);
  const { howTo } = await until('the title', (now) => now.step === 'Title', 5000);
  await sleep(1500);
  await picture('title');
  if (!hands.explained.test(howTo)) throw new Error(`The title does not explain how to play with ${hands.name}. It says "${howTo}"`);
  const stopRecording = options.record && (await record(options.record));

  await tap();
  await until(`${hands.name} to start the game`, (now) => now.step === 'Playing', 3000);
  say(`started by ${hands.name}, after reading "${howTo}"`);
  if (!options.keys) {
    await quickTap();
    await sleep(300);
    if (page.errors.length) throw new Error('A quick tap stopped the game');
  }

  const far = await runAsFarAs(Number(options.metres));
  if (far.score !== far.leaves * 100 || far.leaves === 0) throw new Error(`The score is not 100 a leaf: ${far.score} points, ${far.leaves} leaves`);
  say(`ran ${far.metres} m with ${far.hearts} of 3 hearts: ${far.leaves} leaves, ${far.score} points, after a jump, a double jump, a slide and double tempo`);
  if (options.mouse) {
    const menus = JSON.parse(await page.evaluate('JSON.stringify(window.menus)'));
    if (menus.opened) throw new Error(`The right button opened the menu of the browser ${menus.opened} times`);
    say(`the right button asked for the menu ${menus.asked} times and the page kept it shut`);
  }

  const lost = await until('a runner who does nothing to lose', (now) => now.step === 'Lost', 60_000);
  if (lost.hearts !== 0) throw new Error(`The game was over with ${lost.hearts} hearts left`);
  if (lost.best < lost.score) throw new Error(`The best score ${lost.best} is under the score ${lost.score}`);
  say(`did nothing: game over at ${lost.metres} m with ${lost.score} points, best ${lost.best}`);
  await sleep(1500);
  await picture('lost');
  await tap();
  const again = await until(`${hands.name} to start once more`, (now) => now.step === 'Playing', 3000);
  if (again.score !== 0 || again.hearts !== 3 || again.best !== lost.best) throw new Error(`The next run did not start fresh: ${JSON.stringify(again)}`);
  say(`started once more with 3 hearts, 0 points and best ${again.best}`);
  if (stopRecording) await stopRecording();
  if (page.errors.length) throw new Error(`${page.errors.length} console errors`);
  say('zero console errors');
} catch (error) {
  console.error(error.message);
  for (const line of page.errors) console.error(`console error: ${line}`);
  process.exitCode = 1;
} finally {
  await page.close();
}
