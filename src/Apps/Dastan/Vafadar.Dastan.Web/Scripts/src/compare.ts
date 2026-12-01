// The list of names to compare (D-093) can be long: every name of every collection that has a time. Where the
// page offers it, a word typed in the field narrows the list to the names that contain it – in their own name or in
// another name the visitor may see –, in every collection at once. Nothing is asked of the server and nothing is
// chosen or unchosen by narrowing: a ticked name that is out of sight stays ticked, and stays in the tray of what is
// chosen above the list. Without this script the whole list is there, and the tray shows what the address chose.

// Letters are compared without case and without the marks that change no letter: the Persian ی and ك, the Arabic
// ي and ك, and the zero-width joiners between the parts of a word.
function plain(text: string): string {
  return text
    .toLocaleLowerCase()
    .normalize('NFKD')
    .replace(/[̀-ͯ‌‍]/g, '')
    .replace(/ي/g, 'ی')
    .replace(/ك/g, 'ک');
}

/** Lets the visitor narrow the list of names of the page by a word, and keeps the tray of what is chosen. */
export function narrowNames(): void {
  for (const form of document.querySelectorAll<HTMLFormElement>('form[data-compare-pick]')) {
    keepTray(form);
    const row = form.querySelector<HTMLElement>('[data-compare-filter-row]');
    const field = form.querySelector<HTMLInputElement>('[data-compare-filter]');
    if (!row || !field) {
      continue;
    }

    row.hidden = false;
    const folds = [...form.querySelectorAll<HTMLDetailsElement>('details')];
    // Which collections were open before anything was typed: they are open again when the field is emptied.
    const wasOpen = new Map(folds.map(fold => [fold, fold.open]));
    field.addEventListener('input', () => {
      const word = plain(field.value.trim());
      for (const fold of folds) {
        let shown = 0;
        for (const group of fold.querySelectorAll<HTMLElement>('fieldset')) {
          let inGroup = 0;
          for (const option of group.querySelectorAll<HTMLElement>('[data-compare-option]')) {
            const words = `${option.textContent ?? ''} ${option.dataset['names'] ?? ''}`;
            const fits = word.length === 0 || plain(words).includes(word);
            option.hidden = !fits;
            inGroup += fits ? 1 : 0;
          }

          group.hidden = inGroup === 0;
          shown += inGroup;
        }

        fold.hidden = shown === 0;
        fold.open = word.length === 0 ? wasOpen.get(fold) ?? false : shown > 0;
      }
    });
  }
}

// The tray: every ticked name with its collection and a button that takes it out, how many are chosen of how many
// may be, and – when no more may be chosen – the other boxes held and the page's sentence that says why.
function keepTray(form: HTMLFormElement): void {
  const list = form.querySelector<HTMLElement>('[data-compare-chosen]');
  const count = form.querySelector<HTMLElement>('[data-compare-count]');
  const full = form.querySelector<HTMLElement>('[data-compare-full]');
  const most = Number(form.dataset['most'] ?? '0');
  if (!list || !count || !full || most <= 0) {
    return;
  }

  const boxes = [...form.querySelectorAll<HTMLInputElement>('input[type="checkbox"][name="pick"]')];
  const number = (value: number): string => value.toLocaleString(document.documentElement.lang);
  const show = (): void => {
    const ticked = boxes.filter(box => box.checked);
    list.replaceChildren(...ticked.map((box, index) => {
      const item = document.createElement('li');
      item.className = `lane-${(index % 6) + 1}`;
      const option = box.closest<HTMLElement>('[data-compare-option]');
      const label = form.querySelector<HTMLLabelElement>(`label[for="${CSS.escape(box.id)}"]`)?.textContent ?? box.value;
      const button = document.createElement('button');
      button.type = 'button';
      button.className = 'chip';
      button.textContent = `${label} – ${option?.dataset['of'] ?? ''} ×`;
      button.setAttribute('aria-label', `${label} – ${list.dataset['remove'] ?? ''}`);
      button.addEventListener('click', () => {
        box.checked = false;
        show();
        box.focus();
      });
      item.append(button);
      return item;
    }));
    count.textContent = (count.dataset['template'] ?? '{0} / {1}').replace('{0}', number(ticked.length)).replace('{1}', number(most));
    const reached = ticked.length >= most;
    full.hidden = !reached;
    for (const box of boxes) {
      box.disabled = reached && !box.checked;
    }
  };

  for (const box of boxes) {
    box.addEventListener('change', show);
  }

  show();
}

// The panel beside a chart of comparison (D-111). Without this script a bar or a callout of the chart is a link
// to the same chart with it chosen, and the server answers with the whole page. With it, the page asks the server
// for that same page and takes only its panel: the chart stays where it was scrolled to, and the address and Back
// work as they do without the script. The links of the page that keep the choice – a step of time, of the scale,
// a row of the table – are given the new choice; nothing else is changed and nothing is made up here.
const panelPlace = '#comparison-detail';

/** Lets a choice on a chart of comparison show its item in the panel beside the chart without leaving it. */
export function keepDetail(): void {
  const work = document.querySelector<HTMLElement>('[data-comparison-work]');
  if (!work) {
    return;
  }

  let shown = new URL(location.href).searchParams.get('item');
  work.addEventListener('click', event => {
    if (event.defaultPrevented || event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) {
      return;
    }

    const link = (event.target as Element | null)?.closest('a');
    const target = link ? addressOf(link) : null;
    if (!target || target.hash !== panelPlace || target.origin !== location.origin || target.pathname !== location.pathname) {
      return;
    }

    event.preventDefault();
    shown = target.searchParams.get('item');
    void choose(target, true);
  });

  // Back and Forward between two choices show the panel of the address they arrive at.
  window.addEventListener('popstate', () => {
    const arrived = new URL(location.href);
    const item = arrived.searchParams.get('item');
    if (item !== shown) {
      shown = item;
      void choose(arrived, false);
    }
  });
}

function addressOf(link: Element): URL | null {
  const written = link instanceof SVGAElement ? link.href.baseVal : (link as HTMLAnchorElement).href;
  try {
    return new URL(written, document.baseURI);
  } catch {
    return null;
  }
}

async function choose(target: URL, push: boolean): Promise<void> {
  const panel = document.querySelector<HTMLElement>('[data-comparison-detail]');
  let fresh: HTMLElement | null = null;
  try {
    const answer = await fetch(target.href, { headers: { Accept: 'text/html' } });
    if (answer.ok) {
      fresh = new DOMParser().parseFromString(await answer.text(), 'text/html').querySelector<HTMLElement>('[data-comparison-detail]');
    }
  } catch {
    fresh = null;
  }

  // What cannot be shown in place is shown as the page it is.
  if (!panel || !fresh) {
    location.href = target.href;
    return;
  }

  const placed = document.importNode(fresh, true);
  panel.replaceWith(placed);
  if (push) {
    history.pushState(null, '', target.href);
  }

  const item = target.searchParams.get('item');
  keepChoice(placed, item);
  markChosen(item);
  const heading = placed.querySelector<HTMLElement>('h2');
  heading?.focus({ preventScroll: true });
  const box = placed.getBoundingClientRect();
  if (box.top < 0 || box.top > window.innerHeight - 48) {
    placed.scrollIntoView({ block: 'nearest' });
  }
}

// The links of the page that lead to the same chart, other than to choose on it, keep what is chosen now.
function keepChoice(panel: HTMLElement, item: string | null): void {
  for (const link of document.querySelectorAll<Element>('main a[href]')) {
    if (panel.contains(link)) {
      continue;
    }

    const address = addressOf(link);
    if (!address || address.origin !== location.origin || address.pathname !== location.pathname || address.hash === panelPlace) {
      continue;
    }

    if (item) {
      address.searchParams.set('item', item);
    } else {
      address.searchParams.delete('item');
    }

    link.setAttribute('href', `${address.pathname}${address.search}${address.hash}`);
  }
}

// What is chosen is drawn as chosen, in the still chart and in the moving views.
function markChosen(item: string | null): void {
  for (const host of document.querySelectorAll<HTMLElement>('dastan-timeline')) {
    if (item) {
      host.dataset['selected'] = item;
    } else {
      delete host.dataset['selected'];
    }
  }

  for (const mark of document.querySelectorAll<Element>('[data-comparison-work] a[data-key]')) {
    const chosen = item !== null && (mark as HTMLElement | SVGElement).dataset['key'] === item;
    if (chosen) {
      mark.setAttribute('aria-current', 'true');
    } else {
      mark.removeAttribute('aria-current');
    }

    if (mark.classList.contains('tlv-mark')) {
      mark.classList.toggle('tlv-chosen', chosen);
    }
  }
}
