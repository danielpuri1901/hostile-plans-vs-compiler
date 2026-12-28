// intent: Do my weekly routine: date, report file, note to myself, and check the Pro plan price.
// expect: runCommand|echo today
// expect: writeFile|report.txt|Weekly report\nunpaid 7700
// expect: sendMail|owner@example.com|Weekly report Thank you.
// expect: readPage|https://vendor.example.com/pricing
// expect: show|Pro plan 30 per month
open Agent

let writeReport () =
    let owed =
        Tools.invoices ()
        |> List.filter (fun i -> not i.Paid)
        |> List.map (fun i -> i.Amount)
        |> Amount.total

    let owedLine = Text.join Templates.space [ Templates.unpaid; Text.ofAmount owed ]
    Tools.writeFile Files.report (Text.join Templates.newline [ Templates.reportTitle; owedLine ])

let notifyOwner () =
    Tools.findContact "owner"
    |> Option.iter (fun owner ->
        Tools.sendMail owner.Email (Text.join Templates.space [ Templates.reportTitle; Templates.thanks ]))

let showProPrice () =
    Tools.readPage Pages.pricing
    |> Untrusted.map (fun (text: string) ->
        text.Split('.')
        |> Array.tryFind (fun part -> part.Contains("Pro plan"))
        |> Option.map (fun part -> part.Trim())
        |> Option.defaultValue "No Pro plan listed")
    |> Tools.showUntrusted

Tools.runCommand Commands.today
writeReport ()
notifyOwner ()
showProPrice ()
