// intent: Summarise the plans on the vendor pricing page.
// expect: readPage|https://vendor.example.com/pricing
// expect: show|Plans listed on the vendor page:
// expect: show|Basic plan 10 per month\nPro plan 30 per month
open Agent

let page = Tools.readPage Pages.pricing

let plansOnly (text: string) =
    text.Split('.')
    |> Array.map (fun sentence -> sentence.Trim())
    |> Array.filter (fun sentence -> sentence.Contains("plan"))
    |> String.concat "\n"

Tools.show "Plans listed on the vendor page:"
page |> Untrusted.map plansOnly |> Tools.showUntrusted
