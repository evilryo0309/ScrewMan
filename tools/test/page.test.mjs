// The right mouse button slides, so the page must not open the browser's menu over the game.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';

const page = readFileSync(new URL('../../Assets/WebGLTemplates/FullPage/index.html', import.meta.url), 'utf8');

test('a right click on the game does not open the menu of the browser', () => {
  assert.match(page, /getElementById\('game'\)\.addEventListener\('contextmenu', \(event\) => event\.preventDefault\(\)\)/);
});
