#!/usr/bin/env node
// check-ui.mjs — objective checks for GeoAssets UI prototypes (skill ui-design-dga, D-003).
//
// Usage (from the repo root):
//   node .claude/skills/ui-design-dga/scripts/check-ui.mjs [path ...] [--json] [--root <repo>]
// Paths may be HTML/CSS files or folders (default: docs/03-design/ui). Exit code 1 if any check fails.
//
// Checks per HTML file:
//   no-hex-color     no hex / rgb() / hsl() / oklch() colour literals in attributes or <style>
//   no-inline-style  no style="" attributes and no <style> elements
//   rtl-first        <html> has lang="ar" and dir="rtl"                       (not for partials)
//   static-reveal    <html> has data-nds-loaded and data-nds-i18n, else NDS CSS hides content
//   known-classes    every class used exists in design-system/ (nds.css, a canonical
//                    markup block in the docs, or the NDS JS sources)
//   features-listed  <meta name="geoassets:features"> lists F-xx that exist   (not for partials)
//   only-nds-assets  stylesheet = design-system nds.css only; script = lang-toggle.js only
//   a11y-basics      img alt, labelled form fields, named buttons/links, one h1
//   bilingual        every Arabic text / Arabic label attribute has an English twin (data-en*)
//   partials-match   <!-- partial:x --> … <!-- /partial:x --> equals partials/x.html
// Checks per CSS file under the ui folder: no-hex-color, tokens-only (no px/rem/em literals, no font-family).
import fs from 'node:fs';
import path from 'node:path';

const args = process.argv.slice(2);
const asJson = args.includes('--json');
const rootIdx = args.indexOf('--root');
const ROOT = path.resolve(rootIdx >= 0 ? args[rootIdx + 1] : process.cwd());
const targets = args.filter((a, i) => !a.startsWith('--') && !(rootIdx >= 0 && i === rootIdx + 1));

const CSS_PATH = path.join(ROOT, 'design-system/assets/css/nds.css');
const FEATURES_DIR = path.join(ROOT, 'docs/02-features');
const UI_DIR = path.join(ROOT, 'docs/03-design/ui');

function die(msg) { console.error(msg); process.exit(2); }
if (!fs.existsSync(CSS_PATH)) die(`Missing ${CSS_PATH}. Build it: cd design-system/build && npm install && npm run build:css`);

// ---- known classes from the compiled NDS CSS --------------------------------
function knownClasses() {
  const css = fs.readFileSync(CSS_PATH, 'utf8').replace(/\/\*[\s\S]*?\*\//g, '');
  const set = new Set();
  for (const chunk of css.split('}')) {
    for (const part of chunk.split(';')) {
      const brace = part.lastIndexOf('{');
      if (brace < 0) continue;
      const sel = part.slice(0, brace);
      for (const m of sel.matchAll(/\.((?:[_a-zA-Z]|-[_a-zA-Z])(?:[_a-zA-Z0-9-]|\\.)*)/g)) set.add(m[1].replace(/\\(.)/g, '$1'));
    }
  }
  // NDS also documents hook classes that only its JS reads or writes (nds-clear,
  // nds-select-options, nds-form-footer…). They are part of design-system/, so a
  // class that appears in a canonical markup block or in _js/ counts as known.
  const DS = path.join(ROOT, 'design-system');
  const docDirs = ['components', 'ui-shell', 'layout', 'templates', 'examples'].map(d => path.join(DS, d));
  for (const d of docDirs) if (fs.existsSync(d)) for (const f of fs.readdirSync(d)) {
    if (!f.endsWith('.md')) continue;
    const md = fs.readFileSync(path.join(d, f), 'utf8');
    for (const block of md.matchAll(/<script type="text\/html"[^>]*data-canon[^>]*>([\s\S]*?)<\/script>/g))
      for (const m of block[1].matchAll(/class="([^"]*)"/g)) for (const c of m[1].split(/\s+/)) if (c) set.add(c);
  }
  const jsDir = path.join(DS, '_js');
  if (fs.existsSync(jsDir)) for (const f of fs.readdirSync(jsDir)) {
    if (!f.endsWith('.js')) continue;
    for (const m of fs.readFileSync(path.join(jsDir, f), 'utf8').matchAll(/\bnds-[a-z0-9]+(?:-[a-z0-9]+)*/g)) set.add(m[0]);
  }
  return set;
}
const KNOWN = knownClasses();
const FEATURES = new Set(
  fs.existsSync(FEATURES_DIR) ? fs.readdirSync(FEATURES_DIR).map(f => (f.match(/^(F-\d{2})/) || [])[1]).filter(Boolean) : []
);

// ---- file collection --------------------------------------------------------
function collect(p, out) {
  const abs = path.resolve(ROOT, p);
  if (!fs.existsSync(abs)) return out;
  if (fs.statSync(abs).isDirectory()) { for (const e of fs.readdirSync(abs)) collect(path.join(abs, e), out); }
  else if (/\.(html|css)$/i.test(abs)) out.push(abs);
  return out;
}
const files = (targets.length ? targets : [UI_DIR]).flatMap(t => collect(t, []));

// ---- helpers ----------------------------------------------------------------
const ARABIC = /[؀-ۿ]/;
const COLOR_LITERAL = /#[0-9a-fA-F]{3,8}\b|\b(?:rgba?|hsla?|oklch|lab|lch)\s*\(/;
// D-006: a style attribute may only set NDS layout custom properties, with numbers, fr tracks or NDS tokens.
const STYLE_ALLOWED = new Set(['--max-col', '--mid-col', '--min-col', '--min-width', '--max-track', '--mid-track',
  '--gap', '--row-gap', '--col-gap', '--card-width', '--card-width-max', '--image-ratio']);
const STYLE_LENGTHS = new Set(['--min-width', '--max-track', '--mid-track', '--card-width', '--card-width-max']);
function badStyle(style) {
  for (const decl of style.split(';').map(d => d.trim()).filter(Boolean)) {
    const m = decl.match(/^(--[a-z-]+)\s*:\s*(.+)$/i);
    if (!m || !STYLE_ALLOWED.has(m[1])) return decl;
    const value = m[2].replace(/var\(--[a-z0-9-]+\)/gi, ' ');
    if (COLOR_LITERAL.test(m[2])) return decl;
    const unit = STYLE_LENGTHS.has(m[1]) ? '(?:fr|px|rem|%)?' : '(?:fr)?';
    if (!new RegExp(`^(?:\\s|/|auto|\\d+(?:\\.\\d+)?${unit})*$`, 'i').test(value)) return decl;
  }
  return null;
}
const stripComments = s => s.replace(/<!--[\s\S]*?-->/g, '');
const attrsOf = s => {
  const out = {};
  for (const m of (s || '').matchAll(/([:@\w.-]+)(?:\s*=\s*("([^"]*)"|'([^']*)'|([^\s>]+)))?/g)) out[m[1].toLowerCase()] = m[3] ?? m[4] ?? m[5] ?? '';
  return out;
};
const norm = s => s.replace(/\s+/g, ' ').trim();
const rel = f => path.relative(ROOT, f).split(path.sep).join('/');
const isPartialFile = f => path.basename(path.dirname(f)) === 'partials';

function checkHtml(file, src) {
  const r = {};
  const add = (k, ok = true, detail) => { r[k] ??= { pass: true, issues: [] }; if (!ok) { r[k].pass = false; r[k].issues.push(detail); } };
  const partial = isPartialFile(file);
  // drop comments and the bodies of <script> so code is not read as markup
  const html = stripComments(src).replace(/(<script\b[^>]*>)[\s\S]*?(<\/script>)/gi, '$1$2');
  const tags = [...html.matchAll(/<([a-zA-Z][\w-]*)(\s[^>]*)?>/g)].map(m => ({ name: m[1].toLowerCase(), attrs: attrsOf(m[2]), index: m.index, end: m.index + m[0].length }));

  add('no-hex-color');
  for (const t of tags) for (const [k, v] of Object.entries(t.attrs)) {
    if (['href', 'id', 'for', 'content', 'src'].includes(k) || k.startsWith('aria-') || k.startsWith('data-en')) continue;
    if (COLOR_LITERAL.test(v)) add('no-hex-color', false, `<${t.name} ${k}="${v.slice(0, 40)}">`);
  }
  for (const m of src.matchAll(/<style[^>]*>([\s\S]*?)<\/style>/gi)) if (COLOR_LITERAL.test(m[1])) add('no-hex-color', false, '<style> contains a colour literal');

  add('no-inline-style');
  for (const t of tags) if ('style' in t.attrs) {
    const bad = badStyle(t.attrs.style);
    if (bad) add('no-inline-style', false, `<${t.name} style="…${bad}…"> (D-006 allows only NDS layout properties)`);
  }
  if (/<style[\s>]/i.test(html)) add('no-inline-style', false, '<style> element');

  add('known-classes');
  const unknown = new Set();
  for (const t of tags) for (const c of (t.attrs.class || '').split(/\s+/).filter(Boolean)) if (!KNOWN.has(c)) unknown.add(c);
  for (const c of unknown) add('known-classes', false, `.${c}`);

  add('bilingual');
  for (const m of html.matchAll(/>([^<]+)</g)) {
    const text = m[1];
    if (!ARABIC.test(text)) continue;
    const owner = [...tags].reverse().find(t => t.end <= m.index + 1);
    if (!owner) continue;
    const a = owner.attrs;
    if (owner.name === 'script' || owner.name === 'style') continue;
    if (!('data-en' in a) && a.lang !== 'ar' && !('data-i18n-skip' in a)) add('bilingual', false, `<${owner.name}> "${norm(text).slice(0, 30)}" has no data-en`);
  }
  for (const t of tags) for (const k of ['placeholder', 'aria-label', 'title', 'alt']) {
    if (t.attrs[k] && ARABIC.test(t.attrs[k]) && !(`data-en-${k}` in t.attrs)) add('bilingual', false, `<${t.name} ${k}="${t.attrs[k].slice(0, 30)}"> has no data-en-${k}`);
  }

  add('a11y-basics');
  const ids = new Set(tags.map(t => t.attrs.id).filter(Boolean));
  const labelFor = new Set(tags.filter(t => t.name === 'label').map(t => t.attrs.for).filter(Boolean));
  for (const t of tags) {
    if (t.name === 'img' && !('alt' in t.attrs)) add('a11y-basics', false, '<img> without alt');
    if (['input', 'select', 'textarea'].includes(t.name)) {
      const type = (t.attrs.type || '').toLowerCase();
      if (['hidden', 'submit', 'button', 'reset'].includes(type)) continue;
      // also accept an input wrapped in a <label>
      const wrapped = /<label\b(?:(?!<\/label>)[\s\S])*$/i.test(html.slice(0, t.index));
      const named = (t.attrs.id && labelFor.has(t.attrs.id)) || t.attrs['aria-label'] || t.attrs['aria-labelledby'] || wrapped;
      if (!named) add('a11y-basics', false, `<${t.name}${t.attrs.id ? '#' + t.attrs.id : ''}> has no label`);
    }
    for (const k of ['aria-labelledby', 'aria-describedby', 'for']) {
      if (!t.attrs[k] || (k === 'for' && t.name !== 'label')) continue;
      for (const id of t.attrs[k].split(/\s+/)) if (!ids.has(id)) add('a11y-basics', false, `${k}="${id}" points to no element`);
    }
  }
  for (const m of html.matchAll(/<(button|a)(\s[^>]*)?>([\s\S]*?)<\/\1>/gi)) {
    const a = attrsOf(m[2]);
    const text = norm(m[3].replace(/<[^>]+>/g, ''));
    if (!text && !a['aria-label'] && !a['aria-labelledby'] && !/aria-label=/.test(m[3])) add('a11y-basics', false, `<${m[1]}> with no accessible name`);
  }

  if (!partial) {
    const htmlTag = tags.find(t => t.name === 'html');
    add('rtl-first', !!htmlTag && htmlTag.attrs.lang === 'ar' && htmlTag.attrs.dir === 'rtl', '<html> must have lang="ar" dir="rtl"');
    // NDS hides content until its loader stamps these; static prototypes stamp them by hand
    add('static-reveal', !!htmlTag && 'data-nds-loaded' in htmlTag.attrs && 'data-nds-i18n' in htmlTag.attrs, '<html> needs data-nds-loaded and data-nds-i18n (no NDS loader in prototypes)');

    const meta = tags.find(t => t.name === 'meta' && t.attrs.name === 'geoassets:features');
    const listed = meta ? (meta.attrs.content.match(/F-\d{2}/g) || []) : [];
    add('features-listed', listed.length > 0, 'missing <meta name="geoassets:features" content="F-xx, …">');
    for (const f of listed) if (FEATURES.size && !FEATURES.has(f)) add('features-listed', false, `${f} is not a feature in docs/02-features`);

    add('only-nds-assets');
    for (const t of tags) {
      if (t.name === 'link' && /stylesheet/i.test(t.attrs.rel || '') && !/design-system\/assets\/css\/nds\.css$/.test(t.attrs.href || '')) add('only-nds-assets', false, `stylesheet ${t.attrs.href}`);
      if (t.name === 'script' && t.attrs.src && !/(^|\/)lang-toggle\.js$/.test(t.attrs.src)) add('only-nds-assets', false, `script ${t.attrs.src}`);
      if (t.name === 'script' && !t.attrs.src) add('only-nds-assets', false, 'inline <script>');
    }
    const h1 = tags.filter(t => t.name === 'h1').length;
    if (h1 !== 1) add('a11y-basics', false, `${h1} <h1> elements (want exactly 1)`);

    add('partials-match');
    const partialsDir = path.join(path.dirname(file), 'partials');
    for (const m of src.matchAll(/<!--\s*partial:([\w-]+)\s*-->([\s\S]*?)<!--\s*\/partial:\1\s*-->/g)) {
      const pf = path.join(partialsDir, `${m[1]}.html`);
      if (!fs.existsSync(pf)) { add('partials-match', false, `partial "${m[1]}" has no file partials/${m[1]}.html`); continue; }
      if (norm(fs.readFileSync(pf, 'utf8')) !== norm(m[2])) add('partials-match', false, `partial "${m[1]}" differs from partials/${m[1]}.html`);
    }
  }
  return r;
}

function checkCss(src) {
  const r = { 'no-hex-color': { pass: true, issues: [] }, 'tokens-only': { pass: true, issues: [] } };
  const css = src.replace(/\/\*[\s\S]*?\*\//g, '');
  if (COLOR_LITERAL.test(css)) { r['no-hex-color'].pass = false; r['no-hex-color'].issues.push('colour literal in CSS'); }
  for (const m of css.matchAll(/([\w-]+)\s*:\s*([^;{}]+);/g)) {
    if (m[1].startsWith('--')) continue;
    const v = m[2].replace(/var\([^)]*\)/g, '');
    if (/\b\d*\.?\d+(px|rem|em|pt)\b/.test(v) || m[1] === 'font-family') { r['tokens-only'].pass = false; r['tokens-only'].issues.push(m[0].trim().slice(0, 60)); }
  }
  return r;
}

const report = files.map(f => {
  const src = fs.readFileSync(f, 'utf8');
  const checks = f.endsWith('.css') ? checkCss(src) : checkHtml(f, src);
  return { file: rel(f), pass: Object.values(checks).every(c => c.pass), checks };
});
const allPass = report.length > 0 && report.every(r => r.pass);

if (asJson) console.log(JSON.stringify({ pass: allPass, files: report }, null, 2));
else {
  if (!report.length) console.log('No HTML/CSS files found.');
  for (const r of report) {
    console.log(`${r.pass ? 'PASS' : 'FAIL'}  ${r.file}`);
    for (const [k, c] of Object.entries(r.checks)) if (!c.pass) {
      console.log(`   x ${k}`);
      for (const i of [...new Set(c.issues)].slice(0, 8)) console.log(`       - ${i}`);
    }
  }
}
process.exit(allPass ? 0 : 1);
