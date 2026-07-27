# Quick Reference: New Ore Types with Attenuation Parameters

## 6 New Ore Types Added ✅

### Medium-Strength Ores (5):
1. **FLUORITE ORE** - CaF2, K=295, m=1.68
2. **GRAPHITE ORE** - Carbon, K=285, m=1.70
3. **MAGNESITE ORE** - MgCO3, K=300, m=1.65
4. **RARE EARTH ORE** - REE, K=305, m=1.64
5. **VANADIUM ORE** - V, K=300, m=1.66

### Soft Ore (1):
6. **TALC ORE** - Mg silicate, K=115, m=2.0

## Attenuation Parameters (K and m)

### Formula:
```
PPV = K × (SD)^(-m)
```

### K (Intercept) - Vibration Amplitude:
- **High K** → Vibrations travel far
- **Low K** → Vibrations attenuate quickly

### m (Slope) - Decay Rate:
- **Low m** → Slow attenuation (hard rocks)
- **High m** → Fast attenuation (soft rocks)

## Medium Ore Comparison:

| Ore | Density | Strength | K | m |
|-----|---------|----------|---|---|
| **Fluorite** 🆕 | 3150 | 80 MPa | 295 | 1.68 |
| **Graphite** 🆕 | 2400 | 62 MPa | 285 | 1.70 |
| **Magnesite** 🆕 | 3000 | 72 MPa | 300 | 1.65 |
| **Rare Earth** 🆕 | 4600 | 87 MPa | 305 | 1.64 |
| **Vanadium** 🆕 | 3600 | 77 MPa | 300 | 1.66 |

### Soft Ore:
| Ore | Density | Strength | K | m |
|-----|---------|----------|---|---|
| **Talc** 🆕 | 2750 | 37 MPa | 115 | 2.0 |

## Database Totals:
- **Total Ores:** 27 → **33** (+6)
- **Medium Ores:** 4 → **9** (+5)
- **Ores with K/m:** 0 → **6** (all new)

## Usage:
1. Click **AI Rock/Ore Type** button
2. Search for new ore name
3. Select MIN/TYPICAL/MAX
4. Properties auto-populate
5. Use K and m for blast vibration prediction!

## Build Status: ✅ Successful
