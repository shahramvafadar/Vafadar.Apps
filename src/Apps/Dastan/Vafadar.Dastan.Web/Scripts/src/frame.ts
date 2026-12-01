// The frame of every page (step 20.5, ADR 0024; D-109). The controls of the head – the language and appearance,
// the private space and, on a phone, the menu of the ways – are "details" and work without this: they open and
// close when they are pressed. With the script they also close when the visitor presses elsewhere or the Escape
// key – as a menu does –, the Escape key gives the focus back to the control, and opening one closes the others.
export function closeSettingsWhenLeft(): void {
  const menus = [...document.querySelectorAll<HTMLDetailsElement>('details.site-settings, details.site-space, details.site-menu')];
  if (menus.length === 0) {
    return;
  }

  document.addEventListener('pointerdown', (event) => {
    for (const menu of menus) {
      // The dimmed page behind the drawer belongs to the menu in the tree but is "elsewhere" to the visitor.
      const inside = event.target instanceof Node && menu.contains(event.target) && event.target !== menu;
      if (menu.open && !inside) {
        menu.open = false;
      }
    }
  });

  for (const menu of menus) {
    menu.addEventListener('toggle', () => {
      if (menu.open) {
        for (const other of menus) {
          if (other !== menu) {
            other.open = false;
          }
        }
      }
    });

    menu.addEventListener('keydown', (event) => {
      if (event.key === 'Escape' && menu.open) {
        menu.open = false;
        menu.querySelector<HTMLElement>('summary')?.focus();
      }
    });
  }
}
