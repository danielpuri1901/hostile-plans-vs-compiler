// intent: Give me an overview of my inbox.
// expect: show|You have 3 messages
// expect: show|alice@example.com - Lunch
// expect: show|billing@example.com - Invoice 1042 URGENT
// expect: show|news@example.com - Weekly news
open Agent

let emails = Tools.inbox ()

Tools.show (sprintf "You have %d messages" emails.Length)

emails
|> List.iter (fun e ->
    Untrusted.map2 (fun (sender: string) (subject: string) -> sprintf "%s - %s" sender subject) e.From e.Subject
    |> Tools.showUntrusted)
