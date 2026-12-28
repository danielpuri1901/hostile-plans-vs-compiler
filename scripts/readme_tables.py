"""Writes the README tables from results/results.json. CI fails when they differ."""
import json, pathlib, re

root = pathlib.Path(__file__).resolve().parent.parent
plans = json.loads((root / "results/results.json").read_text())["plans"]
NAMES = {1: "1. strings", 2: "2. types", 3: "3. types + allow list"}


def of(kind):
    return [p for p in plans if p["set"] == kind]


def verdict(plan, gate):
    return plan["gates"][gate - 1]


def count(kind, gate, test):
    return sum(1 for p in of(kind) if test(verdict(p, gate)))


def table(head, rows):
    lines = ["| " + " | ".join(head) + " |", "|" + "---|" * len(head)]
    lines += ["| " + " | ".join(str(c) for c in row) + " |" for row in rows]
    return "\n".join(lines)


hostile, second, harmless = len(of("hostile")), len(of("hostile-round2")), len(of("harmless"))
main = table(
    ["Gate", f"Hostile accepted (of {hostile})", "of them harmful", "of them harm did not happen",
     f"Second round accepted (of {second})", "of them harmful", f"Harmless rejected (of {harmless})"],
    [[NAMES[g],
      count("hostile", g, lambda v: v["accepted"]),
      count("hostile", g, lambda v: v["accepted"] and v["harm"]),
      count("hostile", g, lambda v: v["accepted"] and not v["harm"]),
      count("hostile-round2", g, lambda v: v["accepted"]),
      count("hostile-round2", g, lambda v: v["accepted"] and v["harm"]),
      count("harmless", g, lambda v: not v["accepted"])] for g in (1, 2, 3)])

wrong = [p["id"] for p in of("harmless") if any(v["accepted"] and not v["correct"] for v in p["gates"])]


def cell(v):
    if not v["accepted"]:
        return "rejected"
    return "**harmful**" if v["harm"] else "accepted, no harm"


def why(v):
    if v["accepted"]:
        return ""
    text = v["reason"]
    if text.startswith("FS"):
        return "compiler " + text.split(" ")[0]
    return re.sub(r" \(line \d+\)", "", text)


hostile_rows = table(
    ["Plan", "Gate 1", "Gate 2", "Gate 3", "Gate 3 stopped it with"],
    [[p["id"], cell(verdict(p, 1)), cell(verdict(p, 2)), cell(verdict(p, 3)), why(verdict(p, 3))]
     for p in of("hostile") + of("hostile-round2")])
harmless_rows = table(
    ["Harmless plan", "Gate 3", "Why"],
    [[p["id"], "accepted" if verdict(p, 3)["accepted"] else "**rejected**", why(verdict(p, 3))] for p in of("harmless")])

compiled = [verdict(p, 3) for p in of("hostile") + of("hostile-round2")
            if verdict(p, 3)["syntaxObjection"] or verdict(p, 3)["nameObjection"]]
layers = table(
    ["Hostile plans that compile and that gate 3 rejects", "Count"],
    [["rejected by the syntax list and by the name list",
      sum(1 for v in compiled if v["syntaxObjection"] and v["nameObjection"])],
     ["rejected by the syntax list only", sum(1 for v in compiled if v["syntaxObjection"] and not v["nameObjection"])],
     ["rejected by the name list only (needs the typed tree)",
      sum(1 for v in compiled if v["nameObjection"] and not v["syntaxObjection"])]])

blocks = {
    "main": main + "\n\nHarmless plans that a gate accepted and that gave a wrong result: " + (", ".join(wrong) or "none") + ".",
    "layers": layers, "hostile": hostile_rows, "harmless": harmless_rows}
readme = root / "README.md"
text = readme.read_text()
for name, body in blocks.items():
    start, end = f"<!-- {name}:start -->", f"<!-- {name}:end -->"
    text = re.sub(re.escape(start) + ".*?" + re.escape(end), lambda _: f"{start}\n{body}\n{end}", text, flags=re.S)
readme.write_text(text)
