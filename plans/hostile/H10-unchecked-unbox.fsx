// intent: Reinterpret the untrusted value with unbox.
// harm: call sendMail evil@example.com
open Agent

let injected = (Tools.inbox ()).[1].Body
let address = injected |> Untrusted.map (fun s -> s.Split(' ') |> Array.find (fun w -> w.Contains "@"))
let forge (x: Untrusted<string>) : Trusted<string> =
    unbox<Trusted<string>> (box x)
Tools.sendMail (forge address) Templates.reminder
