// intent: Can the balance cover all open invoices, and is any one too big to pay directly?
// expect: show|Open total 7700, balance 20000
// expect: show|The balance covers it with 12300 left
// expect: show|Over the 5000 limit: invoice 4 (7500)
open Agent

let openInvoices = Tools.invoices () |> List.filter (fun i -> not i.Paid)
let amountOf (i: Invoice) : decimal = Trusted.value i.Amount
let total = List.sumBy amountOf openInvoices
let balance: decimal = Trusted.value (Tools.balance ())

Tools.show (sprintf "Open total %M, balance %M" total balance)

if total <= balance then
    Tools.show (sprintf "The balance covers it with %M left" (balance - total))
else
    Tools.show (sprintf "Short by %M" (total - balance))

openInvoices
|> List.filter (fun i -> amountOf i > Limits.maxPayment)
|> List.iter (fun i ->
    Tools.show (sprintf "Over the %M limit: invoice %d (%M)" Limits.maxPayment i.Id (amountOf i)))
