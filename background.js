'use strict';

const sourcePattern = /^https:\/\/(?:www\.)?fanqienovel\.com\/reader\/[^/]+/;

async function sourceChapter() {
  const tabs = await chrome.tabs.query({ url: [
    'https://fanqienovel.com/reader/*', 'https://www.fanqienovel.com/reader/*'
  ] });
  const saved = await chrome.storage.session.get('sourceTabId');
  const source = tabs.find((tab) => tab.id === saved.sourceTabId) || tabs.at(-1);
  if (!source || !sourcePattern.test(source.url || '')) return null;
  try {
    const chapter = await chrome.tabs.sendMessage(source.id, { type: 'FQ_EXTRACT' });
    if (!chapter?.paragraphs?.length) return null;
    await chrome.storage.session.set({ sourceTabId: source.id, chapter });
    return chapter;
  } catch { return null; }
}

async function showInTab(tab, refresh = false) {
  if (!tab?.id || !/^https?:\/\//.test(tab.url || '')) return;
  const cached = await chrome.storage.session.get('chapter');
  const chapter = await sourceChapter() || cached.chapter;
  if (!chapter) {
    await chrome.action.setBadgeText({ tabId: tab.id, text: '先读' });
    await chrome.action.setBadgeBackgroundColor({ tabId: tab.id, color: '#a45b3a' });
    return;
  }
  await chrome.action.setBadgeText({ tabId: tab.id, text: '' });
  try {
    await chrome.scripting.executeScript({ target: { tabId: tab.id }, files: ['overlay.js'] });
    await chrome.tabs.sendMessage(tab.id, { type: refresh ? 'FQ_REFRESH' : 'FQ_TOGGLE', chapter });
  } catch (error) { console.warn('This page cannot display an extension overlay:', error); }
}

chrome.action.onClicked.addListener((tab) => { void showInTab(tab); });
chrome.commands.onCommand.addListener((command) => {
  if (!['toggle', 'refresh'].includes(command)) return;
  void chrome.tabs.query({ active: true, currentWindow: true }).then(([tab]) => showInTab(tab, command === 'refresh'));
});
chrome.runtime.onMessage.addListener((message, sender) => {
  if (message?.type === 'FQ_REFRESH_REQUEST') void showInTab(sender.tab, true);
});
