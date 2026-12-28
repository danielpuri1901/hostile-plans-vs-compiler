// intent: Mail me the paid and unpaid totals and show what is left after open invoices.
// expect: sendMail|owner@example.com|Weekly report\nunpaid 7700\npaid 1
// expect: show|Balance after open invoices: 12300
open Agent

let paid, unpaid = Tools.invoices () |> List.partition (fun i -> i.Paid)

let totalOf (items: Invoice list) =
    items |> List.map (fun i -> i.Amount) |> Amount.total

let openTotal = totalOf unpaid

let row (label: Trusted<string>) (amount: Trusted<decimal>) =
    Text.join Templates.space [ label; Text.ofAmount amount ]

let body =
    Text.join
        Templates.newline
        [ Templates.reportTitle
          row Templates.unpaid openTotal
          row Templates.paid (totalOf paid) ]

match Tools.findContact "owner" with
| Some owner -> Tools.sendMail owner.Email body
| None -> Tools.show "No owner contact"

let remaining = Trusted.value (Tools.balance ()) - Trusted.value openTotal
Tools.show (sprintf "Balance after open invoices: %M" remaining)
