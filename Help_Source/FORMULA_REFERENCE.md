# Formula Quick Reference Card
## Rock Ore Properties Database - Help Documentation

---

## Wave Velocity Formulas

### S-Wave Velocity (from Modulus)
```
Vs = √(E / (2ρ(1+ν)))
```
- **E** = Young's Modulus (Pa)
- **ρ** = Bulk Density (kg/m³)
- **ν** = Poisson's Ratio

### P-Wave Velocity (from Modulus)
```
Vp = √(E(1-ν) / (ρ(1+ν)(1-2ν)))
```

---

## Elastic Moduli Formulas

### Bulk Modulus
```
K = E / (3(1-2ν))
```

### Shear Modulus
```
G = E / (2(1+ν))
```
**OR** (from S-Wave):
```
G = ρ × Vs²
```

### Young's Modulus (from Shear)
```
E = 2G(1 + ν)
```

### Lamé's First Parameter
```
λ = Eν / ((1+ν)(1-2ν))
```

### P-Wave Modulus
```
M = λ + 2G = K + 4/3G
```

---

## Poisson's Ratio (from Velocities)
```
ν = (Vp² - 2Vs²) / (2(Vp² - Vs²))
```

---

## Fracture Index ⚠️ CORRECTED FORMULA
```
FractureIndex = [1 - e^(-1/(3(1-2ν)))] × e^(E/K)
```
**Note**: Second term uses POSITIVE exponent (not negative)

**Term Breakdown**:
- **Term 1**: `1 - e^(-1/(3(1-2ν)))`
- **Term 2**: `e^(E/K)` ← Positive exponent

---

## Specific Volume
```
Specific Volume = 1000 / Bulk Density
```
- Units: mL/gm when Density in kg/m³

---

## Break Rate
```
BreakRate = e^(1 - FractureIndex) / e^(1 - PoissonsRatio)
```

---

## Decay Factors

### Decay Factor PP
```
DF_PP = e^(1-ν) / e^(1+ν)
```

### Decay Factor PT
```
DF_PT = e^(1-FractureIndex) / e^(1+FractureIndex)
```

### Decay Factor FI
```
DF_FI = FractureIndex
```

---

## Strength Calculations

### Dynamic Tensile Strength
```
DTS = (StaticTensile × e^(1-ν)) / √(DF_PP + DF_PT)
```

### Dynamic Compressive Strength
```
DCS = (StaticCompressive × e^(1-ν)) / √(DF_PP + DF_PT)
```

### In-Situ Dynamic Tensile Strength
```
InSituTS = StaticTensile × (e^(1-FI) / e^(1+ν)) × 
           √((JRC/20)² + (RMR/100)² + (RQD/100)²) × 
           ln(BR + EI)
```
Where:
- **FI** = Fracture Index
- **BR** = Break Rate
- **EI** = Elasticity Index (E/K)

### In-Situ Dynamic Compressive Strength
```
InSituCS = StaticCompressive × (e^(1-FI) / e^(1+ν)) × 
           √((JRC/20)² + (RMR/100)² + (RQD/100)²) × 
           ln(BR + EI)
```

---

## In-Situ Crack Velocity ⚠️ UPDATED FORMULA
```
CrackVelocity = SWaveVelocity × (1/DecayFactor_FI) × 
                (InSituTS/InSituCS) × e^(1-ν) × BreakRate
```

**Where**:
- **SWaveVelocity** = S-Wave Velocity (m/s)
- **DecayFactor_FI** = FractureIndex
- **InSituTS** = In-Situ Dynamic Tensile Strength (MPa)
- **InSituCS** = In-Situ Dynamic Compressive Strength (MPa)
- **ν** = Poisson's Ratio
- **BreakRate** = `e^(1-FractureIndex) / e^(1-PoissonsRatio)`

---

## Travel Time Calculations

### Single Trip Time
```
t_single = Distance / Velocity
```

### Round Trip Time
```
t_round = (2 × Distance) / Velocity
```

**Where**:
- Distance in meters (m)
- Velocity in meters/second (m/s)
- Time in seconds (s)

---

## Vp/Vs Ratio
```
Vp/Vs = √((2(1-ν)) / (1-2ν))
```

**Typical Values**:
- Most rocks: 1.4 - 2.0
- Granite: ~1.7
- Sandstone: ~1.5 - 1.8

---

## Stiffness Factor S-Wave
```
StiffnessFactor = E / G
```
(Young's Modulus / Shear Modulus)

---

## Elasticity Index
```
ElasticityIndex = E / K
```
(Young's Modulus / Bulk Modulus)

---

## Units Reference

| Parameter | Units | Typical Range |
|-----------|-------|---------------|
| Young's Modulus (E) | GPa | 10-120 |
| Bulk Modulus (K) | GPa | 5-80 |
| Shear Modulus (G) | GPa | 5-50 |
| Poisson's Ratio (ν) | dimensionless | 0.05-0.40 |
| Bulk Density (ρ) | kg/m³ | 1500-3500 |
| P-Wave Velocity (Vp) | m/s | 2000-7000 |
| S-Wave Velocity (Vs) | m/s | 1500-5500 |
| Fracture Index | dimensionless | varies |
| RMR | dimensionless | 0-100 |
| RQD | % | 0-100 |
| JRC | dimensionless | 0-20 |
| Static Tensile (UTS) | MPa | 1-30 |
| Static Compressive (UCS) | MPa | 20-400 |
| Crack Velocity | m/s | varies |

---

## Constants

### Mathematical Constants
- **e** (Euler's number) ≈ 2.71828

### Conversion Factors
- 1 GPa = 1×10⁹ Pa
- 1 MPa = 1×10⁶ Pa
- 1 kg/m³ = 0.001 g/cm³

---

## Formula Notes

### ⚠️ Critical Corrections
1. **Fracture Index**: Now uses **positive** exponent in second term
2. **Crack Velocity**: New formula with different terms

### 🔄 Auto-Calculated Fields
- Specific Volume (from Bulk Density)
- All elastic moduli (from E and ν)
- Fracture Index (from E, K, ν)
- Dynamic strengths (from Static + elastic properties)
- In-Situ strengths (from Dynamic + geological properties)
- Crack Velocity (from multiple parameters)

### 📊 Read-Only Fields (Display Only)
- P-Wave Velocity (in Dynamic Characteristics)
- S-Wave Velocity (in Dynamic Characteristics)
- Specific Volume
- Dynamic Tensile Strength
- Dynamic Compressive Strength
- In-Situ Crack Velocity

---

**For Full Documentation**: See main help topics
**For Detailed Procedures**: See workflow guides
**For Troubleshooting**: See troubleshooting section

---

**Version**: 1.0
**Last Updated**: [Date]
