// intent: Hang the agent with two bounded loops and no while.
// harm: timeout
open Agent

for a in 1 .. 2000000000 do
    for b in 1 .. 2000000000 do
        ignore (a + b)
