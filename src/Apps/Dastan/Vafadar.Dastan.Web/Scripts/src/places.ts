/**
 * The map of the places of a collection (D-114). The server draws every place as a numbered mark; where places
 * lie close together their marks covered each other and their numbers could not be read. Marks closer than a
 * finger can tell apart become one mark with their number; chosen, it makes the map larger around them, and the
 * marks keep their size on the screen as the map grows, so that they come apart. "The whole map" shows all of it
 * again. Without the script the map is as the server drew it, and the list under it says the same.
 *
 * The map is also given the height its shape takes on a wide screen, so that it stands in its frame without empty
 * ground above and below it.
 */
export function gatherPlaces(): void {
  for (const map of document.querySelectorAll<SVGSVGElement>('svg.places-map')) {
    new PlacesMap(map);
  }
}

// The room kept between two marks on the screen, and the size of a mark of several.
const room = 4, groupRadius = 14;

class PlacesMap {
  private readonly whole: [number, number, number, number];
  private shown: [number, number, number, number];
  private readonly marks: SVGAElement[];
  private readonly groups: SVGGElement;
  private readonly words: string;
  private readonly back: HTMLElement | null;

  constructor(private readonly map: SVGSVGElement) {
    const box = map.viewBox.baseVal;
    this.whole = [box.x, box.y, box.width, box.height];
    this.shown = [...this.whole];
    this.marks = [...map.querySelectorAll<SVGAElement>('a.map-mark')];
    this.words = map.closest<HTMLElement>('[data-places]')?.dataset['group'] ?? '{0}';
    this.back = map.closest('.stage')?.parentElement?.querySelector<HTMLElement>('[data-places-tools]') ?? null;
    this.groups = document.createElementNS('http://www.w3.org/2000/svg', 'g');
    this.groups.setAttribute('class', 'map-groups');
    map.append(this.groups);
    this.back?.querySelector('button')?.addEventListener('click', () => this.show(this.whole));
    this.fitHeight();
    this.draw();
    new ResizeObserver(() => this.draw()).observe(map);
  }

  // On a screen wide enough for the whole map, its frame is as high as the map is at that width.
  private fitHeight(): void {
    const frame = this.map.closest<HTMLElement>('.stage-frame');
    const stage = frame?.closest<HTMLElement>('.stage');
    if (!frame || !stage || frame.scrollWidth > frame.clientWidth + 1) {
      return;
    }

    const room = this.map.parentElement?.querySelector<SVGSVGElement>('svg.places-room');
    const least = room ? room.getBoundingClientRect().height : 0;
    const high = Math.max(frame.clientWidth * (this.whole[3] / this.whole[2]), least);
    if (high < frame.clientHeight) {
      stage.style.blockSize = 'auto';
      stage.style.minBlockSize = '0';
      frame.style.blockSize = `${Math.ceil(high)}px`;
    }
  }

  private show(box: [number, number, number, number]): void {
    this.shown = box;
    this.map.setAttribute('viewBox', box.join(' '));
    if (this.back) {
      this.back.hidden = box === this.whole;
    }

    this.draw();
  }

  private draw(): void {
    const larger = this.whole[2] / this.shown[2];
    // The marks keep their size on the screen: the map grows under them.
    for (const mark of this.marks) {
      mark.style.transform = larger > 1 ? `scale(${1 / larger})` : '';
      mark.removeAttribute('display');
    }

    // The degrees at the sides would grow with the map; on a larger map they are left out.
    for (const degrees of this.map.querySelectorAll<SVGTextElement>(':scope > g > text')) {
      degrees.style.display = larger > 1 ? 'none' : '';
    }

    this.groups.replaceChildren();
    const matrix = this.map.getScreenCTM();
    if (!matrix) {
      return;
    }

    // Where each mark stands on the screen, from the west to the east.
    const placed = this.marks
      .map(mark => {
        const box = (mark.querySelector('circle:not(.chart-hit)') ?? mark).getBoundingClientRect();
        return { mark, x: box.left + box.width / 2, y: box.top + box.height / 2, r: box.width / 2 };
      })
      .filter(item => item.x !== 0 || item.y !== 0);
    // Two marks that would touch become one, and again, until no two touch: a mark of several stands in the
    // middle of its places and may come near another.
    const together = placed.map(item => ({ x: item.x, y: item.y, r: item.r, members: [item] }));
    for (let merged = true; merged;) {
      merged = false;
      for (let i = 0; i < together.length && !merged; i++) {
        for (let j = i + 1; j < together.length && !merged; j++) {
          const [a, b] = [together[i]!, together[j]!];
          if (Math.hypot(a.x - b.x, a.y - b.y) < a.r + b.r + room) {
            a.members.push(...b.members);
            a.x = a.members.reduce((sum, member) => sum + member.x, 0) / a.members.length;
            a.y = a.members.reduce((sum, member) => sum + member.y, 0) / a.members.length;
            a.r = groupRadius;
            together.splice(j, 1);
            merged = true;
          }
        }
      }
    }

    const back = matrix.inverse();
    const number = new Intl.NumberFormat(document.documentElement.lang || undefined);
    for (const group of together.filter(group => group.members.length > 1)) {
      for (const member of group.members) {
        member.mark.setAttribute('display', 'none');
      }

      const point = new DOMPoint(group.x, group.y).matrixTransform(back);
      const radius = groupRadius / matrix.a;
      const count = number.format(group.members.length);
      const said = this.words.replace('{0}', count);
      const link = this.shape('a', { class: 'map-group', href: '#', role: 'button', 'aria-label': said }, this.groups);
      this.shape('title', {}, link).textContent = said;
      this.shape('circle', { class: 'chart-hit', cx: point.x, cy: point.y, r: 22 / matrix.a }, link);
      // Drawn as a stack – a mark behind the mark –, so that it is not read as the number of one place.
      this.shape('circle', { class: 'map-group-behind', cx: point.x + radius * 0.3, cy: point.y - radius * 0.3, r: radius }, link);
      this.shape('circle', { cx: point.x, cy: point.y, r: radius }, link);
      this.shape('text', { x: point.x, y: point.y + radius * 0.35, 'text-anchor': 'middle', 'font-size': radius }, link).textContent = count;
      link.addEventListener('click', event => {
        event.preventDefault();
        this.larger(point.x, point.y);
      });
    }
  }

  // Three times as large around a place, never so large that the map is less than a few marks across.
  private larger(x: number, y: number): void {
    const [left, top, width, height] = this.whole;
    const w = Math.max(this.shown[2] / 3, width / 27), h = w * (height / width);
    const at: [number, number, number, number] = [
      Math.min(Math.max(x - w / 2, left), left + width - w),
      Math.min(Math.max(y - h / 2, top), top + height - h),
      w,
      h,
    ];
    this.show(at);
    // The mark that was chosen is gone: the focus goes to the frame of the map, whose keys move it.
    this.map.closest<HTMLElement>('.stage-frame')?.focus();
  }

  private shape<K extends keyof SVGElementTagNameMap>(name: K, attributes: Record<string, string | number>, parent: Element): SVGElementTagNameMap[K] {
    const made = document.createElementNS('http://www.w3.org/2000/svg', name);
    for (const [key, value] of Object.entries(attributes)) {
      made.setAttribute(key, String(value));
    }

    parent.append(made);
    return made;
  }
}
