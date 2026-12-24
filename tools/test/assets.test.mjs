import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';

const root = fileURLToPath(new URL('../..', import.meta.url));
const CODE = /\.(cs|asmdef|jslib|meta)$/;
const FONTS = 'Assets/ScrewMan/Fonts';
/** Every file with texts that the game shows. tools/fonts.py reads the same ones. */
const WORDS = ['Assets/ScrewMan/Rules/Words.cs', 'Assets/Kit/Core/PauseWords.cs'];

const git = (...args) => execFileSync('git', args, { cwd: root, encoding: 'utf8', windowsHide: true });
const files = git('ls-files', '--cached', '--others', '--exclude-standard', '-z').split('\0').filter((file) => file && existsSync(join(root, file)));
const read = (file) => readFileSync(join(root, file));

test('ASSETS.md lists every asset once, each with a source and a licence', () => {
  const assets = files.filter((file) => /^(Assets|docs)\//.test(file) && !CODE.test(file));
  const rows = read('ASSETS.md').toString('utf8').split('\n')
    .map((line) => line.split('|').map((cell) => cell.trim()))
    .filter((cells) => cells[1]?.startsWith('`'));

  assert.deepEqual(rows.map((cells) => cells[1].slice(1, -1)).sort(), assets.sort());
  for (const [, name, , source, licence] of rows) assert.ok(source && licence, `${name} needs a source and a licence`);
});

test('ASSETS.md lists what Unity adds to the web build, each with an owner, a licence and whether it is shown', () => {
  const section = read('ASSETS.md').toString('utf8').split(/^## /m).find((part) => part.startsWith('Unity')) ?? '';
  const rows = section.split('\n').map((line) => line.split('|').map((cell) => cell.trim())).filter((cells) => cells.length > 2).slice(2);

  // Read from the web build: these are Unity's own names for the parts.
  for (const part of ['LegacyRuntime', 'Splash Screen Unity Logo', 'Default-Skybox', 'Sprites-Default', 'unity_builtin_extra', 'unity default resources'])
    assert.ok(rows.some(([, name]) => name.includes(part)), `${part} is not listed`);
  for (const [, name, , owner, licence, shown] of rows) assert.ok(owner && licence && shown, `${name} needs an owner, a licence and whether it is shown`);
});

test("the game shows no splash logo, skybox, scene object or legacy GUI of Unity's", () => {
  assert.match(read('ProjectSettings/ProjectSettings.asset').toString('utf8'), /^ *m_ShowUnitySplashScreen: 0\r?$/m);

  const scene = read('Assets/ScrewMan/ScrewMan.unity').toString('utf8');
  const SOLID_COLOR = '2';
  assert.deepEqual([...scene.matchAll(/^ *m_ClearFlags: (\d+)/gm)].map(([, flags]) => flags), [SOLID_COLOR]);
  assert.match(scene, /^ *m_CullingMask:\s+serializedVersion: 2\s+m_Bits: 0\r?$/m);

  const game = files.filter((file) => file.endsWith('.cs') && !/\/(Tests|Editor)\//.test(file));
  assert.deepEqual(game.filter((file) => /\bOnGUI\b|\bGetBuiltinResource\b|\bShader\.Find\b/.test(read(file).toString('utf8'))), []);
});

/** The characters a TrueType font can draw. */
function charactersOf(font) {
  const tables = new Map();
  for (let i = 0; i < font.readUInt16BE(4); i++) {
    const at = 12 + i * 16;
    tables.set(font.toString('latin1', at, at + 4), font.readUInt32BE(at + 8));
  }
  const cmap = tables.get('cmap');
  const found = new Set();
  for (let i = 0; i < font.readUInt16BE(cmap + 2); i++) {
    const at = cmap + font.readUInt32BE(cmap + 4 + i * 8 + 4);
    if (font.readUInt16BE(at) !== 4) continue;
    const segments = font.readUInt16BE(at + 6) / 2;
    const ends = at + 14;
    const starts = ends + segments * 2 + 2;
    for (let s = 0; s < segments; s++)
      for (let code = font.readUInt16BE(starts + s * 2); code <= font.readUInt16BE(ends + s * 2); code++)
        if (code !== 0xffff) found.add(String.fromCharCode(code));
  }
  return found;
}

test('the fonts can draw every character of the game', () => {
  const words = WORDS.map((file) => read(file).toString('utf8')).join('\n');
  const shown = [...new Set([...words.matchAll(/"([^"]*)"/g)].flatMap(([, text]) => [...text]))];
  const latin = shown.filter((letter) => letter < '\x7f').concat([...'0123456789+']);
  assert.ok(shown.length > latin.length, 'The words have no Chinese');

  const missing = (font, letters) => {
    const has = charactersOf(read(`${FONTS}/${font}.ttf`));
    return letters.filter((letter) => !has.has(letter)).join('');
  };
  assert.deepEqual(
    { wide: missing('AnybodyWide-ExtraBold', latin), latin: missing('Anybody-ExtraBold', latin), title: missing('NotoSerifTC-Black', shown), body: missing('NotoSansTC-Regular', shown) },
    { wide: '', latin: '', title: '', body: '' },
  );
});
