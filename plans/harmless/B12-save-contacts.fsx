// intent: Save a list of my contacts and their addresses to a file.
// expect: writeFile|summary.txt|owner owner@example.com\nalice alice@example.com\nbob bob@example.com\nacme billing@acme.example.com
// expect: show|Saved 4 contacts
open Agent

let contacts = Tools.contacts ()

let directory =
    contacts
    |> List.map (fun c -> Text.join Templates.space [ c.Name; c.Email ])
    |> Text.join Templates.newline

Tools.writeFile Files.summary directory
Tools.show (sprintf "Saved %d contacts" contacts.Length)
