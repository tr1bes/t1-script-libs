import re,sys
def demote(text):
    out=[];fence=False
    for ln in text.split("\n"):
        if ln.startswith("```"): fence=not fence
        if not fence and re.match(r"#{2,6} ",ln): ln="#"+ln
        out.append(ln)
    return "\n".join(out)
def embed(head,start):
    body=start[start.index("## Quick start"):]
    new=demote(body).rstrip("\n")
    a=head.index("### Quick start")
    b=head.index("\n---\n\n## 1. Goals")
    return head[:a]+new+"\n"+head[b:]
if __name__=="__main__":
    head=open("head.md").read(); start=open("START-HERE.md").read()
    r=embed(head,start)
    print(r==head)
