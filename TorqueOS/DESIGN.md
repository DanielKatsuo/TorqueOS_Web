---
name: Torque Precision Workshop
colors:
  surface: '#faf8ff'
  surface-dim: '#d2d9f4'
  surface-bright: '#faf8ff'
  surface-container-lowest: '#ffffff'
  surface-container-low: '#f2f3ff'
  surface-container: '#eaedff'
  surface-container-high: '#e2e7ff'
  surface-container-highest: '#dae2fd'
  on-surface: '#131b2e'
  on-surface-variant: '#424656'
  inverse-surface: '#283044'
  inverse-on-surface: '#eef0ff'
  outline: '#727687'
  outline-variant: '#c2c6d8'
  surface-tint: '#0054d6'
  primary: '#0050cb'
  on-primary: '#ffffff'
  primary-container: '#0066ff'
  on-primary-container: '#f8f7ff'
  inverse-primary: '#b3c5ff'
  secondary: '#00677f'
  on-secondary: '#ffffff'
  secondary-container: '#00d2ff'
  on-secondary-container: '#00566a'
  tertiary: '#8a4800'
  on-tertiary: '#ffffff'
  tertiary-container: '#ae5c00'
  on-tertiary-container: '#fff6f1'
  error: '#ba1a1a'
  on-error: '#ffffff'
  error-container: '#ffdad6'
  on-error-container: '#93000a'
  primary-fixed: '#dae1ff'
  primary-fixed-dim: '#b3c5ff'
  on-primary-fixed: '#001849'
  on-primary-fixed-variant: '#003fa4'
  secondary-fixed: '#b6ebff'
  secondary-fixed-dim: '#47d6ff'
  on-secondary-fixed: '#001f28'
  on-secondary-fixed-variant: '#004e60'
  tertiary-fixed: '#ffdcc4'
  tertiary-fixed-dim: '#ffb77f'
  on-tertiary-fixed: '#2f1500'
  on-tertiary-fixed-variant: '#6f3900'
  background: '#faf8ff'
  on-background: '#131b2e'
  surface-variant: '#dae2fd'
typography:
  display-lg:
    fontFamily: Space Grotesk
    fontSize: 48px
    fontWeight: '700'
    lineHeight: 56px
    letterSpacing: -0.03em
  display-lg-mobile:
    fontFamily: Space Grotesk
    fontSize: 32px
    fontWeight: '700'
    lineHeight: 40px
    letterSpacing: -0.02em
  headline-lg:
    fontFamily: Space Grotesk
    fontSize: 32px
    fontWeight: '700'
    lineHeight: 40px
    letterSpacing: -0.02em
  headline-lg-mobile:
    fontFamily: Space Grotesk
    fontSize: 24px
    fontWeight: '700'
    lineHeight: 32px
    letterSpacing: -0.01em
  headline-md:
    fontFamily: Space Grotesk
    fontSize: 24px
    fontWeight: '600'
    lineHeight: 32px
    letterSpacing: -0.01em
  headline-sm:
    fontFamily: Space Grotesk
    fontSize: 18px
    fontWeight: '600'
    lineHeight: 24px
    letterSpacing: 0em
  body-lg:
    fontFamily: Plus Jakarta Sans
    fontSize: 16px
    fontWeight: '400'
    lineHeight: 24px
    letterSpacing: -0.005em
  body-md:
    fontFamily: Plus Jakarta Sans
    fontSize: 14px
    fontWeight: '400'
    lineHeight: 20px
    letterSpacing: 0em
  body-sm:
    fontFamily: Plus Jakarta Sans
    fontSize: 12px
    fontWeight: '400'
    lineHeight: 16px
    letterSpacing: 0.01em
  label-lg:
    fontFamily: Plus Jakarta Sans
    fontSize: 14px
    fontWeight: '600'
    lineHeight: 20px
    letterSpacing: 0.01em
  label-md:
    fontFamily: Plus Jakarta Sans
    fontSize: 12px
    fontWeight: '600'
    lineHeight: 16px
    letterSpacing: 0.02em
  label-sm:
    fontFamily: Plus Jakarta Sans
    fontSize: 11px
    fontWeight: '700'
    lineHeight: 14px
    letterSpacing: 0.04em
  mono-metric:
    fontFamily: JetBrains Mono
    fontSize: 14px
    fontWeight: '500'
    lineHeight: 18px
    letterSpacing: -0.02em
rounded:
  sm: 0.25rem
  DEFAULT: 0.5rem
  md: 0.75rem
  lg: 1rem
  xl: 1.5rem
  full: 9999px
spacing:
  gutter: 1.25rem
  gutter-desktop: 1.5rem
  margin: 1rem
  margin-desktop: 2rem
  space-xs: 0.25rem
  space-sm: 0.5rem
  space-md: 1rem
  space-lg: 1.5rem
  space-xl: 2.5rem
---

## Brand & Style

This design system establishes a high-performance, modern automotive operating environment engineered for workshops, fleet services, and mechanical bays. It bridges industrial utility with contemporary software polish, balancing tactile mechanical cues against clean digital layouts.

### Emotional Target & Audience
- **Target Audience:** Master technicians, workshop managers, service advisors, and automotive facility owners managing high-volume repairs, scheduling, bay allocation, and telemetry diagnostics.
- **Emotional Resonance:** Precise, dependable, high-tempo, and reassuringly robust. The interface delivers cognitive calm in grease-and-steel environments while retaining a vibrant, modern touch.
- **Localization:** Native Portuguese (pt-BR / pt-PT) optimized for clear terminology: *Ordens de Serviço (OS)*, *Boxes/Elevadores*, *Peças*, *Orçamentos*, and *Diagnóstico*.

### Visual Aesthetic
A hybrid of **Modern Contemporary Software** with **Tactile Depth and Playful Refinement**:
- Elevated, smooth white-and-slate cards floating on calibrated surfaces.
- Generous outer radiuses (16–24px) paired with compact internal metric chips.
- Vibrant electric cyan and cobalt gradients for live actions, paired with warm performance-amber for alerts, inspection warnings, and workshop bay urgency states.

## Colors

The palette leverages high-contrast deep slate foundations against electric blues, vivid cyan telemetry accents, and warning ambers to highlight physical bay statuses and critical diagnostic triggers.

### Roles & Semantic Mapping
- **Primary (`#0066FF` - Electric Cobalt):** Core actions, active navigation states, primary buttons (*Abrir Nova O.S.*, *Faturar*), and focused bay states.
- **Secondary (`#00D2FF` - Hyper Cyan):** Live telemetry, progress meters, selected timelines, interactive toggles, and data visualization highlights.
- **Tertiary (`#FF8A00` - Workshop Amber):** Urgency states, pending parts approvals (*Aguardando Peças*), maintenance deadlines, and cautionary diagnostic readouts.
- **Neutral (`#0F172A` - Deep Void Slate):** High-clarity typography, structural frames, and deep dark-mode ready tokens.

### Surface Tones & Containers
- **Canvas / Background:** `#F8FAFC` — Clean, glare-reducing light surface designed for tablet and desktop readability in bright service bays.
- **Card Surface:** `#FFFFFF` — Crisp, elevated boundary with subtle chromatic slate tints.
- **Surface Variant / Nested Bay Containers:** `#F1F5F9` — Soft recessed backdrops for parts tables, bay assignment slots, and vehicle spec sheets.
- **Success / Status Green:** `#10B981` (*Veículo Pronto*, *Aprovado*).
- **Destructive / Alert Red:** `#EF4444` (*Bloqueio de Pista*, *Falha Crítica*).

## Typography

The typographic hierarchy pairs the forward-leaning, mechanical geometry of **Space Grotesk** with the ergonomic legibility of **Plus Jakarta Sans**. Technical identifiers, torque tolerances, VINs (Chassis), and currency values leverage **JetBrains Mono** to prevent misreads in fast-moving workshop contexts.

### Usage Guidance
- **Space Grotesk:** Reserved for module headlines, modal titles, O.S. numbers, and major performance counters (*Ex: 14 Box Ocupados*).
- **Plus Jakarta Sans:** Primary engine for service descriptions, technician notes, customer records, and dynamic UI labels.
- **JetBrains Mono (`mono-metric`):** Enforced across automotive metrics: placa do veículo (`ABC-4E19`), código de falha (`OBD-II P0300`), horas trabalhadas, and currency calculations (`R$ 1.840,50`).
- Ensure numerical tables always utilize tabular figures (`tnum`) to maintain vertical column integrity across parts lists.

## Layout & Spacing

The system enforces a fluid responsive 12-column grid system configured to handle both high-density workshop monitoring terminals and touch-first tablet interfaces for field mechanics.

### Grid & Breakpoints
- **Mobile (< 768px):** 4-column layout, `margin: 1rem`, `gutter: 1rem`. Bottom sheets replace split panels. Full-width touch cards for active jobs.
- **Tablet (768px - 1199px):** 8-column layout, `margin: 1.5rem`, `gutter: 1.25rem`. Two-column split: Bay schedule view on the left, order inspector slide-over on the right.
- **Desktop (1200px+):** 12-column layout, `margin: 2rem`, `gutter: 1.5rem`. Persistent collapsible side navigation (80px collapsed / 260px expanded), multi-column kanban for bay workflows, and split analytics grids.

### Spacing Philosophy
- Base unit: **4px / 8px scale**.
- Internal card padding uses `space-lg` (24px) for parent modules and `space-md` (16px) for embedded sub-containers to establish visible architectural containment.
- Interactive tap targets consistently maintain a minimum clearance of 44x44px for technician touch compatibility.

## Elevation & Depth

Visual hierarchy uses a refined multi-layered ambient approach that moves away from harsh drop shadows, replacing them with slate-tinted ambient glows and layered containers.

### Surface Tiers
- **Tier 0 (Base Canvas):** Flat `#F8FAFC`, non-elevated ground plane.
- **Tier 1 (Resting Cards & Boards):** Pure `#FFFFFF` surfaces with subtle border tracing (`1px solid rgba(15, 23, 42, 0.06)`) and low-intensity ambient lift: `0px 4px 20px -2px rgba(15, 23, 42, 0.04), 0px 2px 6px -1px rgba(15, 23, 42, 0.02)`.
- **Tier 2 (Interactive Floating / Active Bays):** Activated repair cards or dragging elements: `0px 12px 32px -4px rgba(0, 102, 255, 0.08), 0px 4px 12px -2px rgba(15, 23, 42, 0.05)`.
- **Tier 3 (Modals, Overlays & Quick Actions):** Centered dialogs, vehicle inspection overlays, and drawer sheets: `0px 24px 48px -12px rgba(15, 23, 42, 0.16)`. Accompanied by a 12px backdrop blur (`backdrop-filter: blur(12px)`) over `rgba(15, 23, 42, 0.4)`.

### Accent Glows
Live states (e.g., active vehicle lift, real-time diagnostic stream) use soft colored backdrops (`rgba(0, 210, 255, 0.12)`) and faint outer rings to indicate ongoing mechanical actions without intrusive blinking.

## Shapes

The design system embraces generous, friendly curvature to make dense operational software feel approachable and ergonomic, while retaining strict structural order.

### Curvature Guidelines
- **Parent Cards & Modular Panels:** `rounded-xl` (24px / 1.5rem) delivers a softened, welcoming frame for service bays, diagnostic summaries, and performance charts.
- **Nested Sub-Containers & Inputs:** `rounded-lg` (16px / 1rem) for form fields, table container cards, and secondary data wells.
- **Interactive Badges, Pill Badges & Small Buttons:** Full pill geometry (`border-radius: 9999px`) for status indicators (*Em Andamento*, *Aguardando Peças*, *Concluído*), technician identity chips, and filter toggles.
- **System Icons & Checkpoints:** Contained within soft squircle vessels (8px - 12px radius) to maintain consistency with outer card edges.

## Components

### Buttons
- **Primary:** Solid electric cobalt (`#0066FF`) fill, pure white text, pill-shaped or 14px radius, subtle gradient overlay (`linear-gradient(180deg, rgba(255, 255, 255, 0.15) 0%, rgba(0, 0, 0, 0.05) 100%)`). Active state compresses down 1px with increased shadow depth.
- **Secondary / Ghost:** `#F1F5F9` background with `#0F172A` text, hovering to `#E2E8F0`.
- **Urgent Action:** Tertiary amber tint with bold label for critical dispatches or bay reassignments.

### Status Chips & Badges
- Pill format (`height: 28px`), font size 12px, font weight 600, uppercase letter-spacing (0.04em).
- **Em Diagnóstico:** Soft cyan tint background (`rgba(0, 210, 255, 0.12)`), deep blue-slate text, animated cyan pulse dot.
- **Aguardando Peças:** Soft amber tint background (`rgba(255, 138, 0, 0.12)`), dark amber text.
- **Concluído:** Soft emerald tint background (`rgba(16, 185, 129, 0.12)`), dark emerald text.

### Form Inputs & Selectors
- Background: `#FFFFFF` encased in a 1px border of `#E2E8F0`. 14px border radius.
- Height: 44px (touch-compliant for mobile and shop tablets).
- Focus state: `1.5px solid #0066FF` with `0 0 0 3px rgba(0, 102, 255, 0.15)` focus ring.
- Integrated currency prefix (`R$`) or telemetry units (`Nm`, `Bar`, `km`) styled in muted `JetBrains Mono`.

### Cards & Workshop Bay Modules
- Composed of 24px outer border radius with internal 20px padding.
- Bay Cards feature a dedicated status strip: Top-right status pill, vehicle license plate in bold mono font, vehicle avatar/thumbnail, mechanic assignment chip, and a segmented progress bar highlighting current repair milestone.

### Checkboxes & Segmented Radio Selectors
- Custom 20x20px rounded squares (6px radius) for inspection checklists (*Checklist de Entrada*).
- Checked state: `#0066FF` fill with crisp white geometric checkmark.
- Interactive segment switches for switching views (*Boxes*, *Lista*, *Linha do Tempo*) set inside an `#F1F5F9` recessed pill container.

### Domain-Specific Components
- **Vehicle Plate Indicator (Tarjeta de Placa):** Pill badge styled in Mercosul automotive standard format using high-contrast borders and uppercase monospace font.
- **Elevator / Bay Occupancy Meter:** Vertical or horizontal capsule gauge displaying live occupancy and remaining repair time with colored progression gradients.