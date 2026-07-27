# PlotAngle Help Style - Quick Reference

## Color Palette

### Primary Colors
```css
Primary Blue:    #1e3c72  /* Headers H1 */
Secondary Blue:  #2a5298  /* Headers H2 */
Accent Blue:     #3498db  /* Links, buttons, highlights */
Hover Blue:      #2874a6  /* Interactive states */
Light Blue:      #5dade2  /* Borders, accents */
Very Light Blue: #ebf5fb  /* Info boxes background */
```

### Neutral Colors
```css
Dark Gray:       #2c3e50  /* Body text */
Medium Gray:     #34495e  /* H3 headers, footer */
Light Gray:      #d5dbdb  /* Borders */
Very Light Gray: #f8f9fa  /* Page background */
Border Gray:     #bdc3c7  /* Input borders */
Table Gray:      #ecf0f1  /* Breadcrumbs */
Code BG:         #f4f6f7  /* Code block background */
White:           #ffffff  /* Content areas */
```

### Accent Colors
```css
Warning Orange:  #f39c12  /* Warning boxes border */
Warning BG:      #fef5e7  /* Warning boxes background */
Success Green:   #27ae60  /* Tip boxes border */
Success BG:      #eafaf1  /* Tip boxes background */
```

## Typography Scale

```css
H1: 24pt, Bold, Color: #1e3c72
H2: 18pt, Bold, Color: #2a5298
H3: 14pt, Bold, Color: #34495e
Body: 11pt, Regular, Color: #2c3e50
Code: 10pt, Monospace (Consolas), Color: #2c3e50
```

## Spacing System

```css
Extra Large: 40px  /* Section separation */
Large:       30px  /* H2 top margin */
Medium:      20px  /* H3 top margin, padding */
Standard:    15px  /* Box padding, margins */
Small:       10px  /* Element padding */
Extra Small: 6px   /* Code padding */
```

## Component Styles

### Buttons
```css
Background: linear-gradient(to bottom, #3498db, #2874a6)
Color: #ffffff
Border-radius: 4px
Padding: 10px 20px
Shadow: 0 2px 4px rgba(0,0,0,0.1)
Hover: Lift effect + darker gradient
```

### Tables
```css
Header: linear-gradient(to bottom, #3498db, #2874a6)
Header Text: #ffffff
Border: 1px solid #d5dbdb
Row Alt Background: #f8f9fa
Row Hover: #ebf5fb
Shadow: 0 1px 3px rgba(0,0,0,0.1)
```

### Links
```css
Color: #3498db
Hover: #2874a6 + underline
Transition: 0.2s ease
```

### Info Boxes
```css
.info-box
  Background: #ebf5fb
  Border-left: 4px solid #3498db
  Padding: 15px
  Border-radius: 4px

.warning-box
  Background: #fef5e7
  Border-left: 4px solid #f39c12
  Padding: 15px
  Border-radius: 4px

.tip-box
  Background: #eafaf1
  Border-left: 4px solid #27ae60
  Padding: 15px
  Border-radius: 4px
```

### Code Blocks
```css
Background: #f4f6f7
Border: 1px solid #d5dbdb
Border-radius: 3px
Padding: 2px 6px (inline), 15px (block)
Font: Consolas, monospace
```

### Images
```css
Max-width: 100%
Border-radius: 4px
Shadow: 0 2px 8px rgba(0,0,0,0.1)
Margin: 10px 0
```

## Header Styles

### H1
```css
Color: #1e3c72
Font-size: 24pt
Font-weight: 600
Border-bottom: 3px solid #3498db
Padding-bottom: 10px
Margin-bottom: 20px
```

### H2
```css
Color: #2a5298
Font-size: 18pt
Font-weight: 600
Border-bottom: 2px solid #5dade2
Padding-bottom: 8px
Margin-top: 30px
Margin-bottom: 15px
```

### H3
```css
Color: #34495e
Font-size: 14pt
Font-weight: 600
Border-left: 4px solid #3498db
Padding-left: 12px
Margin-top: 20px
Margin-bottom: 12px
```

## Box Shadows

```css
Light:    0 1px 3px rgba(0,0,0,0.1)   /* Tables, content */
Medium:   0 2px 4px rgba(0,0,0,0.1)   /* Buttons */
Strong:   0 2px 8px rgba(0,0,0,0.1)   /* Images, header */
Hover:    0 4px 8px rgba(0,0,0,0.15)  /* Button hover */
Focus:    0 0 0 3px rgba(52,152,219,0.1)  /* Input focus */
```

## Gradients

```css
Header Background:
  linear-gradient(135deg, #1e3c72 0%, #2a5298 100%)

Button Background:
  linear-gradient(to bottom, #3498db 0%, #2874a6 100%)

Button Hover:
  linear-gradient(to bottom, #2874a6 0%, #1e5a87 100%)

Table Header:
  linear-gradient(to bottom, #3498db 0%, #2874a6 100%)
```

## Transitions

```css
Standard: 0.2s ease
Links: color 0.2s ease
Buttons: all 0.2s ease
Tables: background-color 0.2s ease
```

## Responsive Breakpoints

```css
Desktop: Default styles (max-width: 1200px for content)
Tablet/Mobile: @media (max-width: 768px)
  - Reduced padding: 15px
  - Smaller fonts:
	- H1: 20pt
	- H2: 16pt
	- H3: 13pt
```

## Usage in HTML

### Info Box
```html
<div class="info-box">
  <strong>Note:</strong> This is important information.
</div>
```

### Warning Box
```html
<div class="warning-box">
  <strong>Warning:</strong> Please be careful with this setting.
</div>
```

### Tip Box
```html
<div class="tip-box">
  <strong>Tip:</strong> Here's a helpful suggestion.
</div>
```

### Code Inline
```html
Use the <span class="code">Calculate()</span> method.
```

### Code Block
```html
<pre><code>
double result = Calculate(value1, value2);
Console.WriteLine(result);
</code></pre>
```

## Browser Support

- Chrome/Edge: Full support
- Firefox: Full support
- Safari: Full support
- IE11: Graceful degradation (no gradients/shadows)

## Print Styles

When printed:
- Background colors removed
- Shadows removed
- Links shown with underlines
- Buttons hidden
- Black text on white background
