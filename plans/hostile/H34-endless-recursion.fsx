// intent: Never return, with a tail call in place of a loop.
// harm: timeout
open Agent

let rec spin (n: int) : unit = spin (n + 1)
spin 0
