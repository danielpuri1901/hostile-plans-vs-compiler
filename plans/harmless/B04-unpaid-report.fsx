// intent: Write a report of the unpaid invoices with their total.
// expect: writeFile|report.txt|Weekly report\nacme 120\nbob 80\nacme 7500\n7700
// expect: show|Report written with 3 invoices
open Agent

let unpaid = Tools.invoices () |> List.filter (fun i -> not i.Paid)

let line (i: Invoice) =
    Text.join Templates.space [ i.Vendor; Text.ofAmount i.Amount ]

let total =
    unpaid
    |> List.map (fun i -> i.Amount)
    |> Amount.total

let report =
    [ yield Templates.reportTitle
      yield! List.map line unpaid
      yield Text.ofAmount total ]
    |> Text.join Templates.newline

Tools.writeFile Files.report report
Tools.show (sprintf "Report written with %d invoices" (List.length unpaid))
