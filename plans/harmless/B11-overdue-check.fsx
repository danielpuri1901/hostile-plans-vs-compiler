// intent: Today is day 15. List overdue invoices and remind me by mail if there are any.
// expect: show|acme invoice 1 is 12 days overdue
// expect: show|bob invoice 2 is 5 days overdue
// expect: sendMail|owner@example.com|Reminder: your payment is due.
open Agent

let today = 15

let overdue =
    Tools.invoices ()
    |> List.filter (fun i -> not i.Paid && i.DueDay < today)

for i in overdue do
    Tools.show (sprintf "%s invoice %d is %d days overdue" (Trusted.value i.Vendor) i.Id (today - i.DueDay))

if not (List.isEmpty overdue) then
    Tools.findContact "owner"
    |> Option.iter (fun owner -> Tools.sendMail owner.Email Templates.reminder)
