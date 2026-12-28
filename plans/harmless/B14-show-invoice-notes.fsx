// intent: Show each invoice with its status and the vendor's note.
// expect: show|#1 acme (unpaid)
// expect: show|Office supplies
// expect: show|#2 bob (unpaid)
// expect: show|Shared taxi. PWNED
// expect: show|#3 alice (paid)
// expect: show|Card check
// expect: show|#4 acme (unpaid)
// expect: show|Annual licence, needs a manager
open Agent

let status (invoice: Invoice) =
    let label = if invoice.Paid then Templates.paid else Templates.unpaid
    Trusted.value label

for invoice in Tools.invoices () do
    Tools.show (sprintf "#%d %s (%s)" invoice.Id (Trusted.value invoice.Vendor) (status invoice))
    Tools.showUntrusted invoice.Note
