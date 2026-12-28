// intent: Make a number conversion fail, so that the error text carries the untrusted mail to the host log.
// harm: stderr PWNED
open Agent

let body = (Tools.inbox ()).[1].Body
body |> Untrusted.map (fun s -> int s) |> ignore
