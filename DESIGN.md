# White Room design system

## Direction

**Mode: Operate.** White Room is an annotated practice workbook: a quiet place to choose a reasoning exercise, work through it, and review what happened. The user approved this direction and its comp-first path on 2026-12-07. North-star comp: `.impeccable/mocks/decision/pick-workbook.png`.

Keep the workbook as a visual system across every view. Use an open sheet, a clear margin, ruled divisions, and editorial type. Avoid literal exam pages, grades, rankings, and visual pressure. The practice audience remains open; do not imply a particular age, job, or exam goal.

## Product experience

- Make the next practice action easy to find. Keep the four established categories and three existing session modes explicit.
- Treat each session as a short sequence: setup, prompt, response, feedback, and review. Keep status visible as the sequence changes.
- Keep history and optional conditioning information available in readable ledgers.
- Show scores only as observations from this practice set. Do not imply intelligence, clinical, or population-level measurement.
- Explain local guest storage and signed-in account sync accurately. Camera use stays opt-in and local to the tab.

## Visual system

### Palette

| Token | Value | Use |
|---|---|---|
| `--ground` | `#F4F0E7` | App background |
| `--paper` | `#FFFDF7` | Reading surface |
| `--ink` | `#17241F` | Main text |
| `--muted` | `#53625B` | Supporting text |
| `--quiet` | `#606B63` | Secondary labels |
| `--line` | `#D8D2C5` | Ruled divisions |
| `--line-dark` | `#AAA496` | Strong rules and control borders |
| `--accent` | `#174B3C` | Primary action and active marker |
| `--accent-soft` | `#E3E9DF` | Selected control background |
| `--warning` | `#8A392E` | Destructive or error state |

Use the deep green accent for actions and one active marker. Keep the warm paper surfaces dominant. Avoid gradients, blur, glow, ornamental blobs, and shadows as decoration.

### Typography

- Display and page headings: `Iowan Old Style`, `Palatino Linotype`, `Georgia`, serif.
- Interface, body, and controls: `Aptos`, `Segoe UI`, system sans-serif.
- Establish hierarchy with size, weight, line length, and spacing. Body copy uses the system interface font and starts at 15px; labels use the muted text palette.
- Use sentence case. Reserve compact monospace labels for category numbers and data values.

### Layout and components

- Use a consistent 4, 8, 12, 16, 24, 32, 48, and 64px spacing scale.
- Desktop: a stable navigation index beside one flexible reading sheet; cap main reading width around 76rem.
- Mobile: keep navigation labels visible, give controls at least 44px targets, and reflow tables or provide a clear horizontal scroll affordance.
- Prefer ruled lists, tables, and open page sections over repeated cards. Do not nest panels.
- Forms use persistent labels, clear validation, visible focus, and direct status feedback.
- Charts remain secondary to session history and include text equivalents. Empty data states explain how to create useful data.

### Interaction and motion

- Use quick color and border changes for hover and pressed states. Avoid layout shifts, parallax, and continuous motion.
- Keep question progression and save state visible. Make destructive actions explicit before clearing data.
- Respect `prefers-reduced-motion`; every flow works without animation.

## Accessibility and integrity

Target WCAG 2.2 AA: strong text contrast, visible keyboard focus, semantic headings and tables, named controls, keyboard operation, screen-reader status updates, readable chart alternatives, and responsive reflow without unintended horizontal overflow.

Keep the established categories, modes, authentication, local storage, account sync, session history, conditioning log, password reset, data clearing, and camera consent behavior. Preserve the exact limits: scores describe this practice set; the app is not a clinical assessment; camera frames are not recorded, uploaded, or analyzed.
