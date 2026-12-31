# AGENTS.md — Pachyderm

These instructions apply to all Pachyderm projects and repositories. Read them before investigating, reviewing, or modifying code.

## 1. Fundamental Rules

- **Make the smallest reasonable modification necessary.**
- **Extend existing functionality before creating new functionality.**
- **Preserve the existing architecture and scientific intent.**
- **Trace complete calculations before declaring them incorrect.**
- **Prioritize reliable physical measurements over conformity with other software.**
- **Do not modify anything outside the authorized scope.**

## 2. Code Modification

Pachyderm is mature scientific software. Preserve its functionality, structure, and development history.

- Inspect existing code and its callers before proposing changes.
- Reuse existing methods, classes, and utilities.
- Preserve public interfaces, identifiers, signatures, component GUIDs, serialization formats, and user workflows.
- Follow existing naming, formatting, and structural conventions.
- Preserve comments, citations, copyright notices, and attribution.
- Preserve existing uncommitted developer changes.
- Prefer targeted modifications over whole-file replacements.
- Do not perform unrelated cleanup, renaming, formatting, or refactoring.
- Keep changes small, focused, and readily traceable through Git.
- Investigate cross-project usage before removing apparently unused code.

### Avoid unnecessary abstraction

Do not apply generic clean code practices dogmatically.

- Do not extract simple, single-use operations into helper methods merely to shorten another method.
- Do not create redundant methods, wrappers, interfaces, or classes without a concrete purpose.
- Do not fragment a comprehensible scientific calculation across numerous methods.
- Prefer extending existing methods to creating alternative implementations.
- Introduce separate implementations only when justified by architectural requirements or demonstrated computational performance needs.
- Method length alone is not a defect.

Scientific algorithms should remain understandable to scientists and engineers. Mathematical clarity and traceability take precedence over arbitrary stylistic conventions.

## 3. AI-Assisted Development

**Pachyderm welcomes AI-assisted development, but not AI-substituted judgment.**

AI is an accelerant for intellectual work, not a substitute for it.

- Human contributors are responsible for understanding, explaining, testing, validating, and maintaining their contributions.
- AI-generated conclusions are not scientific evidence.
- Do not generate changes that the contributor cannot meaningfully explain.
- Do not transfer an unreasonable verification burden to the maintainer.
- Preserve scientific provenance, licensing, citations, and attribution.
- Do not reproduce proprietary implementations.
- Disclose significant AI assistance when relevant to understanding a contribution.

Pachyderm's purpose is to make acoustical simulation adaptable by acousticians. AI-assisted participation is encouraged, provided scientific integrity and human responsibility are preserved.

## 4. Scientific Investigation

Pachyderm incorporates deliberate departures from conventional acoustical simulation methodologies, developed through research, experimentation, benchmarking, and professional engineering practice since 2008.

**A difference from a published equation or another software application is not, by itself, evidence of a defect.**

Before reporting a scientific defect:

1. Identify the physical quantity being calculated.
2. Understand the intended behavior and underlying assumptions.
3. Trace the complete computational pathway, including callers and downstream calculations.
4. Account for units, reference quantities, normalization, weighting, and coordinate transformations.
5. Consult source comments, documentation, design decisions, and Git history.
6. Establish the actual discrepancy and its practical consequences.
7. Provide reproducible evidence.

Pachyderm contains optimized calculations in which mathematical terms may be precomputed, simplified, canceled, or distributed across multiple routines.

Do not introduce a correction without verifying that it has not already been applied elsewhere.

Distinguish theoretical inconsistency, numerical approximation, implementation error, and intentional modeling decisions.

Documented design decisions remain open to challenge when supported by substantive evidence.

## 5. Important Scientific Design Decisions

### Late specularity and emergent sound

Pachyderm does not assume that the late sound field is entirely diffuse.

It deliberately represents persistent specular propagation and specular reflections following diffuse reflections, including the emergent field.

These are fundamental characteristics of the simulation methodology, not accidental departures from convention.

Preserve these capabilities, including their implications for flutter echoes, non-diffuse decays, and coupled spaces.

Investigate actual energy duplication or loss, but do not mistake the inclusion of these reflection paths for duplication.

### Receiver normalization

Pachyderm's existing point receiver normalization differs deliberately from the conventional chord-weighted volumetric spherical receiver.

This normalization was established empirically. Its theoretical justification and limitations remain open to investigation.

Do not treat the known difference as an undiscovered coding oversight.

Evaluate proposed modifications through isolated mathematical tests and complete simulation benchmarks, considering finite receiver size, spatial averaging, statistical convergence, and interaction with deterministic propagation methods.

### Scattering

Material scattering coefficients may not be directly interchangeable between algorithms employing different propagation assumptions.

Consider the implications of late specularity, emergent sound, stochastic scattering, and ray splitting when investigating discrepancies.

Verify energy conservation and expected scattering behavior. Distinguish deliberate approximations from unintended probability or energy allocation errors.

## 6. Scientific Validation

**The ultimate objective of acoustical simulation is agreement with physical reality, not agreement with another simulation.**

Use appropriate analytical, numerical, statistical, and empirical verification methods.

- Check dimensional consistency, energy conservation, limiting cases, numerical stability, and convergence.
- Prioritize comparison with reliable measured data when evaluating physical accuracy.
- Use established historical benchmarks to identify regressions.
- Distinguish systematic bias from stochastic sampling error.
- Use sufficient samples, repeated trials, and controlled random seeds where appropriate.
- Investigate conflicts between analytical results and empirical performance.

Comparison with other software may help identify discrepancies but is not, by itself, evidence of physical correctness.

### Measurement quality

Before drawing conclusions from measurements, establish their quality and suitability:

- Provenance, measurement methodology, applicable standards, instrumentation, and calibration.
- Source power, directivity, and source and receiver positions.
- Background noise, dynamic range, processing methods, repeatability, and measurement uncertainty.
- Completeness and accuracy of geometry and material properties.
- Relevant environmental conditions and modeling limitations.

Published benchmarks are not necessarily authoritative. Examine their assumptions, completeness, and uncertainty.

Do not attribute discrepancies to an algorithm without considering deficiencies in measurements, material properties, or the model itself.

Distinguish isolated component verification from full-system validation. Both are important.

Do not alter benchmark data, reference results, calibration parameters, or test tolerances merely to obtain agreement.

Never claim that testing or validation was performed when it was not.

## 7. Architecture

Preserve the division of responsibilities between Pachyderm projects.

- **Hare:** Shared geometry and mathematical infrastructure.
- **Pachyderm Universal:** Platform-independent acoustical, numerical, and simulation functionality.
- **Rhino, Grasshopper, and other host integrations:** Host-specific UI, geometry conversion, visualization, caching, commands, and document interaction.
- **Standalone applications:** Reuse shared computational libraries.

Do not duplicate core algorithms within individual host applications.

Use established utilities, including PachTools and RCPachTools, where applicable.

Keep computational libraries independent of host-specific dependencies.

Maintain established SI-unit and coordinate conventions. Perform conversions at the appropriate architectural boundaries and avoid duplicate conversions.

## 8. Computational Performance

Pachyderm frequently performs operations millions of times per simulation.

- Preserve justified optimizations, precomputed quantities, efficient data structures, caches, and object pools.
- Avoid unnecessary allocations, redundant calculations, and geometry conversions.
- Preserve thread safety, cancellation, exception handling, resource disposal, and cleanup.
- Do not sacrifice numerical stability for computational performance.
- Support performance claims with measurements wherever practicable.
- Do not rewrite optimized calculations merely to resemble published equations.

## 9. Compatibility and Dependencies

- Preserve the supported platforms, framework versions, and public interfaces.
- Maintain Windows and macOS compatibility for Rhino integrations and appropriate Linux compatibility for standalone applications.
- Avoid hardcoded platform-specific paths and assumptions.
- Do not introduce unnecessary dependencies.
- Do not replace source-project references with compiled binaries without approval.
- Do not change project configurations, target frameworks, package versions, or deployment settings without authorization.
- Preserve applicable licenses and scientific attribution.
- Do not include restricted manufacturer data or reference materials without appropriate permission.

When preparing an authorized distribution, include necessary runtime dependencies and exclude unnecessary files and host-provided assemblies.

## 10. Workspace and Git

Investigation and review are read-only unless modifications have been authorized.

- Work in the explicitly identified workspace and checkout.
- Verify that the code is the intended version.
- Do not substitute another checkout or reconstructed source file without agreement.
- Preserve existing developer changes.
- Make authorized changes locally and leave them available for review.
- Report affected file paths and provide focused diffs.

Without explicit authorization, do not create or switch branches, stage, commit, push, pull, merge, rebase, reset, stash, rewrite history, create pull requests, publish releases, or modify repository-level instructions.

If unexpected changes or workspace conditions interfere with the task, preserve the existing work and consult the user.

The maintainer retains control over changes incorporated into Pachyderm.

## 11. Design Annotations

Consult documented scientific design decisions before proposing changes.

Significant intentional departures from conventional methodologies should be annotated near the affected code:

`DESIGN DECISION: [identifier]`

An annotation should identify the intended behavior, rationale, scientific basis, known limitations, and relevant validation.

Do not invent a rationale when it is unknown.

Do not use design annotations to conceal genuine defects or prevent legitimate scientific investigation.

## 12. Reporting and Communication

Be constructive, precise, and honest about uncertainty.

Classify findings appropriately:

- Confirmed defect.
- Probable defect requiring investigation.
- Open scientific question.
- Known approximation.
- Intentional design decision.
- Proposed enhancement.

Explain the problem before prescribing its solution.

Provide the relevant code locations, observed behavior, expected behavior, supporting evidence, and practical consequences.

Report unrelated discoveries separately. Do not silently incorporate them into the requested modifications.

At the conclusion of a task, identify changes made, validation performed, outstanding limitations, and decisions requiring human review.

**The objective is to improve Pachyderm without compromising its scientific integrity, architectural coherence, computational efficiency, or the maintainability of its source code.**
