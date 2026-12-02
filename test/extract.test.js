const assert = require('node:assert/strict');
const { test } = require('node:test');
const { extractChapter } = require('../extract');

const doc = {
  title: '小说章节',
  querySelector(selector) {
    if (selector === '.muye-reader-content') return {
      querySelectorAll: () => [{ innerText: '第一段' }, { innerText: '第二段' }]
    };
    return null;
  }
};

test('extracts paragraphs only from the official reader route', () => {
  assert.deepEqual(extractChapter(doc, 'https://fanqienovel.com/reader/123'), {
    title: '小说章节', paragraphs: ['第一段', '第二段'], url: 'https://fanqienovel.com/reader/123'
  });
  assert.equal(extractChapter(doc, 'https://fanqienovel.com.evil.test/reader/123'), null);
  assert.equal(extractChapter(doc, 'http://fanqienovel.com/reader/123'), null);
  assert.equal(extractChapter(doc, 'https://fanqienovel.com/page/123'), null);
});
