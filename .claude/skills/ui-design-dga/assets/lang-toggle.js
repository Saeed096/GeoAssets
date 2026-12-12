/* lang-toggle.js — GeoAssets UI prototypes (skill ui-design-dga, D-003).
 * Arabic is written in the markup. English sits beside it:
 *   <span data-en="Sign in">تسجيل الدخول</span>
 *   <input placeholder="ابحث" data-en-placeholder="Search">
 *   attributes: data-en-placeholder, data-en-aria-label, data-en-title, data-en-alt, data-en-value
 * Any element with [data-lang-toggle] switches the language. The choice is kept in
 * localStorage (BR-21). <html lang/dir> flips (BR-22), and form input is kept (F-11).
 * Arabic is the default on the first visit.
 */
(function () {
  'use strict';
  var KEY = 'geoassets.lang';
  var ATTRS = ['placeholder', 'aria-label', 'title', 'alt', 'value'];
  var root = document.documentElement;

  function swap(lang) {
    document.querySelectorAll('[data-en]').forEach(function (el) {
      if (el.dataset.ar === undefined) el.dataset.ar = el.textContent;
      el.textContent = lang === 'en' ? el.dataset.en : el.dataset.ar;
    });
    ATTRS.forEach(function (attr) {
      var en = 'data-en-' + attr, ar = 'data-ar-' + attr;
      document.querySelectorAll('[' + en + ']').forEach(function (el) {
        if (!el.hasAttribute(ar)) el.setAttribute(ar, el.getAttribute(attr) || '');
        el.setAttribute(attr, lang === 'en' ? el.getAttribute(en) : el.getAttribute(ar));
      });
    });
    root.lang = lang;
    root.dir = lang === 'en' ? 'ltr' : 'rtl';
    // The toggle names the OTHER language, so its own lang is the opposite one.
    document.querySelectorAll('[data-lang-toggle]').forEach(function (b) {
      b.setAttribute('lang', lang === 'en' ? 'ar' : 'en');
    });
    try { localStorage.setItem(KEY, lang); } catch (e) { /* file:// in some browsers */ }
  }

  document.addEventListener('click', function (e) {
    var t = e.target.closest('[data-lang-toggle]');
    if (!t) return;
    e.preventDefault();
    swap(root.lang === 'en' ? 'ar' : 'en');
  });

  var saved = null;
  try { saved = localStorage.getItem(KEY); } catch (e) { /* ignore */ }
  if (saved === 'en') swap('en');
})();
