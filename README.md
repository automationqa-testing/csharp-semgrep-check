# csharp-semgrep-check (TDL-144)

Small C# repo with one planted problem for each of the 15 rules in Testable's C# semgrep ruleset.
The code is deliberately unsafe. Do not use it.

Check on dev: the C# `semgrep` task completes, its log has no semgrep.dev request and no
`vendored_ruleset_missing`, and the report lists the planted problems in `src/Planted.cs`.
