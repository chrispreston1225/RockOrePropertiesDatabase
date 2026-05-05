# Dynamic Compressive Strength Equation Update

## Change Summary

Updated the **Dynamic Compressive Strength** equation to use **Dynamic Poisson's Ratio** instead of the regular Poisson's Ratio.

## Previous Equation

```
DCS = (StaticCompressiveStrength × e^(1 - ν)) / √(DF_PP + DF_PT)
```

Where:
- ν = Poisson's Ratio

## Updated Equation

```
DCS = (StaticCompressiveStrength × e^(1 - ν_dynamic)) / √(DF_PP + DF_PT)
```

Where:
- ν_dynamic = Dynamic Poisson's Ratio

## Mathematical Form

```
DynamicCompressiveStrength = (StaticCompressiveStrength × e^(1 - DynamicPoissonsRatio)) / √(DecayFactorPP + DecayFactorPT)
```

### Decay Factors

**DecayFactorPP** (now uses Dynamic Poisson's Ratio):
```
DF_PP = e^(1 - ν_dynamic) / e^(1 + ν_dynamic)
```

**DecayFactorPT** (unchanged):
```
DF_PT = e^(1 - FractureIndex) / e^(1 + FractureIndex)
```

## Code Changes

### Updated Method Signature and Implementation

**File:** `Form1.cs`

```csharp
/// <summary>
/// Computes the Dynamic Compressive Strength (MPa) using:
/// DCS = (StaticCompressiveStrength × e^(1 - DynamicPoissonsRatio)) / √(DF_PP + DF_PT)
/// </summary>
/// <param name="staticCompressiveStrength">Static Compressive Strength (MPa)</param>
/// <param name="dynamicPoissonsRatio">Dynamic Poisson's Ratio (dimensionless)</param>
/// <param name="fractureIndex">Fracture Index (dimensionless)</param>
/// <returns>Dynamic Compressive Strength (MPa)</returns>
private double ComputeDynamicCompressiveStrength(
    double staticCompressiveStrength,
    double dynamicPoissonsRatio,
    double fractureIndex)
{
    // Calculate decay factors using Dynamic Poisson's Ratio
    double decayFactorPP = ComputeDecayFactorPP(dynamicPoissonsRatio);
    double decayFactorPT = ComputeDecayFactorPT(fractureIndex);

    // Calculate numerator: StaticCompressive × e^(1 - DynamicPoissonsRatio)
    double numerator = staticCompressiveStrength * Math.Pow(Math.E, 1.0 - dynamicPoissonsRatio);

    // Calculate denominator: √(DF_PP + DF_PT)
    double denominator = Math.Sqrt(decayFactorPP + decayFactorPT);

    return numerator / denominator;
}
```

### Updated Call Site

```csharp
/// <summary>
/// Attempts to calculate Dynamic Compressive Strength when all required parameters are available.
/// Requires: Static Compressive, Dynamic Poisson's Ratio, Fracture Index
/// </summary>
private void TryCalculateDynamicCompressiveStrength()
{
    // Check if all required parameters are available
    bool hasStaticCompressive = double.TryParse(txtStaticCompressive.Text, out double staticCompressive) && staticCompressive > 0;
    bool hasDynamicPoissonsRatio = double.TryParse(txtDynamicPoissonsRatio.Text, out double dynamicPoissonsRatio) && dynamicPoissonsRatio > 0;
    bool hasFractureIndex = double.TryParse(txtFractureIndex.Text, out double fractureIndex) && fractureIndex > 0;

    if (hasStaticCompressive && hasDynamicPoissonsRatio && hasFractureIndex)
    {
        try
        {
            double dynamicCompressive = ComputeDynamicCompressiveStrength(
                staticCompressive,
                dynamicPoissonsRatio,
                fractureIndex);

            txtDynamicCompressive.Text = dynamicCompressive.ToString("F2");
        }
        catch (Exception)
        {
            txtDynamicCompressive.Clear();
        }
    }
    else
    {
        txtDynamicCompressive.Clear();
    }
}
```

## Key Changes

1. **Parameter name changed:** `poissonsRatio` → `dynamicPoissonsRatio`
2. **Variable name changed:** `poissonsRatio` → `dynamicPoissonsRatio` 
3. **Documentation updated:** All comments now reference "Dynamic Poisson's Ratio"
4. **Input source:** Already reading from `txtDynamicPoissonsRatio` field (no change needed)

## Required Inputs

For the calculation to work, the user must provide:

1. **Static Compressive Strength** (MPa) - from `txtStaticCompressive`
2. **Dynamic Poisson's Ratio** (dimensionless) - from `txtDynamicPoissonsRatio`
3. **Fracture Index** (dimensionless) - from `txtFractureIndex`

## Output

- **Dynamic Compressive Strength** (MPa) - displayed in `txtDynamicCompressive`
- Format: Two decimal places (F2)

## Impact

This change ensures that the Dynamic Compressive Strength calculation uses the more appropriate **Dynamic Poisson's Ratio** value (which accounts for dynamic loading conditions) rather than the static Poisson's Ratio, making the calculation more accurate for dynamic scenarios.

## Build Status

✅ Build successful - all changes compile without errors

## Testing Recommendation

Test the calculation with:
- Various Static Compressive Strength values
- Different Dynamic Poisson's Ratio values (typical range: 0.15 - 0.35 for rocks)
- Different Fracture Index values

Verify that:
1. The Dynamic Compressive Strength is calculated correctly
2. The output updates when any input changes
3. Edge cases (zero, negative values) are handled properly

