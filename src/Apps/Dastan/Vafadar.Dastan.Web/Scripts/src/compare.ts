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
