'use strict';

chrome.runtime.onMessage.addListener((message, _sender, sendResponse) => {
  if (message?.type !== 'FQ_EXTRACT') return;
  sendResponse(extractChapter(document, location.href));
});
