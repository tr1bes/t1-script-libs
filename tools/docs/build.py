"""Documentation build.

    python tools/docs/build.py

docs/START-HERE.md and docs/SPEC.md are written by hand. Edit them directly. This script makes what
can be made from them and from the code, and checks the rest:

  1. The contents lists of both docs are rewritten from their headings.
  2. config/libs/<library>/helpdoc.cs  -  what std.help shows in the game, one file in each
     library folder. Every "### Function" section of START-HERE.md becomes one Help::add line
     (name, the `signature`, the first paragraph) and its first code block becomes Help::line
     lines. The import system's help goes in config/libs/helpdoc.cs, beside lib.cs.
  3. tools/docs/T1-Script-Libraries.md  -  SPEC.md followed by every file under config/ (not
     committed; see .gitignore in this folder).
  4. Checks. It prints PROBLEM lines and exits with 1 if:
       - a heading slug is used twice, or a link goes to a heading that is not there;
       - a library under config/libs is not mentioned in START-HERE.md, SPEC.md or README.md;
       - a doc quotes a library version that is not the current one;
       - START-HERE.md documents a function that is not defined in config/libs;
       - a function that a library's header comment lists as public is never named in START-HERE.md.
"""
import collections
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, "..", "..")) + os.sep

# named in a header comment for the reader of the code, not for users of the library
INTERNAL = {"hudkit::noop", "hudpanel::attach", "scripts::scan", "timer::rearm"}


def read(path):
    with open(path, newline="") as f:
        return f.read().replace("\r\n", "\n")


def slug(h):
    h = re.sub(r"[`*]", "", h.strip().lower())
    h = re.sub(r"[^a-z0-9 _-]", "", h)
    return h.replace(" ", "-")


def headings(doc):
    """(level, text) for each heading outside code fences."""
    out, fence = [], False
    for ln in doc.split("\n"):
        if ln.startswith("```"):
            fence = not fence
        m = None if fence else re.match(r"(#{1,6}) (.*)", ln)
        if m:
            out.append((len(m.group(1)), m.group(2).strip()))
    return out


# ------------------------------------------------------------ contents lists

def make_toc(doc, first_heading, last_before, top_level):
    """Contents lines for the headings from first_heading up to the line starting with last_before."""
    lines = doc.split("\n")
    s = next(i for i, l in enumerate(lines) if l == first_heading)
    if first_heading == "## Contents":
        s = next(i for i, l in enumerate(lines) if i > s and l == "---")      # headings after the list itself
    if last_before is None:
        e = len(lines)
    else:
        e = next(i for i, l in enumerate(lines) if i > s and l.startswith(last_before))
    out, fence = [], False
    for ln in lines[s:e]:
        if ln.startswith("```"):
            fence = not fence
        m = None if fence else re.match(r"(#{2,6}) (.*)", ln)
        if m and m.group(2).strip() != "Contents":
            t = m.group(2).strip()
            out.append(("- " if len(m.group(1)) == top_level else "  - ") + "[%s](#%s)" % (t, slug(t)))
    return out


def fix_toc(path, first_heading, last_before, top_level):
    """Rewrite the contents list of a doc from its headings. True if the file changed."""
    lines = read(path).split("\n")
    gen = make_toc("\n".join(lines), first_heading, last_before, top_level)
    gen = [g for g in gen if not g.startswith("- [Quick start]")]
    gen.insert(0, "- [Quick start](#quick-start)")
    i0 = next(i for i, l in enumerate(lines) if l.startswith("- [Quick start]"))
    i1 = i0
    while i1 < len(lines) and (lines[i1].startswith("- [") or lines[i1].startswith("  - [")):
        i1 += 1
    new = lines[:i0] + gen + lines[i1:]
    if new == lines:
        return False
    with open(path, "w", newline="") as f:
        f.write("\n".join(new))
    return True


# SPEC.md's contents: one row per category, each library a link to its section.
# A new library goes in one of these rows; until it does, it shows under "Not sorted yet".
SPEC_CATEGORIES = [
    ("Writing scripts", "class signal hook once help test mock trace"),
    ("Game info and events", "events match roster item phase stats session goals listen when watch"),
    ("HUDs and screens", "hud hudaccordion hudchart huddock hudlayout hudmenubar hudmove hudsize hudstudio hudtheme hudwindow scoreboard textfit toast chattabs"),
    ("Menus and input", "menu palette confirm settings hub cmd"),
    ("Lists and data", "list map set pile queue cycle"),
    ("Timing", "timer break"),
    ("Your setup", "scripts profiles quiet"),
]


def fix_spec_contents(path):
    """Rewrite SPEC.md's contents as a table of library categories. True if the file changed."""
    lines = read(path).split("\n")
    c = next(i for i, l in enumerate(lines) if l == "### Contents")
    e = next(i for i, l in enumerate(lines) if i > c and (l.startswith("#") or l == "---"))
    goals = next(i for i, l in enumerate(lines) if l.startswith("## 1. Goals"))
    first, others, fence = {}, [], False
    for ln in lines[e:goals]:
        if ln.startswith("```"):
            fence = not fence
        m = None if fence else re.match(r"### (.*)", ln)
        if not m:
            continue
        t = m.group(1).strip()
        if t.startswith("std."):
            lib = t.split(":")[0].split()[0][4:]            # "std.hud panels: ..." -> "hud"
            first.setdefault(lib, slug(t))                   # the library's first section
        elif t != "Contents":
            others.append("[%s](#%s)" % (t, slug(t)))
    gen = ["", "Start with the [Quick start](#quick-start). Each library name links to its section.", "",
           "| Category | Libraries |", "|---|---|"]
    placed = set()
    for name, libs in SPEC_CATEGORIES:
        have = sorted(l for l in libs.split() if l in first)
        placed.update(have)
        if have:
            gen.append("| **%s** | %s |" % (name, ", ".join("[%s](#%s)" % (l, first[l]) for l in have)))
    rest = sorted(l for l in first if l not in placed)
    if rest:
        gen.append("| **Not sorted yet** | %s |" % ", ".join("[%s](#%s)" % (l, first[l]) for l in rest))
    if others:
        gen += ["", "Also: " + " · ".join(others)]
    gen.append("")
    new = lines[:c + 1] + gen + lines[e:]
    if new == lines:
        return False
    with open(path, "w", newline="") as f:
        f.write("\n".join(new))
    return True

# ---------------------------------------------------------------- helpdoc.cs

def esc(t):
    t = re.sub(r"`", "", t).replace("**", "")
    t = t.replace("\\", "\\\\").replace('"', '\\"')
    return t.replace("\n", " ").strip()


def parse_start(start):
    """[[lib id, lib title, [(name, signature, text, [example lines])]]] in document order."""
    libs, cur, fence = [], None, False
    lines = start.split("\n")
    i = 0
    while i < len(lines):
        ln = lines[i]
        if ln.startswith("```"):
            fence = not fence
            i += 1
            continue
        if fence:
            i += 1
            continue
        if ln.startswith("## "):
            m = re.match(r"## (std\.[a-z]+)[:\s]", ln)
            if ln.startswith("## std.hud panels"):
                cur = next(l for l in libs if l[0] == "std.hud")
            elif m:
                libs.append([m.group(1), ln[3:].strip(), []])
                cur = libs[-1]
            elif ln.startswith("## The import system"):
                libs.append(["lib", "The import system", []])
                cur = libs[-1]
            else:
                cur = None
        if ln.startswith("### ") and cur is not None:
            name = ln[4:].strip()
            j = i + 1
            while j < len(lines) and lines[j].strip() == "":
                j += 1
            sig = None
            if j < len(lines):
                sm = re.match(r"`([^`]+)`(\s+or\s+`([^`]+)`)?$", lines[j])
                if sm:
                    sig = sm.group(1)
                    j += 1
            if sig is not None:
                while j < len(lines) and lines[j].strip() == "":
                    j += 1
                para = []
                while j < len(lines) and lines[j].strip() != "" and not lines[j].startswith("```"):
                    para.append(lines[j])
                    j += 1
                while j < len(lines) and lines[j].strip() == "":
                    j += 1
                ex = []
                if j < len(lines) and lines[j].startswith("```"):
                    j += 1
                    while j < len(lines) and not lines[j].startswith("```"):
                        ex.append(lines[j])
                        j += 1
                cur[2].append((name, sig, " ".join(para), ex))
        i += 1
    return libs


def make_helpdoc(lid, entries):
    """The helpdoc.cs text for one library. entries is a list of (title, functions) sections."""
    out = ["// helpdoc.cs  -  the function descriptions std.help shows for %s." % lid,
           "// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.",
           ""]
    for title, funcs in entries:
        out.append('Help::addLib("%s", "%s");' % (lid, esc(title)))
        for name, sig, text, ex in funcs:
            out.append('Help::add("%s", "%s", "%s", "%s");' % (lid, name, esc(sig), esc(text)))
            for l in ex:
                ind = len(l) - len(l.lstrip(" \t"))
                out.append('Help::line("%s%s");' % (" " * ind, esc(l.replace("\t", "    "))))
    return "\n".join(out) + "\n"


def helpdoc_path(lid):
    if lid == "lib":
        return ROOT + "config/libs/helpdoc.cs"
    return ROOT + "config/libs/%s/helpdoc.cs" % lid


def write_helpdocs(libs, problems):
    """One helpdoc.cs per library folder. A library listed twice in START-HERE is one file."""
    grouped = {}
    for lid, title, funcs in libs:
        grouped.setdefault(lid, []).append((title, funcs))
    total = 0
    for lid, entries in grouped.items():
        if lid != "lib" and not os.path.isdir(ROOT + "config/libs/" + lid):
            problems.append("START-HERE.md has a section for %s, but there is no folder config/libs/%s" % (lid, lid))
            continue
        text = make_helpdoc(lid, entries)
        for n, line in enumerate(text.splitlines(), 1):
            if any(ord(ch) > 127 for ch in line):       # the game's script parser stops at a character like x or an em dash
                problems.append("%s helpdoc.cs line %d has a non-ASCII character; use plain ASCII in START-HERE.md" % (lid, n))
        with open(helpdoc_path(lid), "w", newline="") as f:
            f.write(text)
        total += 1
    # a library folder with no section has no help: say so, and remove a stale file
    for lib in sorted(os.listdir(ROOT + "config/libs")):
        if lib.startswith("std.") and lib not in grouped:
            problems.append("%s has no section in START-HERE.md, so std.help has nothing to show for it" % lib)
            stale = helpdoc_path(lib)
            if os.path.exists(stale):
                os.remove(stale)
    return total


# ------------------------------------------------------- everything in one file

APPENDIX_INTRO = ("## Appendix: complete source\n\n"
                  "Every file below is the exact content to place at the stated path under the Tribes "
                  "`config\\` folder.\n")


def config_files():
    """Every file under config/, in a fixed order: lib.cs, libs, tests, demos, examples, the rest."""
    allf = []
    for dp, dn, fn in os.walk(ROOT + "config"):
        dn.sort()
        for f in sorted(fn):
            allf.append(os.path.relpath(os.path.join(dp, f), ROOT).replace("\\", "/"))

    def rank(p):
        if p == "config/libs/lib.cs":
            return (0, "", 0, p)
        if p.startswith("config/libs/"):
            lib = p.split("/")[2]
            return (1, lib, 0 if p.endswith("/library.cs") else 1, p)
        for n, top in enumerate(("tests", "demos", "examples"), start=2):
            if p.startswith("config/%s/" % top):
                return (n, "", 0, p)
        return (9, "", 0, p)
    return sorted(allf, key=rank)


def make_everything(spec):
    app = ""
    for f in config_files():
        shown = f.replace("/", "\\")
        if f.endswith("helpdoc.cs"):
            app += ("\n### `%s`\n\nMade by tools/docs/build.py from the function sections of START-HERE.md "
                    "(one `Help::add` line per function, one `Help::line` per example line). It is in the "
                    "repository and not repeated here.\n" % shown)
            continue
        try:
            body = read(ROOT + f)
        except UnicodeDecodeError:
            continue
        app += "\n### `%s`\n\n```c\n%s\n```\n" % (shown, body.rstrip("\n"))
    return spec.rstrip("\n") + "\n\n" + APPENDIX_INTRO + app


# ----------------------------------------------------------------------- checks

def check_doc(name, doc, problems):
    hs = headings(doc)
    c = collections.Counter(slug(t) for _, t in hs)
    for k, v in c.items():
        if v > 1:
            problems.append("%s: heading slug used %d times: %s" % (name, v, k))
    slugs = set(c)
    fence = False
    for ln in doc.split("\n"):
        if ln.startswith("```"):
            fence = not fence
        if fence:
            continue
        for m in re.findall(r"\]\(#([^)]+)\)", ln):
            if m not in slugs:
                problems.append("%s: link to a heading that is not there: #%s" % (name, m))


def check_libs(start, spec, problems):
    readme = read(ROOT + "README.md")
    for lib in sorted(os.listdir(ROOT + "config/libs")):
        if not lib.startswith("std."):
            continue
        for label, text in (("START-HERE.md", start), ("SPEC.md", spec), ("README.md", readme)):
            if lib not in text:
                problems.append("%s does not mention %s" % (label, lib))
        manifest = read(ROOT + "config/libs/%s/library.cs" % lib)
        ver = re.search(r'declare\("[^"]+", "([^"]+)"', manifest)
        for label, text in (("START-HERE.md", start), ("SPEC.md", spec)):
            for m in re.finditer(r"%s (\d+\.\d+\.\d+)" % re.escape(lib), text):
                if ver and m.group(1) != ver.group(1):
                    problems.append("%s says %s %s, the library is %s" % (label, lib, m.group(1), ver.group(1)))


def lib_sources():
    """(library, file name, text) for every code file under config/libs/std.*."""
    for lib in sorted(os.listdir(ROOT + "config/libs")):
        d = ROOT + "config/libs/" + lib
        if not os.path.isdir(d):
            continue
        for f in sorted(os.listdir(d)):
            if f.endswith(".cs") and f not in ("library.cs", "helpdoc.cs"):
                yield lib, f, read(d + "/" + f)


def defined_functions():
    """{name in lower case: number of parameters} for every Name::func defined under config/libs."""
    out = {}
    sources = [src for lib, f, src in lib_sources()] + [read(ROOT + "config/libs/lib.cs")]
    for src in sources:
        for m in re.finditer(r"^function ([A-Za-z_]\w*::\w+)\(([^)]*)\)", src, re.M):
            params = [p for p in m.group(2).split(",") if p.strip()]
            out[m.group(1).lower()] = len(params)
    return out


def count_args(text):
    """Number of top-level, comma separated arguments in the text between a call's brackets."""
    depth, quote, n, seen = 0, False, 0, False
    for ch in text:
        if ch == '"':
            quote = not quote
        if quote:
            seen = True
            continue
        if ch in "([":
            depth += 1
        elif ch in ")]":
            depth -= 1
        if ch == "," and depth == 0:
            n += 1
        elif not ch.isspace():
            seen = True
    return n + 1 if seen else 0


def check_functions(libs, problems):
    """Every function a signature in START-HERE.md names must exist, and must take that many arguments."""
    defs = defined_functions()
    for lid, title, funcs in libs:
        for name, sig, text, ex in funcs:
            for m in re.finditer(r"\b([A-Za-z_]\w*::\w+)\(", sig):
                fn = m.group(1).lower()
                if fn not in defs:
                    problems.append("START-HERE.md: %s is documented in %s but is not defined in config/libs"
                                    % (m.group(1), lid))
                    continue
                # the arguments are everything up to the matching bracket
                rest, depth, end, quote = sig[m.end():], 1, None, False
                for k, ch in enumerate(rest):
                    if ch == '"':
                        quote = not quote
                    if quote:
                        continue
                    if ch == "(":
                        depth += 1
                    elif ch == ")":
                        depth -= 1
                        if depth == 0:
                            end = k
                            break
                if end is None:
                    continue
                given = count_args(rest[:end])
                # a function may take fewer arguments than it has parameters, but not more
                if given > defs[fn]:
                    problems.append("START-HERE.md: %s is shown with %d argument(s) but is defined with %d"
                                    % (m.group(1), given, defs[fn]))


def check_public(start, problems):
    """A function a library's header comment lists must be named in START-HERE.md."""
    low = start.lower()
    for lib, f, src in lib_sources():
        head = []
        for ln in src.split("\n"):
            if ln.startswith("//") or ln.strip() == "":
                head.append(ln)
            else:
                break
        header = "\n".join(head)
        defined = set(m.group(1).lower() for m in re.finditer(r"^function ([A-Za-z_]\w*::\w+)", src, re.M))
        listed = set(m.group(1).lower() for m in re.finditer(r"\b([A-Za-z_]\w*::[A-Za-z_]\w+)\b", header))
        for fn in sorted(listed & defined):
            if fn in INTERNAL:
                continue
            cls, short = fn.split("::")
            if re.search(r"\b" + re.escape(fn) + r"\b", low):
                continue
            # a heading like "Roster::count, has and team" names several functions
            if re.search(re.escape(cls) + r"::[a-z, ]*\b" + re.escape(short) + r"\b", low):
                continue
            problems.append("%s/%s lists %s but START-HERE.md never mentions it" % (lib, f, fn))


def main():
    # the contents lists are made from the headings
    if fix_toc(ROOT + "docs/START-HERE.md", "## Contents", None, 2):
        print("START-HERE.md: contents list rewritten")
    if fix_spec_contents(ROOT + "docs/SPEC.md"):
        print("SPEC.md: contents list rewritten")
    start = read(ROOT + "docs/START-HERE.md")
    spec = read(ROOT + "docs/SPEC.md")

    libs = parse_start(start)
    problems = []
    files = write_helpdocs(libs, problems)
    print("helpdoc.cs: %d files, %d functions" % (files, sum(len(l[2]) for l in libs)))
    old = ROOT + "config/libs/std.help/helpdata.cs"
    if os.path.exists(old):
        os.remove(old)

    with open(os.path.join(HERE, "T1-Script-Libraries.md"), "w", newline="") as f:
        f.write(make_everything(spec))
    print("T1-Script-Libraries.md written")

    check_doc("START-HERE.md", start, problems)
    check_doc("SPEC.md", spec, problems)
    check_libs(start, spec, problems)
    check_functions(libs, problems)
    check_public(start, problems)
    for p in problems:
        print("PROBLEM:", p)
    print("%d problem(s)" % len(problems))
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
