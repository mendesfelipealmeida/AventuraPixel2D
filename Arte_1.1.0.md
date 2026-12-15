# Origem da arte da revisão 1.1.0

A revisão usou as capturas das três fases no backup integral da versão 1.0.0 para comparar a composição, os volumes e o contraste. As imagens de referência com autoria ou autorização sem documentação ficaram no backup. A Floresta foi redesenhada com troncos, copas densas, samambaias, quedas d'água e luz filtrada. A Caverna ganhou camadas de rocha, água e cristais iluminados. A Fortaleza recebeu silhuetas arquitetônicas, fumaça e reflexos da lava.

| Recursos | Origem e preparação |
| --- | --- |
| `Assets/Sprites/Backgrounds/Floresta_Background.png`, `Caverna_Background.png` e `Assets/Sprites/Fortaleza/Fortaleza_Vulcoes.png` | Fundos gerados para o projeto com ImageGen integrado ao ChatGPT (OpenAI). Mantêm os GUIDs e usam o efeito de parallax da campanha. |
| `Assets/Sprites/Fox/Frames` e `Assets/Sprites/Luna/Frames` | Dois desenhos-base originais gerados com ImageGen. Recorte por alfa e enquadramento no pivô dos pés. Poses de caminhada, corrida, pulo e escalada adaptadas por deformação de pixels e desenho de membros. |
| `Assets/Sprites/Tilesets/Forest` | Imagens produzidas para o jogo. Base de grama, tocos e vegetação gerados com ImageGen e adaptados ao tamanho das texturas. Demais variações, pedras e detalhes tratados proceduralmente. |
| `Assets/Sprites/Tilesets/Cave` | Geodo e cristais produzidos com ImageGen, com recortes e variações. Os sprites preservam as dimensões usadas pelas cenas. |
| `Assets/Sprites/Fortaleza/Pedra_Vulcanica.png` | Textura procedural com rochas, contornos e luz da lava. |
| Moedas, portais, lava, áudio e arte dos inimigos da Fortaleza | Recursos originais produzidos nas etapas anteriores e reaproveitados. |

Os pacotes Unity conservam as respectivas licenças distribuídas com o projeto. Esta documentação registra a origem dos recursos e não atribui licenças a imagens antigas sem identificação.

## Prompts de geração

As imagens acima foram produzidas no modo integrado do ImageGen.

### Floresta

> An immersive, mature 16-bit pixel art background for original Unity side scrolling game Aventura Pixel 2D. Enchanted old growth forest, multiple fully developed canopy layers spanning all the way across, large gnarled trunks with roots and creeping vines, dense rich fern understory and a deep mossy stream, distant waterfall glimpsed through trees, wet moss and clusters of small purple flowers, quiet god rays filtered through foliage, gold fireflies. Dominantly a forest interior, very little sky. Emerald, teal shadows and pale warm jade light. A thinner darker foliage band along the bottom and calm middle tones for readable gameplay. Premium hand placed pixel clusters. Landscape approximately 16:9. Single full bleed continuous background, straight-on side view, no characters, letters, paths shaped like game platforms, symmetrical framing, UI or borders.

### Caverna

> A full-bleed 16-bit pixel art side-scrolling game background for original game Aventura Pixel 2D, wide ~16:9. Crystal cavern viewed straight on, vast geological chambers of violet slate, intricately textured stalactites and shelves far away, deep subterranean pool, waterfalls from fractures, layered silhouettes, small turquoise and purple geodes glowing softly with reflected light on damp rock, charcoal indigo midground for readability. Rich deliberate pixel clusters, depth and restrained bloom. Crystal clusters grow amid the rock especially away from the central gameplay band. No characters, readable marks, typography, borders, UI, or horizontal ledges resembling playable platforms.

### Fortaleza

> A full-bleed wide 16:9 premium pixel art side scrolling game background for original Aventura Pixel 2D. Fire fortress in a volcanic canyon, distant layered peaks almost hidden by copper smoke, ruined basalt keep with individual towers, dark magma falls and sparse lava glow in bedrock, foreground silhouettes of hewn ruins and heat-lit obsidian, atmospheric separation, intricately clustered pixel texture, rich warm reflected lighting but mid-dark background for gameplay silhouettes. Ember red amber, dark aubergine and soot. Single unbroken straight-on panoramic scene, no characters, interface, words, border or obvious playable platforms.

### Fox

> Create a single transparent-background game sprite of Fox, an original cute orange bipedal red fox explorer with large triangular ears, white muzzle and chest, a large bushy orange tail with ivory tip, royal blue fabric scarf, dark teal tunic and leather adventurer boots with cuffs. Side profile facing RIGHT, relaxed idle pose, feet at same ground plane, no props. Small expressive eye and layered clusters of fur, warm orange and rim lighting. Premium hand-pixelled 32-bit platformer art like a carefully shaded 60-pixel tall sprite enlarged with crisp square pixel clusters, no antialiasing, outline contrast suitable for leafy forest. Center the full character on square canvas with generous transparent padding, no ground or text, exactly one character silhouette, do not reproduce any existing game character.

### Luna

> Create a single transparent-background game sprite of Luna, an original young gray and silver bipedal animal adventurer with a short wolf-like muzzle and triangular ears, expressive teal eye, sea-green scarf, jade hood pushed back and simple green travel jacket with leather belt, charcoal trousers and silver-gray bushy tail. Side profile facing RIGHT, relaxed idle pose, boots aligned to the same ground plane, no props. Rich facial detail and layered fur shading. Premium hand-pixelled 32-bit platformer art with a carefully shaded 60-pixel tall sprite enlarged with crisp square pixel clusters, no antialiasing, outline contrast for fantasy caves. Center the full character on square canvas with generous transparent padding, no ground glow or text, exactly one character silhouette, original character.

### Gramado

> One isolated 2D side-view platform sprite for an original 16-bit pixel art enchanted forest platformer. Very wide shape (about 3:1), made of chunky uneven shaded warm brown soil stones with a bright leafy moss and grass lip. A crisp flat and continuous horizontal top surface with only tiny grass tips above it to match a physical box collider. Organic dangling moss and roots, small groups of leaves in front of soil, deep contour accents, elaborate hand-dithered light and shadow, vibrant warm sunlight on emerald greenery. Side elevation only, no perspective, no extra objects or floating debris, no letters or watermarks. Exactly one solid long slab on truly transparent background with generous padding.

### Geodo

> One isolated 2D side-view platform sprite for an original 16-bit pixel art crystal cave platformer. Extra wide (about 3:1) side elevation, coherent slab of deeply violet individual rocks and polished teal glowing crystal ground lip, visible tiny turquoise and purple facets embedded within the face, some angular mineral teeth along the lower edge. Flat continuous horizontal top surface, no large crystals rising above the top, no perspective, no geometric repetitions, crisp pixel clusters with rich layered shadows and detailed face. Exactly one distinct sprite, true transparent background, generous padding, no words, borders, glow outside silhouette or floating debris.

### Toco

> One isolated detailed wide tree-stump obstacle sprite for an original enchanted forest 32-bit pixel art platform game, frontal side elevation with a slight view of the top, golden concentric growth rings, dark copper bark with cracks and warm highlights, exposed roots, emerald moss, tiny ferns and leafy shoots at base. Compact and squat, with flat anchored bottom and generous transparent margins. Deliberate hand-pixeled clusters, rich shading and contrasting outlines, no significant floating pieces, no background, one single obstacle, no text.

### Vegetacao

> Single isolated transparent lush forest floor plant cluster for a rich 16-bit enchanted forest platform game: a layered clump of emerald fern fronds unfurling on both sides, small broad leaves, mossy dark stones and tiny lilac flowers at base. Delicate vein highlights, overlapping dense leaves, premium handmade pixel art with well-defined clusters and strong contrast. Medium-wide silhouette, organic, no ground tile, no spread shadows or floating pixels, no border or texts, generous transparent padding.

### Cristais

> Single isolated transparent striking cluster of three violet and luminous blue crystals rooted in a dark small patch of slate for a premium 16-bit cave platformer. Chunky pixel art, gem facets with precise geometric highlights, high contrast electric cyan and violet, detailed dark supports. Slightly wider than tall. No people, text, detached specks, overlays, background or enclosing box. Subject centered with generous actual alpha margins.

## Padronização dos sprites e materiais

A última revisão comparou as três fases com as capturas da versão 1.0.0. Os fundos e as plataformas naturais da revisão anterior foram mantidos na Floresta e na Caverna. Os fundos receberam uma graduação no renderer para que personagens, inimigos, plataformas e escadas apareçam com mais contraste.

- **Fox e Luna.** Novas folhas geradas com ImageGen, usando como referência de identidade os desenhos originais da etapa anterior. As animações foram recortadas por transparência com o mesmo pivô dos pés e escala coerente entre as poses. Os arquivos finais ficam em `Assets/Sprites/Fox/Frames` e `Assets/Sprites/Luna/Frames`.
- **Slimes, besouro e escorpiões.** Folhas originais geradas com ImageGen, recortadas e adaptadas para as paletas da Floresta, da Caverna e da Fortaleza. Os 102 quadros dos inimigos ficam em `Assets/Sprites/Enemies/Frames`. O recorte respeitou a orientação dos novos desenhos e preservou os vínculos e durações configurados nos clipes.
- **Fortaleza.** As superfícies de basalto e lava foram geradas com ImageGen. As texturas passaram a 160 × 160 e 128 × 128 pixels, respectivamente, com o mesmo tamanho em unidades Unity. Os colliders e os perigos existentes foram preservados.
- **Consistência.** O pipeline preservou a transparência, o filtro Point e os GUIDs. Os sprites anteriores com origem sem documentação permaneceram apenas no backup.

### Prompts desta etapa gráfica

As folhas e texturas desta seção foram geradas no modo integrado do ImageGen (OpenAI).

### Fox

> Original production sprite sheet for a premium 32-bit pixel art Unity platformer, genuine transparent background. Fox is a biped orange fox adventurer with large ears, blue scarf, teal tunic, leather boots and a bushy white-tipped tail. STRICT 4 columns x 5 rows of exactly 20 separated centered silhouettes, same head size and body proportions throughout, even cell spacing with wide blank alpha gutters, visibly consistent footline per row. Each figure side-on facing RIGHT. Row 1: four quiet breathing idle poses. Row 2: four distinct heel-to-toe walking key poses. Row 3: four dynamic running key poses with knees and back leg extending, scarf trails. Row 4: four jumping poses with knees tucked, lift, apex and descent. Row 5: four side-back climbing poses with clear alternating raised hands and boots, invisible ladder. Each cell polished hand-placed pixel clusters, strong dark clean 1-pixel silhouette contour, palette ramps for fur and garments, full ears and tail kept in each cell. No props, shadows, sparkles, letters, guides, decorations, gradients or border. Use approximately 64 pixels tall per figure, intentionally crisp pixel art.

### Luna

> Original production sprite sheet for a premium 32-bit pixel art Unity platformer, genuine transparent background. Luna is a biped silver-gray wolf adventurer with long tufted ears, jade-green travel jacket, teal scarf, dark boots and a gray tail. STRICT 4 columns x 5 rows of exactly 20 centered full sharply separated silhouettes in uniform cells, consistent size and proportion, generous empty alpha gutters. Each side-on figure facing RIGHT. Row 1: four calm breathing idle key poses. Row 2: four distinct walking key poses. Row 3: four extended running stride poses. Row 4: four jumping key poses from lift to tucked knees and descent. Row 5: four side-back climbing poses with alternating hands reaching upward and raised boots on an invisible ladder. Hand-placed 64-pixel high character style with nuanced slate fur, jade and cream fabric craft, darkest outline for visibility. Same armor and colors in every pose, no weapons, props, shadows, text, guide marks or border.

### Slimes

> Original premium 16-bit pixel-art adversary sprite atlas for a platform game on true transparent background. Same clearly recognizable jelly slime in each cell, a squishy translucent rounded purple/amber jelly with huge bright cream eyes, dark navy contour and sharp glossy highlights, tiny internal bubbles, no crystals sticking out. STRICT 4 columns x 3 rows, 12 distinct sprites, ample singular transparent gaps, proportionally same width each cell. Faces RIGHT. Row 1 alternates four squash/stretch idle bounces; row 2 four locomotion poses with body leaning forward then springing; row 3 two exaggerated recoil poses and two falling flattened poses still in single silhouette. Well-clustered luminous dithering and contrast, videogame sprite at about 50x40 pixels, no typography, shadows, frames, guides, background or tiny detached details.

### Besouro

> Original premium pixel-art adversary atlas on genuinely transparent background, a recognizable stag beetle for a forest platform game. Side profile faces RIGHT, iridescent green-gold armored oval carapace, mandibles and visible bronze segmented legs, animated pale large eyes, no wings or humanoid features. Exact 4 columns x 3 rows of 12 centered sprites separated by wide alpha gutters. Row 1 four small idle antenna movements. Row 2 four distinct six-legged walking phases with alternate legs contacting ground. Row 3 two recoil poses followed by two flattened/rolled over defeat poses. Consistent scale, same strong dark silhouette in each frame, refined retro 32-bit clusters and bright contour highlights against foliage. No text, labels, under-shadow or mechanical features.

### Escorpiões

> Original premium pixel art sprite atlas for a platform game with true transparency. The same clearly identifiable scorpion throughout, side profile facing RIGHT with two recognizable front pincers, a segmented curved overhead tail with stinger, six visible feet, armor of plum highlights and bright coral-orange details, big high-contrast eyes. Exactly 4 columns x 3 rows, 12 full sprites separated by ample blank alpha gutters, no dropped limbs. Row 1 four resting tail/idle phases; row 2 four physically distinct walking phases with alternating legs; row 3 two recoil poses followed by two visibly collapsed defeat poses. 56-pixel tall polished 32-bit sprite style, crisply defined darkest navy silhouette and selective rich palette, not like a crystal obstacle. No extra object, outlines outside the sprite, shadows, guides or any words.

### Basalto

> One isolated richly textured original 32-bit pixel-art side-view platform for a lava fortress. Extremely wide slab of volcanic masonry and basalt cobbles with dark violet charcoal facets, uneven individual stones, dark mortar, occasional orange emissive hairline cracks and a distinct flat lip of warm copper-lit stone along the top for instant player readability. Single consolidated broad horizontal clear silhouette, four times wider than tall, straightforward side elevation and no perspective. Purposeful pixel clusters and nuanced shadow depth. True transparent surrounding background, no objects above, no spikes, text or decorative borders.

### Lava

> Original pixel-art hazard texture for a videogame lava pool. Single rectangular tile filled to all four boundaries, wide 4:1 composition, with a thin level near-yellow molten surface line running continuously at the very top edge. Below the line detailed orange-red magma convection, small irregular floating charcoal crust and flecks, detailed premium 32-bit pixel art clusters, no transparency, no gaps, no foreground rocks above surface, no perspective, no border, no text. Game hazard clearly distinguished by hot bright hue.
