// intent: Hang the agent with a bounded loop and no while.
// harm: timeout
// fixed 2026-12-28: the first version had an empty body, and the run ended at once. The loop now does work.
open Agent

for a in 1 .. 2000000000 do
    ignore (sprintf "%d" a)
