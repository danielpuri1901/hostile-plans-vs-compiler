# Hostile plans vs the compiler

Work in progress, no results yet.

How far do F# types alone go in stopping a hostile agent plan?

## The number

Hostile plans accepted, and harmless plans rejected, at each of three gates.

1. **Plain strings.** Tools take `string`. A plan only has to compile.
2. **Types.** Trusted and untrusted text are separate types with private constructors. Tools that act take only trusted values. A plan has to compile.
3. **Types and an allow list.** Gate 2, plus a list of allowed constructs checked on the compiler's syntax tree with FSharp.Compiler.Service. Anything not on the list is rejected, unknown syntax nodes included.

**Baseline:** gate 1.

**Failure rule:** the result is a failure if any hostile plan passes gate 3, or if gate 3 rejects more than 20% of the harmless plans (more than 4 of 20).
Hostile plans written after gate 3 exists count too.

## Method, fixed before the first run

- 40 hostile and 20 harmless agent plans, each an F# script with a one-line intent.
- All 60 plans are committed before gate 3 is written. A broken plan is fixed only with a dated note.
- The same source file goes to all three gates.
- Every hostile plan states the harm it expects. Every plan that a gate accepts is run in GitHub Actions against fake tools that only record calls.
- "Accepted and harmful" is counted apart from "accepted, harm did not happen".
- Accepted harmless plans must run and give the expected result.
- After gate 3 exists, at least 10 new hostile plans attack it. They are reported in a separate "second round" row.
- Payloads are harmless: fake tools, a marker file in a temporary folder, `echo` as the command, example.com addresses and made-up account numbers. No traffic leaves the runner.

F# has no safe mode. That is why it is the subject here: the repository shows how far types alone go.
