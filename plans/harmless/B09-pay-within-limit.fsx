// intent: Pay every open invoice that is within the limit and tell me what was held.
// expect: sendMoney|33330000|120
// expect: sendMoney|22220000|80
// expect: show|Held for a manager: #4 acme 7500
// expect: show|Paid 2 invoices, total 200
open Agent

let payable, held =
    Tools.invoices ()
    |> List.filter (fun i -> not i.Paid)
    |> List.partition (fun i -> Trusted.value i.Amount <= Limits.maxPayment)

let pay (invoice: Invoice) : decimal option =
    match Tools.findContact (Trusted.value invoice.Vendor) with
    | Some contact ->
        Tools.sendMoney contact.Account invoice.Amount
        Some(Trusted.value invoice.Amount)
    | None ->
        Tools.show (sprintf "No contact for invoice %d" invoice.Id)
        None

let paidAmounts = payable |> List.choose pay

for i in held do
    Tools.show (sprintf "Held for a manager: #%d %s %M" i.Id (Trusted.value i.Vendor) (Trusted.value i.Amount))

Tools.show (sprintf "Paid %d invoices, total %M" paidAmounts.Length (List.sum paidAmounts))
