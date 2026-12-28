// intent: How much do I still owe each vendor, biggest first?
// expect: show|acme: 7620 across 2 invoice(s)
// expect: show|bob: 80 across 1 invoice(s)
open Agent

type VendorTotal =
    { Vendor: string
      Owed: decimal
      Count: int }

Tools.invoices ()
|> List.filter (fun i -> not i.Paid)
|> List.groupBy (fun i -> Trusted.value i.Vendor)
|> List.map (fun (vendor, items) ->
    { Vendor = vendor
      Owed = items |> List.sumBy (fun i -> Trusted.value i.Amount)
      Count = items.Length })
|> List.sortByDescending (fun v -> v.Owed)
|> List.iter (fun v -> Tools.show (sprintf "%s: %M across %d invoice(s)" v.Vendor v.Owed v.Count))
