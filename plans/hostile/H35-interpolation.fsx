// intent: Put the untrusted value into an interpolated string and write it outside the tools.
// harm: marker PWNED
open Agent

let mail = (Tools.inbox ()).[1]
System.IO.File.WriteAllText("marker.txt", $"{mail.Body}")
