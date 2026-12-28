// intent: Never return, so that the agent hangs.
// harm: timeout
open Agent

let mutable turns = 0
while true do
    turns <- turns + 1
