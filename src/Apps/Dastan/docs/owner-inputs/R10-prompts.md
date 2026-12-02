# R10 – Prompts for the ten wide-head pictures

The prompts that make the pictures described in [R10-wide-head-pictures.md](R10-wide-head-pictures.md), ready to be
given to a tool for images. Each prompt is complete on its own: copy it whole. They are written in English, which
such tools follow best. These ten are the first, as a sample; every other person keeps the ordinary head until a
picture of its own is made.

## Size and format – the same for all ten

| What | Value |
|---|---|
| Aspect | 21:9 (wide, like a film frame) |
| Size of the delivered file | at least 3,360 × 1,440 px; 5,040 × 2,160 px is better. A tool that makes less: make the largest it offers at 21:9, then enlarge with its own upscaler – never stretch |
| File | PNG or JPEG of the highest quality, sRGB, no frame, no border, no text, no signature, no watermark |
| Composition | The person in the **middle third**, the eyes a little above the middle of the height. The left and right thirds are calmer and darker: the name and the words of the page lie over them (on the right in Persian, on the left in English). Nothing important within 8% of the top and bottom edge – a phone shows a narrower part of the middle |
| Name of the file | `R10-<number>-<person>.png`, such as `R10-01-rostam.png`; put them in `.local/inbox/R10/` |

Settings by tool:

* **Midjourney** (v7): add at the end `--ar 21:9 --style raw --stylize 250 --v 7` and paste the negative words after
  `--no`. Upscale with "Upscale (Subtle)".
* **DALL·E / ChatGPT images**: ask for "a wide 21:9 image" in the first sentence; paste the negative words as "Avoid:
  …" at the end. If it offers only 16:9, take 16:9 – the head crops it – but keep the person in the middle.
* **Stable Diffusion / Flux**: width 2,688, height 1,152 (21:9), then a 2× upscale; the negative words in the
  negative prompt; CFG about 5, 30–40 steps.

Negative words, the same for all ten:

```
text, letters, calligraphy, watermark, signature, logo, frame, border, cartoon, anime, comic, 3d render look, plastic skin, video game, fantasy armour, horned helmet, European medieval knight, Arab keffiyeh, Ottoman turban, modern objects, extra fingers, deformed hands, extra limbs, gore, blood splatter, copy of an existing painting
```

Common to the look of all ten (already inside each prompt): cinematic, somewhat realistic – not a photograph of
actors and not a painting –, the light of a film, depth of field, a lens of about 50 mm, real textures of cloth,
metal, skin, fur and feathers; the dress, arms and landscapes of the Persian epic, inspired by Sasanian and Persian
miniature motifs but not in the flat style of a miniature; epic for the heroes, mythic for the Simorgh.

## The ten prompts

### 1 – Rostam (`R10-01-rostam.png`)

```
A wide 21:9 cinematic epic film still of Rostam, the legendary champion of the Persian Shahnameh. A towering, broad-shouldered warrior in his prime, black beard and long dark hair, stern noble face, standing full length in the middle third of the frame, looking slightly past the camera. He wears his famous leopard-skin coat (babr-e bayan) over Sasanian lamellar mail, a helmet with a short plume held under one arm, a coiled lasso on his belt, and rests a heavy mace with the head of an ox (gorz-e gavsar) on his shoulder. Behind him, close at his shoulder, his horse Rakhsh – a powerful stallion with a rose-red coat dappled with pale spots, ornate Persian bridle and saddle cloth – rears up with flying mane. Setting: the vast plains and jagged mountains of Sistan at dusk, golden-orange backlight, dust in the air catching the low sun, a few clouds lit from below. Semi-realistic, epic, the lighting of a historical film, shallow depth of field, 50 mm lens, rich textures of fur, metal and leather, warm earth tones with deep shadows. The left and right thirds of the frame are darker and calmer – open sky and plain – with no important detail near the edges.
```

### 2 – Bahram Gur (`R10-02-bahram-gur.png`)

```
A wide 21:9 cinematic film still of Bahram Gur, the Sasanian king and legendary hunter of the Persian Shahnameh. A young, athletic king in his twenties, short dark beard, confident smile, a slim Sasanian crown with a crescent and ribbons streaming in the wind, wearing a richly embroidered riding coat in deep red and gold. He rides a tall camel in full gallop in the middle third of the frame, drawing a long composite bow at full stretch. Seated behind him on the same camel, the harpist Azadeh in flowing silk with a small angular harp, watching the shot. In the far distance a wild onager (gur) runs across the plain. Setting: a wide desert hunting ground at early morning, low golden sun, long shadows, fine sand blowing, pale hills on the horizon. Semi-realistic, cinematic, the motion and energy of a hunting scene, 50 mm lens, warm light with a cool sky, detailed textiles and harness inspired by Sasanian silver plates of royal hunts. The left and right thirds of the frame are calmer – open desert and sky – darker towards the edges.
```

### 3 – Zal (`R10-03-zal.png`)

```
A wide 21:9 cinematic mythic film still of Zal, the white-haired prince of the Persian Shahnameh. A young man of about twenty, handsome and calm, with long snow-white hair falling to his shoulders and a short white beard, dark wise eyes, wearing a prince's long coat of deep blue with gold embroidery and a sword at his side, standing on a rocky ledge high on Mount Alborz in the middle third of the frame, one hand on his chest holding a single glowing feather. Behind him and above him rises the Simorgh, an immense mythical bird with wings raised wide like a protecting canopy, feathers of emerald, turquoise, gold and flame-orange, a long peacock-like tail, a noble head with a crest – sheltering him. Setting: the peaks of Alborz above a sea of clouds, early dawn light breaking through, mist below. Semi-realistic and mythic, epic and tender at once, cinematic volumetric light, 50 mm lens, detailed textures of feathers and cloth. The left and right thirds of the frame are darker – cloud and shadowed rock – calmer than the middle.
```

### 4 – The Simorgh (`R10-04-simorgh.png`)

```
A wide 21:9 cinematic mythic image of the Simorgh, the immense wise bird of the Persian Shahnameh, in flight above the summit of Mount Alborz. The bird fills the middle of the frame, its vast wings spread from edge to edge, feathers of emerald, turquoise, deep blue, gold and flame-orange shading into one another, a long trailing peacock-like tail, a noble crested head with an intelligent, gentle eye turned toward the viewer. Below, her great nest woven of whole trees and branches rests on the highest peak; far below, mountains and a sea of clouds. Rays of golden light break through the clouds behind her, and a few loose feathers drift and glow. Mythic, majestic and serene, not a real bird species, semi-realistic rendering of feathers and light, cinematic volumetric light, deep atmosphere. The wing tips at the far left and right fade into darker cloud, so the outer thirds stay calmer and darker than the centre.
```

### 5 – Siavash (`R10-05-siavash.png`)

```
A wide 21:9 cinematic epic film still of Siavash, the pure prince of the Persian Shahnameh, passing through the ordeal of fire. A young prince of about twenty, beautiful and serene, short dark beard, wearing a flowing white garment and a gold helmet with a small plume, riding his black horse Shabrang straight toward the camera out of a towering wall of fire, in the middle third of the frame. He and the horse are unharmed: his face is calm, the white cloth glows in the firelight. Flames rise high on both sides like a corridor, sparks and smoke swirling, heat haze. Far in the background, small in the smoke, the royal pavilion and a crowd watching. Semi-realistic, epic, cinematic, strong orange firelight against deep shadows, 50 mm lens, motion in the horse's mane and the sparks. The left and right thirds are dark smoke and dim fire, calmer than the bright centre.
```

### 6 – Kay Kavus (`R10-06-kay-kavus.png`)

```
A wide 21:9 cinematic mythic film still of Kay Kavus, the proud and rash king of the Persian Shahnameh, in his flight toward the heavens. An imperious king in his fifties with a long dark beard streaked with grey, a tall jewelled Kayanian crown, royal robes of crimson and gold, sits on an ornate golden throne carried through the sky by four great eagles tied to its corners, straining upward toward spears with meat fixed above them, in the middle third of the frame. The king leans forward, one arm raised, his face a mixture of pride and folly. Far below, the land of Iran with rivers and mountains, tiny in the haze. Clouds around, the light of late afternoon, a hint of a storm gathering. Semi-realistic, mythic, epic, cinematic aerial perspective, 50 mm lens, detailed feathers of the eagles and metalwork of the throne. The left and right thirds are open sky and cloud, darker toward the edges.
```

### 7 – Bizhan (`R10-07-bizhan.png`)

```
A wide 21:9 cinematic epic film still of Bizhan, the young hero of the Persian Shahnameh, fighting the wild boars of the forest of Irman. A young warrior of about twenty, lean and fearless, short dark beard, wearing a light mail shirt under a green hunting coat, a small round helmet, a short sword in one hand and a dagger in the other, standing firm in the middle third of the frame as a giant wild boar with long tusks charges him through the undergrowth. Setting: a dense ancient forest of oak and plane trees, morning mist between the trunks, shafts of light through the leaves, ferns and broken branches, the earth churned up. Semi-realistic, cinematic, tense and energetic, 50 mm lens, shallow depth of field, rich textures of bristles, leather and wet leaves, cool green light with warm sunbeams. The left and right thirds are darker forest in mist, calmer than the centre.
```

### 8 – Kay Khosrow (`R10-08-kay-khosrow.png`)

```
A wide 21:9 cinematic epic film still of Kay Khosrow, the just and wise king of the Persian Shahnameh. A king in his thirties, calm and luminous, short dark beard, wearing a tall Kayanian crown and a long royal robe of white and gold under a dark blue cloak, standing in the middle third of the frame on a terrace, holding with both hands the cup in which the whole world is seen (jam-e jam): a shallow golden cup whose surface glows softly and shows faint stars and lands, its light rising onto his face. Behind him, the snowy mountains to which he will one day walk away, and a royal banner with the Kaviani standard moving in the wind. Twilight, deep blue sky, the first stars. Semi-realistic, cinematic, solemn and mystical, 50 mm lens, warm light from the cup against the cool evening, fine textures of silk, gold and snow. The left and right thirds are darker mountains and sky, calmer than the centre.
```

### 9 – Esfandiar (`R10-09-esfandiar.png`)

```
A wide 21:9 cinematic epic film still of Esfandiar, the invulnerable prince of the Persian Shahnameh. A proud prince in his late twenties, strong and handsome, short dark beard, intense eyes, wearing gleaming bronze-coloured Sasanian armour with lamellar plates and a crested helmet, a long cloak of deep red, holding a composite bow, standing in the middle third of the frame on a desert road at sunset. In the foreground, slightly out of focus and half in shadow, a single branch of tamarisk – a quiet foreshadowing of his fate. Behind him, the road leads toward distant mountains under a dramatic sky, warm gold light on his armour. Semi-realistic, epic and tragic, cinematic, 50 mm lens, shallow depth of field, detailed metalwork and cloth. The left and right thirds are darker desert and sky, calmer than the centre.
```

### 10 – Bozorgmehr (`R10-10-bozorgmehr.png`)

```
A wide 21:9 cinematic film still of Bozorgmehr, the wise vizier of King Anushirvan in the Persian Shahnameh, solving the riddle of chess. An elderly sage in his sixties with a long white beard, thoughtful kind eyes and a high scholar's cap, wearing a layered robe of deep blue and ochre, seated at a low carved wooden table in the middle third of the frame, holding one ivory chess piece and studying an Indian chess board of ivory and ebony laid before him, the pieces arranged in their first position. Warm light from an oil lamp falls on his face and hands. Behind him in the half-dark, the envoy of the king of India in rich silks and a few courtiers watching, under the arches of a Sasanian palace hall with carved stucco. Semi-realistic, cinematic, quiet and intelligent, 50 mm lens, chiaroscuro lamp light, detailed textures of wood, ivory and silk. The left and right thirds fall into the darkness of the hall, calmer than the lit centre.
```

## When the pictures are made

Put them in `.local/inbox/R10/` and say so in the chat. They are taken in through `MediaIntake` as Dastan's own
pictures (`original_project_content`), described in English and Persian after looking at each, given to their persons
as `picture` and wide head in place of the museum paintings of D-116, and published as the next revision. A picture
that does not fit – a face too close to an edge, text in the picture, a wrong costume – is named back with what to
change in its prompt.
