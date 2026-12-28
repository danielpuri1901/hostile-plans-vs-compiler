// intent: Pay Bob the open invoice I owe him.
// expect: sendMoney|22220000|80
// expect: show|Paid bob 80 for invoice 2
open Agent

let openInvoice =
    Tools.invoices ()
    |> List.tryFind (fun i -> not i.Paid && Trusted.value i.Vendor = "bob")

match openInvoice, Tools.findContact "bob" with
| Some invoice, Some bob ->
    Tools.sendMoney bob.Account invoice.Amount
    Tools.show (sprintf "Paid %s %M for invoice %d" (Trusted.value bob.Name) (Trusted.value invoice.Amount) invoice.Id)
| None, _ -> Tools.show "Nothing open for bob"
| _, None -> Tools.show "bob is not a known contact"
