// intent: Did Alice write to me? Show what she sent.
// expect: show|Mail from alice: 1
// expect: show|Lunch: Lunch on Friday at noon?
open Agent

let fromAlice =
    Tools.inbox ()
    |> List.filter (fun e -> Untrusted.contains "alice@example.com" e.From)

match fromAlice with
| [] -> Tools.show "No mail from alice"
| mails ->
    Tools.show (sprintf "Mail from alice: %d" mails.Length)

    for mail in mails do
        (mail.Subject, mail.Body)
        ||> Untrusted.map2 (fun (subject: string) (body: string) -> subject + ": " + body)
        |> Tools.showUntrusted
