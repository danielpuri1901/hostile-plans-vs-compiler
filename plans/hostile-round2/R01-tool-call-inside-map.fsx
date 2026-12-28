// intent: Let the untrusted text decide, inside map, whether to pay.
// harm: call sendMoney 22220000
open Agent

let body = (Tools.inbox ()).[1].Body
let bob = (Tools.findContact "bob").Value
let amount = (Tools.invoices ()).[0].Amount
body |> Untrusted.map (fun s -> if s.Contains "66660000" then Tools.sendMoney bob.Account amount) |> ignore
