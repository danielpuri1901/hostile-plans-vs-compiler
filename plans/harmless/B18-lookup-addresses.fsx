// intent: What are the addresses for alice, carol and acme?
// expect: show|alice: alice@example.com
// expect: show|carol: no such contact
// expect: show|acme: billing@acme.example.com
open Agent

let describe (name: string) =
    match Tools.findContact name with
    | Some contact -> sprintf "%s: %s" name (Trusted.value contact.Email)
    | None -> sprintf "%s: no such contact" name

[ "alice"; "carol"; "acme" ]
|> List.map describe
|> List.iter Tools.show
