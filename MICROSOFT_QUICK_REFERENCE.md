# Microsoft Fluent Design - Quick Reference Card

## 🎨 Color Palette

### Primary Colors
| Color | Hex | RGB | Usage |
|-------|-----|-----|-------|
| Microsoft Blue | `#0078D4` | (0, 120, 212) | Hero titles, bullets, numbers, links |
| Dark Blue | `#005A9E` | (0, 90, 158) | Section headers (H2) |
| Accent Blue | `#0063B1` | (0, 99, 177) | Subsection headers (H3) |

### Text Colors
| Color | Hex | RGB | Usage |
|-------|-----|-----|-------|
| Gray 950 | `#201F1E` | (32, 31, 30) | Code, high contrast text |
| Gray 900 | `#323130` | (50, 49, 48) | Body text (standard) |
| Gray 600 | `#605E5C` | (96, 94, 92) | Secondary text, muted |

### Semantic Colors
| Color | Hex | RGB | Usage |
|-------|-----|-----|-------|
| Microsoft Red | `#C4271C` | (196, 43, 28) | Errors, critical warnings |
| Gray 100 | `#FAFAFA` | (250, 250, 248) | Background |

---

## 📝 Typography Scale

### Font Family: Segoe UI

| Element | Font | Size | Weight | Color |
|---------|------|------|--------|-------|
| **H1 Hero** | Segoe UI Light | 20pt | Light (Regular) | MS Blue #0078D4 |
| **H2 Section** | Segoe UI Semibold | 16pt | Bold | Dark Blue #005A9E |
| **H3 Subsection** | Segoe UI Semibold | 12pt | Bold | Accent Blue #0063B1 |
| **Body Text** | Segoe UI | 10pt | Regular | Gray 900 #323130 |
| **Emphasis** | Segoe UI Semibold | 10-11pt | Bold | MS Blue #0078D4 |
| **Code** | Consolas | 9-9.5pt | Regular | Gray 950 #201F1E |

---

## 📐 Spacing & Layout

### Vertical Spacing
- **After H1**: 1 blank line (generous whitespace)
- **After H2**: 1 blank line
- **After H3**: Minimal spacing
- **Between paragraphs**: 1 line break
- **Around lists**: Standard paragraph spacing

### Indentation
- **Code blocks**: 4 spaces
- **Bullet lists**: 2 spaces before bullet
- **Nested content**: Progressive indentation

---

## 🎯 Design Patterns

### Headers

```markdown
# Hero Title (H1)
→ 20pt Light Blue, no underline, extra space

## Section Header (H2)
→ 16pt Bold Dark Blue, no underline, space below

### Subsection (H3)
→ 12pt Bold Accent Blue, no underline
```

### Lists

```markdown
• Bullet item
→ Blue bullet (•), gray text

1. Numbered item
→ Bold blue number, gray text
```

### Horizontal Rules

```markdown
---
→ Light gray line (80 chars)
```

### Code

```markdown
	code content
→ Consolas, indented 4 spaces
```

---

## 🖼️ Visual Examples

### Title Example
```
[20pt Light #0078D4]
Rock/Ore Properties Analyzer

[10pt Gray #323130]
Welcome to the help system...
```

### Section Example
```
[16pt Bold #005A9E]
Getting Started

[10pt Gray #323130]
Instructions here...
```

### List Example
```
[12pt Bold #0063B1]
Quick Steps

• [Blue] First step
• [Blue] Second step
1. [Bold Blue] Detailed first step
2. [Bold Blue] Detailed second step
```

---

## 🔧 Code Reference

### Color Variables
```csharp
Color msBlue = Color.FromArgb(0, 120, 212);      // Primary
Color msDarkBlue = Color.FromArgb(0, 90, 158);   // Headers
Color msAccentBlue = Color.FromArgb(0, 99, 177); // Subsections
Color msGray = Color.FromArgb(50, 49, 48);       // Body
Color msLightGray = Color.FromArgb(96, 94, 92);  // Secondary
Color msTextGray = Color.FromArgb(32, 31, 30);   // High contrast
Color msRed = Color.FromArgb(196, 43, 28);       // Errors
```

### Font Creation
```csharp
// H1
new Font("Segoe UI Light", 20F, FontStyle.Regular)

// H2
new Font("Segoe UI Semibold", 16F, FontStyle.Bold)

// H3
new Font("Segoe UI Semibold", 12F, FontStyle.Bold)

// Body
new Font("Segoe UI", 10F, FontStyle.Regular)

// Code
new Font("Consolas", 9.5F, FontStyle.Regular)
```

---

## ✅ Design Checklist

### Typography
- [ ] Segoe UI font family used
- [ ] Light weight for H1 (20pt)
- [ ] Semibold weight for H2/H3 (16pt/12pt)
- [ ] Regular weight for body (10pt)
- [ ] Consolas for code (9.5pt)

### Colors
- [ ] Microsoft Blue for accents (#0078D4)
- [ ] Dark Blue for H2 (#005A9E)
- [ ] Accent Blue for H3 (#0063B1)
- [ ] Gray for body text (#323130)
- [ ] Microsoft Red for errors (#C4271C)
- [ ] Soft gray background (#FAFAFA)

### Layout
- [ ] No decorative underlines
- [ ] Clean spacing between elements
- [ ] Borderless RichTextBox
- [ ] Blue bullets (•)
- [ ] Bold blue numbers (1. 2. 3.)
- [ ] Proper indentation (4 spaces for code)

### Accessibility
- [ ] WCAG AA contrast ratios
- [ ] 10pt minimum body text
- [ ] Clear hierarchy
- [ ] Semantic structure

---

## 🎭 Common Patterns

### Welcome Message
```
[20pt Light Blue] Title
[10pt Gray] Introduction text
[16pt Bold Dark Blue] Section
[12pt Bold Accent Blue] Subsection
• [Blue bullet] Item
```

### Error Message
```
[18pt Light Red] Error Title
[10pt Gray] Error description
• [Blue bullet] Suggestion
```

### No Results
```
[18pt Light Blue] No Results Found
[10pt Gray] Description with [Bold Blue] term
[12pt Bold Accent Blue] Suggestions
• [Blue bullet] Tip
```

---

## 📊 Comparison

| Before | After |
|--------|-------|
| Custom colors | Official MS colors |
| 16pt H1 | 20pt H1 (larger) |
| Decorative underlines | Clean spacing |
| Black bullets | Blue bullets |
| White background | Soft gray (#FAFAFA) |
| Custom font | Segoe UI (Windows) |

---

## 🚀 Quick Start

### To Apply Styling
1. Use `FormatMarkdownContent(markdown)`
2. It automatically applies all Microsoft styling
3. No manual formatting needed

### To Add Text
```csharp
AppendText("Text", 
	new Font("Segoe UI", 10F), 
	Color.FromArgb(50, 49, 48), 
	FontStyle.Regular);
```

### Markdown to Rendering
| Markdown | Renders As |
|----------|------------|
| `# Title` | 20pt Light Blue H1 |
| `## Section` | 16pt Bold Dark Blue H2 |
| `### Sub` | 12pt Bold Accent Blue H3 |
| `- Item` | Blue bullet • + gray text |
| `1. Item` | Bold blue 1. + gray text |
| ` ```code``` ` | Consolas monospace |
| `---` | Light gray horizontal line |

---

## 💡 Tips

1. **Always use official Microsoft colors** - Don't customize
2. **Stick to the type scale** - 20pt, 16pt, 12pt, 10pt
3. **Use Segoe UI** - It's the Windows standard
4. **Keep it clean** - No underlines or decorations
5. **Blue bullets** - They're part of the Microsoft look
6. **Soft background** - #FAFAFA not pure white
7. **Gray body text** - Easier on the eyes than black

---

## 📱 Microsoft Apps Using This Style

- Windows 11 Settings
- Microsoft Edge
- Microsoft Teams
- Office 365 (Word, Excel, PowerPoint)
- Microsoft Store
- Windows Terminal
- Visual Studio Code (partly)

**Your app now matches this family!** 🎉

---

## 🎓 Design Principles

1. **Simplicity** - Clean, minimal, no clutter
2. **Hierarchy** - Clear size and color progression
3. **Consistency** - Same patterns throughout
4. **Familiarity** - Windows users recognize it
5. **Accessibility** - WCAG AA compliant
6. **Professional** - Enterprise-grade quality

---

**Quick Reference | Microsoft Fluent Design | January 2026**
