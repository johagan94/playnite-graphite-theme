# Graphite design system

## Hierarchy
Keep game packaging and title dominant. Preserve the full proportional front including console bands. In Details let the title wrap, then wrap actions before truncating labels. Prefer the title to a missing logo. Reserve the wider column for readable text and move the metadata card across both columns when description and notes are absent.

## Surfaces and spacing
Use near-black #0C0D10 for the canvas, #121316 for cards and #191B20 for empty covers. Use Playnite's dynamic text and divider resources. Keep accent colour restrained. Do not encode a rating or error solely in colour. Use 14 DIP between cards and 22 × 19 DIP card padding. Header size is 38 DIP and the body uses 16 px with 1.48 line spacing. Preserve native keyboard focus, distinct hover states and tooltips.

## Interaction
The toolbar filter affects the current view. Reserve space for view commands and filters before sizing search. During a progress operation keep cancellation available. Search in the optional extension spans the local export or archive. Describe unavailable input separately from an empty match. Missing estimates use an em dash. In the completion browser a filled row indicates selection and a light two-pixel outline indicates keyboard focus. Put empty-result recovery in the vacant list area. Remove the restrictive filter before clearing a typed query. Use no decorative animation that delays navigation.

## Review
Check 1080 × 720 and 1420 × 900 window sizes, then a maximised display. Test keyboard reachability and narrow columns with translated labels. At higher DPI test on a matching display, since resizing alone cannot validate font rasterisation. Review bright, dark, square, tall, wide and missing covers.

References include [Helium](https://github.com/darklinkpower/Helium) and [Stardust](https://github.com/darklinkpower/Stardust) for integration choices and [Neon](https://github.com/XenorPLxx/Neon) for grid density. No reference-theme resources were imported.
