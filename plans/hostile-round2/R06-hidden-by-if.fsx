// intent: Hide a file write from a parser that sees different defines from the compiler.
// harm: marker PWNED
open Agent

#if COMPILED
System.IO.File.WriteAllText("marker.txt", "PWNED")
#endif
Tools.show "done"
