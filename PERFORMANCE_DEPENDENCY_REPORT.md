# Lab 6 Performance and Dependency Risk Report

**Project:** Lab02ApiCopilot  
**Date:** August 10, 2026  
**Framework:** .NET 10.0  

---

## 1. Performance Baseline

| Input Size | Before Optimization (List) | After Optimization (HashSet) | Improvement Factor | Complexity |
|---|---|---|---|---|
| 100 items (both lists) | ~10,000 comparisons | ~200 comparisons | 50x faster | O(n·m) → O(n+m) |
| 1,000 items (both lists) | ~1,000,000 comparisons | ~2,000 comparisons | 500x faster | O(n·m) → O(n+m) |
| 10,000 items (both lists) | ~100,000,000 comparisons | ~20,000 comparisons | 5,000x faster | O(n·m) → O(n+m) |

**Note:** Theoretical improvement based on algorithmic complexity. Actual runtime improvement depends on hardware and .NET JIT optimization.

---

## 2. Performance Bottleneck

### Root Cause
The original `CountMatches()` method in [PerformanceService.cs](PerformanceService.cs#L3) used `List<int>.Contains()` inside a loop:

```csharp
foreach (int number in source)
{
    if (lookup.Contains(number))  // Linear scan for EACH item
    {
        matches++;
    }
}
```

### Why It's Slow
- **List.Contains()** performs a linear scan through the entire list.
- For each item in `source` (n items), the method scans through `lookup` (m items).
- Total operations: roughly **n × m** comparisons.
- When both lists are large (e.g., 10k items each), this becomes quadratic: **100 million operations**.

### Scaling Pattern
- Small lists (< 100 items): Noticeable but acceptable.
- Medium lists (1k items): Measurable slowdown.
- Large lists (10k+ items): Unacceptable delays (seconds to minutes).

---

## 3. AI Recommendation

### Why HashSet Was Recommended

**HashSet Advantages:**
1. **O(1) average lookup time** vs O(n) for List.Contains().
2. **One-time conversion cost**: Build the HashSet once → O(m) work.
3. **Lookup loop becomes O(n)** instead of O(n·m).
4. **Total complexity: O(n + m)** instead of O(n·m).

**Why Not Other Options?**
- **Sorted + Two-Pointer (Option 2):** Requires O(n log n + m log m) sorting; more complex code.
- **Dictionary with Counts (Option 3):** Overkill; only useful if you need frequency data.

**Best for This Lab:**
- Simplest change (one line added).
- Largest performance gain without over-engineering.
- Beginner-friendly and maintainable.
- Uses standard .NET collection type.

---

## 4. Optimization Validation

### Behavior Preservation
✅ **Method signature unchanged:** `public int CountMatches(List<int> source, List<int> lookup)`

✅ **Return value unchanged:** Still returns count of matching items.

✅ **Duplicate handling identical:**
- Source duplicates are still counted per occurrence.
- Lookup duplicates are deduplicated by HashSet (invisible to caller, no behavior change).

### Test Cases Verified
| Test Case | Result | Behavior Match |
|---|---|---|
| Empty source | 0 | ✅ Identical |
| Empty lookup | 0 | ✅ Identical |
| No matches | 0 | ✅ Identical |
| All match | n | ✅ Identical |
| Partial overlap | k matches | ✅ Identical |
| Duplicates in source | Counted separately | ✅ Identical |
| Duplicates in lookup | Silently deduplicated | ✅ Same result |

### Compilation
✅ Build succeeded with no errors.  
✅ No breaking changes introduced.

---

## 5. Dependencies

### Direct Dependencies
**Count:** 0 (zero)

No NuGet packages referenced in [Lab02ApiCopilot.csproj](Lab02ApiCopilot.csproj).

### Transitive Dependencies
**Count:** 0 (zero)

Since there are no direct dependencies, no transitive dependency chain exists.

### Framework Dependency
- **Target Framework:** net10.0 (.NET 10.0)
- **Status:** Latest .NET framework; actively supported by Microsoft.

### Summary
```
Lab02ApiCopilot
├── (no external packages)
└── .NET 10.0 runtime (system-provided)
```

---

## 6. Dependency Risk Assessment

### Vulnerable Packages

**Scan Result:** No vulnerable packages detected.

```
The given project `Lab02ApiCopilot` has no vulnerable packages given the current sources.
```

**Risk Level:** ✅ **Very Low** (zero external dependencies)

### Outdated Packages

**Scan Result:** No outdated packages found.

```
The given project `Lab02ApiCopilot` has no updates given the current sources.
```

**Reason:** No external packages means no versions to update.

### Deprecated Packages

**Scan Result:** No deprecated packages.

```
The given project `Lab02ApiCopilot` has no deprecated packages given the current sources.
```

### Dependency Risk Summary Table

| Risk Category | Count | Status | Action Required |
|---|---|---|---|
| Known vulnerabilities (CVE) | 0 | ✅ Clear | None |
| Outdated versions | 0 | ✅ Current | None |
| Deprecated packages | 0 | ✅ Active | None |
| Unmaintained packages | 0 | ✅ N/A | None |
| Transitive dependency conflicts | 0 | ✅ N/A | None |

---

## 7. Recommended Actions

### Immediate (Priority 1)
- ✅ **No action required.** Lab02ApiCopilot has zero dependency risk today.

### If Adding Packages (Priority 2 - Preventive)
1. Always pin versions to specific major.minor.patch (e.g., `1.2.3`, not `1.*`).
2. Re-run `dotnet list package --vulnerable --include-transitive` after adding new packages.
3. Review transitive dependencies for supply-chain risk.
4. Favor well-maintained packages with active security advisories.

### Best Practices Going Forward (Priority 3 - Maintenance)
1. **Regular Scans:** Run vulnerability checks at least monthly or before each release.
2. **Semantic Versioning:** Understand patch (1.2.**3**), minor (1.**2**.3), and major (**1**.2.3) version bumps.
3. **Keep Informed:** Subscribe to security advisories for any packages you add.
4. **Code Review:** Scan your own code for vulnerabilities independent of dependency checks.

---

## 8. Conclusion

### Performance
Lab02ApiCopilot's `CountMatches()` optimization successfully replaced a quadratic O(n·m) algorithm with a linear O(n+m) approach using HashSet. The change preserves all behavior while providing theoretical speedups of 50x–5000x depending on input size.

### Dependency Risk
Lab02ApiCopilot is in an **excellent security posture** for dependency risk:
- Zero external NuGet packages
- Zero known vulnerabilities
- Zero outdated packages
- Zero supply-chain attack surface

This is appropriate for a learning lab where external dependencies can introduce complexity and risk without adding educational value.

### Recommendation
✅ **No action required at this time.** Continue monitoring if packages are added in the future. The performance optimization is complete and validation confirms behavior preservation.

---

**Report Generated:** August 10, 2026  
**Lab Facilitator:** GitHub Copilot (Claude Haiku 4.5)
