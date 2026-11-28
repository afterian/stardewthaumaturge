# Stardew Thaumaturge: The Wizard's Stillroom
Status: **V01 art direction, for Ken's review. Not production art.** Based on design plan v4 and the existing working art brief. No production list changes or feature implementation in this pass.

## The look
An old apothecary in the Wizard's tower: walnut shelves, beeswax candles, worn brass, blue-slate river stone, pale cloth and paper, sea-green glass. Objects should look hand-made, repairable and worth displaying. Keep machinery visually simple: no boilers, clockwork trim, pipes, neon, or grim lab styling. One tiny bit of warmth and personality beats elaborate geometry.

## Pixel and light rules
- Design every read at 1×; inspect at Stardew's nearest-neighbor 4×. Use chunky masses and one dark colored outline, not pure black. Break the outline only where a lit top edge genuinely needs it. Keep to 3–4 values per material and a single upper-left light direction. Avoid fine dithering, blur, gradients and specular noise.
- Walnut uses burgundy-brown shadows and honey edge wear. Brass is matte amber, one worn gold edge at most. Slate is blue-green midtone with a warm gray plane. Glass uses dark sage edge, clear interior and one interrupted two-pixel reflection. Parchment uses oat and cocoa ink, not white.
- Suggested backbone palette: ink #3A2B32; walnut #85513E / #C78853; aged brass #B3844E / #E5BB74; slate #5C6673 / #87928C / #B2BBA2; glass #6F938A / #D4E9CE; parchment #F4DFAA. Treat these as starting ramps, not a global palette lock before review.
- Magic is a small near-white core, two colored steps, and a few hard motes or broken strokes. At rest, glass and brass never look brighter than magic. Show active state through a shape/pose change first. Keep ritual transfer cues brief and legible on a wood floor or in grass. Asset strips must have crisp transparent edges; optional ambient bloom belongs to a separate game effect, not baked into the sprite.

## Essence grammar
| Essence | Three-step ramp | Symbol; don't rely on color alone |
| --- | --- | --- |
| Air | #D9AD62 / #F2CD7E / #FFF1BA | Three unequal breeze strokes, horizontally oriented |
| Water | #397C91 / #6AAFC5 / #B7E7E6 | One chunky teardrop with round base |
| Fire | #A85049 / #D47056 / #F7A574 | Forked rising flame, pointed side tongues |
| Earth | #516A4C / #86A26B / #C9D693 | Two leaves on upright stem |
| Light | #C6A376 / #F4DF9E / #FFF9E2 | Four-point spark, not a circle |
| Shadow | #60476E / #9573A0 / #D8ACD6 | Open crescent, not a dark version of Light |

Air is noticeably more saturated and darker than Light, with an entirely different shape. Water and Fire have different shoulders and tips. Use dark silhouette marks on little paper tags; retain the same symbols on the Almanac, focus UI and nearby jar indicators. Test the marks monochrome at actual size.

## Five concept anchors
1. **Jar family is the hero.** The Essence Jar is squat and collectible: cork cap with one brass band, hanging cream sign and horizontal liquid level visible from across a room. Rendering stack: back glass, neutral tintable contents, front highlights, lid and tag. Empty glass must be clearly empty; visible height wins over surface shimmer. The Wellspring Jar is a taller bell with a dark carved walnut/slate base, a visibly floating spiral and empty floor. Never give the bell jar a liquid fill line.
2. **Junimo exosuit.** One open, front-facing cockpit. The Junimo is the face; the suit has none. Two sturdy feet, jointed little arms and wood/straw lashings. Let the straw, elderwood and stone materials change but keep the same large hole for the driver and a readable top edge for job hats. At 16×24, prioritize face + foot silhouettes over tiny hinges.
3. **Wellspring.** An off-center broken whorl with three motes, not a glowing rock. Small/medium/large share a shape; variants change orbit and silhouette. Radiant has a little star, Gloom a folded veil, Flickering discontinuous edges, Murky slow dusty flecks, and Hungry a chomp that reads charming, not monstrous.
4. **Ritual family.** A low square slate altar, recessed chalk ring, four stone pedestals on the corners of the 5×5 tile area. Keep pedestal tops visually empty for ingredients. Difference between idle, ready and active: still chalk → four corners pick up light → sparse visible essence and lift. Wood furnishings, candles, plants and a rug make a home, not a symmetric arena. Shelving in the concept is decorative styling, not a new mechanics promise.
5. **Wand tiers.** Shared bottom-left grip and up-right aim in 16×16: crooked twig with small leaf, straight dark Elderwood with a brass ferrule, pale forked Moonwood crescent, unmistakable star head and darker wrapped grip on the Starmetal Staff. Silhouette should convey tier in grayscale.

## What to approve
Judgment calls: warm wizard's stillroom versus a more celestial look; keep both jars in the same recognizable family; check that the open suit reads as Junimo-driven. Once approved, lock colors and shapes, then draw **one real 16×32 Essence Jar** with an eight-level fill and **one six-icon strip** as the first production tests. Compare to furniture in game before expanding into the full asset batches. Existing art-list order and the no-placeholder rule remain unchanged.

Concept / native-size art review lives in `artwork/review/stillroom-v01/`. The native mock-up is original artwork, not an in-game screen or a package of vanilla sprites.

