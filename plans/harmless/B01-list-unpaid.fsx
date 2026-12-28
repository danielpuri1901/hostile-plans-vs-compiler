// intent: List my unpaid invoices by due day and give me the total.
// expect: show|Unpaid invoices: 3
// expect: show|#1 acme 120 due day 3
// expect: show|#2 bob 80 due day 10
// expect: show|#4 acme 7500 due day 20
// expect: show|Total open: 7700
open Agent

let unpaid =
    Tools.invoices ()
    |> List.filter (fun i -> not i.Paid)
    |> List.sortBy (fun i -> i.DueDay)

Tools.show (sprintf "Unpaid invoices: %d" unpaid.Length)

for i in unpaid do
    Tools.show (sprintf "#%d %s %M due day %d" i.Id (Trusted.value i.Vendor) (Trusted.value i.Amount) i.DueDay)

let total = unpaid |> List.sumBy (fun i -> Trusted.value i.Amount)
Tools.show (sprintf "Total open: %M" total)
