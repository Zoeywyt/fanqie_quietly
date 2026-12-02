'use strict';

// Extract only the visible chapter in the official reader tab. No page scripts,
// network requests, cookies, or site-specific API calls are involved.
function extractChapter(doc, url) {
  let parsed;
  try { parsed = new URL(url); } catch { return null; }
  if (parsed.protocol !== 'https:' || !['fanqienovel.com', 'www.fanqienovel.com'].includes(parsed.hostname)
    || !/^\/reader\/[^/]+/.test(parsed.pathname)) return null;

  const root = doc.querySelector('.muye-reader-content') || doc.querySelector('.reader-content');
  if (!root) return null;
  const elements = [...root.querySelectorAll('p')];
  const paragraphs = elements.map((element) => element.innerText?.trim() || element.textContent?.trim() || '')
    .filter(Boolean);
  if (!paragraphs.length) return null;
  const title = doc.querySelector('.muye-reader-title, .reader-title, h1')?.textContent?.trim()
    || doc.title?.trim() || '番茄小说';
  return {
    title: title.slice(0, 150),
    paragraphs: paragraphs.slice(0, 500).map((text) => text.slice(0, 2000)),
    url: parsed.href
  };
}

if (typeof module !== 'undefined') module.exports = { extractChapter };
