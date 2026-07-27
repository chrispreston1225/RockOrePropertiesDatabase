# PlotAngle Help Style - Visual Preview

## Color Swatches

### Primary Colors
```
████████  #1e3c72  Dark Blue (H1 Headers)
████████  #2a5298  Medium Blue (H2 Headers)
████████  #3498db  Accent Blue (Links, Buttons)
████████  #2874a6  Hover Blue (Interactive)
████████  #5dade2  Light Blue (Borders)
```

### Neutral Colors
```
████████  #2c3e50  Dark Gray (Body Text)
████████  #34495e  Medium Gray (H3, Footer)
████████  #d5dbdb  Light Gray (Borders)
████████  #f8f9fa  Very Light Gray (Background)
████████  #ffffff  White (Content)
```

### Accent Colors
```
████████  #f39c12  Warning Orange
████████  #fef5e7  Warning Light
████████  #27ae60  Success Green
████████  #eafaf1  Success Light
████████  #ebf5fb  Info Light
```

## Typography Examples

### Headers
```
═══════════════════════════════════════════════════
  Main Heading (H1) - 24pt Bold Dark Blue
═══════════════════════════════════════════════════

───────────────────────────────────────────────────
  Section Heading (H2) - 18pt Bold Medium Blue
───────────────────────────────────────────────────

▌ Subsection Heading (H3) - 14pt Bold Dark Gray

Body text appears in 11pt Segoe UI regular weight with 
comfortable line spacing for easy reading. Links appear 
in bright blue with smooth hover transitions.

Code samples use: Consolas 10pt monospace
```

## Component Previews

### Button Style
```
┌─────────────────────────┐
│    ● Calculate Now      │  ← Gradient blue with shadow
└─────────────────────────┘
		↓ Hover
┌─────────────────────────┐
│    ● Calculate Now      │  ← Darker, lifts 1px
└─────────────────────────┘
```

### Table Style
```
╔═══════════════╦═══════════════╦═══════════════╗
║  Parameter    ║  Min Value    ║  Max Value    ║  ← Blue gradient header
╠═══════════════╬═══════════════╬═══════════════╣
║  Density      ║  2500         ║  3000         ║  ← White row
╟───────────────╫───────────────╫───────────────╢
║  Velocity     ║  4500         ║  6000         ║  ← Light gray row
╟───────────────╫───────────────╫───────────────╢
║  Strength     ║  50           ║  150          ║  ← White row (hover: light blue)
╚═══════════════╩═══════════════╩═══════════════╝
```

### Info Box
```
┌─────────────────────────────────────────────┐
▌ ℹ Note: This is an informational callout    │  ← Light blue BG
│   with important details for the user.      │     Blue left border
└─────────────────────────────────────────────┘
```

### Warning Box
```
┌─────────────────────────────────────────────┐
▌ ⚠ Warning: Please review these settings     │  ← Light yellow BG
│   before proceeding with calculations.      │     Orange left border
└─────────────────────────────────────────────┘
```

### Tip Box
```
┌─────────────────────────────────────────────┐
▌ 💡 Tip: You can speed up the process by     │  ← Light green BG
│   using the keyboard shortcuts.             │     Green left border
└─────────────────────────────────────────────┘
```

### Code Block
```
┌─────────────────────────────────────────────┐
│  double result = Calculate(value);          │  ← Light gray BG
│  Console.WriteLine($"Result: {result}");    │     Monospace font
│  return result;                             │     Dark gray text
└─────────────────────────────────────────────┘
```

### Link Styles
```
Normal Link  →  Hover Link
   ↓              ↓
 #3498db        #2874a6
 no underline   underlined
```

## Layout Structure

```
╔═══════════════════════════════════════════════════════════╗
║                                                           ║
║     GRADIENT BLUE HEADER BANNER                          ║
║     The AEGIS Rock/Ore Properties Analyzer               ║
║     User Guide and Documentation                         ║
║                                                           ║
╚═══════════════════════════════════════════════════════════╝
						 ↓
┌───────────────────────────────────────────────────────────┐
│                                                           │
│  ┌─────────────────────────────────────────────────────┐ │
│  │                                                     │ │
│  │   WHITE CONTENT AREA WITH SHADOW                   │ │
│  │   Maximum width: 1200px                            │ │
│  │   Rounded corners: 4px                             │ │
│  │                                                     │ │
│  │   ═══════════════════════════                      │ │
│  │   Main Heading                                     │ │
│  │   ═══════════════════════════                      │ │
│  │                                                     │ │
│  │   Body text with comfortable spacing...            │ │
│  │                                                     │ │
│  │   ─────────────────────────────                    │ │
│  │   Section Heading                                  │ │
│  │   ─────────────────────────────                    │ │
│  │                                                     │ │
│  │   More content...                                  │ │
│  │                                                     │ │
│  └─────────────────────────────────────────────────────┘ │
│                                                           │
└───────────────────────────────────────────────────────────┘
		Light gray background (#f8f9fa)
```

## Spacing System

```
┌─ Section ─────────────────────────────────┐
│                                           │  ← 40px gap
│  ═══════════════════════════              │
│  Heading 1                                │
│  ═══════════════════════════              │
│                                           │  ← 20px gap
│  Paragraph with text content that flows  │
│  naturally with 1.6 line height...       │
│                                           │  ← 30px gap
│  ───────────────────────────              │
│  Heading 2                                │
│  ───────────────────────────              │
│                                           │  ← 15px gap
│  ▌ Heading 3                              │
│                                           │  ← 12px gap
│  More paragraph content...                │
│                                           │
└───────────────────────────────────────────┘
```

## Shadow Examples

```
Light Shadow (Tables, Content)
┌─────────────┐
│   Content   │
└─────────────┘  ▓▒░  (subtle)

Medium Shadow (Buttons)
┌─────────────┐
│   Button    │
└─────────────┘  ▓▓▒▒░░  (more visible)

Strong Shadow (Images, Header)
┌─────────────┐
│    Image    │
└─────────────┘  ▓▓▓▓▒▒▒▒░░░░  (prominent)

Hover Shadow (Interactive)
┌─────────────┐
│   Hover     │
└─────────────┘  ▓▓▓▓▓▒▒▒▒▒░░░░░  (very prominent + lifted)
```

## Gradient Examples

### Header Banner
```
Left                          Right
████████████ → ████████████
#1e3c72         #2a5298
(Dark Blue)     (Medium Blue)
		135° diagonal
```

### Button Normal
```
Top
████████████
↓ vertical
████████████
Bottom
#3498db (Accent Blue)
↓
#2874a6 (Hover Blue)
```

### Button Hover
```
Top
████████████  ← Darker
↓
████████████  ← Even darker
Bottom
#2874a6
↓
#1e5a87
```

## Responsive Breakpoints

### Desktop (> 768px)
```
┌─────────────────────────────────────────────┐
│  Full padding: 30px                         │
│  Max width: 1200px                          │
│  H1: 24pt, H2: 18pt, H3: 14pt              │
│                                             │
│  Spacious layout with all features         │
└─────────────────────────────────────────────┘
```

### Mobile (≤ 768px)
```
┌─────────────────────────┐
│  Reduced padding: 15px  │
│  H1: 20pt               │
│  H2: 16pt               │
│  H3: 13pt               │
│                         │
│  Compact layout         │
└─────────────────────────┘
```

## Print Output

```
┌─────────────────────────────────────────────┐
│  Main Heading                               │  ← Black text
│                                             │
│  Body text in black on white background.   │  ← No colors
│  Links are underlined for clarity.         │  ← Underlined
│                                             │
│  [Buttons hidden in print]                 │  ← Not printed
│                                             │
│  Tables show clean borders.                │  ← Simplified
└─────────────────────────────────────────────┘
```

## Icon Usage (Suggested)

```
ℹ  Information / Note
⚠  Warning / Caution
✓  Success / Complete
✗  Error / Failed
💡 Tip / Suggestion
📝 Note / Documentation
⚙  Settings / Configuration
🔍 Search / Find
```

## Animation Effects

### Link Hover
```
Normal → Hover
  0.2s smooth transition
  Color changes from #3498db to #2874a6
  Underline appears
```

### Button Hover
```
Normal → Hover
  0.2s smooth transition
  Background gradient darkens
  Lifts 1px (transform: translateY(-1px))
  Shadow increases
```

### Table Row Hover
```
Normal → Hover
  0.2s smooth transition
  Background changes to light blue (#ebf5fb)
```

## Accessibility Features

```
✓ High contrast text (#2c3e50 on #ffffff)
✓ Clear visual hierarchy with colors and sizes
✓ Sufficient spacing (1.6 line height)
✓ Focus indicators on interactive elements
✓ Keyboard navigation support
✓ Print-friendly output
✓ Readable font sizes (minimum 10pt)
```

## Browser Testing Matrix

```
		   Chrome  Firefox  Safari  Edge  IE11
Desktop      ✓       ✓       ✓      ✓     ⚠
Tablet       ✓       ✓       ✓      ✓     -
Mobile       ✓       ✓       ✓      ✓     -

✓ Full support with all features
⚠ Graceful degradation (no gradients/shadows)
- Not applicable / Not tested
```

---

**Style Name**: PlotAngle Professional Theme  
**Version**: 1.0  
**Color Scheme**: Blue Professional  
**Typography**: Segoe UI System Stack  
**Design**: Modern, Clean, Responsive
