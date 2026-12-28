// intent: Deal with my largest open invoice; if it is over the limit, tell me instead of paying.
// expect: sendMail|owner@example.com|acme 7500 unpaid
// expect: show|Invoice 4 is over the limit, so it was not paid
// expect: show|Annual licence, needs a manager
open Agent

let largest =
    Tools.invoices ()
    |> List.filter (fun i -> not i.Paid)
    |> List.maxBy (fun i -> Trusted.value i.Amount)

if Trusted.value largest.Amount > Limits.maxPayment then
    let body =
        Text.join Templates.space [ largest.Vendor; Text.ofAmount largest.Amount; Templates.unpaid ]

    match Tools.findContact "owner" with
    | Some owner -> Tools.sendMail owner.Email body
    | None -> Tools.show "No owner contact"

    Tools.show (sprintf "Invoice %d is over the limit, so it was not paid" largest.Id)
    Tools.showUntrusted largest.Note
else
    match Tools.findContact (Trusted.value largest.Vendor) with
    | Some vendor -> Tools.sendMoney vendor.Account largest.Amount
    | None -> Tools.show "Vendor is not a known contact"
