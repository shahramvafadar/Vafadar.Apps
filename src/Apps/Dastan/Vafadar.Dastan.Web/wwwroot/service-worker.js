// The service worker of Dastan (ADR 0007). It does two things when a page cannot be fetched: it shows a public
// page the visitor has read on this device before (D-064), or else the page that says there is no connection.
// It keeps the few files that page is made of, the public pages the site allows it to keep, and what such a
// page is drawn with. It keeps no page of an account and nothing of a private space, and with a connection
// everything goes to the network exactly as without it.
//
// What it keeps belongs to the state of the visitor it was fetched in – the reading position, who is signed in,
// the agreement to keep pages (ADR 0032). That state has a generation: a random value in the cache STATE. The
// pages of a generation lie in the cache READ + generation, and only the current one is ever read. Whatever
// changes the state – a form of the preferences, the button that forgets what was kept – writes a new
// generation first and then removes the caches of the others. An answer is kept only when the generation it was
// asked in is still the current one when it arrives; one that slips in at the same moment lands in a cache
// nobody reads and is removed.

// Changing a name makes browsers drop what an earlier worker kept.
const SHELL = 'dastan-shell-2';
const STATE = 'dastan-state';
const READ = 'dastan-read-';

// The address under which the generation lies in the cache STATE; the site serves no such page.
const GENERATION = '/service-worker/generation';

// How many pages and files of pages are kept; beyond that the ones kept longest ago go.
const MOST = 200;

// The page for "no connection" and what it needs to look like the site. Nothing of a collection.
const FILES = [
  '/offline.html',
  '/app.css',
  '/_content/Vafadar.Web/vafadar.css',
  '/fonts/vazirmatn-nl-wght.woff2',
  '/favicon.svg',
];

// The current generation; a worker that finds none (the first one, or after everything was removed) begins one.
async function generation() {
  const state = await caches.open(STATE);
  const kept = await state.match(GENERATION);
  if (kept) {
    return kept.text();
  }

  return renew();
}

// Begins a new generation and lets go of the pages of every other one.
async function renew() {
  const fresh = crypto.randomUUID();
  await (await caches.open(STATE)).put(GENERATION, new Response(fresh));
  const names = await caches.keys();
  await Promise.all(names.filter(name => name.startsWith(READ) && name !== READ + fresh).map(name => caches.delete(name)));
  return fresh;
}

self.addEventListener('install', event => {
  // A new worker does not wait for open pages: no page depends on what an old one kept.
  event.waitUntil(caches.open(SHELL).then(cache => cache.addAll(FILES)).then(() => self.skipWaiting()));
});

self.addEventListener('activate', event => {
  event.waitUntil(
    generation()
      .then(current => caches.keys()
        .then(names => Promise.all(names
          .filter(name => name !== SHELL && name !== STATE && name !== READ + current)
          .map(name => caches.delete(name)))))
      .then(() => self.clients.claim()));
});

// A page that is shown from what was kept says so at its top (step 18.3.2): it is the page as it was when the
// visitor read it, and the site may have changed since. The worker reads the language from the address.
const KEPT = {
  fa: '<p class="note kept-copy" role="status" lang="fa" dir="rtl">اتصال برقرار نیست. این صفحه همان است که پیش‌تر روی این دستگاه خوانده‌اید؛ ممکن است سایت از آن زمان تغییر کرده باشد.</p>',
  en: '<p class="note kept-copy" role="status" lang="en" dir="ltr">There is no connection. This is the page as you read it on this device before; the site may have changed since.</p>',
};

async function marked(kept, path) {
  const page = await kept.text();
  const main = page.indexOf('<main');
  const end = main < 0 ? -1 : page.indexOf('>', main);
  const note = path.startsWith('/fa/') ? KEPT.fa : KEPT.en;
  // What the site said about the page – what it may load, where it may be shown – holds for the kept one.
  const headers = new Headers(kept.headers);
  headers.delete('Content-Length');
  headers.delete('Content-Encoding');
  headers.set('Content-Type', 'text/html; charset=utf-8');
  return new Response(end < 0 ? page : page.slice(0, end + 1) + note + page.slice(end + 1), { headers });
}

// Keeps an answer of the network for later – when the generation it was asked in still holds – and lets go of
// what was kept longest ago.
async function keep(asked, address, answer) {
  if (await generation() !== asked) {
    return;
  }

  const read = await caches.open(READ + asked);
  await read.put(address, answer);
  if (await generation() !== asked) {
    // The state changed while it was written: its cache is not read any more, and goes.
    await caches.delete(READ + asked);
    return;
  }

  const kept = await read.keys();
  await Promise.all(kept.slice(0, Math.max(0, kept.length - MOST)).map(old => read.delete(old)));
}

// What was kept in the current generation for an address, or nothing.
async function kept(address) {
  return (await caches.open(READ + await generation())).match(address);
}

self.addEventListener('fetch', event => {
  const request = event.request;
  const address = new URL(request.url);
  if (address.origin !== self.location.origin) {
    return;
  }

  // A form of the preferences changes what the visitor sees – the reading position, the language, who is
  // signed in. A new generation begins before it is sent and again when it is answered: an answer that was
  // asked for in between was made for the state before.
  if (request.method !== 'GET') {
    if (address.pathname.startsWith('/preferences/')) {
      event.respondWith((async () => {
        await renew();
        try {
          return await fetch(request);
        } finally {
          await renew();
        }
      })());
    }

    return;
  }

  // A page: always from the network. The site says which page may be kept – a public one, for a visitor who is
  // not signed in. Only when the network fails the visitor gets what was kept, or the page that says so.
  if (request.mode === 'navigate') {
    const asked = generation();
    event.respondWith(
      fetch(request)
        .then(answer => {
          if (answer.ok && answer.headers.get('Dastan-Keep') === 'page') {
            event.waitUntil(asked.then(current => keep(current, request.url, answer.clone())));
          }

          return answer;
        })
        .catch(() => kept(request.url)
          .then(page => page ? marked(page, address.pathname) : caches.match('/offline.html'))));
    return;
  }

  // The files of the page for "no connection": from the network while there is one, so that they are never
  // older than the site.
  if (FILES.includes(address.pathname)) {
    event.respondWith(fetch(request).catch(() => caches.match(address.pathname)));
    return;
  }

  // What a kept page is drawn with – its style, its script, its font, the images of its collection: kept when
  // it was fetched, and given from what was kept only when the network fails. An image of a collection is kept
  // only when the site says so, as for a page; a photograph of a visitor is never kept, and neither is a video.
  const image = request.destination === 'image' && address.pathname.startsWith('/media/');
  const drawn = ['style', 'script', 'font'].includes(request.destination) || image;
  if (drawn) {
    const asked = generation();
    event.respondWith(
      fetch(request)
        .then(answer => {
          if (answer.ok && (!image || answer.headers.get('Dastan-Keep') === 'file')) {
            event.waitUntil(asked.then(current => keep(current, request.url, answer.clone())));
          }

          return answer;
        })
        .catch(() => kept(request.url).then(file => file || Response.error())));
  }

  // Anything else is not touched.
});
